namespace LookupFoundation.UI.Avalonia.Navigation;

/// <summary>
///     Provides data for the <see cref="BreadcrumbBar.ItemClicked" /> event.
/// </summary>
/// <param name="index">The position of the clicked item in the items of the breadcrumb bar.</param>
/// <param name="item">The clicked item.</param>
[PublicAPI]
public sealed class BreadcrumbBarItemClickedEventArgs(int index, object? item) : EventArgs
{
    /// <summary>
    ///     Gets the position of the clicked item in the items of the breadcrumb bar.
    /// </summary>
    /// <value>The same position for an item shown in the bar and an item shown in the overflow flyout.</value>
    public int Index { get; } = index;

    /// <summary>
    ///     Gets the clicked item.
    /// </summary>
    public object? Item { get; } = item;
}
