namespace LookupFoundation.UI.Avalonia.NativeAot.SampleData;

/// <summary>
///     Represents a row of the tree data grid of the window: a group of planets or one planet.
/// </summary>
/// <param name="Name">The name of the group or the planet.</param>
/// <param name="Planets">The planets of the group. A planet has an empty list.</param>
public sealed record PlanetGroup(string Name, IReadOnlyList<PlanetGroup> Planets);
