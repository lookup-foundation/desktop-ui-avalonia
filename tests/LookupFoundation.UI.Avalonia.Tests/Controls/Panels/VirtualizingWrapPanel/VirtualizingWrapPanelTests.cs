using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Controls;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class VirtualizingWrapPanelTests
{
    /// <summary>
    ///     Determines how a source collection changes from one filter to the next.
    /// </summary>
    public enum SourceChange
    {
        /// <summary>A new list replaces the items source.</summary>
        Replace,

        /// <summary>The collection clears with one reset and refills with one addition per item.</summary>
        ClearAndAdd,

        /// <summary>The collection removes the items outside the filter and inserts the missing ones, one notification per item.</summary>
        RemoveAndInsert
    }

    private const int ItemCount = 1000;
    private const double ItemLength = 50;
    private const double ListLength = 200;

    /// <summary>
    ///     The divisors and remainders of three filters that match different items.
    /// </summary>
    /// <remarks>Each filter selects a new first item.</remarks>
    private static readonly (int Divisor, int Remainder)[] Filters = [(7, 1), (40, 2), (300, 3)];

    [Test]
    [Arguments(0.5d, 16)]
    [Arguments(1d, 32)]
    [Arguments(2d, 64)]
    [Arguments(-1d, 0)]
    public async Task CacheLength_ListScrolledIntoTheMiddle_RealizesTheBufferBeforeAndAfterTheViewport(double cacheLength, int expectedBufferedCount)
    {
        // Arrange
        var panel = new VirtualizingWrapPanel { CacheLength = 0 };
        var scrollViewer = CreateList(panel);
        using var window = ControlWindow.Show(scrollViewer);

        scrollViewer.Offset = new Vector(x: 0, ItemLength * 100);
        Dispatcher.UIThread.RunJobs();
        var unbufferedCount = CountRealizedItems(panel);

        // Act
        panel.CacheLength = cacheLength;
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(CountRealizedItems(panel) - unbufferedCount).IsEqualTo(expectedBufferedCount).Because("a viewport shows four rows of four items with a buffer of the cache length of a viewport on each side");
    }

    [Test]
    [Arguments(1_000)]
    [Arguments(100_000)]
    public async Task ItemsSource_ReplacedWithAListOfAnySize_ReadsOnlyTheItemsItRealizes(int itemCount)
    {
        // Arrange
        var panel = new VirtualizingWrapPanel { CacheLength = 0 };
        var scrollViewer = CreateList(panel);
        var itemsControl = (ItemsControl)scrollViewer.Content!;
        var items = new CountingList(Enumerable.Range(start: 0, itemCount));
        using var window = ControlWindow.Show(scrollViewer);

        // Act
        itemsControl.ItemsSource = items;
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(items.ReadCount).IsLessThanOrEqualTo(CountRealizedItems(panel) * 4).Because("a list of uniform items computes its extent from the item size and reads only the items of the viewport");
    }

    [Test]
    public async Task ItemsRemoved_DifferentSizedItemsBeforeOneLayout_ReadsTheListOncePerLayout()
    {
        // Arrange
        const int removedCount = 50;
        var panel = new VirtualizingWrapPanel { CacheLength = 0, IsVariableItemSizeEnabled = true };
        var scrollViewer = CreateList(panel);
        var itemsControl = (ItemsControl)scrollViewer.Content!;
        var items = new CountingList(Enumerable.Range(start: 0, ItemCount));
        itemsControl.ItemsSource = items;
        using var window = ControlWindow.Show(scrollViewer);
        items.ResetReads();

        // Act
        for (var removal = 0; removal < removedCount; removal++)
        {
            items.RemoveAt(index: 0);
        }

        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(items.ReadCount).IsLessThan(ItemCount * 2).Because("after a removal forgets the sizes of the removed items without a pass over the list, the extent of the next layout reads each item once");
    }

    [Test]
    [Arguments(SourceChange.Replace)]
    [Arguments(SourceChange.ClearAndAdd)]
    [Arguments(SourceChange.RemoveAndInsert)]
    public async Task SelectedItem_FirstItemOfAFilteredSource_ShowsEachItemOnceWithoutOverlap(SourceChange sourceChange)
    {
        // Arrange
        var panel = new VirtualizingWrapPanel { CacheLength = 0 };
        var items = new ObservableCollection<int>(Enumerable.Range(start: 0, ItemCount));
        var listBox = new ListBox
        {
            Width = ListLength * 2,
            Height = ListLength * 2,
            ItemsSource = items,
            ItemsPanel = new FuncTemplate<Panel?>(() => panel),
            ItemTemplate = new FuncDataTemplate<int>((_, _) => new Border { Width = ItemLength, Height = ItemLength })
        };

        ScrollViewer.SetHorizontalScrollBarVisibility(listBox, ScrollBarVisibility.Disabled);
        using var window = ControlWindow.Show(listBox, ListLength * 3, ListLength * 3);
        listBox.SelectedIndex = 5;
        Dispatcher.UIThread.RunJobs();

        var failures = new List<string>();

        // Act
        foreach (var (divisor, remainder) in Filters)
        {
            var filtered = Enumerable.Range(start: 0, ItemCount).Where(number => number % divisor == remainder).ToArray();
            ApplyFilter(listBox, items, filtered, sourceChange);
            listBox.SelectedItem = filtered[0];
            Dispatcher.UIThread.RunJobs();
            failures.AddRange(FindLayoutFailures(listBox, panel).Select(failure => $"items % {divisor} == {remainder}: {failure}"));
        }

        // Assert
        await Assert.That(failures).IsEmpty().Because("after the selection scrolls the first item of the new source into view before the layout, the panel shows that item once in its own cell");
    }

    [Test]
    public async Task ScrollIntoView_FirstItemOfAReplacedSourceBeforeTheLayout_ShowsEachItemOnceWithoutOverlap()
    {
        // Arrange
        var panel = new VirtualizingWrapPanel { CacheLength = 0 };
        var scrollViewer = CreateList(panel);
        var itemsControl = (ItemsControl)scrollViewer.Content!;
        using var window = ControlWindow.Show(scrollViewer);

        var failures = new List<string>();

        // Act
        foreach (var (divisor, remainder) in Filters)
        {
            itemsControl.ItemsSource = Enumerable.Range(start: 0, ItemCount).Where(number => number % divisor == remainder).ToArray();
            itemsControl.ScrollIntoView(index: 0);
            Dispatcher.UIThread.RunJobs();
            failures.AddRange(FindLayoutFailures(itemsControl, panel).Select(failure => $"items % {divisor} == {remainder}: {failure}"));
        }

        // Assert
        await Assert.That(failures).IsEmpty().Because("the element created to scroll an unrealized item into view becomes the realized element of that item");
    }

    [Test]
    public async Task ScrollIntoView_ItemOutsideTheRealizedRange_RealizesItOnceInItsCell()
    {
        // Arrange
        const int targetIndex = 500;
        const int targetLine = 125;
        var panel = new VirtualizingWrapPanel { CacheLength = 0 };
        var scrollViewer = CreateList(panel);
        var itemsControl = (ItemsControl)scrollViewer.Content!;
        using var window = ControlWindow.Show(scrollViewer);

        // Act
        itemsControl.ScrollIntoView(targetIndex);
        Dispatcher.UIThread.RunJobs();

        // Assert
        var container = itemsControl.ContainerFromIndex(targetIndex);
        using (Assert.Multiple())
        {
            await Assert.That(container).IsNotNull();
            await Assert.That(container!.Bounds.Position).IsEqualTo(new Point(x: 0, ItemLength * targetLine)).Because("item 500 starts line 125 when four items fill a line");
            await Assert.That(FindLayoutFailures(itemsControl, panel)).IsEmpty();
        }
    }

    [Test]
    [Arguments(VirtualizingWrapPanelSpacingMode.None, 0d, 80d, 160d)]
    [Arguments(VirtualizingWrapPanelSpacingMode.Uniform, 10d, 100d, 190d)]
    [Arguments(VirtualizingWrapPanelSpacingMode.BetweenItemsOnly, 0d, 100d, 200d)]
    [Arguments(VirtualizingWrapPanelSpacingMode.StartAndEndOnly, 20d, 100d, 180d)]
    public async Task SpacingMode_LineWithFreeSpace_DistributesTheFreeSpace(VirtualizingWrapPanelSpacingMode spacingMode, double expectedFirst, double expectedSecond, double expectedThird)
    {
        // Arrange
        var panel = new VirtualizingWrapPanel { SpacingMode = spacingMode };
        var itemsControl = CreateItems(panel, new Size(80, 50), new Size(80, 50), new Size(80, 50));

        // Act
        using var window = ControlWindow.Show(itemsControl);

        // Assert
        double[] positions = [.. Enumerable.Range(start: 0, count: 3).Select(index => itemsControl.ContainerFromIndex(index)!.Bounds.X)];
        await Assert.That(positions).IsEquivalentTo([expectedFirst, expectedSecond, expectedThird]).Because("three items of 80 pixels leave 40 pixels free in a line of 280");
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task IsItemStretchingEnabled_True_StretchesTheItemsOverTheLine(bool isVariableItemSizeEnabled)
    {
        // Arrange
        var panel = new VirtualizingWrapPanel { IsItemStretchingEnabled = true, IsVariableItemSizeEnabled = isVariableItemSizeEnabled };
        var itemsControl = CreateItems(panel, new Size(80, 50), new Size(80, 50), new Size(80, 50));
        itemsControl.Width = 270;

        // Act
        using var window = ControlWindow.Show(itemsControl);

        // Assert
        Rect[] bounds = [.. Enumerable.Range(start: 0, count: 3).Select(index => itemsControl.ContainerFromIndex(index)!.Bounds)];
        await Assert.That(bounds).IsEquivalentTo([new Rect(0, 0, 90, 50), new Rect(90, 0, 90, 50), new Rect(180, 0, 90, 50)]).Because("three items share the 270 pixels of the line");
    }

    [Test]
    [Arguments(true, 10d)]
    [Arguments(false, 100d)]
    public async Task IsGridLayoutEnabled_LastLineWithOneItem_PlacesTheItem(bool isGridLayoutEnabled, double expectedX)
    {
        // Arrange
        var panel = new VirtualizingWrapPanel { IsGridLayoutEnabled = isGridLayoutEnabled };
        var itemsControl = CreateItems(panel, new Size(80, 50), new Size(80, 50), new Size(80, 50), new Size(80, 50));

        // Act
        using var window = ControlWindow.Show(itemsControl);

        // Assert
        var lastItem = itemsControl.ContainerFromIndex(3)!;
        await Assert.That(lastItem.Bounds.Position).IsEqualTo(new Point(expectedX, y: 50)).Because("the grid places the item in the first of three columns: only a line without the grid spreads its free space around one item");
    }

    [Test]
    [Arguments(VirtualizingWrapPanelItemAlignment.Start, 0d, 40d)]
    [Arguments(VirtualizingWrapPanelItemAlignment.Center, 20d, 40d)]
    [Arguments(VirtualizingWrapPanelItemAlignment.End, 40d, 40d)]
    [Arguments(VirtualizingWrapPanelItemAlignment.Stretch, 0d, 80d)]
    public async Task ItemAlignment_ItemLowerThanTheLine_AlignsTheItemOnTheCrossAxis(VirtualizingWrapPanelItemAlignment itemAlignment, double expectedY, double expectedHeight)
    {
        // Arrange
        var panel = new VirtualizingWrapPanel { IsVariableItemSizeEnabled = true, ItemAlignment = itemAlignment };
        var itemsControl = CreateItems(panel, new Size(60, 40), new Size(60, 80));

        // Act
        using var window = ControlWindow.Show(itemsControl);

        // Assert
        var lowItem = itemsControl.ContainerFromIndex(0)!;
        using (Assert.Multiple())
        {
            await Assert.That(lowItem.Bounds.Y).IsEqualTo(expectedY).Because("the second item makes the line 80 pixels high");
            await Assert.That(lowItem.Bounds.Height).IsEqualTo(expectedHeight);
        }
    }

    [Test]
    public async Task ItemSize_100By30_ArrangesEveryItemInACellOfTheSize()
    {
        // Arrange
        var panel = new VirtualizingWrapPanel { ItemSize = new Size(100, 30), SpacingMode = VirtualizingWrapPanelSpacingMode.None };
        var itemsControl = CreateItems(panel, [.. Enumerable.Repeat(new Size(50, 50), count: 6)]);
        itemsControl.Width = 300;

        // Act
        using var window = ControlWindow.Show(itemsControl);

        // Assert
        await Assert.That(itemsControl.ContainerFromIndex(4)!.Bounds).IsEqualTo(new Rect(100, 30, 100, 30)).Because("three cells of 100 pixels fill a line of 300");
    }

    [Test]
    [Arguments(200d, 33.3)]
    [Arguments(129.6, 21.6)]
    public async Task ItemSize_FractionalWidthThatFitsSixTimes_ArrangesSixItemsInALineAndSizesTheListForThem(double listWidth, double itemWidth)
    {
        // Arrange
        const int itemsPerLine = 6;
        const int lineCount = 2;
        const double itemHeight = 30;
        var panel = new VirtualizingWrapPanel { ItemSize = new Size(itemWidth, itemHeight) };
        var itemsControl = CreateItems(panel, [.. Enumerable.Repeat(new Size(itemHeight, itemHeight), itemsPerLine * lineCount)]);
        itemsControl.Width = listWidth;

        // Act
        using var window = ControlWindow.Show(itemsControl);

        // Assert
        var firstLineCount = panel.Children.Count(child => child is { IsVisible: true, Bounds.Y: 0 });
        using (Assert.Multiple())
        {
            await Assert.That(firstLineCount).IsEqualTo(itemsPerLine).Because("six items take 199.8 of 200 pixels, or all 129.6 pixels");
            await Assert.That(panel.DesiredSize.Height).IsEqualTo(lineCount * itemHeight);
        }
    }

    [Test]
    public async Task Orientation_Vertical_WrapsTheItemsIntoColumnsThatScrollHorizontally()
    {
        // Arrange
        var panel = new VirtualizingWrapPanel { Orientation = Orientation.Vertical };
        var scrollViewer = CreateList(panel);
        scrollViewer.HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden;
        scrollViewer.VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;
        var itemsControl = (ItemsControl)scrollViewer.Content!;

        // Act
        using var window = ControlWindow.Show(scrollViewer);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(itemsControl.ContainerFromIndex(5)!.Bounds.Position).IsEqualTo(new Point(ItemLength, ItemLength)).Because("four items fill a column of 200 pixels");
            await Assert.That(scrollViewer.Extent).IsEqualTo(new Size(ItemLength * ItemCount / 4, ListLength));
        }
    }

    [Test]
    [Arguments(Orientation.Horizontal, 3, Key.Right, 4)]
    [Arguments(Orientation.Horizontal, 4, Key.Left, 3)]
    [Arguments(Orientation.Vertical, 3, Key.Down, 4)]
    [Arguments(Orientation.Vertical, 4, Key.Up, 3)]
    [Arguments(Orientation.Horizontal, 5, Key.Home, 0)]
    [Arguments(Orientation.Horizontal, 5, Key.End, ItemCount - 1)]
    public async Task KeyDown_KeyAtTheEdgeOfALine_SelectsTheItemInTheNextLine(Orientation orientation, int fromIndex, Key key, int expectedIndex)
    {
        // Arrange
        var listBox = new ListBox
        {
            Width = ListLength,
            Height = ListLength,
            ItemsSource = Enumerable.Range(start: 0, ItemCount).ToArray(),
            ItemsPanel = new FuncTemplate<Panel?>(() => new VirtualizingWrapPanel { Orientation = orientation, ItemSize = new Size(ItemLength, ItemLength) })
        };

        ScrollViewer.SetHorizontalScrollBarVisibility(listBox, orientation == Orientation.Vertical ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled);
        ScrollViewer.SetVerticalScrollBarVisibility(listBox, orientation == Orientation.Horizontal ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled);
        using var window = ControlWindow.Show(listBox);
        listBox.SelectedIndex = fromIndex;
        listBox.ContainerFromIndex(fromIndex)!.Focus();
        Dispatcher.UIThread.RunJobs();

        // Act
        window.Press(key);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(listBox.SelectedIndex).IsEqualTo(expectedIndex).Because("four items fill a line");
            await Assert.That(listBox.ContainerFromIndex(expectedIndex)?.IsFocused).IsTrue();
        }
    }

    [Test]
    public async Task Items_ClearedAndThenOneAdded_RealizesNoItemAndThenTheNewItem()
    {
        // Arrange
        var panel = new VirtualizingWrapPanel { CacheLength = 0 };
        var scrollViewer = CreateList(panel);
        var items = new ObservableCollection<int>(Enumerable.Range(start: 0, ItemCount));
        ((ItemsControl)scrollViewer.Content!).ItemsSource = items;
        using var window = ControlWindow.Show(scrollViewer);

        // Act
        items.Clear();
        Dispatcher.UIThread.RunJobs();
        var clearedFirstIndex = panel.FirstRealizedIndex;
        var clearedShownCount = panel.Children.Count(child => child.IsVisible);
        var clearedSize = panel.DesiredSize;
        items.Add(7);
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(clearedFirstIndex).IsEqualTo(-1);
            await Assert.That(clearedShownCount).IsEqualTo(0);
            await Assert.That(clearedSize).IsEqualTo(default);
            await Assert.That((panel.FirstRealizedIndex, panel.LastRealizedIndex)).IsEqualTo((0, 0));
            await Assert.That(panel.Children.Where(child => child.IsVisible).Select(child => (child.DataContext, child.Bounds))).IsEquivalentTo([((object?)7, new Rect(x: 0, y: 0, ItemLength, ItemLength))]);
        }
    }

    [Test]
    public async Task Offset_ListOf10000ItemsScrolledToTheEnd_RealizesOnlyTheItemsAroundTheViewport()
    {
        // Arrange
        const int itemCount = 10_000;
        const int itemsPerLine = 4;
        const double scrollStep = ItemLength * 3.5;
        var panel = new VirtualizingWrapPanel { CacheLength = 0 };
        var scrollViewer = CreateList(panel);
        ((ItemsControl)scrollViewer.Content!).ItemsSource = Enumerable.Range(start: 0, itemCount).ToArray();
        using var window = ControlWindow.Show(scrollViewer);
        var lastOffset = scrollViewer.Extent.Height - ListLength;
        var offsetsWithMissingItems = new List<double>();
        var maximumHiddenCount = 0;
        var maximumChildCount = 0;

        // Act
        for (var offset = 0d; offset <= lastOffset; offset += scrollStep)
        {
            scrollViewer.Offset = new Vector(x: 0, offset);
            Dispatcher.UIThread.RunJobs();

            var firstVisibleIndex = (int)Math.Floor(offset / ItemLength) * itemsPerLine;
            var lastVisibleIndex = (int)Math.Ceiling((offset + ListLength) / ItemLength) * itemsPerLine - 1;
            if (panel.FirstRealizedIndex > firstVisibleIndex || panel.LastRealizedIndex < lastVisibleIndex)
            {
                offsetsWithMissingItems.Add(offset);
            }

            var visibleCount = lastVisibleIndex - firstVisibleIndex + 1;
            maximumHiddenCount = Math.Max(maximumHiddenCount, CountRealizedItems(panel) - visibleCount);
            maximumChildCount = Math.Max(maximumChildCount, panel.Children.Count);
        }

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(offsetsWithMissingItems).IsEmpty();
            await Assert.That(maximumHiddenCount).IsLessThanOrEqualTo(itemsPerLine + 1).Because("the panel stops at the first item past the line that touches the edge of the viewport");
            await Assert.That(maximumChildCount).IsLessThanOrEqualTo(itemsPerLine * 10).Because("the panel reuses the elements of the items that left the viewport");
        }
    }

    private static int CountRealizedItems(VirtualizingWrapPanel panel)
    {
        return panel.LastRealizedIndex - panel.FirstRealizedIndex + 1;
    }

    /// <summary>
    ///     Creates a list of square items in a viewport four items wide and four items high, without the padding of a list box item.
    /// </summary>
    private static ScrollViewer CreateList(VirtualizingWrapPanel panel)
    {
        var itemsControl = new ItemsControl
        {
            ItemsSource = Enumerable.Range(start: 0, ItemCount).ToArray(),
            ItemsPanel = new FuncTemplate<Panel?>(() => panel),
            ItemTemplate = new FuncDataTemplate<int>((_, _) => new Border { Width = ItemLength, Height = ItemLength })
        };

        return new ScrollViewer
        {
            Width = ListLength,
            Height = ListLength,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Hidden,
            Content = itemsControl
        };
    }

    /// <summary>
    ///     Creates a list 280 pixels wide that shows one item of each specified size, without the padding of a list box item.
    /// </summary>
    private static ItemsControl CreateItems(VirtualizingWrapPanel panel, params Size[] itemSizes)
    {
        return new ItemsControl
        {
            Width = 280,
            ItemsSource = itemSizes,
            ItemsPanel = new FuncTemplate<Panel?>(() => panel),
            ItemTemplate = new FuncDataTemplate<Size>((size, _) => new Border { Width = size.Width, Height = size.Height })
        };
    }

    /// <summary>
    ///     Changes the items of the list to the specified filtered items.
    /// </summary>
    private static void ApplyFilter(ItemsControl itemsControl, ObservableCollection<int> items, int[] filtered, SourceChange sourceChange)
    {
        switch (sourceChange)
        {
            case SourceChange.Replace:
                itemsControl.ItemsSource = filtered;
                break;
            case SourceChange.ClearAndAdd:
                items.Clear();
                foreach (var number in filtered)
                {
                    items.Add(number);
                }

                break;
            case SourceChange.RemoveAndInsert:
                for (var index = items.Count - 1; index >= 0; index--)
                {
                    if (Array.IndexOf(filtered, items[index]) < 0)
                    {
                        items.RemoveAt(index);
                    }
                }

                for (var index = 0; index < filtered.Length; index++)
                {
                    if (index >= items.Count || items[index] != filtered[index])
                    {
                        items.Insert(index, filtered[index]);
                    }
                }

                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(sourceChange), sourceChange, message: null);
        }
    }

    /// <summary>
    ///     Finds the shown children of the panel that are not the realized container of an item of the current source, that show an item a second time, or that overlap another shown child.
    /// </summary>
    private static List<string> FindLayoutFailures(ItemsControl itemsControl, VirtualizingWrapPanel panel)
    {
        var failures = new List<string>();
        var shownChildren = panel.Children.Where(child => child.IsVisible).ToList();
        var shownItems = new HashSet<object?>();

        foreach (var child in shownChildren)
        {
            var index = itemsControl.IndexFromContainer(child);
            if (index < 0 || index >= itemsControl.ItemCount)
            {
                failures.Add($"item {child.DataContext} at {child.Bounds} is shown, and its index {index} is outside the {itemsControl.ItemCount} items");
            }

            if (!shownItems.Add(child.DataContext))
            {
                failures.Add($"item {child.DataContext} is shown twice");
            }
        }

        for (var first = 0; first < shownChildren.Count; first++)
        {
            for (var second = first + 1; second < shownChildren.Count; second++)
            {
                var overlap = shownChildren[first].Bounds.Intersect(shownChildren[second].Bounds);
                if (overlap is { Width: > 0, Height: > 0 })
                {
                    failures.Add($"items {shownChildren[first].DataContext} and {shownChildren[second].DataContext} overlap at {overlap}");
                }
            }
        }

        return failures;
    }
}
