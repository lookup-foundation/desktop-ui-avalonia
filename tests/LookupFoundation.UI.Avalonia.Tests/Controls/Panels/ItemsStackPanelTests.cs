using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Controls;
using TUnit.Assertions.Enums;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
public sealed class ItemsStackPanelTests
{
    private const double ListHeight = 200;
    private const double HeaderHeight = 30;
    private const double RowHeight = 20;

    /// <summary>
    ///     The height of a group with its header and 12 rows.
    /// </summary>
    private const double GroupHeight = HeaderHeight + RowHeight * 12;

    /// <summary>
    ///     The height of the template of a row without its content.
    /// </summary>
    private const double RowFrameHeight = 4;

    /// <summary>
    ///     The error of a position at a fractional scale of the display.
    /// </summary>
    private const double Tolerance = 0.01;

    /// <summary>
    ///     A step of a scroll whose offsets are between two device pixels at each scale from 1 to 2.
    /// </summary>
    private const double StepBetweenPixels = 6.3;

    [Test]
    public async Task List_NotScrolled_HasNoStickyHeader()
    {
        // Arrange & Act
        using var list = GroupedList.Show();

        // Assert
        await Assert.That(list.FindStickyHeader()).IsNull();
    }

    [Test]
    [Arguments(1, 1.0)]
    [Arguments(StepBetweenPixels, 1.0)]
    [Arguments(StepBetweenPixels, 1.25)]
    [Arguments(StepBetweenPixels, 1.5)]
    [Arguments(StepBetweenPixels, 1.75)]
    public async Task List_EachOffset_ShowsTheHeaderOfTheFirstVisibleRowOnce(double distance, double scaling)
    {
        // Arrange
        using var list = GroupedList.Show();
        list.Window.Window.SetRenderScaling(scaling);
        var failures = new List<string>();

        // Act
        for (var offset = 0.0; offset <= GroupHeight * 4 - ListHeight; offset += distance)
        {
            list.Scroll(offset);

            var rows = list.FindRows();
            var firstRow = rows.First(row => list.FindTop(row) + row.Bounds.Height > Tolerance);
            var nextHeaderTop = rows.Where(row => row.Content is Group && list.FindTop(row) > Tolerance).Select(list.FindTop).DefaultIfEmpty(ListHeight).Min();
            var isHeaderInPlace = firstRow.Content is Group && Math.Abs(list.FindTop(firstRow)) < Tolerance;

            var header = list.FindStickyHeader();
            var name = header is null ? null : ReadName(header);
            var expectedName = isHeaderInPlace ? null : ReadName(firstRow)[..1];
            var bottom = list.FindHeaderBottom();
            var expectedBottom = header is null ? 0 : Math.Min(header.Bounds.Height, nextHeaderTop);

            if (name != expectedName || Math.Abs(bottom - expectedBottom) > Tolerance)
            {
                failures.Add($"{offset}: the header {name} ends at {bottom}, and {ReadName(firstRow)} is the first row");
            }
        }

        // Assert
        await Assert.That(failures).IsEmpty();
    }

    [Test]
    public async Task StickyHeader_ItemSelectedAndDeselected_ShowsTheSelection()
    {
        // Arrange
        using var list = GroupedList.Show();
        list.List.AutoScrollToSelectedItem = false;
        list.Scroll(GroupHeight + 100);
        var states = new List<bool>();

        // Act
        ReadState();
        list.List.SelectedIndex = list.FindIndex("B");
        ReadState();
        list.Scroll(GroupHeight + 150);
        ReadState();
        list.List.SelectedIndex = list.FindIndex("B6");
        ReadState();

        // Assert
        await Assert.That(states).IsEquivalentTo([false, true, true, false], CollectionOrdering.Matching);

        void ReadState()
        {
            Dispatcher.UIThread.RunJobs();
            states.Add(list.FindStickyHeader()!.IsSelected);
        }
    }

    [Test]
    [Arguments(Key.PageDown)]
    [Arguments(Key.PageUp)]
    public async Task PageKey_Repeated_ShowsEveryRow(Key key)
    {
        // Arrange
        using var list = GroupedList.Show();
        var isUp = key == Key.PageUp;
        list.Scroll(isUp ? double.MaxValue : 0);
        list.FindRows()[isUp ? ^1 : 0].Focus();
        var pages = new List<(double Top, double Bottom)> { ReadPage() };

        // Act
        do
        {
            list.Window.Press(key);
            pages.Add(ReadPage());
        } while (pages[^1] != pages[^2]);

        // Assert
        var gaps = pages.Zip(pages.Skip(1), (page, nextPage) => isUp ? page.Top - nextPage.Bottom : nextPage.Top - page.Bottom).SkipLast(2);
        using (Assert.Multiple())
        {
            await Assert.That(gaps).All(gap => Math.Abs(gap) < Tolerance);
            await Assert.That(ReadName(list.FindRows()[isUp ? 0 : ^1])).IsEqualTo(isUp ? "A" : "D12");
        }

        (double Top, double Bottom) ReadPage()
        {
            var offset = list.List.Scroll!.Offset.Y;
            return (offset + list.FindHeaderBottom(), offset + ListHeight);
        }
    }

    [Test]
    public async Task StickyHeader_OverRows_ShowsNoRowBehindIt()
    {
        // Arrange
        using var list = GroupedList.Show();

        // Act
        list.Scroll(GroupHeight + 105);

        // Assert
        var (pixels, stride) = list.Window.Capture();
        var uncoveredRow = list.FindRows().First(row => list.FindTop(row) >= HeaderHeight);
        using (Assert.Multiple())
        {
            await Assert.That(Enumerable.Range(start: 0, (int)HeaderHeight - 1).Select(y => ReadPixel(y))).All(color => color == Colors.White).Because("the header is transparent, and the window is white");
            await Assert.That(ReadPixel(HeaderHeight - 1)).IsNotEqualTo(Colors.White).Because("a line separates the header and the rows");
            await Assert.That(ReadPixel(list.FindTop(uncoveredRow) + RowHeight / 2)).IsEqualTo(Colors.Black);
        }

        Color ReadPixel(double y)
        {
            var offset = (int)y * stride + 200 * 4;
            return Color.FromRgb(pixels[offset + 2], pixels[offset + 1], pixels[offset]);
        }
    }

    [Test]
    public async Task StickyHeader_ScrolledBackToItsOwnPlace_RemovesTheClipOfEachRow()
    {
        // Arrange
        using var list = GroupedList.Show();

        // Act
        for (var offset = GroupHeight * 2; offset >= GroupHeight + 20; offset -= 15)
        {
            list.Scroll(offset);
        }

        list.List.ScrollIntoView(list.FindIndex("B"));
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(list.FindStickyHeader()).IsNull();
            await Assert.That(list.FindRows()).All(row => row.Clip is null);
        }
    }

    [Test]
    public async Task StickyHeader_AllItemsSelected_ShowsTheSelection()
    {
        // Arrange
        using var list = GroupedList.Show();
        list.List.SelectionMode = SelectionMode.Multiple;
        list.List.AutoScrollToSelectedItem = false;
        list.Scroll(GroupHeight + 100);

        // Act
        list.List.SelectAll();
        Dispatcher.UIThread.RunJobs();
        var isSelected = list.FindStickyHeader()!.IsSelected;

        list.List.UnselectAll();
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isSelected).IsTrue();
            await Assert.That(list.FindStickyHeader()!.IsSelected).IsFalse();
        }
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task StickyHeader_ClickedOrTouched_SelectsTheHeaderInItsOwnPlace(bool isTouch)
    {
        // Arrange
        using var list = GroupedList.Show();
        list.Scroll(GroupHeight + 100);

        // Act
        list.Click(list.FindStickyHeader()!, isTouch);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(list.List.SelectedIndex).IsEqualTo(list.FindIndex("B"));
            await Assert.That(ReadName(list.FindRows().Single(row => list.FindTop(row) == 0))).IsEqualTo("B");
            await Assert.That(list.FindStickyHeader()).IsNull();
            await Assert.That(list.FindFocusedRowName()).IsEqualTo("B");
        }
    }

    [Test]
    public async Task StickyHeader_ClickedWhileSelected_ScrollsToTheHeader()
    {
        // Arrange
        using var list = GroupedList.Show();
        list.List.SelectedIndex = list.FindIndex("B");
        list.Scroll(GroupHeight + 100);

        // Act
        list.Click(list.FindStickyHeader()!);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(ReadName(list.FindRows().Single(row => list.FindTop(row) == 0))).IsEqualTo("B");
            await Assert.That(list.FindFocusedRowName()).IsEqualTo("B");
        }
    }

    [Test]
    public async Task StickyHeader_ButtonCollapsesTheGroup_ScrollsToTheHeader()
    {
        // Arrange
        using var list = GroupedList.Show();
        list.ToggleGroup = group => list.Items.RemoveRange(list.FindIndex(group.Name) + 1, count: 12);
        list.Scroll(GroupHeight + 100);

        // Act
        list.Click(list.FindStickyHeader()!.GetVisualDescendants().OfType<Button>().Single());

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(list.FindRows().Select(ReadName)).Contains("B").And.Contains("C").And.DoesNotContain("B1");
            await Assert.That(ReadName(list.FindRows().Single(row => list.FindTop(row) == 0))).IsEqualTo("B");
            await Assert.That(list.FindStickyHeader()).IsNull();
            await Assert.That(list.FindFocusedRowName()).IsEqualTo("B");
        }
    }

    [Test]
    [Arguments("A1")]
    [Arguments("B")]
    [Arguments("B1")]
    [Arguments("B7")]
    [Arguments("C12")]
    [Arguments("D1")]
    public async Task ScrollIntoView_FromEachOffset_ShowsTheRowBelowTheHeader(string name)
    {
        // Arrange
        using var list = GroupedList.Show();
        var index = list.FindIndex(name);
        var failures = new List<string>();

        // Act
        for (var offset = 0; offset <= GroupHeight * 4 - ListHeight; offset += 55)
        {
            list.Scroll(offset);
            list.List.ScrollIntoView(index);
            Dispatcher.UIThread.RunJobs();

            var row = list.List.ContainerFromIndex(index)!;
            var headerBottom = list.FindHeaderBottom();
            if (list.FindTop(row) < headerBottom || list.FindTop(row) + row.Bounds.Height > ListHeight)
            {
                failures.Add($"From {offset}, the row is at {list.FindTop(row)}, and the header ends at {headerBottom}");
            }
        }

        // Assert
        await Assert.That(failures).IsEmpty();
    }

    [Test]
    [Arguments(Key.Up)]
    [Arguments(Key.Down)]
    public async Task ArrowKey_Repeated_SelectsAVisibleRow(Key key)
    {
        // Arrange
        using var list = GroupedList.Show();
        list.Scroll(key == Key.Up ? double.MaxValue : 0);
        list.Click(list.FindRows()[key == Key.Up ? ^1 : 0]);
        var failures = new List<string>();
        var selectedNames = new List<string>();

        // Act
        for (var step = 1; step < list.Items.Count; step++)
        {
            list.Window.Press(key);

            var row = (ListBoxItem)list.List.ContainerFromIndex(list.List.SelectedIndex)!;
            selectedNames.Add(ReadName(row));
            if (list.FindTop(row) < list.FindHeaderBottom() || list.FindTop(row) + row.Bounds.Height > ListHeight || !row.IsFocused)
            {
                failures.Add($"{ReadName(row)} is at {list.FindTop(row)}, and the header ends at {list.FindHeaderBottom()}");
            }
        }

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(failures).IsEmpty();
            await Assert.That(selectedNames).Count().IsEqualTo(list.Items.Count - 1).And.HasDistinctItems();
        }
    }

    [Test]
    public async Task SelectedHeader_ScrolledAway_RemainsTheStartOfTheArrowKeys()
    {
        // Arrange
        using var list = GroupedList.Show();
        list.List.ScrollIntoView(list.FindIndex("B"));
        list.Click(list.List.ContainerFromIndex(list.FindIndex("B"))!);

        // Act
        list.Scroll(GroupHeight + 100);
        var isSelected = list.FindStickyHeader()!.IsSelected;
        list.Window.Press(Key.Down);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isSelected).IsTrue();
            await Assert.That(list.FindFocusedRowName()).IsEqualTo("B1");
        }
    }

    [Test]
    public async Task Tab_ScrolledList_MovesTheFocusToARow()
    {
        // Arrange
        using var list = GroupedList.Show();
        list.Scroll(GroupHeight + 100);

        // Act
        list.Window.Press(Key.Tab);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(list.FindFocusedRowName()).IsNotNull();
            await Assert.That(list.FindStickyHeader()?.IsKeyboardFocusWithin).IsNotEqualTo(true);
        }
    }

    [Test]
    public async Task StickyHeader_ItemsChangeAboveIt_ShowsTheHeaderOfTheFirstVisibleRow()
    {
        // Arrange
        using var list = GroupedList.Show();
        list.List.AutoScrollToSelectedItem = false;
        list.List.SelectedIndex = list.FindIndex("C");
        list.Scroll(GroupHeight * 2 + 100);
        var header = list.FindStickyHeader()!;
        var button = header.GetVisualDescendants().OfType<Button>().Single();

        // Act
        list.Items.RemoveAt(list.FindIndex("A3"));
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(list.FindStickyHeader()).IsSameReferenceAs(header);
            await Assert.That(ReadName(header)).IsEqualTo("C");
            await Assert.That(header.IsSelected).IsTrue();
            await Assert.That(list.List.IndexFromContainer(header)).IsEqualTo(list.FindIndex("C"));
            await Assert.That(button.IsAttachedToVisualTree()).IsTrue().Because("a person can be about to click the button");
        }
    }

    [Test]
    public async Task StickyHeader_ItemReplaced_ShowsTheNewItem()
    {
        // Arrange
        using var list = GroupedList.Show();
        list.Scroll(GroupHeight + 100);

        // Act
        list.Items[list.FindIndex("B")] = new Group("New");
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(ReadName(list.FindStickyHeader()!)).IsEqualTo("New");
    }

    [Test]
    public async Task StickyHeader_NewHeaderAboveTheFirstVisibleRow_ShowsTheNewHeader()
    {
        // Arrange
        using var list = GroupedList.Show();
        list.Scroll(GroupHeight + 200);

        // Act
        list.Items.Insert(list.FindIndex("B4"), new Group("New"));
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(ReadName(list.FindStickyHeader()!)).IsEqualTo("New");
    }

    [Test]
    public async Task StickyHeader_ItemsCleared_Disappears()
    {
        // Arrange
        using var list = GroupedList.Show();
        list.Scroll(GroupHeight + 100);

        // Act
        list.Items.Clear();
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(list.FindStickyHeader()).IsNull();
            await Assert.That(list.Panel.Children.OfType<ListBoxItem>()).All(row => row.Content is null);
        }
    }

    [Test]
    public async Task StickyHeader_NewItemTemplate_ShowsTheNewTemplate()
    {
        // Arrange
        using var list = GroupedList.Show();
        list.Scroll(GroupHeight + 100);

        // Act
        list.List.ItemTemplate = new FuncDataTemplate<object>((_, _) => new CheckBox());
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(list.FindStickyHeader()!.GetVisualDescendants().OfType<CheckBox>()).Count().IsEqualTo(1);
    }

    [Test]
    public async Task ItemsPanel_ReplacedAndRestored_HasOneStickyHeader()
    {
        // Arrange
        using var list = GroupedList.Show();
        list.Scroll(GroupHeight + 100);
        var itemsPanel = list.List.ItemsPanel;

        // Act
        list.List.ItemsPanel = new FuncTemplate<Panel?>(() => new VirtualizingStackPanel());
        Dispatcher.UIThread.RunJobs();
        list.List.ItemsPanel = itemsPanel;
        Dispatcher.UIThread.RunJobs();
        list.Scroll(GroupHeight + 120);

        // Assert
        await Assert.That(ReadName(list.FindStickyHeader()!)).IsEqualTo("B");
    }

    [Test]
    public async Task Row_BeforeTheFirstGroup_HasNoStickyHeader()
    {
        // Arrange
        using var list = GroupedList.Show();
        list.Items.RemoveAt(0);

        // Act
        list.Scroll(100);

        // Assert
        await Assert.That(list.FindStickyHeader()).IsNull();
    }

    [Test]
    public async Task AreStickyGroupHeadersEnabled_Changed_ShowsAndHidesTheHeader()
    {
        // Arrange
        using var list = GroupedList.Show();
        list.Scroll(GroupHeight + 105);

        // Act
        list.Panel.AreStickyGroupHeadersEnabled = false;
        Dispatcher.UIThread.RunJobs();
        var disabledHeader = list.FindStickyHeader();
        var clippedRows = list.FindRows().Where(row => row.Clip is not null).ToList();

        list.Panel.AreStickyGroupHeadersEnabled = true;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(disabledHeader).IsNull();
            await Assert.That(clippedRows).IsEmpty();
            await Assert.That(ReadName(list.FindStickyHeader()!)).IsEqualTo("B");
        }
    }

    [Test]
    public async Task GroupHeaderType_Changed_FindsTheHeadersOfTheNewType()
    {
        // Arrange
        using var list = GroupedList.Show();
        list.Scroll(GroupHeight + 100);

        // Act
        list.Panel.GroupHeaderType = null;
        Dispatcher.UIThread.RunJobs();
        var header = list.FindStickyHeader();

        list.Panel.GroupHeaderType = typeof(object);
        list.Scroll(GroupHeight + 105);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(header).IsNull();
            await Assert.That(ReadName(list.FindStickyHeader()!)).IsEqualTo("B4");
        }
    }

    [Test]
    public async Task HorizontalList_Scrolled_HasNoStickyHeader()
    {
        // Arrange
        using var list = GroupedList.Show();
        list.Panel.Orientation = Orientation.Horizontal;
        ScrollViewer.SetHorizontalScrollBarVisibility(list.List, ScrollBarVisibility.Auto);
        Dispatcher.UIThread.RunJobs();

        // Act
        list.List.Scroll!.Offset = new Vector(x: 200, y: 0);
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(list.FindStickyHeader()).IsNull();
    }

    [Test]
    public async Task List_HeadersAreValues_ShowsOneStickyHeaderWithoutNewContainers()
    {
        // Arrange
        var list = new ListBox
        {
            Width = 300,
            Height = ListHeight,
            ItemsSource = new List<object>(Enumerable.Range(start: 0, count: 40).Select(object (index) => index % 20 == 0 ? index : $"{index}")),
            ItemsPanel = new FuncTemplate<Panel?>(() => new ItemsStackPanel { GroupHeaderType = typeof(int) })
        };
        using var window = ControlWindow.Show(list);
        var clearedCount = 0;

        // Act
        list.Scroll!.Offset = new Vector(x: 0, y: 200);
        Dispatcher.UIThread.RunJobs();
        list.ContainerClearing += (_, eventArgs) => clearedCount += eventArgs.Container.ZIndex;
        list.Scroll!.Offset = new Vector(x: 0, y: 205);
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(list.ItemsPanelRoot!.Children.Single(row => row.ZIndex > 0).DataContext).IsEqualTo(0);
            await Assert.That(clearedCount).IsEqualTo(0);
        }
    }

    [Test]
    public async Task List_HeadersAreControls_HasNoStickyHeader()
    {
        // Arrange
        var list = new ListBox
        {
            Width = 300,
            Height = ListHeight,
            ItemsSource = new List<object>(Enumerable.Range(start: 0, count: 40).Select(object (index) => index % 20 == 0 ? new ListBoxItem { Content = index } : $"{index}")),
            ItemsPanel = new FuncTemplate<Panel?>(() => new ItemsStackPanel { GroupHeaderType = typeof(ListBoxItem) })
        };
        using var window = ControlWindow.Show(list);

        // Act
        list.Scroll!.Offset = new Vector(x: 0, y: 300);
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(list.ItemsPanelRoot!.Children).All(row => row.ZIndex == 0);
    }

    [Test]
    public async Task AutomationTree_ScrolledList_ContainsOnlyTheRowsInTheirPlaces()
    {
        // Arrange
        using var list = GroupedList.Show();
        list.Scroll(GroupHeight + 100);

        // Act
        var peers = FindDescendants(ControlAutomationPeer.CreatePeerForElement(list.List)).OfType<ControlAutomationPeer>();

        // Assert
        await Assert.That(peers.Select(peer => peer.Owner).OfType<ListBoxItem>()).IsEquivalentTo(list.FindRows());
    }

    private static IEnumerable<AutomationPeer> FindDescendants(AutomationPeer peer)
    {
        return peer.GetChildren().SelectMany(child => FindDescendants(child).Prepend(child));
    }

    private static string ReadName(ListBoxItem row)
    {
        return row.Content is Group group ? group.Name : (string)row.Content!;
    }

    /// <summary>
    ///     Represents the header of a group.
    /// </summary>
    private sealed class Group(string name)
    {
        public string Name { get; } = name;
    }

    /// <summary>
    ///     Represents a window with a list of four groups. Each group has a header and 12 rows, and the name of a row starts with the name of its group.
    /// </summary>
    private sealed class GroupedList : IDisposable
    {
        private GroupedList(ControlWindow window, ListBox list, AvaloniaList<object> items)
        {
            Window = window;
            List = list;
            Items = items;
        }

        public ControlWindow Window { get; }

        public ListBox List { get; }

        public AvaloniaList<object> Items { get; }

        /// <summary>
        ///     Gets or sets the action of the button in a header.
        /// </summary>
        public Action<Group>? ToggleGroup { get; set; }

        public ItemsStackPanel Panel => (ItemsStackPanel)List.ItemsPanelRoot!;

        public void Dispose()
        {
            Window.Dispose();
        }

        public static GroupedList Show()
        {
            var items = new AvaloniaList<object>(new[] { "A", "B", "C", "D" }.SelectMany(name => Enumerable.Range(start: 1, count: 12).Select(object (index) => $"{name}{index}").Prepend(new Group(name))));
            GroupedList? groupedList = null;
            var list = new ListBox
            {
                Width = 300,
                Height = ListHeight,
                Padding = default,
                BorderThickness = default,
                ItemsSource = items,
                ItemsPanel = new FuncTemplate<Panel?>(() => new ItemsStackPanel { GroupHeaderType = typeof(Group) }),
                DataTemplates =
                {
                    new FuncDataTemplate<Group>((_, _) => CreateHeader()),
                    new FuncDataTemplate<string>((name, _) => new Border { Height = RowHeight - RowFrameHeight, Background = Brushes.Black, Child = new TextBlock { Text = name } })
                },
                Styles =
                {
                    new Style(selector => selector.OfType<ListBoxItem>())
                    {
                        Setters =
                        {
                            new Setter(TemplatedControl.PaddingProperty, default(Thickness)),
                            new Setter(ContentControl.HorizontalContentAlignmentProperty, HorizontalAlignment.Stretch),
                            new Setter(Layoutable.MarginProperty, default(Thickness)),
                            new Setter(Layoutable.MinHeightProperty, 0.0)
                        }
                    }
                }
            };

            return groupedList = new GroupedList(ControlWindow.Show(list), list, items);

            Control CreateHeader()
            {
                var button = new Button { Width = 20, Height = 20 };
                button.Click += (_, _) => groupedList!.ToggleGroup?.Invoke((Group)button.DataContext!);

                return new Panel { Height = HeaderHeight - RowFrameHeight, Children = { button } };
            }
        }

        /// <summary>
        ///     Clicks the center of a control with the mouse, or touches it.
        /// </summary>
        public void Click(Visual target, bool isTouch = false)
        {
            if (!isTouch)
            {
                Window.Click(target);
                return;
            }

            var point = target.TranslatePoint(new Point(target.Bounds.Width / 2, target.Bounds.Height / 2), Window.Window)!.Value;
            using var touch = Window.Window.TouchBegin(point);
            Window.Window.TouchEnd(touch, point);
            Dispatcher.UIThread.RunJobs();
        }

        public void Scroll(double offset)
        {
            List.Scroll!.Offset = new Vector(x: 0, offset);
            Dispatcher.UIThread.RunJobs();
        }

        /// <summary>
        ///     Finds the rows in their own places, from top to bottom.
        /// </summary>
        public List<ListBoxItem> FindRows()
        {
            return [.. List.GetRealizedContainers().Cast<ListBoxItem>().OrderBy(row => row.Bounds.Top)];
        }

        public ListBoxItem? FindStickyHeader()
        {
            return Panel.Children.OfType<ListBoxItem>().SingleOrDefault(row => row is { IsVisible: true, ZIndex: > 0 });
        }

        /// <summary>
        ///     Finds the bottom of the sticky header, or 0 without a sticky header.
        /// </summary>
        public double FindHeaderBottom()
        {
            return FindStickyHeader() is { } header ? FindTop(header) + header.Bounds.Height : 0;
        }

        public string? FindFocusedRowName()
        {
            return Window.Window.FocusManager.GetFocusedElement() is ListBoxItem row && FindRows().Contains(row) ? ReadName(row) : null;
        }

        public double FindTop(Visual row)
        {
            return row.TranslatePoint(default, List)!.Value.Y;
        }

        public int FindIndex(string name)
        {
            return Items.ToList().FindIndex(item => (item as Group)?.Name == name || item as string == name);
        }
    }
}
