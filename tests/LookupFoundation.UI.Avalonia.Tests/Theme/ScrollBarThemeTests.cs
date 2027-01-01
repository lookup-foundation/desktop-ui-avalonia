using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using TUnit.Assertions.Enums;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Theme;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class ScrollBarThemeTests
{
    private const double DragDistance = 40;

    [Test]
    [Arguments(Orientation.Vertical, 0.1)]
    [Arguments(Orientation.Vertical, 0.5)]
    [Arguments(Orientation.Horizontal, 0.1)]
    [Arguments(Orientation.Horizontal, 0.5)]
    public async Task Thumb_FirstPressOnTheCollapsedThumb_FollowsThePointer(Orientation orientation, double crossFraction)
    {
        // Arrange
        var scrollViewer = CreateScrollViewer(orientation);
        using var window = ControlWindow.Show(scrollViewer);
        var scrollBar = FindScrollBar(scrollViewer, orientation);
        var thumb = FindThumb(scrollBar);
        var press = GetThumbPoint(thumb, window.Window, orientation, crossFraction);
        var release = orientation == Orientation.Vertical ? press + new Point(x: 0, DragDistance) : press + new Point(DragDistance, y: 0);
        var thumbStart = GetPositionAlongTrack(thumb.Bounds, orientation);

        // Act
        window.Window.MouseMove(press);
        var isExpandedAtPress = scrollBar.IsExpanded;
        window.Window.MouseDown(press, MouseButton.Left);
        window.Window.MouseMove(release);
        window.Window.MouseUp(release, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isExpandedAtPress).IsFalse().Because("the press comes before the show delay of the scroll bar ends");
            await Assert.That(GetPositionAlongTrack(thumb.Bounds, orientation) - thumbStart).IsEqualTo(DragDistance).Within(0.5).Because("the collapsed thumb takes a press in the area of the expanded thumb, away from its drawn line");
            await Assert.That(orientation == Orientation.Vertical ? scrollViewer.Offset.Y : scrollViewer.Offset.X).IsGreaterThan(0).Because("the content scrolls with the thumb");
        }
    }

    [Test]
    [Arguments(Orientation.Vertical, false, new[] { 4, 5 })]
    [Arguments(Orientation.Vertical, true, new[] { 0, 1, 2, 3, 4, 5 })]
    [Arguments(Orientation.Horizontal, false, new[] { 4, 5 })]
    [Arguments(Orientation.Horizontal, true, new[] { 0, 1, 2, 3, 4, 5 })]
    public async Task Thumb_ExpansionState_DrawsTheThicknessOfTheState(Orientation orientation, bool isExpanded, int[] expectedDrawnOffsets)
    {
        // Arrange
        var scrollViewer = CreateScrollViewer(orientation);
        scrollViewer.AllowAutoHide = !isExpanded;
        // The black thumb stands out from the light track of the expanded scroll bar.
        scrollViewer.Resources["ScrollBarThumbBackground"] = Brushes.Black;

        // Act
        using var window = ControlWindow.Show(scrollViewer);
        var scrollBar = FindScrollBar(scrollViewer, orientation);
        var drawnOffsets = ReadDrawnOffsets(window, FindThumb(scrollBar), orientation);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(scrollBar.IsExpanded).IsEqualTo(isExpanded);
            await Assert.That(drawnOffsets).IsEquivalentTo(expectedDrawnOffsets, CollectionOrdering.Matching).Because("the collapsed thumb draws a line at the outer edge of the expanded thumb");
        }
    }

    /// <summary>
    ///     Creates a scroll viewer whose content overflows it along the specified orientation.
    /// </summary>
    private static ScrollViewer CreateScrollViewer(Orientation orientation)
    {
        return new ScrollViewer
        {
            Width = 200,
            Height = 200,
            HorizontalScrollBarVisibility = orientation == Orientation.Horizontal ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = orientation == Orientation.Vertical ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled,
            Content = orientation == Orientation.Vertical ? new Border { Width = 150, Height = 1000 } : new Border { Width = 1000, Height = 150 }
        };
    }

    private static ScrollBar FindScrollBar(ScrollViewer scrollViewer, Orientation orientation)
    {
        var name = orientation == Orientation.Vertical ? "PART_VerticalScrollBar" : "PART_HorizontalScrollBar";

        return scrollViewer.GetVisualDescendants().OfType<ScrollBar>().Single(scrollBar => scrollBar.Name == name);
    }

    private static Thumb FindThumb(ScrollBar scrollBar)
    {
        return scrollBar.GetVisualDescendants().OfType<Track>().Single().Thumb!;
    }

    /// <summary>
    ///     Gets a point of the layout area of the thumb in the coordinates of the window, at the middle of its length.
    /// </summary>
    /// <param name="thumb">The thumb of a scroll bar.</param>
    /// <param name="window">The window that shows the scroll bar.</param>
    /// <param name="orientation">The orientation of the scroll bar.</param>
    /// <param name="crossFraction">The position across the thumb, from 0 at the edge away from the drawn line of the collapsed thumb to 1 at the line.</param>
    private static Point GetThumbPoint(Thumb thumb, Window window, Orientation orientation, double crossFraction)
    {
        // The track has no transform: its point and the layout bounds of the thumb give the area of the expanded thumb.
        var origin = thumb.GetVisualParent()!.TranslatePoint(default, window)!.Value + thumb.Bounds.Position;

        return orientation == Orientation.Vertical
            ? origin + new Point(thumb.Bounds.Width * crossFraction, thumb.Bounds.Height / 2)
            : origin + new Point(thumb.Bounds.Width / 2, thumb.Bounds.Height * crossFraction);
    }

    private static double GetPositionAlongTrack(Rect bounds, Orientation orientation)
    {
        return orientation == Orientation.Vertical ? bounds.Y : bounds.X;
    }

    /// <summary>
    ///     Renders the window and finds the pixels that the black thumb draws across the middle of its length.
    /// </summary>
    /// <returns>The offsets of the pixels darker than the middle gray, from the edge of the layout area of the thumb away from the drawn line.</returns>
    private static int[] ReadDrawnOffsets(ControlWindow window, Thumb thumb, Orientation orientation)
    {
        var frame = window.Capture();
        var thickness = (int)(orientation == Orientation.Vertical ? thumb.Bounds.Width : thumb.Bounds.Height);
        var start = GetThumbPoint(thumb, window.Window, orientation, crossFraction: 0);

        return Enumerable.Range(start: 0, thickness)
            .Where(offset =>
            {
                var (column, row) = orientation == Orientation.Vertical
                    ? ((int)start.X + offset, (int)start.Y)
                    : ((int)start.X, (int)start.Y + offset);

                return frame.GetPixel(column, row).G < 128;
            })
            .ToArray();
    }
}
