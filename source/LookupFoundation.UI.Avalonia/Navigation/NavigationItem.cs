using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.Navigation;

/// <summary>
///     Represents an entry of a navigation menu: a page, or a category that groups pages.
/// </summary>
/// <remarks>
///     A category opens a page when <see cref="PageType" /> is set.
///     An entry sets the <see cref="Parent" /> of each entry of <see cref="Children" />.
/// </remarks>
[PublicAPI]
public sealed partial class NavigationItem : ObservableObject
{
    /// <summary>
    ///     Gets the text that the menu, the breadcrumbs, and the tooltip of the compact menu show.
    /// </summary>
    public required string Header { get; init; }

    /// <summary>
    ///     Gets the sentence that describes the page of the entry, for a tile or a tooltip.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    ///     Gets the icon that the menu shows before the header.
    /// </summary>
    /// <value>An icon element, or a value that the icon template of the menu renders. <see langword="null" /> shows an empty icon column.</value>
    public object? Icon { get; init; }

    /// <summary>
    ///     Gets the badge that the menu shows at the right edge of the entry, or in its top right corner while the menu is compact.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the entry has no badge.</value>
    /// <remarks>
    ///     <para>
    ///         The data context of the badge is the data context of the menu.
    ///         A badge marks only one entry.
    ///     </para>
    ///     <para>
    ///         A screen reader announces a visible badge as the status of the entry: the automation name of the badge, or its number if it has no name.
    ///     </para>
    /// </remarks>
    public InfoBadge? InfoBadge { get; init; }

    /// <summary>
    ///     Gets the type of the page the entry opens, resolved through the page factory.
    /// </summary>
    /// <value><see langword="null" /> for a category that only groups its children.</value>
    public Type? PageType { get; init; }

    /// <summary>
    ///     Gets the parameter the opened page receives.
    /// </summary>
    public object? Parameter { get; init; }

    /// <summary>
    ///     Gets the entries nested under this entry.
    /// </summary>
    /// <remarks>The entry becomes the <see cref="Parent" /> of each child.</remarks>
    public IReadOnlyList<NavigationItem> Children
    {
        get;
        init
        {
            foreach (var child in value)
            {
                child.Parent = this;
            }

            field = value;
        }
    } = [];

    /// <summary>
    ///     Gets the category that contains this entry.
    /// </summary>
    /// <value><see langword="null" /> for a top-level entry.</value>
    public NavigationItem? Parent { get; private set; }

    /// <summary>
    ///     Gets a value indicating whether the entry groups other entries.
    /// </summary>
    public bool HasChildren => Children.Count > 0;

    /// <summary>
    ///     Gets the number of categories that contain the entry.
    /// </summary>
    /// <value>0 for a top-level entry.</value>
    public int Depth => Parent is null ? 0 : Parent.Depth + 1;

    /// <summary>
    ///     Gets or sets a value indicating whether the expanded menu lists the children of the entry.
    /// </summary>
    [ObservableProperty]
    public partial bool IsExpanded { get; set; }

    /// <summary>
    ///     Returns the entry and every entry nested under it, depth first.
    /// </summary>
    /// <returns>The entry followed by its descendants.</returns>
    public IEnumerable<NavigationItem> EnumerateTree()
    {
        yield return this;

        foreach (var descendant in Children.SelectMany(child => child.EnumerateTree()))
        {
            yield return descendant;
        }
    }

    /// <inheritdoc />
    public override string ToString()
    {
        return Header;
    }
}
