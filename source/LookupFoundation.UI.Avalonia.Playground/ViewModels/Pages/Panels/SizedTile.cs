namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

/// <summary>
///     Represents a numbered tile of a panel example with its own size.
/// </summary>
public sealed record SizedTile
{
    /// <summary>
    ///     Gets the number in the tile.
    /// </summary>
    public required int Number { get; init; }

    /// <summary>
    ///     Gets the width of the tile in pixels.
    /// </summary>
    public required double Width { get; init; }

    /// <summary>
    ///     Gets the height of the tile in pixels.
    /// </summary>
    public required double Height { get; init; }
}
