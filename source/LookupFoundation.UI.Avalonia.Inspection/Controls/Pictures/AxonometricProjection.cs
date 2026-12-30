using Avalonia;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Converts the points of the model to the positions in an axonometric drawing.
/// </summary>
/// <param name="Scale">The length of an axis of the model with the length 1.</param>
/// <param name="Origin">The position of the origin of the model.</param>
internal readonly record struct AxonometricProjection(double Scale, Point Origin)
{
    /// <summary>
    ///     Gets the projection with the scale of the model.
    /// </summary>
    public static AxonometricProjection Unit { get; } = new(1, default);

    /// <summary>
    ///     Converts a point.
    /// </summary>
    /// <param name="point">The point of the model.</param>
    /// <returns>The position with its depth. A nearer position has a greater depth.</returns>
    /// <remarks>The three axes of the model have equal lengths in the drawing. The depth has the same scale as a vector that is perpendicular to the direction to the viewer.</remarks>
    public Vector3D Project(Vector3D point)
    {
        var horizontal = (point.X + point.Y) * Math.Cos(Math.PI / 6);
        var vertical = (point.X - point.Y) * Math.Sin(Math.PI / 6) - point.Z;
        var depth = (point.X - point.Y + point.Z) * Math.Sqrt(0.5);

        return new Vector3D(Origin.X + horizontal * Scale, Origin.Y + vertical * Scale, depth * Scale);
    }

    /// <summary>
    ///     Converts the points of a line.
    /// </summary>
    /// <param name="line">The points of the model.</param>
    /// <returns>The positions with their depths.</returns>
    public Vector3D[] ProjectLine(Vector3D[] line)
    {
        return Array.ConvertAll(line, Project);
    }
}
