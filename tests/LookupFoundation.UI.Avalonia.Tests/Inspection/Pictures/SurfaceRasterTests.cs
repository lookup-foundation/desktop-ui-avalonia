using Avalonia;
using Avalonia.Media;
using LookupFoundation.UI.Avalonia.Inspection;

namespace LookupFoundation.UI.Avalonia.Tests.Inspection;

internal sealed class SurfaceRasterTests
{
    private const double Tolerance = 0.001;

    [Test]
    public async Task Add_NarrowTriangleWithTones_CoversSampleAtItsCorner()
    {
        // Arrange
        // The lightest corner is the center of a sample, and its interpolated tone has a rounding error above 1
        var lightestCorner = new Vector3D(5.375, 11.125, 1);
        using var raster = new SurfaceRaster(new Size(20, 20), renderScaling: 1);

        // Act
        raster.Add(new Vector3D(6.875, 6.75, 1), lightestCorner, new Vector3D(5.75, 10.031250000000009, 1), [0.3, 1, 0.6], SurfaceLight.CreateShades(Colors.White));

        // Assert
        await Assert.That(raster.GetDepth(lightestCorner.X, lightestCorner.Y)).IsEqualTo(1).Within(Tolerance);
    }
}
