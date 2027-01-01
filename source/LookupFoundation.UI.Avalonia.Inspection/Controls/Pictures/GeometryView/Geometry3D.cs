using Avalonia;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents a geometry of a <see cref="GeometryView" /> in the units of the application.
/// </summary>
/// <remarks>The Z axis points up.</remarks>
[PublicAPI]
public closed record Geometry3D;

/// <summary>
///     Represents a box whose edges are parallel to the axes.
/// </summary>
[PublicAPI]
public sealed record BoxGeometry3D : Geometry3D
{
    /// <summary>
    ///     Gets or initializes the corner with the smallest coordinates.
    /// </summary>
    public required Vector3D Minimum { get; init; }

    /// <summary>
    ///     Gets or initializes the corner with the largest coordinates.
    /// </summary>
    public required Vector3D Maximum { get; init; }
}

/// <summary>
///     Represents a surface of triangles, for example a mesh or a face of a solid.
/// </summary>
/// <param name="Positions">The corners of the triangles. Several triangles can use one corner.</param>
/// <param name="TriangleIndices">The indices of <paramref name="Positions" />, three for each triangle. The picture doesn't contain a triangle with an index outside the list.</param>
[PublicAPI]
public sealed record MeshGeometry3D(IReadOnlyList<Vector3D> Positions, IReadOnlyList<int> TriangleIndices) : Geometry3D
{
    /// <summary>
    ///     Gets or initializes the distance by which the surface moves along its normals.
    /// </summary>
    /// <value>Defaults to 0.</value>
    /// <remarks>Lines connect the border of the moved surface with the border of the mesh.</remarks>
    public double Extrusion { get; init; }
}

/// <summary>
///     Represents a solid with its edges.
/// </summary>
/// <param name="Positions">The corners of the triangles. Several triangles can use one corner.</param>
/// <param name="TriangleIndices">The indices of <paramref name="Positions" />, three for each triangle. The picture doesn't contain a triangle with an index outside the list.</param>
/// <param name="Edges">The points of each edge from its start to its end.</param>
/// <remarks>
///     The shade changes continuously between two triangles if the angle between their normals is 30 degrees or less.
///     An edge and a greater angle separate the shades.
/// </remarks>
[PublicAPI]
public sealed record SolidGeometry3D(IReadOnlyList<Vector3D> Positions, IReadOnlyList<int> TriangleIndices, IReadOnlyList<IReadOnlyList<Vector3D>> Edges) : Geometry3D
{
    /// <summary>
    ///     Gets or initializes the size of the picture in relation to the size of the solid.
    /// </summary>
    /// <value>Defaults to 1.</value>
    /// <remarks>The center of the solid doesn't move.</remarks>
    public double Scale { get; init; } = 1;
}

/// <summary>
///     Represents a curve or a chain of curves.
/// </summary>
/// <param name="Lines">The points of each curve from its start to its end.</param>
[PublicAPI]
public sealed record CurveGeometry3D(IReadOnlyList<IReadOnlyList<Vector3D>> Lines) : Geometry3D
{
    /// <summary>
    ///     Gets or initializes the diameter of the tube around the curves.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the tube has the same thickness in each scale.</value>
    public double? Diameter { get; init; }
}

/// <summary>
///     Represents a point with three planes and three axes through it.
/// </summary>
[PublicAPI]
public sealed record PointGeometry3D : Geometry3D
{
    /// <summary>
    ///     Gets or initializes the length of an axis from the point to the end of its arrow.
    /// </summary>
    /// <value>Defaults to 1.</value>
    public double AxisLength { get; init; } = 1;
}
