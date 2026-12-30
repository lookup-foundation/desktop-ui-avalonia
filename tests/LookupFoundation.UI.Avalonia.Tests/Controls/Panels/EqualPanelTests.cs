using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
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
    [Arguments(247d, new[] { 81d, 57d, 58d }, new[] { 81d, 81d, 81d })]
    [Arguments(301d, new[] { 81d, 57d, 58d }, new[] { 99d, 99d, 99d })]
    public async Task Arrange_EqualShareFitsTheLongestChild_SharesTheLengthEqually(double availableLength, double[] neededLengths, double[] expectedLengths)
    {
        await AssertChildLengths(availableLength, neededLengths, expectedLengths);
    }

    [Test]
    [Arguments(246d, new[] { 81d, 57d, 58d }, new[] { 81d, 80.5d, 80.5d })]
    [Arguments(204d, new[] { 81d, 57d, 58d }, new[] { 81d, 59.5d, 59.5d })]
    [Arguments(200d, new[] { 81d, 57d, 58d }, new[] { 81d, 57d, 58d })]
    [Arguments(226d, new[] { 100d, 70d, 20d, 10d }, new[] { 100d, 70d, 25d, 25d })]
    [Arguments(206d, new[] { 100d, 60d, 30d, 10d }, new[] { 100d, 60d, 30d, 10d })]
    public async Task Arrange_LongestChildNeedsMoreThanTheEqualShare_GivesEachChildTheLengthThatItNeeds(double availableLength, double[] neededLengths, double[] expectedLengths)
    {
        await AssertChildLengths(availableLength, neededLengths, expectedLengths);
    }

    [Test]
    [Arguments(199d, new[] { 81d, 57d, 58d }, new[] { 80d, 57d, 58d })]
    [Arguments(154d, new[] { 81d, 57d, 58d }, new[] { 50d, 50d, 50d })]
    [Arguments(102d, new[] { 140d, 20d }, new[] { 80d, 20d })]
    [Arguments(156d, new[] { 100d, 60d, 40d, 10d }, new[] { 50d, 50d, 40d, 10d })]
    [Arguments(4d, new[] { 81d, 57d, 58d }, new[] { 0d, 0d, 0d })]
    [Arguments(3d, new[] { 81d, 57d, 58d }, new[] { 0d, 0d, 0d })]
    public async Task Arrange_ChildrenNeedMoreThanTheAvailableLength_ShrinksTheLongestChildrenToOneLength(double availableLength, double[] neededLengths, double[] expectedLengths)
    {
        await AssertChildLengths(availableLength, neededLengths, expectedLengths);
    }

    [Test]
    public async Task Arrange_HiddenChildLongerThanTheEqualShare_SharesTheLengthAmongTheVisibleChildren()
    {
        // Arrange
        var panel = new EqualPanel { Spacing = 2, Children = { CreateChild(81), CreateChild(200), CreateChild(57), CreateChild(58) } };
        panel.Children[1].IsVisible = false;

        // Act
        Layout(panel, new Size(width: 205, height: 100));

        // Assert
        var visibleChildren = panel.Children.Where(child => child.IsVisible).ToList();
        using (Assert.Multiple())
        {
            await Assert.That(visibleChildren.Select(child => child.Bounds.Width)).IsEquivalentTo([81d, 60d, 60d], CollectionOrdering.Matching);
            await Assert.That(visibleChildren.Select(child => child.Bounds.X)).IsEquivalentTo([0d, 83d, 145d], CollectionOrdering.Matching);
        }
    }

    [Test]
    public async Task Arrange_AlignedToTheStartInANarrowPlace_FitsTheChildrenIntoThePlace()
    {
        // Arrange
        var panel = new EqualPanel { HorizontalAlignment = HorizontalAlignment.Left, Spacing = 2, Children = { CreateChild(81), CreateChild(57), CreateChild(58) } };

        // Act
        Layout(panel, new Size(width: 205, height: 100));

        // Assert
        await Assert.That(panel.Children.Select(child => child.Bounds.Width)).IsEquivalentTo([81d, 60d, 60d], CollectionOrdering.Matching);
    }

    [Test]
    public async Task Arrange_RightToLeft_StartsWithTheFirstChildAtTheRightEdge()
    {
        // Arrange
        var panel = new EqualPanel
        {
            Width = 205,
            FlowDirection = FlowDirection.RightToLeft,
            Spacing = 2,
            Children = { CreateChild(81), CreateChild(57), CreateChild(58) }
        };

        // Act
        using var window = ControlWindow.Show(panel);

        // Assert
        var boundsInWindow = panel.Children.Select(child => new Rect(child.Bounds.Size).TransformToAABB(child.TransformToVisual(window.Window)!.Value)).ToList();
        using (Assert.Multiple())
        {
            await Assert.That(boundsInWindow.Select(bounds => bounds.Right)).IsEquivalentTo([205d, 122d, 60d], CollectionOrdering.Matching);
            await Assert.That(boundsInWindow.Select(bounds => bounds.Width)).IsEquivalentTo([81d, 60d, 60d], CollectionOrdering.Matching);
        }
    }

    [Test]
    [Arguments(Orientation.Horizontal)]
    [Arguments(Orientation.Vertical)]
    public async Task Measure_PicturesLongerThanTheShare_ScalesThePicturesIntoTheShare(Orientation orientation)
    {
        // Arrange
        var isHorizontal = orientation == Orientation.Horizontal;
        var pictureSize = isHorizontal ? new Size(width: 200, height: 100) : new Size(width: 100, height: 200);
        var pictures = Enumerable.Range(start: 0, count: 3).Select(_ => new Viewbox { Child = new Border { Width = pictureSize.Width, Height = pictureSize.Height } }).ToArray();
        var panel = new EqualPanel { Orientation = orientation, Spacing = 8 };
        panel.Children.AddRange(pictures.Select(picture => new StackPanel { Orientation = isHorizontal ? Orientation.Vertical : Orientation.Horizontal, Children = { picture } }));

        // Act
        Layout(panel, isHorizontal ? new Size(width: 316, height: 1000) : new Size(width: 1000, height: 316));

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(pictures.Select(picture => picture.Bounds.Size)).All(size => size == pictureSize / 2);
            await Assert.That(panel.DesiredSize).IsEqualTo(isHorizontal ? new Size(width: 316, height: 50) : new Size(width: 50, height: 316));
        }
    }

    [Test]
    public async Task Measure_TrimmedTextsLongerThanTheShare_EndTheTextsWithAnEllipsisInTheShare()
    {
        // Arrange
        var texts = Enumerable.Range(start: 0, count: 3).Select(_ => new TextBlock { Text = "A text that is longer than its share", TextTrimming = TextTrimming.CharacterEllipsis }).ToArray();
        var panel = new EqualPanel { Spacing = 8 };
        panel.Children.AddRange(texts.Select(text => new StackPanel { Children = { text } }));

        // Act
        Layout(panel, new Size(width: 316, height: 1000));

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(texts.Select(text => text.Bounds.Width)).All(width => width == 100);
            await Assert.That(texts.Select(text => text.TextLayout.TextLines[0].HasCollapsed)).All(isTrimmed => isTrimmed);
        }
    }

    [Test]
    [Arguments(HorizontalAlignment.Stretch)]
    [Arguments(HorizontalAlignment.Left)]
    public async Task Measure_WrappedTextLongerThanTheShare_TakesTheHeightOfItsLines(HorizontalAlignment alignment)
    {
        // Arrange
        const string wrappedText = "A text that is longer than its share";
        var panel = new EqualPanel
        {
            HorizontalAlignment = alignment,
            Spacing = 8,
            Children = { new TextBlock { Text = wrappedText, TextWrapping = TextWrapping.Wrap }, new TextBlock { Text = wrappedText }, new TextBlock { Text = wrappedText } }
        };
        var separateText = new TextBlock { Text = wrappedText, TextWrapping = TextWrapping.Wrap };
        separateText.Measure(new Size(width: 100, height: 1000));

        // Act
        Layout(panel, new Size(width: 316, height: 1000));

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(separateText.TextLayout.TextLines).Count().IsGreaterThan(1);
            await Assert.That(panel.DesiredSize.Height).IsEqualTo(separateText.DesiredSize.Height);
            await Assert.That(panel.Children.Select(child => child.Bounds.Size)).All(size => size == new Size(width: 100, separateText.DesiredSize.Height));
        }
    }

    [Test]
    [Arguments(166d)]
    [Arguments(200d)]
    [Arguments(double.PositiveInfinity)]
    public async Task Measure_ChildrenFit_MeasuresEachChildOnce(double availableWidth)
    {
        // Arrange
        MeasuredChild[] children = [new(80), new(50), new(20)];
        var panel = new EqualPanel { Spacing = 8 };
        panel.Children.AddRange(children);

        // Act
        panel.Measure(new Size(availableWidth, height: 1000));

        // Assert
        await Assert.That(children.Select(child => child.AvailableSizes)).All(sizes => sizes is [var size] && size == new Size(availableWidth, height: 1000));
    }

    [Test]
    [Arguments(Orientation.Horizontal)]
    [Arguments(Orientation.Vertical)]
    public async Task Measure_ChildrenNeedMoreThanTheAvailableLength_MeasuresOnlyTheShortenedChildrenAgain(Orientation orientation)
    {
        // Arrange
        var isHorizontal = orientation == Orientation.Horizontal;
        var availableSize = isHorizontal ? new Size(width: 136, height: 1000) : new Size(width: 1000, height: 136);
        MeasuredChild[] children = [new(80), new(50), new(200) { IsVisible = false }, new(20)];
        var panel = new EqualPanel { Orientation = orientation, Spacing = 8 };
        panel.Children.AddRange(children);

        // Act
        panel.Measure(availableSize);

        // Assert
        var share = isHorizontal ? new Size(width: 50, height: 1000) : new Size(width: 1000, height: 50);
        using (Assert.Multiple())
        {
            await Assert.That(children[0].AvailableSizes).IsEquivalentTo([availableSize, share], CollectionOrdering.Matching);
            await Assert.That(children[1].AvailableSizes).IsEquivalentTo([availableSize], CollectionOrdering.Matching).Because("the child needs exactly its share");
            await Assert.That(children[2].AvailableSizes).IsEmpty().Because("the child is hidden");
            await Assert.That(children[3].AvailableSizes).IsEquivalentTo([availableSize], CollectionOrdering.Matching);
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

    private static async Task AssertChildLengths(double availableLength, double[] neededLengths, double[] expectedLengths)
    {
        foreach (var orientation in Enum.GetValues<Orientation>())
        {
            // Arrange
            const double spacing = 2;
            var isHorizontal = orientation == Orientation.Horizontal;
            var panel = new EqualPanel { Orientation = orientation, Spacing = spacing, UseLayoutRounding = false };
            panel.Children.AddRange(neededLengths.Select(CreateChild));

            // Act
            Layout(panel, isHorizontal ? new Size(availableLength, height: 1000) : new Size(width: 1000, availableLength));

            // Assert
            var expectedOffsets = expectedLengths.Select((_, index) => expectedLengths.Take(index).Sum() + index * spacing);
            using (Assert.Multiple())
            {
                await Assert.That(panel.Children.Select(child => isHorizontal ? child.Bounds.Width : child.Bounds.Height)).IsEquivalentTo(expectedLengths, CollectionOrdering.Matching).Because($"the panel is {orientation}");
                await Assert.That(panel.Children.Select(child => isHorizontal ? child.Bounds.X : child.Bounds.Y)).IsEquivalentTo(expectedOffsets, CollectionOrdering.Matching).Because($"the panel is {orientation}");
            }
        }
    }

    private static Border CreateChild(double neededLength)
    {
        return new Border { UseLayoutRounding = false, Child = new Border { Width = neededLength, Height = neededLength, UseLayoutRounding = false } };
    }

    private static void Layout(EqualPanel panel, Size availableSize)
    {
        panel.Measure(availableSize);
        panel.Arrange(new Rect(panel.HorizontalAlignment == HorizontalAlignment.Stretch ? availableSize : panel.DesiredSize));
    }
}
