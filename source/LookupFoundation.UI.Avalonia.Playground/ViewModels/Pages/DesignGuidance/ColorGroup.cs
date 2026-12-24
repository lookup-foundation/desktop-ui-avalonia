namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.DesignGuidance;

/// <summary>
///     Represents a group of color, brush, or shadow resources on the colors page that share one purpose.
/// </summary>
public sealed record ColorGroup
{
    /// <summary>
    ///     Gets the name of the group.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    ///     Gets the sentences that say what the resources of the group color.
    /// </summary>
    public required string Description { get; init; }

    /// <summary>
    ///     Gets the resources of the group.
    /// </summary>
    public required IReadOnlyList<ColorResource> Colors { get; init; }
}
