namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

/// <summary>
///     Represents an open document of the bound tabs on the tab control page.
/// </summary>
public sealed record TabDocument
{
    /// <summary>
    ///     Gets the file name that the tab header shows.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    ///     Gets the text that the tab shows.
    /// </summary>
    public required string Text { get; init; }
}
