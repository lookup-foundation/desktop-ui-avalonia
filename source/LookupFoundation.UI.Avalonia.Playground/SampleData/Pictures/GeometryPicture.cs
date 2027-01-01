using LookupFoundation.UI.Avalonia.Inspection;

namespace LookupFoundation.UI.Avalonia.Playground.SampleData;

/// <summary>
///     Represents a geometry with the text below its picture.
/// </summary>
/// <param name="Name">The text below the picture.</param>
/// <param name="Geometry">The geometry.</param>
[PublicAPI]
public sealed record GeometryPicture(string Name, Geometry3D Geometry)
{
    /// <summary>
    ///     Gets or initializes a value indicating whether the picture has the surface of the geometry.
    /// </summary>
    public bool IsSurfaceVisible { get; init; } = true;

    /// <summary>
    ///     Gets or initializes a value indicating whether the picture has the planes of a point.
    /// </summary>
    public bool ArePlanesVisible { get; init; } = true;
}
