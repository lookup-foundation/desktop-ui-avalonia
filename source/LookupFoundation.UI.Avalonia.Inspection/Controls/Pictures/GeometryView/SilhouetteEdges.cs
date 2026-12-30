using System.Runtime.InteropServices;
using Avalonia;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Finds the lines where a curved surface turns away from the viewer.
/// </summary>
internal static class SilhouetteEdges
{
    /// <summary>
    ///     Finds the sides between a triangle that faces the viewer and a triangle that faces away.
    /// </summary>
    /// <param name="corners">The corners of the triangles, three for each one.</param>
    /// <param name="edges">The points of the edges that the picture already contains.</param>
    /// <param name="tolerance">The largest distance between two corners with one position.</param>
    /// <returns>The two points of each side.</returns>
    /// <remarks>
    ///     The direction to the viewer is constant, and the sides are the same for each scale of the picture.
    ///     A side of one triangle is the border of an open surface and isn't in the result.
    /// </remarks>
    public static Vector3D[][] Find(Vector3D[] corners, Vector3D[][] edges, double tolerance)
    {
        // A closed surface has two triangles for each position and for every three sides
        var positions = new List<Vector3D>(corners.Length / 6);
        var indices = new Dictionary<Vector3D, int>(corners.Length / 6);
        var sides = new Dictionary<(int Start, int End), TriangleSide>(corners.Length / 2);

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

            var isFacingViewer = Vector3D.Dot(normal, SurfaceLight.ViewerDirection) > 0;
            var (firstIndex, secondIndex, thirdIndex) = (GetIndex(first), GetIndex(second), GetIndex(third));
            AddSide(firstIndex, secondIndex, isFacingViewer);
            AddSide(secondIndex, thirdIndex, isFacingViewer);
            AddSide(thirdIndex, firstIndex, isFacingViewer);
        }

        foreach (var (start, end) in edges.SelectMany(static edge => edge.Zip(edge.Skip(1))))
        {
            sides.Remove(GetKey(GetIndex(start), GetIndex(end)));
        }

        return [.. sides.Where(static side => side.Value is { TriangleCount: 2, IsSilhouette: true }).Select(side => new[] { positions[side.Key.Start], positions[side.Key.End] })];

        // The corners of two faces with one position can have different rounding errors
        int GetIndex(Vector3D position)
        {
            var cell = new Vector3D(Math.Round(position.X / tolerance), Math.Round(position.Y / tolerance), Math.Round(position.Z / tolerance));
            ref var index = ref CollectionsMarshal.GetValueRefOrAddDefault(indices, cell, out var isKnown);

            if (!isKnown)
            {
                index = positions.Count;
                positions.Add(position);
            }

            return index;
        }

        void AddSide(int start, int end, bool isFacingViewer)
        {
            var isForward = start < end;
            ref var side = ref CollectionsMarshal.GetValueRefOrAddDefault(sides, GetKey(start, end), out var isKnown);

            // Two triangles with the same order of corners have their common side in opposite directions
            side = isKnown
                ? side with { TriangleCount = side.TriangleCount + 1, IsSilhouette = side.IsFacingViewer == isFacingViewer == (side.IsForward == isForward) }
                : new TriangleSide(TriangleCount: 1, isForward, isFacingViewer, IsSilhouette: false);
        }
    }

    private static (int Start, int End) GetKey(int start, int end)
    {
        return (Math.Min(start, end), Math.Max(start, end));
    }

    /// <summary>
    ///     Represents a side of one or more triangles.
    /// </summary>
    /// <param name="TriangleCount">The number of the triangles.</param>
    /// <param name="IsForward"><see langword="true" /> if the first triangle has the side from the smaller index to the greater one; otherwise, <see langword="false" />.</param>
    /// <param name="IsFacingViewer"><see langword="true" /> if the first triangle faces the viewer; otherwise, <see langword="false" />.</param>
    /// <param name="IsSilhouette"><see langword="true" /> if only one of the last two triangles faces the viewer; otherwise, <see langword="false" />.</param>
    private readonly record struct TriangleSide(int TriangleCount, bool IsForward, bool IsFacingViewer, bool IsSilhouette);
}
