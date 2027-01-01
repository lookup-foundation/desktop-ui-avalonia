using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Controls;
using TreeDataGrid.Controls.A.Primitives;
using TUnit.Assertions.Enums;
using TUnit.Core.Executors;
using IndexPath = TreeDataGrid.Abstractions.IndexPath;

namespace LookupFoundation.UI.Avalonia.Tests.TreeDataGrid;

[TestExecutor<HeadlessTestExecutor>]
public sealed class StickyRowsTests
{
    private const double RowHeight = 32;

    /// <summary>
    ///     A step of a scroll whose offsets are between two device pixels at each scale from 1 to 2.
    /// </summary>
    /// <remarks>
    ///     After 320 steps, the border of a row is at the top of the viewport again.
    /// </remarks>
    private const double StepBetweenPixels = 6.3;

    [Test]
    public async Task Tree_ScrolledToAChildOfTheThirdLevel_ShowsItsParentsFromTheRootDown()
    {
        // Arrange
        using var window = ShowTree();

        // Act
        window.Scroll(FindOffset(window, "1.1.1.3"));

        // Assert
        var stickyRows = window.FindStickyRows();
        using (Assert.Multiple())
        {
            await Assert.That(ReadNames(stickyRows)).IsEquivalentTo(["1", "1.1", "1.1.1"], CollectionOrdering.Matching);
            await Assert.That(stickyRows.Select(window.FindTop)).IsEquivalentTo([0, RowHeight, RowHeight * 2], CollectionOrdering.Matching);
        }
    }

    [Test]
    public async Task Tree_NotScrolled_HasNoStickyRows()
    {
        // Arrange & Act
        using var window = ShowTree();

        // Assert
        await Assert.That(window.FindStickyRows()).IsEmpty();
    }

    [Test]
    [Arguments(5, 1.0)]
    [Arguments(StepBetweenPixels, 1.0)]
    [Arguments(StepBetweenPixels, 1.25)]
    [Arguments(StepBetweenPixels, 1.5)]
    [Arguments(StepBetweenPixels, 1.75)]
    public async Task Tree_EachOffset_ShowsEachParentOfTheFirstUncoveredRowOnce(double distance, double scaling)
    {
        // Arrange
        using var window = ShowTree();
        TopLevel.GetTopLevel(window.Grid)!.SetRenderScaling(scaling);
        var extent = window.Source.Rows.Count * RowHeight - 268;
        var failures = new List<string>();

        // Act
        for (var offset = 0.0; offset <= extent; offset += distance)
        {
            window.Scroll(offset);

            var stickyRows = window.FindStickyRows();
            var bottom = stickyRows.Select(row => FindTopPixel(window, row, scaling) + RowHeight * scaling).DefaultIfEmpty(0).Max();
            var firstRow = FindRows(window).First(row => FindTopPixel(window, row, scaling) + RowHeight * scaling > bottom);
            var visibleNames = FindRows(window).Where(row => FindTopPixel(window, row, scaling) >= bottom).Select(ReadName).Concat(ReadNames(stickyRows)).ToList();
            var parents = FindParents(ReadName(firstRow)).ToList();

            if (!parents.All(visibleNames.Contains) || visibleNames.Distinct().Count() != visibleNames.Count)
            {
                failures.Add($"{offset}: {ReadName(firstRow)} is below {string.Join(", ", ReadNames(stickyRows))}");
            }
        }

        // Assert
        await Assert.That(failures).IsEmpty();
    }

    [Test]
    [Arguments(1.0)]
    [Arguments(1.25)]
    [Arguments(1.5)]
    [Arguments(1.75)]
    [Arguments(2.0)]
    public async Task Tree_OffsetBetweenTwoPixels_ShowsTheParentsWithoutAGap(double scaling)
    {
        // Arrange
        using var window = ShowTree([1, 1, 1, 200]);
        TopLevel.GetTopLevel(window.Grid)!.SetRenderScaling(scaling);
        var failures = new List<string>();

        // Act
        for (var step = 1; step <= 320; step++)
        {
            window.Scroll(step * StepBetweenPixels);

            var pixels = window.FindStickyRows().Select(row => FindTopPixel(window, row, scaling)).ToList();
            if (!pixels.SequenceEqual([0, RowHeight * scaling, RowHeight * scaling * 2]))
            {
                failures.Add($"{step * StepBetweenPixels}: {string.Join(", ", pixels)}");
            }
        }

        // Assert
        await Assert.That(failures).IsEmpty();
    }

    [Test]
    public async Task Tree_RowsWithAFractionalHeight_ShowsNoCompletelyCoveredStickyRow()
    {
        // Arrange
        const double scaling = 1.25;
        using var window = ShowTree();
        window.Grid.Styles.Add(new Style(static selector => selector.OfType<TreeDataGridRow>()) { Setters = { new Setter(Layoutable.HeightProperty, 33.6) } });
        TopLevel.GetTopLevel(window.Grid)!.SetRenderScaling(scaling);
        Dispatcher.UIThread.RunJobs();
        var extent = window.Grid.Scroll!.Extent.Height - window.Grid.Scroll.Viewport.Height;
        var failures = new List<string>();

        // Act
        for (var offset = 0.0; offset <= extent; offset += StepBetweenPixels)
        {
            window.Scroll(offset);

            var coveredRows = window.FindStickyRows().Where(row => row.Clip?.Bounds.Top > row.Bounds.Height - 0.5 / scaling).ToList();
            if (coveredRows.Count > 0)
            {
                failures.Add($"{offset}: {string.Join(", ", ReadNames(coveredRows))}");
            }
        }

        // Assert
        await Assert.That(failures).IsEmpty();
    }

    [Test]
    [Arguments(0, 0)]
    [Arguments(10, -10)]
    [Arguments(31, -31)]
    public async Task StickyRow_NextRowOfTheSameLevel_PushesItUp(double distance, double expectedTop)
    {
        // Arrange
        using var window = ShowTree();

        // Act
        window.Scroll(FindOffset(window, "2") - RowHeight + distance);

        // Assert
        var stickyRow = window.FindStickyRows()[0];
        using (Assert.Multiple())
        {
            await Assert.That(ReadName(stickyRow)).IsEqualTo("1");
            await Assert.That(window.FindTop(stickyRow)).IsEqualTo(expectedTop);
        }
    }

    [Test]
    public async Task StickyRow_NextRowOfADeeperLevel_PushesItUnderItsParent()
    {
        // Arrange
        using var window = ShowTree();

        // Act
        window.Scroll(FindOffset(window, "1.2") - RowHeight * 2 + 10);

        // Assert
        var stickyRows = window.FindStickyRows();
        using (Assert.Multiple())
        {
            await Assert.That(ReadNames(stickyRows)).IsEquivalentTo(["1", "1.1"], CollectionOrdering.Matching);
            await Assert.That(stickyRows.Select(window.FindTop)).IsEquivalentTo([0, RowHeight - 10], CollectionOrdering.Matching);
            await Assert.That(stickyRows[1].Clip!.Bounds.Top).IsEqualTo(10);
        }
    }

    [Test]
    public async Task StickyRow_AnyLevel_LooksLikeTheRowInItsPlace()
    {
        // Arrange
        using var window = ShowTree();
        var row = window.FindRow(FindIndex(window, "1.1"));
        var expectedLeft = window.FindLeft(FindName(row));
        var expectedSize = row.Bounds.Size;

        // Act
        window.Scroll(FindOffset(window, "1.1.1.3"));

        // Assert
        var stickyRow = window.FindStickyRows()[1];
        var chevron = stickyRow.GetVisualDescendants().OfType<ToggleButton>().First();
        using (Assert.Multiple())
        {
            await Assert.That(window.FindLeft(FindName(stickyRow))).IsEqualTo(expectedLeft);
            await Assert.That(stickyRow.Bounds.Size).IsEqualTo(expectedSize);
            await Assert.That(chevron.IsChecked).IsTrue();
        }
    }

    [Test]
    public async Task StickyRow_SelectionOfTheTreeChanges_ShowsTheSelection()
    {
        // Arrange
        using var window = ShowTree();
        window.Scroll(FindOffset(window, "1.1.1.3"));
        var stickyRow = window.FindStickyRows()[1];
        var isSelectedBefore = stickyRow.IsSelected;

        // Act
        window.Source.RowSelection!.SelectedIndex = new IndexPath(0, 0);
        Dispatcher.UIThread.RunJobs();
        var isSelectedAfter = stickyRow.IsSelected;

        window.Source.RowSelection.SelectedIndex = new IndexPath(0, 0, 0, 5);
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isSelectedBefore).IsFalse();
            await Assert.That(isSelectedAfter).IsTrue();
            await Assert.That(stickyRow.IsSelected).IsFalse();
        }
    }

    [Test]
    public async Task StickyRow_SelectedRowScrollsAway_ShowsTheCompleteSelectionIndicatorAtOnce()
    {
        // Arrange
        using var window = ShowTree();
        window.Scroll(FindOffset(window, "1.2.1.3"));
        window.Source.RowSelection!.SelectedIndex = new IndexPath(1, 0);
        Dispatcher.UIThread.RunJobs();

        // Act
        window.Scroll(FindOffset(window, "2.1.1.3"));

        // Assert
        var stickyRow = window.FindStickyRows()[1];
        var indicator = stickyRow.GetVisualDescendants().OfType<Rectangle>().Single(rectangle => rectangle.Name == "SelectionIndicator");
        using (Assert.Multiple())
        {
            await Assert.That(ReadName(stickyRow)).IsEqualTo("2.1");
            await Assert.That(indicator.IsVisible).IsTrue();
            await Assert.That(indicator.RenderTransform!.Value).IsEqualTo(Matrix.Identity);
        }
    }

    [Test]
    public async Task StickyRow_Clicked_SelectsTheRowAndScrollsToIt()
    {
        // Arrange
        using var window = ShowTree();
        window.Scroll(FindOffset(window, "1.2.2.3"));
        var stickyRow = window.FindStickyRows()[1];
        var top = window.FindTop(stickyRow);

        // Act
        window.Click(FindName(stickyRow));

        // Assert
        var row = window.FindRow(FindIndex(window, "1.2"));
        using (Assert.Multiple())
        {
            await Assert.That(window.Source.RowSelection!.SelectedItem!.Name).IsEqualTo("1.2");
            await Assert.That(window.FindTop(row)).IsEqualTo(top);
            await Assert.That(row.IsKeyboardFocusWithin).IsTrue();
            await Assert.That(ReadNames(window.FindStickyRows())).IsEquivalentTo(["1"]);
        }
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task StickyRow_Clicked_TheHandlerOfTheApplicationFindsTheRow(bool isSelected)
    {
        // Arrange
        using var window = ShowTree();
        window.Scroll(FindOffset(window, "1.2.2.3"));
        if (isSelected)
        {
            window.Source.RowSelection!.SelectedIndex = new IndexPath(0, 1);
            Dispatcher.UIThread.RunJobs();
        }

        string? clickedName = null;
        window.Grid.Tapped += (_, eventArgs) => clickedName = window.Grid.TryGetRowModel<TreeItem>((Control)eventArgs.Source!, out var item) ? item.Name : null;

        // Act
        window.Click(FindName(window.FindStickyRows()[1]));

        // Assert
        await Assert.That(clickedName).IsEqualTo("1.2");
    }

    [Test]
    public async Task StickyRow_RightClicked_SelectsTheRowAndRequestsItsContextMenuInPlace()
    {
        // Arrange
        using var window = ShowTree();
        var offset = FindOffset(window, "1.2.2.3");
        window.Scroll(offset);

        var requests = new List<string>();
        window.Grid.ContextRequested += (_, eventArgs) =>
        {
            var row = ((Visual)eventArgs.Source!).FindAncestorOfType<TreeDataGridRow>(includeSelf: true)!;
            requests.Add($"{row.RowIndex}: {ReadName(row)}");
        };

        // Act
        window.RightClick(FindName(window.FindStickyRows()[1]));

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(requests).IsEquivalentTo([$"{FindIndex(window, "1.2")}: 1.2"]);
            await Assert.That(window.Source.RowSelection!.SelectedItem!.Name).IsEqualTo("1.2");
            await Assert.That(window.Grid.Scroll!.Offset.Y).IsEqualTo(offset);
            await Assert.That(ReadNames(window.FindStickyRows())).IsEquivalentTo(["1", "1.2", "1.2.2"], CollectionOrdering.Matching);
        }
    }

    [Test]
    public async Task StickyRow_ChevronClicked_CollapsesTheBranchBelowItsParents()
    {
        // Arrange
        using var window = ShowTree();
        window.Scroll(FindOffset(window, "1.2.2.3"));
        var stickyRow = window.FindStickyRows()[1];

        // Act
        window.Click(stickyRow.GetVisualDescendants().OfType<ToggleButton>().First());

        // Assert
        var row = window.FindRow(FindIndex(window, "1.2"));
        using (Assert.Multiple())
        {
            await Assert.That(FindIndex(window, "1.2.1")).IsEqualTo(-1);
            await Assert.That(window.FindTop(row)).IsEqualTo(RowHeight);
            await Assert.That(ReadNames(window.FindStickyRows())).IsEquivalentTo(["1"]);
        }
    }

    [Test]
    public async Task StickyRows_LowTree_TakeAtMost40PercentOfTheHeight()
    {
        // Arrange
        using var window = ShowTree();
        window.Grid.Height = 32 + RowHeight * 2 / 0.4;

        // Act
        window.Scroll(FindOffset(window, "1.1.1.3"));
        var names = ReadNames(window.FindStickyRows());

        window.Grid.Height -= 1;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(names).IsEquivalentTo(["1", "1.1"], CollectionOrdering.Matching);
            await Assert.That(ReadNames(window.FindStickyRows())).IsEquivalentTo(["1"]);
        }
    }

    [Test]
    public async Task MaxRows_LessThanTheParents_ShowsTheParentsNearestToTheRoot()
    {
        // Arrange
        using var window = ShowTree();
        window.Scroll(FindOffset(window, "1.1.1.3"));

        // Act
        StickyRows.SetMaxRows(window.Grid, value: 2);
        Dispatcher.UIThread.RunJobs();
        var limitedNames = ReadNames(window.FindStickyRows());

        StickyRows.SetMaxRows(window.Grid, value: 0);
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(limitedNames).IsEquivalentTo(["1", "1.1"], CollectionOrdering.Matching);
            await Assert.That(ReadNames(window.FindStickyRows())).IsEquivalentTo(["1", "1.1", "1.1.1"], CollectionOrdering.Matching);
        }
    }

    [Test]
    public async Task MaxRows_ScrollUpToARow_PutsTheRowDirectlyBelowTheStickyRows()
    {
        // Arrange
        using var window = ShowTree();
        StickyRows.SetMaxRows(window.Grid, value: 1);
        window.Scroll(double.MaxValue);
        var index = FindIndex(window, "1.1.1.3");

        // Act
        window.Grid.RowsPresenter!.BringIntoView(index);
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(ReadNames(window.FindStickyRows())).IsEquivalentTo(["1"]);
            await Assert.That(window.FindTop(window.FindRow(index))).IsEqualTo(RowHeight);
        }
    }

    [Test]
    public async Task MaxRows_NegativeValue_ThrowsArgumentException()
    {
        // Arrange
        using var window = ShowTree();

        // Act & Assert
        await Assert.That(() => StickyRows.SetMaxRows(window.Grid, value: -1)).Throws<ArgumentException>();
    }

    [Test]
    [Arguments("1.1.1.1")]
    [Arguments("1.1.1.6")]
    [Arguments("1.1")]
    [Arguments("1.2.2.4")]
    [Arguments("2.1.1")]
    [Arguments("2")]
    [Arguments("3.2.2.6")]
    public async Task BringIntoView_FromEachOffset_ShowsTheRowBelowItsParents(string name)
    {
        // Arrange
        using var window = ShowTree();
        var extent = window.Source.Rows.Count * RowHeight - 268;
        var index = FindIndex(window, name);
        var failures = new List<string>();

        // Act
        for (var offset = 0d; offset <= extent; offset += 60)
        {
            window.Scroll(offset);
            window.Grid.RowsPresenter!.BringIntoView(index);
            Dispatcher.UIThread.RunJobs();

            var bottom = window.FindStickyRows().Select(row => window.FindTop(row) + RowHeight).DefaultIfEmpty(0).Max();
            var top = window.FindTop(window.FindRow(index));

            if (top < bottom || top + RowHeight > 268)
            {
                failures.Add($"From {offset}, the row is at {top}, and the sticky rows end at {bottom}");
            }
        }

        // Assert
        await Assert.That(failures).IsEmpty();
    }

    [Test]
    [Arguments(Key.Up)]
    [Arguments(Key.Down)]
    [Arguments(Key.PageUp)]
    [Arguments(Key.PageDown)]
    public async Task Key_Repeated_SelectsAVisibleRow(Key key)
    {
        // Arrange
        using var window = ShowTree();
        var isUp = key is Key.Up or Key.PageUp;
        window.Scroll(isUp ? double.MaxValue : 0);
        window.Click(FindName(FindRows(window)[isUp ? ^1 : 0]));

        var failures = new List<string>();
        var steps = 0;

        // Act
        var lastIndex = isUp ? 0 : window.Source.Rows.Count - 1;
        while (window.Source.Rows.ModelIndexToRowIndex(window.Source.RowSelection!.SelectedIndex) != lastIndex && steps < window.Source.Rows.Count)
        {
            window.Press(key);
            steps++;

            var index = window.Source.Rows.ModelIndexToRowIndex(window.Source.RowSelection.SelectedIndex);
            var bottom = window.FindStickyRows().Select(row => window.FindTop(row) + RowHeight).DefaultIfEmpty(0).Max();
            var top = window.FindTop(window.FindRow(index));

            if (top < bottom || top + RowHeight > 268 || !window.FindRow(index).IsKeyboardFocusWithin)
            {
                failures.Add($"{ReadName(window.FindRow(index))} is at {top}, and the sticky rows end at {bottom}");
            }
        }

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(failures).IsEmpty();
            await Assert.That(steps).IsLessThan(key is Key.PageUp or Key.PageDown ? window.Source.Rows.Count / 3 : window.Source.Rows.Count);
        }
    }

    [Test]
    public async Task Tab_LastCell_LeavesTheRowsOfTheTree()
    {
        // Arrange
        using var window = ShowTree();
        window.Scroll(double.MaxValue);
        window.Click(FindName(FindRows(window)[^1]));

        // Act: the cell of the name, the cell of the check box, and the check box take the focus one after another
        window.Press(Key.Tab);
        window.Press(Key.Tab);
        window.Press(Key.Tab);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(window.FindStickyRows()).IsNotEmpty();
            await Assert.That(window.FindFocusedControl()).IsTypeOf<TreeDataGridColumnHeader>();
        }
    }

    [Test]
    public async Task AutomationTree_ScrolledTree_ContainsOnlyTheRowsInTheirPlaces()
    {
        // Arrange
        using var window = ShowTree();
        window.Scroll(FindOffset(window, "1.1.1.3"));

        // Act
        var peers = FindDescendants(ControlAutomationPeer.CreatePeerForElement(window.Grid)).OfType<ControlAutomationPeer>();

        // Assert
        await Assert.That(peers.Select(peer => peer.Owner).OfType<TreeDataGridRow>()).IsEquivalentTo(FindRows(window));
    }

    [Test]
    public async Task StickyRow_CheckBoxClicked_ChangesTheValueWithoutTheFocus()
    {
        // Arrange
        using var window = ShowTree();
        window.Scroll(FindOffset(window, "1.1.1.3"));
        var stickyRow = window.FindStickyRows()[1];

        // Act
        window.Click(stickyRow.GetVisualDescendants().OfType<CheckBox>().Single());

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(((TreeItem)stickyRow.Model!).IsActive).IsTrue();
            await Assert.That(stickyRow.IsKeyboardFocusWithin).IsFalse();
            await Assert.That(window.FindStickyRows()).Contains(stickyRow);
        }
    }

    [Test]
    public async Task Tree_WithoutTheProperty_HasNoStickyRowsAndNoClip()
    {
        // Arrange
        using var window = ShowTree();
        window.Scroll(FindOffset(window, "1.1.1.3"));

        // Act
        StickyRows.SetIsEnabled(window.Grid, value: false);
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(window.FindStickyRows()).IsEmpty();
            await Assert.That(window.Grid.RowsPresenter!.Clip).IsNull();
        }
    }

    [Test]
    public async Task Tree_PropertiesSetOnTheWindow_HasTheStickyRowsOfTheWindow()
    {
        // Arrange
        using var window = TreeDataGridWindow.Show(CreateItems(string.Empty, [3, 2, 2, 6]), isExpanded: true);

        // Act
        StickyRows.SetIsEnabled(window.Window.Window, value: true);
        StickyRows.SetMaxRows(window.Window.Window, value: 2);
        window.Scroll(FindOffset(window, "1.1.1.3"));

        // Assert
        await Assert.That(ReadNames(window.FindStickyRows())).IsEquivalentTo(["1", "1.1"], CollectionOrdering.Matching);
    }

    [Test]
    public async Task Tree_OwnValueInAWindowWithTheProperty_HasNoStickyRows()
    {
        // Arrange
        using var window = TreeDataGridWindow.Show(CreateItems(string.Empty, [3, 2, 2, 6]), isExpanded: true);
        StickyRows.SetIsEnabled(window.Window.Window, value: true);

        // Act
        StickyRows.SetIsEnabled(window.Grid, value: false);
        window.Scroll(FindOffset(window, "1.1.1.3"));

        // Assert
        await Assert.That(window.FindStickyRows()).IsEmpty();
    }

    [Test]
    public async Task Tree_ExpandedBeforeTheWindowOpens_CreatesOnlyTheVisibleRows()
    {
        // Arrange & Act
        using var window = TreeDataGridWindow.Show(CreateItems(string.Empty, [3, 2, 2, 6]), isExpanded: true);

        // Assert
        await Assert.That(window.Grid.RowsPresenter!.GetVisualChildren()).IsEquivalentTo(FindRows(window));
    }

    [Test]
    public async Task Tree_OnlyRowsOfTheFirstLevel_HasNoStickyRows()
    {
        // Arrange
        using var window = TreeDataGridWindow.Show(Enumerable.Range(start: 1, count: 50).Select(index => new TreeItem($"{index}")));
        StickyRows.SetIsEnabled(window.Grid, value: true);

        // Act
        window.Scroll(RowHeight * 10 + 5);

        // Assert
        await Assert.That(window.FindStickyRows()).IsEmpty();
    }

    [Test]
    public async Task StickyRows_RowsAppearAboveTheViewport_ShowTheSameParents()
    {
        // Arrange
        using var window = ShowTree();
        window.Scroll(FindOffset(window, "2.1.1.3"));

        // Act
        window.Source.Items.First().Children.Insert(index: 0, new TreeItem("1.0"));
        Dispatcher.UIThread.RunJobs();

        // Assert
        var stickyRows = window.FindStickyRows();
        var firstRow = FindRows(window).First(row => window.FindTop(row) >= stickyRows.Count * RowHeight);
        var expectedIndexes = ReadNames(stickyRows).Select(name => FindIndex(window, name)).ToList();
        using (Assert.Multiple())
        {
            await Assert.That(ReadNames(stickyRows)).IsEquivalentTo(FindParents(ReadName(firstRow)), CollectionOrdering.Matching);
            await Assert.That(stickyRows.Select(row => row.RowIndex)).IsEquivalentTo(expectedIndexes, CollectionOrdering.Matching);
        }
    }

    [Test]
    public async Task StickyRows_TreeSorted_ShowTheParentsOfTheNewFirstRow()
    {
        // Arrange
        using var window = ShowTree();
        window.Scroll(FindOffset(window, "1.1.1.3"));

        // Act
        window.Source.SortBy(window.Source.Columns[0], System.ComponentModel.ListSortDirection.Descending);
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(ReadNames(window.FindStickyRows())).IsEquivalentTo(["3", "3.2", "3.2.2"], CollectionOrdering.Matching);
    }

    [Test]
    public async Task StickyRows_TreeLeavesAndEntersTheWindow_ShowTheParentsAgain()
    {
        // Arrange
        using var window = ShowTree();
        window.Scroll(FindOffset(window, "1.1.1.3"));
        var panel = (Panel)window.Grid.Parent!;

        // Act
        panel.Children.Clear();
        Dispatcher.UIThread.RunJobs();
        panel.Children.Add(window.Grid);
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(ReadNames(window.FindStickyRows())).IsEquivalentTo(["1", "1.1", "1.1.1"], CollectionOrdering.Matching);
    }

    /// <summary>
    ///     Shows an expanded tree of four levels with 3, 2, 2, and 6 children. The name of an item is its path.
    /// </summary>
    private static TreeDataGridWindow ShowTree()
    {
        return ShowTree([3, 2, 2, 6]);
    }

    private static TreeDataGridWindow ShowTree(int[] counts)
    {
        var window = TreeDataGridWindow.Show(CreateItems(string.Empty, counts));
        StickyRows.SetIsEnabled(window.Grid, value: true);
        window.Source.ExpandAll();
        Dispatcher.UIThread.RunJobs();

        return window;
    }

    private static IEnumerable<TreeItem> CreateItems(string parentName, int[] counts)
    {
        return counts.Length == 0 ? [] : Enumerable.Range(start: 1, counts[0]).Select(index => new TreeItem($"{parentName}{index}", CreateItems($"{parentName}{index}.", counts[1..])));
    }

    private static int FindIndex(TreeDataGridWindow window, string name)
    {
        for (var index = 0; index < window.Source.Rows.Count; index++)
        {
            if (((TreeItem)window.Source.Rows[index].Model!).Name == name)
            {
                return index;
            }
        }

        return -1;
    }

    private static double FindOffset(TreeDataGridWindow window, string name)
    {
        return FindIndex(window, name) * RowHeight;
    }

    private static double FindTopPixel(TreeDataGridWindow window, TreeDataGridRow row, double scaling)
    {
        return Math.Round(window.FindTop(row) * scaling);
    }

    private static List<TreeDataGridRow> FindRows(TreeDataGridWindow window)
    {
        return [.. window.Grid.RowsPresenter!.GetRealizedElements().OfType<TreeDataGridRow>().OrderBy(row => row.RowIndex)];
    }

    private static IEnumerable<string> FindParents(string name)
    {
        var parts = name.Split('.');
        return Enumerable.Range(start: 1, parts.Length - 1).Select(count => string.Join('.', parts.Take(count)));
    }

    private static IEnumerable<AutomationPeer> FindDescendants(AutomationPeer peer)
    {
        return peer.GetChildren().SelectMany(child => FindDescendants(child).Prepend(child));
    }

    private static TextBlock FindName(TreeDataGridRow row)
    {
        return row.GetVisualDescendants().OfType<TextBlock>().First();
    }

    private static string ReadName(TreeDataGridRow row)
    {
        return ((TreeItem)row.Model!).Name;
    }

    private static List<string> ReadNames(IEnumerable<TreeDataGridRow> rows)
    {
        return [.. rows.Select(ReadName)];
    }
}
