using Avalonia;
using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Controls;
using TUnit.Assertions.Enums;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class AdaptiveGridTests
{
    [Test]
    [Arguments(299d, 1)]
    [Arguments(611d, 1)]
    [Arguments(612d, 2)]
    [Arguments(922d, 2)]
    [Arguments(924d, 3)]
    public async Task Arrange_Width_FitsAsManyEqualColumnsAsTheMinimumWidthAllows(double width, int expectedColumns)
    {
        // Arrange
        var grid = CreateGrid(4);

        // Act
        Layout(grid, width);

        // Assert
        var expectedItemWidth = (width - grid.ColumnSpacing * (expectedColumns - 1)) / expectedColumns;
        using (Assert.Multiple())
        {
            await Assert.That(grid.Children.Select(child => child.Bounds.X).Distinct().Count()).IsEqualTo(expectedColumns);
            await Assert.That(grid.Children).All(child => Math.Abs(child.Bounds.Width - expectedItemWidth) < 0.001);
        }
    }

    [Test]
    public async Task Arrange_RowOfDifferentHeights_GivesEachChildTheTallestHeight()
    {
        // Arrange
        var grid = new AdaptiveGrid { Children = { new Border { MinHeight = 40 }, new Border { MinHeight = 80 }, new Border { MinHeight = 20 } } };

        // Act
        Layout(grid, width: 612);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(grid.Children.Select(child => child.Bounds.Height)).IsEquivalentTo([80d, 80d, 20d], CollectionOrdering.Matching);
            await Assert.That(grid.Children[2].Bounds.Y).IsEqualTo(80d + grid.RowSpacing);
            await Assert.That(grid.DesiredSize.Height).IsEqualTo(80d + grid.RowSpacing + 20d);
        }
    }

    [Test]
    public async Task Arrange_HiddenChild_AddsNoGap()
    {
        // Arrange
        var grid = CreateGrid(3);
        grid.Children[1].IsVisible = false;

        // Act
        Layout(grid, width: 612);

        // Assert
        await Assert.That(grid.Children[2].Bounds.Position).IsEqualTo(new Point(x: 312, y: 0));
    }

    [Test]
    public async Task Measure_NoChildren_TakesNoHeight()
    {
        // Arrange
        var grid = new AdaptiveGrid();

        // Act
        grid.Measure(new Size(width: 600, double.PositiveInfinity));

        // Assert
        await Assert.That(grid.DesiredSize).IsEqualTo(new Size(width: 600, height: 0));
    }

    [Test]
    public async Task Measure_UnboundedWidth_PlacesEveryChildInOneRow()
    {
        // Arrange
        var grid = CreateGrid(3);

        // Act
        grid.Measure(Size.Infinity);

        // Assert
        await Assert.That(grid.DesiredSize).IsEqualTo(new Size(3 * 300 + 2 * 12, height: 50));
    }

    [Test]
    [Arguments(0d)]
    [Arguments(-1d)]
    [Arguments(double.PositiveInfinity)]
    [Arguments(double.NaN)]
    public async Task MinItemWidth_NotPositiveOrInfinite_IsRejected(double width)
    {
        // Arrange
        var grid = new AdaptiveGrid();

        // Act
        var assign = () => grid.MinItemWidth = width;

        // Assert
        await Assert.That(assign).Throws<ArgumentException>();
        await Assert.That(grid.MinItemWidth).IsEqualTo(300d);
    }

    [Test]
    [Arguments(-1d)]
    [Arguments(double.PositiveInfinity)]
    [Arguments(double.NaN)]
    public async Task Spacing_NegativeOrNotFinite_IsRejected(double spacing)
    {
        // Arrange
        var grid = new AdaptiveGrid();

        // Act
        var assignColumnSpacing = () => grid.ColumnSpacing = spacing;
        var assignRowSpacing = () => grid.RowSpacing = spacing;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(assignColumnSpacing).Throws<ArgumentException>();
            await Assert.That(assignRowSpacing).Throws<ArgumentException>();
            await Assert.That((grid.ColumnSpacing, grid.RowSpacing)).IsEqualTo((12d, 12d));
        }
    }

    [Test]
    public async Task Arrange_ZeroSpacing_PlacesTheChildrenEdgeToEdge()
    {
        // Arrange
        var grid = CreateGrid(4);
        grid.ColumnSpacing = 0;
        grid.RowSpacing = 0;

        // Act
        Layout(grid, width: 600);

        // Assert
        await Assert.That(grid.Children.Select(child => child.Bounds.TopLeft)).IsEquivalentTo(
            [new Point(x: 0, y: 0), new Point(x: 300, y: 0), new Point(x: 0, y: 50), new Point(x: 300, y: 50)],
            CollectionOrdering.Matching);
    }

    private static AdaptiveGrid CreateGrid(int childCount)
    {
        var grid = new AdaptiveGrid();
        for (var index = 0; index < childCount; index++)
        {
            grid.Children.Add(new Border { Height = 50 });
        }

        return grid;
    }

    private static void Layout(AdaptiveGrid grid, double width)
    {
        grid.Measure(new Size(width, double.PositiveInfinity));
        grid.Arrange(new Rect(x: 0, y: 0, width, grid.DesiredSize.Height));
    }
}
