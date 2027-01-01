using Avalonia;
using LookupFoundation.UI.Avalonia.Inspection;
using TUnit.Assertions.Enums;

namespace LookupFoundation.UI.Avalonia.Tests.Inspection;

internal sealed class LineSplitterTests
{
    private const double SurfaceDepth = 10;

    [Test]
    public async Task Split_LineBehindSurface_HasHiddenPartAtSurface()
    {
        // Arrange
        using var raster = CreateSquare();

        // Act
        var parts = new LineSplitter(raster).Split([new Vector3D(0, 20, 0), new Vector3D(40, 20, 0)]);

        // Assert
        await Assert.That(parts.Select(static part => part.Visibility)).IsEquivalentTo([LineVisibility.Outer, LineVisibility.Hidden, LineVisibility.Outer], CollectionOrdering.Matching);
        await Assert.That(parts[1].Points[0].X).IsEqualTo(10).Within(1);
        await Assert.That(parts[1].Points[^1].X).IsEqualTo(30).Within(1);
    }

    [Test]
    [Arguments(20, false)]
    [Arguments(10, true)]
    [Arguments(30, true)]
    public async Task Split_LineOnSurface_IsOuterOnlyAtBorder(double y, bool isOuter)
    {
        // Arrange
        using var raster = CreateSquare();

        // Act
        var parts = new LineSplitter(raster).Split([new Vector3D(12, y, SurfaceDepth), new Vector3D(28, y, SurfaceDepth)]);

        // Assert
        var part = await Assert.That(parts).HasSingleItem();
        await Assert.That(part!.Visibility).IsEqualTo(isOuter ? LineVisibility.Outer : LineVisibility.Inner);
        await Assert.That(part.Points).IsEquivalentTo([new Point(12, y), new Point(28, y)], CollectionOrdering.Matching);
    }

    [Test]
    [Arguments(1e3)]
    [Arguments(1e6)]
    [Arguments(1e9)]
    public async Task Split_LineFarOutsideRaster_HasHiddenPartAtSurface(double distance)
    {
        // Arrange
        using var raster = CreateSquare();

        // Act
        var parts = new LineSplitter(raster).Split([new Vector3D(-distance, 20, 0), new Vector3D(distance, 20, 0)]);

        // Assert
        await Assert.That(parts.Select(static part => part.Visibility)).IsEquivalentTo([LineVisibility.Outer, LineVisibility.Hidden, LineVisibility.Outer], CollectionOrdering.Matching);
        await Assert.That(parts[1].Points[0].X).IsEqualTo(10).Within(1);
        await Assert.That(parts[1].Points[^1].X).IsEqualTo(30).Within(1);
    }

    private static SurfaceRaster CreateSquare()
    {
        var raster = new SurfaceRaster(new Size(40, 40), renderScaling: 1);
        raster.Add(new Vector3D(10, 10, SurfaceDepth), new Vector3D(30, 10, SurfaceDepth), new Vector3D(30, 30, SurfaceDepth), color: null);
        raster.Add(new Vector3D(10, 10, SurfaceDepth), new Vector3D(30, 30, SurfaceDepth), new Vector3D(10, 30, SurfaceDepth), color: null);

        return raster;
    }
}
