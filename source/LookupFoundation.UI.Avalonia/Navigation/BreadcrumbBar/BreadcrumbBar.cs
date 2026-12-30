using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Styling;
using Avalonia.Threading;

namespace LookupFoundation.UI.Avalonia.Navigation;

/// <summary>
///     Represents the path to the current page as a row of entries.
/// </summary>
/// <remarks>
///     <para>
///         A click on an entry raises <see cref="ItemClicked" />.
///         The bar shows each item of <see cref="ItemsControl.ItemsSource" /> through <see cref="ItemsControl.ItemTemplate" />, separated by chevrons.
///         The last item is the current page: it has no chevron and doesn't raise <see cref="ItemClicked" />.
///     </para>
///     <para>
///         When the entries don't fit, the leading entries move into a flyout that an ellipsis entry at the start of the row opens.
///         The last entry is always visible.
///         The ellipsis appears only when the hidden entries are wider than the ellipsis itself.
///     </para>
///     <para>
///         The Left and Right keys move the focus between the entries.
///         Enter and Space invoke the focused entry.
///         The Up and Down keys move the focus inside the flyout.
///     </para>
///     <para>
///         Bound to <see cref="INavigationService.Breadcrumbs" />, the bar shows each <see cref="NavigationBreadcrumb.Header" />.
///         An <see cref="ItemClicked" /> handler then passes <see cref="BreadcrumbBarItemClickedEventArgs.Item" /> to <see cref="INavigationService.GoToAsync" />.
///     </para>
/// </remarks>
[PublicAPI]
public class BreadcrumbBar : ItemsControl
{
    /// <summary>
    ///     The resource key of the control theme that styles the presenter of the overflow flyout.
    /// </summary>
    private const string EllipsisFlyoutPresenterThemeResourceKey = "BreadcrumbBarEllipsisFlyoutPresenterTheme";

    /// <summary>
    ///     The overflow flyout that the ellipsis entry opens, created when it first opens.
    /// </summary>
    private Flyout? _ellipsisFlyout;

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(BreadcrumbBar);

    /// <summary>
    ///     An event that is raised when the user invokes an entry that isn't the last one, in the bar or in the overflow flyout.
    /// </summary>
    public event EventHandler<BreadcrumbBarItemClickedEventArgs>? ItemClicked;

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NeedsContainer<BreadcrumbBarItem>(item, out recycleKey);
    }

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return new BreadcrumbBarItem();
    }

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);

        if (container is BreadcrumbBarItem breadcrumbItem)
        {
            breadcrumbItem.Owner = this;
        }
    }

    /// <inheritdoc />
    protected override void ClearContainerForItemOverride(Control container)
    {
        base.ClearContainerForItemOverride(container);

        if (container is BreadcrumbBarItem breadcrumbItem)
        {
            breadcrumbItem.Owner = null;
        }
    }

    /// <summary>
    ///     Responds to the invocation of an item of the bar or of the overflow flyout.
    /// </summary>
    /// <param name="item">The invoked item.</param>
    internal void OnItemInvoked(BreadcrumbBarItem item)
    {
        switch (item.Kind)
        {
            case BreadcrumbBarItemKind.Ellipsis:
                OpenEllipsisFlyout(item);
                break;

            case BreadcrumbBarItemKind.DropDown:
                _ellipsisFlyout?.Hide();
                RaiseItemClicked(item.DropDownIndex);
                break;

            case BreadcrumbBarItemKind.Inline:
                RaiseItemClicked(IndexFromContainer(item));
                break;
        }
    }

    private void RaiseItemClicked(int index)
    {
        if (index < 0 || index >= ItemsView.Count)
        {
            return;
        }

        ItemClicked?.Invoke(this, new BreadcrumbBarItemClickedEventArgs(index, ItemsView[index]));
    }

    private void OpenEllipsisFlyout(BreadcrumbBarItem ellipsisItem)
    {
        if (ItemsPanelRoot is not BreadcrumbBarPanel panel || panel.FirstVisibleIndex == 0)
        {
            return;
        }

        var dropDownItems = new List<BreadcrumbBarItem>();
        for (var index = 0; index < panel.FirstVisibleIndex; index++)
        {
            dropDownItems.Add(new BreadcrumbBarItem
            {
                Kind = BreadcrumbBarItemKind.DropDown,
                DropDownIndex = index,
                Owner = this,
                Content = ItemsView[index],
                ContentTemplate = ItemTemplate
            });
        }

        _ellipsisFlyout ??= CreateEllipsisFlyout();
        _ellipsisFlyout.Content = new ItemsControl
        {
            ItemsSource = dropDownItems
        };

        _ellipsisFlyout.ShowAt(ellipsisItem);
        Dispatcher.UIThread.Post(() => dropDownItems[0].Focus(NavigationMethod.Directional), DispatcherPriority.Loaded);
    }

    private Flyout CreateEllipsisFlyout()
    {
        var flyout = new Flyout
        {
            Placement = PlacementMode.Bottom
        };

        if (this.TryFindResource(EllipsisFlyoutPresenterThemeResourceKey, out var theme) && theme is ControlTheme presenterTheme)
        {
            flyout.FlyoutPresenterTheme = presenterTheme;
        }

        return flyout;
    }
}
