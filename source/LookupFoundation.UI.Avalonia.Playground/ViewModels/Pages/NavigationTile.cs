using Humanizer;
using LookupFoundation.UI.Avalonia.Navigation;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages;

/// <summary>
///     Represents a tile of the home page or a category page that opens a menu entry.
/// </summary>
/// <param name="Item">The menu entry the tile opens.</param>
/// <param name="Subtitle">The line under the header, or an empty string for none.</param>
[PublicAPI]
public sealed record NavigationTile(NavigationItem Item, string Subtitle)
{
    /// <summary>
    ///     Gets the header of the tile, the header of the menu entry.
    /// </summary>
    public string Header => Item.Header;

    /// <summary>
    ///     Gets the sentence under the header, the description of the menu entry.
    /// </summary>
    public string? Description => Item.Description;

    /// <summary>
    ///     Gets the icon of the tile, the icon of the menu entry.
    /// </summary>
    /// <value><see langword="null" /> for an entry without its own icon.</value>
    public object? Icon => Item.Icon;

    /// <summary>
    ///     Creates the tile of a category, with the number of its pages as the subtitle.
    /// </summary>
    /// <param name="category">The menu entry of the category.</param>
    /// <returns>The tile that opens the page of the category.</returns>
    public static NavigationTile ForCategory(NavigationItem category)
    {
        ArgumentNullException.ThrowIfNull(category);

        var pageCount = category.Children.Count(child => child.PageType is not null);

        return new NavigationTile(category, "page".ToQuantity(pageCount));
    }

    /// <summary>
    ///     Creates the tile of a page, without a subtitle.
    /// </summary>
    /// <param name="page">The menu entry of the page.</param>
    /// <returns>The tile that opens the page.</returns>
    public static NavigationTile ForPage(NavigationItem page)
    {
        ArgumentNullException.ThrowIfNull(page);

        return new NavigationTile(page, string.Empty);
    }
}
