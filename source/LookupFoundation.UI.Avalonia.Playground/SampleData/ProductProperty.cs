namespace LookupFoundation.UI.Avalonia.Playground.SampleData;

/// <summary>
///     Represents a property of a product that an example lists with its value, such as the material.
/// </summary>
[PublicAPI]
public sealed record ProductProperty
{
    /// <summary>
    ///     Gets or initializes the name of the property.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    ///     Gets or initializes the value of the property.
    /// </summary>
    public required string Value { get; init; }
}
