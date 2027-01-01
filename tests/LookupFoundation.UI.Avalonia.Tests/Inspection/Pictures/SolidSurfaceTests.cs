using Avalonia;
using LookupFoundation.UI.Avalonia.Inspection;

namespace LookupFoundation.UI.Avalonia.Tests.Inspection;

internal sealed class SolidSurfaceTests
{
    private const double Tolerance = 1e-6;

    [Test]
    public async Task FindSilhouette_SeparateCornersInMixedOrder_ReturnsSameSides()
    {
        // Arrange
        var separateCorners = SeparateCorners(GetCorners(GeometrySamples.Cylinder));

        // Act
        var silhouette = new SolidSurface(separateCorners, GetEdges(GeometrySamples.Cylinder), Tolerance).FindSilhouette();

        // Assert
        await Assert.That(silhouette).Count().IsEqualTo(2);
    }

    [Test]
    public async Task FindSilhouette_TrianglesWithoutHeight_ReturnsSameSides()
    {
        // Arrange
        var corners = GetCorners(GeometrySamples.Cylinder);
        var lines = corners.Chunk(3).SelectMany(static triangle => new[] { triangle[0], triangle[1], triangle[0], triangle[1], triangle[2], triangle[1], triangle[2], triangle[0], triangle[2] });

        // Act
        var silhouette = new SolidSurface([.. corners, .. lines], GetEdges(GeometrySamples.Cylinder), Tolerance).FindSilhouette();

        // Assert
        await Assert.That(silhouette).Count().IsEqualTo(2);
    }

    [Test]
    [Arguments(12)]
    [Arguments(24)]
    [Arguments(48)]
    public async Task GetTones_SideOfCylinder_ReturnsTonesOfRadius(int sideCount)
    {
        // Arrange
        var cylinder = GeometrySamples.CreateCylinder(sideCount);
        var corners = GetCorners(cylinder);
        var expectedTones = Enumerable.Range(0, corners.Length).Where(index => IsOnSide(corners, index)).Select(index => SurfaceLight.GetTone(corners[index] with { Z = 0 }, GetNormal(corners, index)));

        // Act
        var tones = CreateSurface(cylinder).GetTones();

        // Assert
        var toneDifferences = tones.Where((_, index) => IsOnSide(corners, index)).Zip(expectedTones, static (tone, expectedTone) => Math.Abs(tone - expectedTone)).ToArray();

        await Assert.That(toneDifferences).Count().IsEqualTo(6 * sideCount);
        await Assert.That(toneDifferences.Max()).IsLessThan(Tolerance);
    }

    [Test]
    public async Task GetTones_SeparateCornersInMixedOrder_ReturnsSameTones()
    {
        // Arrange
        var corners = GetCorners(GeometrySamples.Cylinder);
        var separateCorners = SeparateCorners(corners);

        // Act
        var tones = new SolidSurface(corners, GetEdges(GeometrySamples.Cylinder), Tolerance).GetTones();
        var separateTones = new SolidSurface(separateCorners, GetEdges(GeometrySamples.Cylinder), Tolerance).GetTones();

        // Assert
        await Assert.That(tones.Order().Zip(separateTones.Order(), static (tone, separateTone) => Math.Abs(tone - separateTone)).Max()).IsLessThan(Tolerance);
    }

    [Test]
    [Arguments(30, 1)]
    [Arguments(30.01, 2)]
    [Arguments(90, 2)]
    [Arguments(150, 2)]
    public async Task GetTones_FoldWithoutEdge_SeparatesTonesAboveLimit(double angle, int expectedCount)
    {
        // Arrange
        var (sine, cosine) = Math.SinCos(angle * Math.PI / 180);
        Vector3D[] corners = [new(0, 0, 0), new(0, 1, 0), new(-1, 0, 0), new(0, 1, 0), new(0, 0, 0), new(cosine, 0, -sine)];

        // Act
        var tones = new SolidSurface(corners, [], Tolerance).GetTones();

        // Assert
        await Assert.That(new[] { tones[0], tones[4] }.Select(static tone => Math.Round(tone, digits: 6)).Distinct().Count()).IsEqualTo(expectedCount);
    }

    [Test]
    public async Task GetTones_TipOfCone_ReturnsTonesOfTriangles()
    {
        // Arrange
        const int sideCount = 24;
        var circle = GeometrySamples.CreateCylinder(sideCount).Positions.Take(sideCount).ToArray();
        var corners = circle.SelectMany((point, index) => new[] { new Vector3D(0, 0, 600), point, circle[(index + 1) % sideCount] }).ToArray();

        // Act
        var tones = new SolidSurface(corners, [], Tolerance).GetTones();

        // Assert
        var tipDifferences = Enumerable.Range(0, sideCount).Select(side => Math.Abs(tones[side * 3] - SurfaceLight.GetTone(GetNormal(corners, side * 3), GetNormal(corners, side * 3))));
        var baseDifferences = Enumerable.Range(0, sideCount - 1).Where(side => IsFacingViewer(side) == IsFacingViewer(side + 1)).Select(side => Math.Abs(tones[side * 3 + 2] - tones[side * 3 + 4]));

        using (Assert.Multiple())
        {
            await Assert.That(tipDifferences.Max()).IsLessThan(Tolerance);
            await Assert.That(baseDifferences.Max()).IsLessThan(Tolerance);
        }

        bool IsFacingViewer(int side)
        {
            return Vector3D.Dot(GetNormal(corners, side * 3), SurfaceLight.ViewerDirection) >= 0;
        }
    }

    private static SolidSurface CreateSurface(SolidGeometry3D solid)
    {
        return new SolidSurface(GetCorners(solid), GetEdges(solid), Tolerance);
    }

    private static Vector3D[] SeparateCorners(Vector3D[] corners)
    {
        var separateCorners = corners.Select(static (corner, index) => corner + new Vector3D(index % 3 - 1, index % 2, 0) * (Tolerance / 100)).ToArray();
        for (var index = 0; index < separateCorners.Length; index += 6)
        {
            (separateCorners[index], separateCorners[index + 1]) = (separateCorners[index + 1], separateCorners[index]);
        }

        return separateCorners;
    }

    // The circles of the cylinder contain triangles without a height
    private static bool IsOnSide(Vector3D[] corners, int index)
    {
        return GetNormal(corners, index) is { Length: > 0 } normal && Math.Abs(normal.Z) < Tolerance;
    }

    private static Vector3D GetNormal(Vector3D[] corners, int index)
    {
        var (first, second, third) = (corners[index / 3 * 3], corners[index / 3 * 3 + 1], corners[index / 3 * 3 + 2]);

        return (second - first).Cross(third - first);
    }

    private static Vector3D[] GetCorners(SolidGeometry3D solid)
    {
        return solid.TriangleIndices.Select(index => solid.Positions[index]).ToArray();
    }

    private static Vector3D[][] GetEdges(SolidGeometry3D solid)
    {
        return solid.Edges.Select(static edge => edge.ToArray()).ToArray();
    }
}
