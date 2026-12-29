using LookupFoundation.UI.Avalonia.Inspection;

namespace LookupFoundation.UI.Avalonia.Playground.SampleData;

/// <summary>
///     Represents layers of materials with the text below their picture.
/// </summary>
/// <param name="Name">The text below the picture.</param>
/// <param name="Layers">The layers from the first side to the last side.</param>
[PublicAPI]
public sealed record MaterialLayersPicture(string Name, IReadOnlyList<MaterialLayer> Layers);
