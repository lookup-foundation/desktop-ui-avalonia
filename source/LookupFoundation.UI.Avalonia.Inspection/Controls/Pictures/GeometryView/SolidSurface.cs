using System.Runtime.InteropServices;
using Avalonia;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents the triangles of a solid with their common sides.
/// </summary>
/// <remarks>A side has the index of its first corner. The direction to the viewer is constant, and the results are the same for each scale of the picture.</remarks>
internal sealed class SolidSurface
{
    /// <summary>
    ///     The cosine of the largest angle between the normals of two triangles of one curved face.
    /// </summary>
    /// <remarks>
    ///     The angle is 30 degrees, the default of VTK and of Blender:
    ///     https://github.com/Kitware/VTK/blob/6c9597517c40d960a20b7c70536b2850dd5b7db0/Filters/Core/vtkPolyDataNormals.h#L79-L85 and
    ///     https://github.com/blender/blender/blob/b1290f06c4a5a81eae9aed153e511a14ebe4ce34/source/blender/editors/object/object_edit.cc#L1811-L1816.
    ///     The normals of a cylinder with 12 sides have exactly this angle.
    ///     At the origin, the rounding of its coordinates to single precision changes the cosine by less than 2e-7.
    /// </remarks>
    private static readonly double SmoothCosine = Math.Cos(Math.PI / 6) - 1e-6;

    private readonly Vector3D[] _corners;
    private readonly Vector3D[] _normals;
    private readonly int[] _positions;
    private readonly int?[] _oppositeSides;

    /// <summary>
    ///     Creates a <see cref="SolidSurface" /> and finds the common sides of its triangles.
    /// </summary>
    /// <param name="corners">The corners of the triangles, three for each one.</param>
    /// <param name="edges">The points of the edges of the solid. An edge separates the triangles at its sides.</param>
    /// <param name="tolerance">The largest distance between two corners with one position.</param>
    public SolidSurface(Vector3D[] corners, Vector3D[][] edges, double tolerance)
    {
        _corners = corners;
        _normals = new Vector3D[corners.Length / 3];
        _positions = new int[corners.Length];
        _oppositeSides = new int?[corners.Length];

        // A closed surface has two triangles for each position and for every three sides
        var positions = new Dictionary<Vector3D, int>(corners.Length / 6);
        var sides = new Dictionary<(int Start, int End), CommonSide>(corners.Length / 2);

        for (var index = 0; index < corners.Length; index += 3)
        {
            var (first, second, third) = (corners[index], corners[index + 1], corners[index + 2]);
            var normal = (second - first).Cross(third - first);
            var longestSide = Math.Max(Vector3D.Distance(first, second), Math.Max(Vector3D.Distance(second, third), Vector3D.Distance(third, first)));

            // The normal of a triangle without a height is a rounding error
            if (normal.Length <= longestSide * tolerance)
            {
                continue;
            }

            _normals[index / 3] = normal;
            (_positions[index], _positions[index + 1], _positions[index + 2]) = (GetPosition(first), GetPosition(second), GetPosition(third));
            AddSide(index);
            AddSide(index + 1);
            AddSide(index + 2);
        }

        foreach (var (start, end) in edges.SelectMany(static edge => edge.Zip(edge.Skip(1))))
        {
            sides.Remove(GetKey(GetPosition(start), GetPosition(end)));
        }

        foreach (var side in sides.Values.Where(static side => side.TriangleCount == 2))
        {
            _oppositeSides[side.First] = side.Last;
            _oppositeSides[side.Last] = side.First;
        }

        // The corners of two faces with one position can have different rounding errors
        int GetPosition(Vector3D corner)
        {
            var cell = new Vector3D(Math.Round(corner.X / tolerance), Math.Round(corner.Y / tolerance), Math.Round(corner.Z / tolerance));
            ref var position = ref CollectionsMarshal.GetValueRefOrAddDefault(positions, cell, out var isKnown);

            if (!isKnown)
            {
                position = positions.Count;
            }

            return position;
        }

        void AddSide(int index)
        {
            ref var side = ref CollectionsMarshal.GetValueRefOrAddDefault(sides, GetKey(_positions[index], _positions[GetNext(index)]), out var isKnown);
            side = isKnown ? side with { Last = index, TriangleCount = side.TriangleCount + 1 } : new CommonSide(First: index, Last: index, TriangleCount: 1);
        }
    }

    /// <summary>
    ///     Finds the sides between a triangle that faces the viewer and a triangle that faces away.
    /// </summary>
    /// <returns>The two points of each side.</returns>
    /// <remarks>An edge of the solid and the border of an open surface aren't in the result.</remarks>
    public Vector3D[][] FindSilhouette()
    {
        var silhouette = new List<Vector3D[]>();

        for (var side = 0; side < _oppositeSides.Length; side++)
        {
            if (_oppositeSides[side] is { } oppositeSide && oppositeSide > side && IsFacingViewer(side) == IsFacingViewer(oppositeSide) == HaveSameDirection(side, oppositeSide))
            {
                silhouette.Add([_corners[side], _corners[GetNext(side)]]);
            }
        }

        return [.. silhouette];

        bool IsFacingViewer(int corner)
        {
            return Vector3D.Dot(_normals[corner / 3], SurfaceLight.ViewerDirection) > 0;
        }
    }

    /// <summary>
    ///     Gets the tone at each corner.
    /// </summary>
    /// <returns>The tones in the order of the corners.</returns>
    /// <remarks>Two triangles of one curved face have the same tones at their common side.</remarks>
    public double[] GetTones()
    {
        var tones = new double[_corners.Length];
        var isInFan = new bool[_corners.Length];
        var fan = new List<(int Corner, int Orientation)>();

        for (var corner = 0; corner < _corners.Length; corner++)
        {
            if (isInFan[corner])
            {
                continue;
            }

            fan.Clear();
            AddCorner(corner, orientation: 1);
            AddNeighbors(corner, corner);
            AddNeighbors(corner, GetPrevious(corner));

            var normal = default(Vector3D);
            foreach (var (fanCorner, orientation) in fan)
            {
                normal += GetWeightedNormal(fanCorner) * orientation;
            }

            foreach (var (fanCorner, orientation) in fan)
            {
                var triangleNormal = _normals[fanCorner / 3];

                // The tip of a cone has no common normal
                tones[fanCorner] = SurfaceLight.GetTone(IsSmooth(triangleNormal, normal * orientation) ? normal * orientation : triangleNormal, triangleNormal);
            }
        }

        return tones;

        void AddCorner(int corner, int orientation)
        {
            isInFan[corner] = true;
            fan.Add((corner, orientation));
        }

        // The triangles around a position are connected by the sides from this position
        void AddNeighbors(int corner, int side)
        {
            var orientation = 1;

            while (_oppositeSides[side] is { } oppositeSide && IsSmooth(_normals[side / 3], _normals[oppositeSide / 3] * (HaveSameDirection(side, oppositeSide) ? -1 : 1)))
            {
                var isStart = _positions[oppositeSide] == _positions[corner];
                var neighbor = isStart ? oppositeSide : GetNext(oppositeSide);
                if (isInFan[neighbor])
                {
                    return;
                }

                orientation = HaveSameDirection(side, oppositeSide) ? -orientation : orientation;
                AddCorner(neighbor, orientation);
                side = isStart ? GetPrevious(neighbor) : neighbor;
            }
        }
    }

    private static (int Start, int End) GetKey(int start, int end)
    {
        return (Math.Min(start, end), Math.Max(start, end));
    }

    private static int GetNext(int corner)
    {
        return corner % 3 == 2 ? corner - 2 : corner + 1;
    }

    private static int GetPrevious(int corner)
    {
        return corner % 3 == 0 ? corner + 2 : corner - 1;
    }

    private static bool IsSmooth(Vector3D normal, Vector3D otherNormal)
    {
        var product = Vector3D.Dot(normal, otherNormal);

        return product > 0 && product * product >= SmoothCosine * SmoothCosine * Vector3D.Dot(normal, normal) * Vector3D.Dot(otherNormal, otherNormal);
    }

    // Two triangles with the same order of corners have their common side in opposite directions
    private bool HaveSameDirection(int side, int oppositeSide)
    {
        return _positions[side] == _positions[oppositeSide];
    }

    /// <summary>
    ///     Gets the normal of a triangle with the weight of one of its corners.
    /// </summary>
    /// <param name="corner">The corner.</param>
    /// <returns>The normal, or a vector without a length for a triangle without a height.</returns>
    /// <remarks>
    ///     With these weights, the sum for a corner of a cylinder or a sphere has exactly the direction of the radius:
    ///     Nelson Max, "Weights for Computing Vertex Normals from Facet Normals", 1999, https://doi.org/10.1080/10867651.1999.10487501.
    ///     The area of the triangles as the weight turns the normals of a cylinder with 12 sides by 5 degrees.
    /// </remarks>
    private Vector3D GetWeightedNormal(int corner)
    {
        var normal = _normals[corner / 3];
        if (normal == default)
        {
            return normal;
        }

        return normal * (1 / (Vector3D.DistanceSquared(_corners[corner], _corners[GetNext(corner)]) * Vector3D.DistanceSquared(_corners[corner], _corners[GetPrevious(corner)])));
    }

    /// <summary>
    ///     Represents a side with the triangles that contain it.
    /// </summary>
    /// <param name="First">The index of the side in the first triangle.</param>
    /// <param name="Last">The index of the side in the last triangle.</param>
    /// <param name="TriangleCount">The number of the triangles.</param>
    private readonly record struct CommonSide(int First, int Last, int TriangleCount);
}
