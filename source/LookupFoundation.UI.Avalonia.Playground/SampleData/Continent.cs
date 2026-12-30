namespace LookupFoundation.UI.Avalonia.Playground.SampleData;

/// <summary>
///     Represents a continent with its cities, a section of a grouped list.
/// </summary>
[PublicAPI]
public sealed class Continent
{
    /// <summary>
    ///     Gets or initializes the name of the continent.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    ///     Gets or initializes the cities of the continent.
    /// </summary>
    public required IReadOnlyList<City> Cities { get; init; }
}
