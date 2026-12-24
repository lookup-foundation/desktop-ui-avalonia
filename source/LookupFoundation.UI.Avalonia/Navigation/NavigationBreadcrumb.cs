namespace LookupFoundation.UI.Avalonia.Navigation;

/// <summary>
///     Represents one entry of the navigation path: a category of the menu, or a page of the navigation stack.
/// </summary>
/// <param name="Header">The text the breadcrumb bar shows.</param>
/// <param name="StackIndex">The position of the page in the navigation stack, or <see langword="null" /> for a category.</param>
/// <param name="Item">The menu entry of a category, or <see langword="null" /> for a page.</param>
[PublicAPI]
public sealed record NavigationBreadcrumb(string Header, int? StackIndex = null, NavigationItem? Item = null)
{
    /// <summary>
    ///     Gets a value indicating whether a selection of the entry opens a page.
    /// </summary>
    public bool IsNavigable => StackIndex is not null || Item?.PageType is not null;

    /// <inheritdoc />
    public override string ToString()
    {
        return Header;
    }
}
