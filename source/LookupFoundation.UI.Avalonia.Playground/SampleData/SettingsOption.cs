namespace LookupFoundation.UI.Avalonia.Playground.SampleData;

/// <summary>
///     Represents a setting that an example shows as a settings card.
/// </summary>
[PublicAPI]
public sealed record SettingsOption
{
    /// <summary>
    ///     Gets or initializes the header of the card.
    /// </summary>
    public required string Header { get; init; }

    /// <summary>
    ///     Gets or initializes the description of the card.
    /// </summary>
    public required string Description { get; init; }
}
