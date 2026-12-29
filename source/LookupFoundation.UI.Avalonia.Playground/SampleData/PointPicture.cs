using Avalonia;

namespace LookupFoundation.UI.Avalonia.Playground.SampleData;

/// <summary>
///     Represents a point with the text below its picture.
/// </summary>
/// <param name="Name">The text below the picture.</param>
/// <param name="Point">The coordinates of the point in millimeters.</param>
[PublicAPI]
public sealed record PointPicture(string Name, Vector3D Point);
