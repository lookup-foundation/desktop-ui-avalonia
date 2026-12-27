using LookupFoundation.UI.Avalonia.Inspection;

namespace LookupFoundation.UI.Avalonia.Playground.SampleData;

/// <summary>
///     Represents a property of a product with a typed value.
/// </summary>
[PublicAPI]
public sealed record InspectedProperty
{
    /// <summary>
    ///     Gets or initializes the name of the property.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    ///     Gets or initializes the value of the property.
    /// </summary>
    public required FormattedValue Value { get; init; }
}
