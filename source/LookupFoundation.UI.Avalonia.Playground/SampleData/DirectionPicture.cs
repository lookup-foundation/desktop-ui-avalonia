using Avalonia;

namespace LookupFoundation.UI.Avalonia.Playground.SampleData;

/// <summary>
///     Represents a direction with the text below its picture.
/// </summary>
/// <param name="Name">The text below the picture.</param>
/// <param name="Direction">The direction.</param>
[PublicAPI]
public sealed record DirectionPicture(string Name, Vector3D Direction);
