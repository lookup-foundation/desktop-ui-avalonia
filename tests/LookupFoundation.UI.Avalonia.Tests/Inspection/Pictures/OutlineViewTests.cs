using Avalonia;
using Avalonia.Media;
using LookupFoundation.UI.Avalonia.Inspection;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Inspection;

[TestExecutor<HeadlessTestExecutor>]
public sealed class OutlineViewTests
{
    private static readonly PixelSize Size = new(276, 208);

    [Test]
    public async Task Render_LongSegments_HasArrowOnEachOfThem()
    {
        // Act
        var count = CreateArrows(CreateLoop([(0, 0), (8, 0), (8, 4), (4, 4), (4, 8), (0, 8)])).CountRegions(Size);

        // Assert
        await Assert.That(count).IsEqualTo(6);
    }

    [Test]
    public async Task Render_ShortSegments_HasArrowsOnlyOnLongSegments()
    {
        // Act
        var count = CreateArrows(CreateLoop([(0.6, 0), (8, 0), (8, 6), (0, 6), (0, 0.6), (0.6, 0.6)])).CountRegions(Size);

        // Assert
        await Assert.That(count).IsEqualTo(4);
    }

    [Test]
    public async Task Render_Arc_HasOneArrow()
    {
        // Arrange
        var arc = Enumerable.Range(0, 17).Select(static step => new Vector3D(4 + 4 * Math.Cos(step * Math.PI / 16), 4 * Math.Sin(step * Math.PI / 16), 0)).ToArray();

        // Act
        var count = CreateArrows(new OutlineLoop([arc, [arc[^1], arc[0]]])).CountRegions(Size);

        // Assert
        await Assert.That(count).IsEqualTo(2);
    }

    [Test]
    public async Task Render_LoopInsideLoop_IsOpening()
    {
        // Arrange
        var border = CreateLoop([(0, 0), (8, 0), (8, 8), (0, 8)]);
        var opening = CreateLoop([(2, 2), (6, 2), (6, 6), (2, 6)]);
        var center = Size.Height / 2 * Size.Width + Size.Width / 2;

        // Act
        var complete = CreateArea(border).ReadPixels(Size)[center];
        var open = CreateArea(border, opening).ReadPixels(Size)[center];

        // Assert
        await Assert.That(complete.A).IsGreaterThan((byte)0);
        await Assert.That(open.A).IsEqualTo((byte)0);
    }

    [Test]
    [Arguments(0.001)]
    [Arguments(1000)]
    public async Task Render_UnitsOfLoop_HaveNoEffect(double factor)
    {
        // Arrange
        (double X, double Y)[] corners = [(0, 0), (8, 0), (8, 6), (0, 6)];

        // Act
        var pixels = CreateArea(CreateLoop(corners.Select(corner => (corner.X * factor, corner.Y * factor)).ToArray())).CountRegions(Size);
        var count = CreateArea(CreateLoop(corners)).CountRegions(Size);

        // Assert
        await Assert.That(pixels).IsEqualTo(count);
    }

    // Without a brush for the contours, only the arrows are visible
    private static OutlineView CreateArrows(params OutlineLoop[] loops)
    {
        return new OutlineView { Loops = loops, DirectionBrush = Brushes.Red };
    }

    private static OutlineView CreateArea(params OutlineLoop[] loops)
    {
        return new OutlineView { Loops = loops, AccentBrush = Brushes.Blue };
    }

    private static OutlineLoop CreateLoop(IReadOnlyList<(double X, double Y)> corners)
    {
        var points = corners.Select(static corner => new Vector3D(corner.X, corner.Y, 0)).ToArray();

        return new OutlineLoop(points.Select((point, index) => new[] { point, points[(index + 1) % points.Length] }).ToArray());
    }
}
