using Avalonia;
using LookupFoundation.UI.Avalonia.Inspection;

namespace LookupFoundation.UI.Avalonia.Tests.Inspection;

public sealed class SilhouetteEdgesTests
{
    private const double Tolerance = 1e-6;

    [Test]
    public async Task Find_Cylinder_ReturnsItsTwoLongSides()
    {
        // Act
        var silhouette = Find(GeometrySamples.Cylinder);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(silhouette).Count().IsEqualTo(2);
            await Assert.That(silhouette).All(static side => Math.Abs(side[0].Z - side[1].Z) == GeometrySamples.CylinderHeight);
            // The viewer looks along the diagonal of X and Y, and the two sides are at the right and at the left of this diagonal
            await Assert.That(silhouette.Select(static side => Math.Sign(side[0].X + side[0].Y))).IsEquivalentTo([-1, 1]);
        }
    }

    [Test]
    public async Task Find_SeparateCornersInMixedOrder_ReturnsSameSides()
    {
        // Arrange
        var corners = GetCorners(GeometrySamples.Cylinder);
        var separateCorners = corners.Select(static (corner, index) => corner + new Vector3D(index % 3 - 1, index % 2, 0) * (Tolerance / 100)).ToArray();
        for (var index = 0; index < separateCorners.Length; index += 6)
        {
            (separateCorners[index], separateCorners[index + 1]) = (separateCorners[index + 1], separateCorners[index]);
        }

        // Act
        var silhouette = SilhouetteEdges.Find(separateCorners, GetEdges(GeometrySamples.Cylinder), Tolerance);

        // Assert
        await Assert.That(silhouette).Count().IsEqualTo(2);
    }

    [Test]
    public async Task Find_TrianglesWithoutHeight_ReturnsSameSides()
    {
        // Arrange
        var corners = GetCorners(GeometrySamples.Cylinder);
        var lines = corners.Chunk(3).SelectMany(static triangle => new[] { triangle[0], triangle[1], triangle[0], triangle[1], triangle[2], triangle[1], triangle[2], triangle[0], triangle[2] });

        // Act
        var silhouette = SilhouetteEdges.Find([.. corners, .. lines], GetEdges(GeometrySamples.Cylinder), Tolerance);

        // Assert
        await Assert.That(silhouette).Count().IsEqualTo(2);
    }

    [Test]
    public async Task Find_SideOnEdge_ReturnsNothing()
    {
        // Act
        var silhouette = Find(GeometrySamples.Step);
        var silhouetteWithoutEdges = SilhouetteEdges.Find(GetCorners(GeometrySamples.Step), [], Tolerance);

        // Assert
        await Assert.That(silhouette).IsEmpty();
        await Assert.That(silhouetteWithoutEdges).IsNotEmpty();
    }

    [Test]
    public async Task Find_BorderOfOpenSurface_ReturnsNothing()
    {
        // Arrange
        var corners = GeometrySamples.Rectangle.TriangleIndices.Select(static index => GeometrySamples.Rectangle.Positions[index]).ToArray();

        // Act
        var silhouette = SilhouetteEdges.Find(corners, [], Tolerance);

        // Assert
        await Assert.That(silhouette).IsEmpty();
    }

    private static Vector3D[][] Find(SolidGeometry3D solid)
    {
        return SilhouetteEdges.Find(GetCorners(solid), GetEdges(solid), Tolerance);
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
