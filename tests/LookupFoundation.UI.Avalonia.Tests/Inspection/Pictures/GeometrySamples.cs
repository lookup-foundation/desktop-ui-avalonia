using Avalonia;
using LookupFoundation.UI.Avalonia.Inspection;

namespace LookupFoundation.UI.Avalonia.Tests.Inspection;

/// <summary>
///     Contains a geometry of each kind in millimeters.
/// </summary>
internal static class GeometrySamples
{
    /// <summary>
    ///     A box of 4 × 3 × 2 m.
    /// </summary>
    public static readonly BoxGeometry3D Box = new(new Vector3D(0, 0, 0), new Vector3D(4000, 3000, 2000));

    /// <summary>
    ///     A vertical rectangle of 1200 × 900 mm with two triangles.
    /// </summary>
    public static readonly MeshGeometry3D Rectangle = new([new(0, 0, 0), new(1200, 0, 0), new(1200, 0, 900), new(0, 0, 900)], [0, 1, 2, 0, 2, 3]);

    /// <summary>
    ///     A solid with the form of a step.
    /// </summary>
    public static readonly SolidGeometry3D Step = CreateStep();

    /// <summary>
    ///     A curve of three segments with a length of 2.6 m.
    /// </summary>
    public static readonly CurveGeometry3D Curve = new([[new(0, 0, 0), new(750, 250, 0), new(1000, 1000, 0), new(2000, 1000, 0)]]) { Diameter = 50 };

    /// <summary>
    ///     A closed contour of 900 × 600 mm.
    /// </summary>
    public static readonly CurveGeometry3D Loop = new([[new(0, 0, 0), new(900, 0, 0), new(900, 600, 0), new(0, 600, 0), new(0, 0, 0)]]) { Diameter = 50 };

    /// <summary>
    ///     A point with axes of 270 mm.
    /// </summary>
    public static readonly PointGeometry3D Point = new() { AxisLength = 270 };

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
