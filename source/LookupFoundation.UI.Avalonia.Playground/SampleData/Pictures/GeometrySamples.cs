using Avalonia;
using LookupFoundation.UI.Avalonia.Inspection;

namespace LookupFoundation.UI.Avalonia.Playground.SampleData;

/// <summary>
///     Contains a geometry of each kind in millimeters.
/// </summary>
internal static class GeometrySamples
{
    /// <summary>
    ///     Gets a vertical face of 1200 × 900 mm.
    /// </summary>
    public static MeshGeometry3D Face { get; } = new(
        [new Vector3D(0, 0, 0), new Vector3D(1200, 0, 0), new Vector3D(1200, 0, 900), new Vector3D(0, 0, 900)],
        [0, 1, 2, 0, 2, 3]);

    /// <summary>
    ///     Gets a terrain of 1350 × 1350 mm with 162 triangles.
    /// </summary>
    public static MeshGeometry3D Terrain { get; } = CreateTerrain();

    /// <summary>
    ///     Gets a pyramid with a height of 2.5 m.
    /// </summary>
    public static MeshGeometry3D Pyramid { get; } = new(
        [new Vector3D(0, 0, 0), new Vector3D(3000, 0, 0), new Vector3D(3000, 3000, 0), new Vector3D(0, 3000, 0), new Vector3D(1500, 1500, 2500)],
        [0, 1, 4, 1, 2, 4, 2, 3, 4, 3, 0, 4, 0, 2, 1, 0, 3, 2]);

    /// <summary>
    ///     Gets an I-beam with the profile HE 100 M of <see href="https://www.stad.fr/en/sections-products-ranges-he">EN 10365</see> and a length of 150 mm.
    /// </summary>
    public static SolidGeometry3D Beam { get; } = CreateBeam();

    /// <summary>
    ///     Gets a vertical cylinder with a radius of 300 mm and a height of 1200 mm.
    /// </summary>
    public static SolidGeometry3D Cylinder { get; } = CreateCylinder();

    /// <summary>
    ///     Gets a curve of three segments with a length of 2.6 m.
    /// </summary>
    public static CurveGeometry3D Curve { get; } = new([[new Vector3D(0, 0, 0), new Vector3D(750, 250, 0), new Vector3D(1000, 1000, 0), new Vector3D(2000, 1000, 0)]]) { Diameter = 50 };

    /// <summary>
    ///     Gets a closed curve of 900 × 600 mm.
    /// </summary>
    public static CurveGeometry3D ClosedCurve { get; } = new([[new Vector3D(0, 0, 0), new Vector3D(900, 0, 0), new Vector3D(900, 600, 0), new Vector3D(0, 600, 0), new Vector3D(0, 0, 0)]]) { Diameter = 50 };

    /// <summary>
    ///     Creates a box of 4 × 3 m.
    /// </summary>
    /// <param name="height">The height in millimeters.</param>
    /// <returns>The box.</returns>
    public static BoxGeometry3D CreateBox(double height)
    {
        return new BoxGeometry3D { Minimum = new Vector3D(0, 0, 0), Maximum = new Vector3D(4000, 3000, height) };
    }

    private static MeshGeometry3D CreateTerrain()
    {
        const int pointsPerSide = 10;
        const double spacing = 150;
        const double hillHeight = 157.5;

        var positions = Enumerable.Range(start: 0, pointsPerSide * pointsPerSide)
            .Select(static index => (Column: index % pointsPerSide, Row: index / pointsPerSide))
            .Select(static point => new Vector3D(point.Column * spacing, point.Row * spacing, hillHeight * Math.Sin(point.Column * 0.75) * Math.Cos(point.Row * 0.6)));

        var triangleIndices = Enumerable.Range(start: 0, pointsPerSide * (pointsPerSide - 1))
            .Where(static index => index % pointsPerSide < pointsPerSide - 1)
            .SelectMany(static index => new[] { index, index + 1, index + pointsPerSide + 1, index, index + pointsPerSide + 1, index + pointsPerSide });

        return new MeshGeometry3D(positions.ToArray(), triangleIndices.ToArray());
    }

    private static SolidGeometry3D CreateBeam()
    {
        const double height = 120;
        const double halfWidth = 53;
        const double halfWebThickness = 6;
        const double flangeThickness = 20;
        const double filletRadius = 12;
        const double length = 150;
        const int filletSegments = 6;

        // The profile is counterclockwise from its lower right corner, and a half turn assigns the point i to the point i + 18
        var fillet = Enumerable.Range(start: 0, filletSegments + 1)
            .Select(static segment => Math.SinCos(segment * Math.PI / 2 / filletSegments))
            .Select(static angle => (X: halfWebThickness + filletRadius * (1 - angle.Sin), Z: flangeThickness + filletRadius * (1 - angle.Cos)));

        (double X, double Z)[] quarter = [(halfWidth, 0), (halfWidth, flangeThickness), .. fillet];
        (double X, double Z)[] half = [.. quarter, .. quarter.Reverse().Select(static point => (point.X, height - point.Z))];
        (double X, double Z)[] profile = [.. half, .. half.Select(static point => (-point.X, height - point.Z))];

        var last = profile.Length - 1;
        int[] flange = [0, 1, 2, 0, 2, last - 2, 0, last - 2, last - 1, 0, last - 1, last];
        var web = Enumerable.Range(start: 2, half.Length - 5).SelectMany(index => new[] { index, index + 1, last - index - 1, index, last - index - 1, last - index });
        int[] front = [.. flange, .. flange.Select(index => (index + half.Length) % profile.Length), .. web];

        int[] quarterCorners = [0, 1, 2, quarter.Length - 1];
        int[] halfCorners = [.. quarterCorners, .. quarterCorners.Select(index => half.Length - 1 - index)];

        return Extrude(
            Array.ConvertAll(profile, static point => new Vector3D(point.X, 0, point.Z)),
            front,
            new Vector3D(0, length, 0),
            [.. halfCorners, .. halfCorners.Select(index => index + half.Length)]);
    }

    private static SolidGeometry3D CreateCylinder()
    {
        const int pointCount = 48;
        const double radius = 300;
        const double height = 1200;

        var circle = Enumerable.Range(start: 0, pointCount).Select(static index => Math.SinCos(-index * Math.Tau / pointCount)).Select(static angle => new Vector3D(radius * angle.Cos, radius * angle.Sin, 0));

        return Extrude(circle.ToArray(), Enumerable.Range(start: 1, pointCount - 2).SelectMany(static index => new[] { 0, index, index + 1 }).ToArray(), new Vector3D(0, 0, height), []);
    }

    /// <summary>
    ///     Creates a solid between a profile and its copy.
    /// </summary>
    /// <param name="profile">The points of the profile, counterclockwise from the outside.</param>
    /// <param name="triangleIndices">The triangles of the profile.</param>
    /// <param name="direction">The distance to the copy.</param>
    /// <param name="corners">The indices of the points with an edge to the copy.</param>
    /// <returns>The solid.</returns>
    private static SolidGeometry3D Extrude(Vector3D[] profile, int[] triangleIndices, Vector3D direction, int[] corners)
    {
        var count = profile.Length;
        var copy = Array.ConvertAll(profile, point => point + direction);
        var sides = Enumerable.Range(start: 0, count).Select(index => (Start: index, End: (index + 1) % count)).SelectMany(side => new[] { side.Start, side.Start + count, side.End + count, side.Start, side.End + count, side.End });

        return new SolidGeometry3D(
            [.. profile, .. copy],
            [.. triangleIndices, .. triangleIndices.Reverse().Select(index => index + count), .. sides],
            [[.. profile, profile[0]], [.. copy, copy[0]], .. corners.Select(index => new[] { profile[index], copy[index] })]);
    }
}
