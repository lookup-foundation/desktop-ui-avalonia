using Avalonia;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents a closed contour of an <see cref="OutlineView" />.
/// </summary>
/// <param name="Segments">The points of each segment from its start to its end. The end of a segment is the start of the next one, and the last segment ends at the start of the first one.</param>
/// <remarks>A line is a segment with two points, and an arc is one segment with many points.</remarks>
[PublicAPI]
public sealed record OutlineLoop(IReadOnlyList<IReadOnlyList<Vector3D>> Segments);
