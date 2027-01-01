using Avalonia;
using LookupFoundation.UI.Avalonia.Inspection;

namespace LookupFoundation.UI.Avalonia.Tests.Inspection;

/// <summary>
///     Contains a geometry of each kind in millimeters.
/// </summary>
internal static class GeometrySamples
{
    /// <summary>
    ///     The height of <see cref="Cylinder" />.
    /// </summary>
    public const double CylinderHeight = 1200;

    /// <summary>
    ///     A box of 4 × 3 × 2 m.
    /// </summary>
    public static readonly BoxGeometry3D Box = new() { Minimum = new Vector3D(0, 0, 0), Maximum = new Vector3D(4000, 3000, 2000) };

    /// <summary>
    ///     A vertical rectangle of 1200 × 900 mm with two triangles.
    /// </summary>
    public static readonly MeshGeometry3D Rectangle = new([new Vector3D(0, 0, 0), new Vector3D(1200, 0, 0), new Vector3D(1200, 0, 900), new Vector3D(0, 0, 900)], [0, 1, 2, 0, 2, 3]);

    /// <summary>
    ///     A solid with the form of a step.
    /// </summary>
    public static readonly SolidGeometry3D Step = CreateStep();

    /// <summary>
    ///     A vertical cylinder with a radius of 300 mm. Its edges are the two circles.
    /// </summary>
    public static readonly SolidGeometry3D Cylinder = CreateCylinder(sideCount: 24);

    /// <summary>
    ///     A curve of three segments with a length of 2.6 m.
    /// </summary>
    public static readonly CurveGeometry3D Curve = new([[new Vector3D(0, 0, 0), new Vector3D(750, 250, 0), new Vector3D(1000, 1000, 0), new Vector3D(2000, 1000, 0)]]) { Diameter = 50 };

    /// <summary>
    ///     A closed contour of 900 × 600 mm.
    /// </summary>
    public static readonly CurveGeometry3D Loop = new([[new Vector3D(0, 0, 0), new Vector3D(900, 0, 0), new Vector3D(900, 600, 0), new Vector3D(0, 600, 0), new Vector3D(0, 0, 0)]]) { Diameter = 50 };

    /// <summary>
    ///     A point with axes of 270 mm.
    /// </summary>
    public static readonly PointGeometry3D Point = new() { AxisLength = 270 };

    /// <summary>
    ///     Creates a vertical cylinder with a radius of 300 mm. Its edges are the two circles.
    /// </summary>
    /// <param name="sideCount">The number of the flat sides that replace the curved surface.</param>
    /// <returns>The cylinder. The first positions are the ones of the lower circle.</returns>
    public static SolidGeometry3D CreateCylinder(int sideCount)
    {
        const double radius = 300;

        var circle = Enumerable.Range(0, sideCount).Select(index => Math.SinCos(index * Math.Tau / sideCount)).Select(static angle => new Vector3D(angle.Cos * radius, angle.Sin * radius, 0)).ToArray();
        Vector3D[] positions = [.. circle, .. circle.Select(static point => point + new Vector3D(0, 0, CylinderHeight))];
        var triangleIndices = Enumerable.Range(0, sideCount).SelectMany(index =>
        {
            var next = (index + 1) % sideCount;

            return new[] { index, next, next + sideCount, index, next + sideCount, index + sideCount, 0, next, index, sideCount, index + sideCount, next + sideCount };
        });

        return new SolidGeometry3D(positions, triangleIndices.ToArray(), [[.. positions[..sideCount], positions[0]], [.. positions[sideCount..], positions[sideCount]]]);
    }

    private static SolidGeometry3D CreateStep()
    {
        Vector3D[] positions =
        [
            new(0, 0, 0), new(4000, 0, 0), new(4000, 0, 1000), new(2000, 0, 1000), new(2000, 0, 2000), new(0, 0, 2000),
            new(0, 3000, 0), new(4000, 3000, 0), new(4000, 3000, 1000), new(2000, 3000, 1000), new(2000, 3000, 2000), new(0, 3000, 2000)
        ];

        int[] triangleIndices =
        [
            0, 1, 2, 0, 2, 3, 0, 3, 4, 0, 4, 5,
            6, 8, 7, 6, 9, 8, 6, 10, 9, 6, 11, 10,
            0, 6, 7, 0, 7, 1,
            1, 7, 8, 1, 8, 2,
            2, 8, 9, 2, 9, 3,
            3, 9, 10, 3, 10, 4,
            4, 10, 11, 4, 11, 5,
            5, 11, 6, 5, 6, 0
        ];

        int[][] edges =
        [
            [0, 1, 2, 3, 4, 5, 0],
            [6, 7, 8, 9, 10, 11, 6],
            [0, 6],
            [1, 7],
            [2, 8],
            [3, 9],
            [4, 10],
            [5, 11]
        ];

        return new SolidGeometry3D(positions, triangleIndices, Array.ConvertAll(edges, edge => Array.ConvertAll(edge, index => positions[index])));
    }
}
