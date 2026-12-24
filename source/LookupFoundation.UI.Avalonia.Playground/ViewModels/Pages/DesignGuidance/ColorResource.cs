namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.DesignGuidance;

/// <summary>
///     Represents a color, a brush, or a shadow resource that the colors page lists.
/// </summary>
public sealed record ColorResource
{
    /// <summary>
    ///     Gets the key of the resource.
    /// </summary>
    public required string Key { get; init; }

    /// <summary>
    ///     Gets a value indicating whether the resource colors text.
    /// </summary>
    /// <remarks>The page draws a text color as a text example.</remarks>
    public bool IsText { get; init; }

    /// <summary>
    ///     Gets the key of the fill under the text example.
    /// </summary>
    /// <value><see langword="null" /> for a text color that the page draws on the background of the swatch.</value>
    public string? FillKey { get; init; }
}
