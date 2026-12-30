using Avalonia;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents the positions of the parts of a <see cref="PointView" />.
/// </summary>
internal sealed record PointLayout
{
    /// <summary>
    ///     Gets the projection for which an axis has the length 1.
    /// </summary>
    public required AxonometricProjection Axes { get; init; }

    /// <summary>
    ///     Gets the position of the point.
    /// </summary>
    public required Point Position { get; init; }

    /// <summary>
    ///     Gets the position of the point on the horizontal plane of the origin.
    /// </summary>
    public required Point Foot { get; init; }

    /// <summary>
    ///     Gets the position of the first coordinate on its axis.
    /// </summary>
    public required Point FirstCoordinate { get; init; }

    /// <summary>
    ///     Gets the position of the second coordinate on its axis.
    /// </summary>
    public required Point SecondCoordinate { get; init; }

    /// <summary>
    ///     Gets the names of the axes, each with the value of its coordinate after it.
    /// </summary>
    public required IReadOnlyList<PictureLabel> Labels { get; init; }
}
