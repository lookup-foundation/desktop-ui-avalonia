namespace LookupFoundation.UI.Avalonia.Navigation;

/// <summary>
///     Determines the role of a <see cref="BreadcrumbBarItem" /> in its breadcrumb bar.
/// </summary>
internal enum BreadcrumbBarItemKind
{
    /// <summary>
    ///     An entry of the path followed by a chevron.
    /// </summary>
    Inline,

    /// <summary>
    ///     The last entry of the path, without a chevron and without a response to clicks.
    /// </summary>
    Last,

    /// <summary>
    ///     The ellipsis that opens the flyout of the entries that don't fit.
    /// </summary>
    Ellipsis,

    /// <summary>
    ///     An entry of the overflow flyout.
    /// </summary>
    DropDown
}
