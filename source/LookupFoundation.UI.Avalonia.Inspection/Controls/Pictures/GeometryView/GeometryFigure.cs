using Avalonia;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Determines a part of a geometry that has a separate color.
/// </summary>
internal enum GeometryPart
{
    /// <summary>
    ///     The faces of a box or a solid, a mesh, or the tube around a curve.
    /// </summary>
    Surface,

    /// <summary>
    ///     The edges of a box or a solid.
    /// </summary>
    Edges,

    /// <summary>
    ///     The triangles of a mesh.
    /// </summary>
    Mesh,

    /// <summary>
    ///     The arrow of the normal in the center of a mesh.
    /// </summary>
    Normal,

    /// <summary>
    ///     The arrows of the axes at two corners of a box.
    /// </summary>
    Axes,

    /// <summary>
    ///     The lines of a curve or of a chain of curves.
    /// </summary>
    Curve,

    /// <summary>
    ///     The arrows along a curve.
    /// </summary>
    Direction,

    /// <summary>
    ///     The X axis through a point and its plane.
    /// </summary>
    XAxis,

    /// <summary>
    ///     The Y axis through a point and its plane.
    /// </summary>
    YAxis,

    /// <summary>
    ///     The Z axis through a point and its plane.
    /// </summary>
    ZAxis
}

/// <summary>
///     Represents figures of one part of a <see cref="Geometry3D" />.
/// </summary>
/// <param name="Part">The part that determines the color.</param>
internal closed record GeometryFigure(GeometryPart Part);

/// <summary>
///     Represents a surface with the opacity of the geometry.
/// </summary>
/// <param name="Part">The part that determines the color.</param>
/// <param name="Corners">The corners of the triangles, three for each one.</param>
/// <param name="Tones">The part of the color at each corner from 0 to 1. The lightest corner has exactly the color of the surface.</param>
/// <param name="IsPlane"><see langword="true" /> for a plane through a point; otherwise, <see langword="false" />.</param>
internal sealed record SurfaceFigure(GeometryPart Part, Vector3D[] Corners, double[] Tones, bool IsPlane = false) : GeometryFigure(Part);

/// <summary>
///     Represents a tube around lines with the opacity of the geometry.
/// </summary>
/// <param name="Lines">The points of each line. Connected curves are one line, and the last point of a closed line is its first point.</param>
/// <param name="Diameter">The diameter in the units of the geometry, or <see langword="null" /> for a tube with a constant thickness in the picture.</param>
internal sealed record TubeFigure(IReadOnlyList<Vector3D[]> Lines, double? Diameter) : GeometryFigure(GeometryPart.Surface);

/// <summary>
///     Represents the edges of a surface.
/// </summary>
/// <param name="Part">The part that determines the color.</param>
/// <param name="Lines">The points of each edge.</param>
internal sealed record EdgesFigure(GeometryPart Part, IReadOnlyList<Vector3D[]> Lines) : GeometryFigure(Part);

/// <summary>
///     Represents the lines where a curved surface turns away from the viewer.
/// </summary>
/// <param name="Lines">The points of each line.</param>
/// <remarks>The picture contains only the visible parts, because the edges already show the hidden form.</remarks>
internal sealed record SilhouetteFigure(IReadOnlyList<Vector3D[]> Lines) : GeometryFigure(GeometryPart.Edges);

/// <summary>
///     Represents the edges of the triangles of a surface.
/// </summary>
/// <param name="Corners">The corners of the triangles, three for each one.</param>
internal sealed record TrianglesFigure(Vector3D[] Corners) : GeometryFigure(GeometryPart.Mesh);

/// <summary>
///     Represents lines that no surface covers.
/// </summary>
/// <param name="Lines">The points of each line.</param>
internal sealed record CurvesFigure(IReadOnlyList<Vector3D[]> Lines) : GeometryFigure(GeometryPart.Curve);

/// <summary>
///     Represents the direction of lines.
/// </summary>
/// <param name="Lines">The points of each line from its start to its end.</param>
internal sealed record DirectionsFigure(IReadOnlyList<Vector3D[]> Lines) : GeometryFigure(GeometryPart.Direction);

/// <summary>
///     Represents a normal of a surface.
/// </summary>
internal sealed record NormalFigure() : GeometryFigure(GeometryPart.Normal)
{
    /// <summary>
    ///     Gets or initializes the start of the normal.
    /// </summary>
    public required Vector3D Origin { get; init; }

    /// <summary>
    ///     Gets or initializes the unit vector of the normal.
    /// </summary>
    public required Vector3D Direction { get; init; }
}

/// <summary>
///     Represents the directions of the three axes at a corner of a box.
/// </summary>
/// <param name="Corner">The corner.</param>
/// <param name="Sign">1 for the directions of the axes, or -1 for the opposite ones.</param>
internal sealed record CornerAxesFigure(Vector3D Corner, int Sign) : GeometryFigure(GeometryPart.Axes);

/// <summary>
///     Represents an axis through a point.
/// </summary>
/// <param name="Part">The part that determines the color.</param>
/// <param name="End">The end of the axis, whose other end is on the opposite side of the point.</param>
internal sealed record AxisFigure(GeometryPart Part, Vector3D End) : GeometryFigure(Part);
