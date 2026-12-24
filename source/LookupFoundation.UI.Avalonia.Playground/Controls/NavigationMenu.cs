using System.Collections.ObjectModel;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Navigation;

namespace LookupFoundation.UI.Avalonia.Playground.Controls;

/// <summary>
///     Represents the menu of a navigation pane: top-level entries, and the entries of expanded categories.
/// </summary>
/// <remarks>
///     <para>
///         The menu belongs in the drawer of a <see cref="DrawerPage" />.
///         While the drawer shows its compact rail, the menu lists only the top-level entries.
///         It highlights the category of a selected nested entry.
///     </para>
///     <para>
///         A click, Enter, or Space on a category expands or collapses it and opens the drawer first when the rail is compact.
///         A selection of an entry with a page sets <see cref="SelectedItem" /> and closes a drawer that overlays the content.
///         A category with a page does both on one click.
///     </para>
///     <para>
///         The drawer opens when its layout changes to a side-by-side mode and closes when it changes to an overlay mode.
///     </para>
/// </remarks>
[TemplatePart(ItemsListPartName, typeof(ListBox))]
[PseudoClasses(CompactPseudoClass)]
[PublicAPI]
public partial class NavigationMenu : TemplatedControl
{
    /// <summary>
    ///     The name of the template part that lists the visible entries.
    /// </summary>
    private const string ItemsListPartName = "PART_ItemsList";

    /// <summary>
    ///     The pseudo-class of the menu while the drawer shows its compact rail.
    /// </summary>
    private const string CompactPseudoClass = ":compact";

    /// <summary>
    ///     The entries that the menu lists in its current state, exposed read-only through <see cref="VisibleItems" />.
    /// </summary>
    private readonly ObservableCollection<NavigationItem> _visibleItems = [];

    /// <summary>
    ///     The drawer page that hosts the menu, found when the menu attaches to the visual tree.
    /// </summary>
    private DrawerPage? _drawer;

    /// <summary>
    ///     A value indicating whether the menu is updating the selection of its list.
    /// </summary>
    /// <remarks>A selection change of the list during the update is not a choice of the user.</remarks>
    private bool _isSynchronizing;

    /// <summary>
    ///     The list box of the template that shows the visible entries.
    /// </summary>
    private ListBox? _itemsList;

    /// <summary>
    ///     The top-level entries whose trees the menu observes for changes of expansion.
    /// </summary>
    private IReadOnlyList<NavigationItem> _subscribedItems = [];

    /// <summary>
    ///     Initializes a new instance of the <see cref="NavigationMenu" /> class.
    /// </summary>
    public NavigationMenu()
    {
        VisibleItems = new ReadOnlyObservableCollection<NavigationItem>(_visibleItems);
    }

    /// <summary>
    ///     Gets or sets the top-level entries of the menu.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IEnumerable<NavigationItem>? ItemsSource { get; set; }

    /// <summary>
    ///     Gets or sets the entry of the visible page.
    /// </summary>
    /// <value>An entry with a page, at any depth, or <see langword="null" />.</value>
    [GeneratedStyledProperty(DefaultBindingMode = BindingMode.TwoWay)]
    public partial NavigationItem? SelectedItem { get; set; }

    /// <summary>
    ///     Gets or sets the template that renders <see cref="NavigationItem.Icon" /> values that aren't controls.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IDataTemplate? IconTemplate { get; set; }

    /// <summary>
    ///     Gets the entries that the menu lists in its current state.
    /// </summary>
    [GeneratedDirectProperty]
    public partial ReadOnlyObservableCollection<NavigationItem> VisibleItems { get; private set; }

    /// <summary>
    ///     Gets a value indicating whether the drawer shows its compact rail, with icons and without headers.
    /// </summary>
    [GeneratedDirectProperty]
    public partial bool IsCompact { get; private set; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(NavigationMenu);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs eventArgs)
    {
        base.OnApplyTemplate(eventArgs);

        if (_itemsList is not null)
        {
            _itemsList.SelectionChanged -= OnItemsListSelectionChanged;
            _itemsList.RemoveHandler(TappedEvent, OnItemsListTapped);
            _itemsList.RemoveHandler(DoubleTappedEvent, OnItemsListTapped);
            _itemsList.RemoveHandler(KeyDownEvent, OnItemsListKeyDown);
        }

        _itemsList = eventArgs.NameScope.Find<ListBox>(ItemsListPartName);

        if (_itemsList is not null)
        {
            _itemsList.SelectionChanged += OnItemsListSelectionChanged;
            _itemsList.AddHandler(TappedEvent, OnItemsListTapped, handledEventsToo: true);
            _itemsList.AddHandler(DoubleTappedEvent, OnItemsListTapped, handledEventsToo: true);
            _itemsList.AddHandler(KeyDownEvent, OnItemsListKeyDown, handledEventsToo: true);
        }

        Synchronize();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs eventArgs)
    {
        base.OnAttachedToVisualTree(eventArgs);

        _drawer = this.FindAncestorOfType<DrawerPage>();
        _drawer?.PropertyChanged += OnDrawerPropertyChanged;
        UpdateIsCompact();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs eventArgs)
    {
        base.OnDetachedFromVisualTree(eventArgs);

        _drawer?.PropertyChanged -= OnDrawerPropertyChanged;
        _drawer = null;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ItemsSourceProperty)
        {
            AttachItems(change.GetNewValue<IEnumerable<NavigationItem>?>());
        }
        else if (change.Property == SelectedItemProperty)
        {
            ExpandAncestors(change.GetNewValue<NavigationItem?>());
            Synchronize();
        }
        else if (change.Property == IsCompactProperty)
        {
            PseudoClasses.Set(CompactPseudoClass, IsCompact);
            Synchronize();
        }
    }

    private void AttachItems(IEnumerable<NavigationItem>? items)
    {
        foreach (var item in _subscribedItems.SelectMany(root => root.EnumerateTree()))
        {
            item.PropertyChanged -= OnItemPropertyChanged;
        }

        _subscribedItems = items?.ToList() ?? [];

        foreach (var item in _subscribedItems.SelectMany(root => root.EnumerateTree()))
        {
            item.PropertyChanged += OnItemPropertyChanged;
        }

        Synchronize();
    }

    private void OnItemPropertyChanged(object? sender, PropertyChangedEventArgs eventArgs)
    {
        if (eventArgs.PropertyName == nameof(NavigationItem.IsExpanded))
        {
            Synchronize();
        }
    }

    private void OnDrawerPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs eventArgs)
    {
        if (eventArgs.Property == DrawerPage.DisplayModeProperty)
        {
            OpenForDisplayMode(eventArgs.GetNewValue<SplitViewDisplayMode>());
        }

        if (eventArgs.Property == DrawerPage.IsOpenProperty || eventArgs.Property == DrawerPage.DisplayModeProperty)
        {
            UpdateIsCompact();
        }
    }

    private void OpenForDisplayMode(SplitViewDisplayMode displayMode)
    {
        _drawer?.IsOpen = displayMode is SplitViewDisplayMode.Inline or SplitViewDisplayMode.CompactInline;
    }

    private void UpdateIsCompact()
    {
        IsCompact = _drawer is { IsOpen: false, DisplayMode: SplitViewDisplayMode.CompactInline or SplitViewDisplayMode.CompactOverlay };
    }

    private void OnItemsListSelectionChanged(object? sender, SelectionChangedEventArgs eventArgs)
    {
        if (_isSynchronizing || _itemsList?.SelectedItem is not NavigationItem selected)
        {
            return;
        }

        if (selected.PageType is null)
        {
            Synchronize();

            return;
        }

        SetCurrentValue(SelectedItemProperty, selected);

        if (_drawer is { IsOpen: true, DisplayMode: SplitViewDisplayMode.Overlay or SplitViewDisplayMode.CompactOverlay })
        {
            _drawer.IsOpen = false;
        }
    }

    // A second click within the double-click time raises DoubleTapped in place of Tapped.
    // Each click toggles the category.
    private void OnItemsListTapped(object? sender, TappedEventArgs eventArgs)
    {
        if (FindItem(eventArgs.Source) is { HasChildren: true } category)
        {
            ToggleCategory(category);
        }
    }

    private void OnItemsListKeyDown(object? sender, KeyEventArgs eventArgs)
    {
        if (eventArgs.Key is not (Key.Enter or Key.Space))
        {
            return;
        }

        var focused = TopLevel.GetTopLevel(this)?.FocusManager.GetFocusedElement();
        if (FindItem(focused) is { HasChildren: true } category)
        {
            ToggleCategory(category);
            eventArgs.Handled = true;
        }
    }

    private static NavigationItem? FindItem(object? source)
    {
        return (source as Visual)?.FindAncestorOfType<ListBoxItem>(includeSelf: true)?.DataContext as NavigationItem;
    }

    private void ToggleCategory(NavigationItem category)
    {
        if (IsCompact)
        {
            _drawer?.IsOpen = true;
            category.IsExpanded = true;
        }
        else
        {
            category.IsExpanded = !category.IsExpanded;
        }
    }

    private void ExpandAncestors(NavigationItem? item)
    {
        for (var ancestor = item?.Parent; ancestor is not null; ancestor = ancestor.Parent)
        {
            ancestor.IsExpanded = true;
        }
    }

    private void Synchronize()
    {
        _isSynchronizing = true;
        try
        {
            var visible = _subscribedItems.SelectMany(EnumerateVisible).ToList();
            ApplyVisibleItems(visible);

            _itemsList?.SelectedItem = FindVisibleSelection(visible);
        }
        finally
        {
            _isSynchronizing = false;
        }
    }

    private IEnumerable<NavigationItem> EnumerateVisible(NavigationItem item)
    {
        yield return item;

        if (IsCompact || !item.IsExpanded)
        {
            yield break;
        }

        foreach (var descendant in item.Children.SelectMany(EnumerateVisible))
        {
            yield return descendant;
        }
    }

    private void ApplyVisibleItems(List<NavigationItem> visible)
    {
        for (var index = _visibleItems.Count - 1; index >= 0; index--)
        {
            if (!visible.Contains(_visibleItems[index]))
            {
                _visibleItems.RemoveAt(index);
            }
        }

        for (var index = 0; index < visible.Count; index++)
        {
            if (index >= _visibleItems.Count || _visibleItems[index] != visible[index])
            {
                _visibleItems.Insert(index, visible[index]);
            }
        }
    }

    private NavigationItem? FindVisibleSelection(List<NavigationItem> visible)
    {
        for (var item = SelectedItem; item is not null; item = item.Parent)
        {
            if (visible.Contains(item))
            {
                return item;
            }
        }

        return null;
    }
}
