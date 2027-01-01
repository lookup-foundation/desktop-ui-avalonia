using LookupFoundation.UI.Avalonia.Inspection;

namespace LookupFoundation.UI.Avalonia.Playground.SampleData;

/// <summary>
///     Represents loops with the text below their picture.
/// </summary>
/// <param name="Name">The text below the picture.</param>
/// <param name="Loops">The loops.</param>
[PublicAPI]
public sealed record OutlinePicture(string Name, IReadOnlyList<OutlineLoop> Loops);
