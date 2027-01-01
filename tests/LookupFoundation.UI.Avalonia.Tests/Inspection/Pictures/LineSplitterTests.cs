using Avalonia;
using LookupFoundation.UI.Avalonia.Inspection;
using TUnit.Assertions.Enums;

namespace LookupFoundation.UI.Avalonia.Tests.Inspection;

internal sealed class LineSplitterTests
{
    private const double SurfaceDepth = 10;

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
