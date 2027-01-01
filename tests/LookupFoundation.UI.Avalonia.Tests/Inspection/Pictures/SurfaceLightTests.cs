using Avalonia;
using LookupFoundation.UI.Avalonia.Inspection;

namespace LookupFoundation.UI.Avalonia.Tests.Inspection;

internal sealed class SurfaceLightTests
{
    private const double Tolerance = 0.001;

    private static readonly Vector3D Origin = default;
    private static readonly Vector3D X = new(1, 0, 0);
    private static readonly Vector3D Y = new(0, 1, 0);
    private static readonly Vector3D Z = new(0, 0, 1);

    [Test]
    public async Task GetTone_VisibleSidesOfBox_HaveEqualSteps()
    {
        // Act
        var top = SurfaceLight.GetTone(Origin, X, Y);
        var left = SurfaceLight.GetTone(Origin, X, Z);
        var right = SurfaceLight.GetTone(Origin, Y, Z);

        // Assert
        await Assert.That(top - left).IsEqualTo(left - right).Within(Tolerance);
        await Assert.That(right / top).IsEqualTo(SurfaceLight.DarkestTone).Within(Tolerance);
    }

    [Test]
    public async Task GetTone_OppositeOrderOfCorners_ReturnsSameTone()
    {
        // Act
        var tone = SurfaceLight.GetTone(X, Y, Z);
        var oppositeTone = SurfaceLight.GetTone(X, Z, Y);

        // Assert
        await Assert.That(oppositeTone).IsEqualTo(tone).Within(Tolerance);
    }
}
