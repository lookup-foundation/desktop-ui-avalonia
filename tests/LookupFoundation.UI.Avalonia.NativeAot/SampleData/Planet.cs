namespace LookupFoundation.UI.Avalonia.NativeAot.SampleData;

/// <summary>
///     Represents a planet that the data grid of the window lists.
/// </summary>
/// <param name="Name">The name of the planet.</param>
/// <param name="MoonCount">The number of known moons of the planet.</param>
/// <param name="HasRings">A value indicating whether the planet has a ring system.</param>
public sealed record Planet(string Name, int MoonCount, bool HasRings);
