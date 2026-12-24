using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using LookupFoundation.UI.Avalonia.Controls;
using TUnit.Assertions.Enums;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
public sealed class EqualPanelTests
{
    [Test]
    [Arguments(Orientation.Horizontal)]
    [Arguments(Orientation.Vertical)]
    public async Task Arrange_ChildrenOfDifferentSizes_GivesEachTheSizeOfTheLargestWithoutAGapForAHiddenChild(Orientation orientation)
    {
        // Arrange
        var panel = new EqualPanel
        {
            Orientation = orientation,
            Spacing = 8,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Children =
            {
                new Border { MinWidth = 40, MinHeight = 20 },
                new Border { MinWidth = 100, MinHeight = 30 },
                new Border { Width = 200, Height = 200, IsVisible = false },
                new Border { MinWidth = 60, MinHeight = 10 }
            }
        };

        // Act
        Layout(panel, new Size(width: 1000, height: 1000));

        // Assert
        var visibleChildren = panel.Children.Where(child => child.IsVisible).ToList();
        var expectedOffsets = orientation == Orientation.Horizontal ? new[] { 0d, 108d, 216d } : [0d, 38d, 76d];
        using (Assert.Multiple())
        {
            await Assert.That(visibleChildren).All(child => child.Bounds.Size == new Size(width: 100, height: 30));
            await Assert.That(visibleChildren.Select(child => orientation == Orientation.Horizontal ? child.Bounds.X : child.Bounds.Y))
                .IsEquivalentTo(expectedOffsets, CollectionOrdering.Matching);
        }
    }

    [Test]
    public async Task Arrange_StretchedInAFiniteWidth_SharesTheWidthEqually()
    {
        // Arrange
        var panel = new EqualPanel
        {
            Spacing = 10,
            Children = { new Border { MinWidth = 40 }, new Border { MinWidth = 100 } }
        };

        // Act
        Layout(panel, new Size(width: 310, height: 100));

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(panel.DesiredSize.Width).IsEqualTo(310d);
            await Assert.That(panel.Children.Select(child => child.Bounds.X)).IsEquivalentTo([0d, 160d], CollectionOrdering.Matching);
        }
    }

    [Test]
    public async Task Measure_NoVisibleChildren_TakesNoSpace()
    {
        // Arrange
        var panel = new EqualPanel
        {
            Spacing = 10,
            Children = { new Border { Width = 40, Height = 20, IsVisible = false } }
        };

        // Act
        panel.Measure(new Size(width: 300, height: 100));

        // Assert
        await Assert.That(panel.DesiredSize).IsEqualTo(default);
    }

    [Test]
    [Arguments(NavigationDirection.Next, 0, false, 1)]
    [Arguments(NavigationDirection.Next, 2, false, -1)]
    [Arguments(NavigationDirection.Next, 2, true, 0)]
    [Arguments(NavigationDirection.Previous, 0, false, -1)]
    [Arguments(NavigationDirection.Previous, 0, true, 2)]
    [Arguments(NavigationDirection.First, 1, false, 0)]
    [Arguments(NavigationDirection.Last, 1, false, 2)]
    public async Task GetControl_DirectionFromAChild_MovesToTheNeighborAndWrapsOnlyWhenAsked(NavigationDirection direction, int fromIndex, bool wrap, int expectedIndex)
    {
        // Arrange
        var panel = new EqualPanel { Children = { new Button(), new Button(), new Button() } };
        INavigableContainer container = panel;

        // Act
        var target = container.GetControl(direction, panel.Children[fromIndex], wrap);

        // Assert
        await Assert.That(target).IsSameReferenceAs(expectedIndex < 0 ? null : panel.Children[expectedIndex]);
    }

    private static void Layout(EqualPanel panel, Size availableSize)
    {
        panel.Measure(availableSize);
        panel.Arrange(new Rect(panel.HorizontalAlignment == HorizontalAlignment.Stretch ? availableSize : panel.DesiredSize));
    }
}
