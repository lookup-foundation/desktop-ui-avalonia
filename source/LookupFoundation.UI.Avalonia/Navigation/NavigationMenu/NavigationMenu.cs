using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace LookupFoundation.UI.Avalonia.Navigation;

/// <summary>
///     Represents the menu of a navigation pane: top-level entries, the entries of expanded categories, and a footer at the bottom of the pane.
/// </summary>
/// <remarks>
///     <para>
///         The menu belongs in the drawer of a <see cref="DrawerPage" />.
///         While the drawer shows its compact rail, the menu lists only the top-level entries.
///         It highlights the category of a selected nested entry.
///     </para>
///     <para>
///         A click, Enter, or Space on a category expands or collapses it and opens the drawer first when the rail is compact.
///         A click, Enter, or Space on an entry with a page sets <see cref="SelectedItem" /> and closes a drawer that overlays the content.
///         A category with a page does both on one click.
///     </para>
///     <para>
///         The arrow keys, Home, and End move the focus through the entries of the menu and its footer.
///     </para>
///     <para>
///         The drawer opens when its layout changes to a side-by-side mode and closes when it changes to an overlay mode.
///     </para>
/// </remarks>
[TemplatePart(ItemsListPartName, typeof(ListBox))]
[TemplatePart(FooterItemsListPartName, typeof(ListBox))]
[PseudoClasses(CompactPseudoClass)]
[PublicAPI]
public partial class NavigationMenu : TemplatedControl
{
    /// <summary>
    ///     The name of the template part that lists the visible entries of <see cref="ItemsSource" />.
    /// </summary>
    private const string ItemsListPartName = "PART_ItemsList";

    /// <summary>
    ///     The name of the template part that lists the visible entries of <see cref="FooterItemsSource" />.
    /// </summary>
    private const string FooterItemsListPartName = "PART_FooterItemsList";

    /// <summary>
    ///     The pseudo-class of the menu while the drawer shows its compact rail.
    /// </summary>
    private const string CompactPseudoClass = ":compact";

    /// <summary>
    ///     The entries of <see cref="FooterItemsSource" /> and the list box that shows them.
    /// </summary>
    private readonly EntryList _footerItems;

    /// <summary>
    ///     The entries of <see cref="ItemsSource" /> and the list box that shows them.
    /// </summary>
    private readonly EntryList _items;

    /// <summary>
    ///     The drawer page that hosts the menu, found when the menu attaches to the visual tree.
    /// </summary>
    private DrawerPage? _drawer;

    /// <summary>
    ///     A value indicating whether the menu is updating the selection of its lists.
    /// </summary>
    /// <remarks>A selection change of a list during the update is not a choice of the user.</remarks>
    private bool _isSynchronizing;

    /// <summary>
    ///     Initializes a new instance of the <see cref="NavigationMenu" /> class.
    /// </summary>
    public NavigationMenu()
    {
        _items = new EntryList(Synchronize);
        _footerItems = new EntryList(Synchronize);

        AddHandler(SelectingItemsControl.SelectionChangedEvent, OnListSelectionChanged);
        AddHandler(TappedEvent, OnEntryTapped, handledEventsToo: true);
        AddHandler(DoubleTappedEvent, OnEntryTapped, handledEventsToo: true);
    }

    /// <summary>
    ///     Gets or sets the top-level entries of the menu.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IEnumerable<NavigationItem>? ItemsSource { get; set; }

    /// <summary>
    ///     Gets or sets the top-level entries at the bottom of the menu, such as the settings.
    /// </summary>
    /// <remarks>The footer stays in view while the entries of <see cref="ItemsSource" /> scroll.</remarks>
    [GeneratedStyledProperty]
    public partial IEnumerable<NavigationItem>? FooterItemsSource { get; set; }

    /// <summary>
    ///     Gets or sets the entry of the visible page.
    /// </summary>
    /// <value>An entry with a page, at any depth of <see cref="ItemsSource" /> or <see cref="FooterItemsSource" />, or <see langword="null" />.</value>
    [GeneratedStyledProperty(DefaultBindingMode = BindingMode.TwoWay)]
    public partial NavigationItem? SelectedItem { get; set; }

    /// <summary>
    ///     Gets or sets the template that renders <see cref="NavigationItem.Icon" /> values that aren't controls.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IDataTemplate? IconTemplate { get; set; }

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

        _items.ListBox = eventArgs.NameScope.Find<ListBox>(ItemsListPartName);
        _footerItems.ListBox = eventArgs.NameScope.Find<ListBox>(FooterItemsListPartName);
        Synchronize();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs eventArgs)
    {
        base.OnAttachedToVisualTree(eventArgs);

        _drawer = this.FindAncestorOfType<DrawerPage>();
        _drawer?.PropertyChanged += OnDrawerPropertyChanged;
        _items.Observe(ItemsSource);
        _footerItems.Observe(FooterItemsSource);
        UpdateIsCompact();
        Synchronize();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs eventArgs)
    {
        base.OnDetachedFromVisualTree(eventArgs);

        _items.StopObserving();
        _footerItems.StopObserving();
        _drawer?.PropertyChanged -= OnDrawerPropertyChanged;
        _drawer = null;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ItemsSourceProperty)
        {
            ReplaceSource(_items, change.GetNewValue<IEnumerable<NavigationItem>?>());
        }
        else if (change.Property == FooterItemsSourceProperty)
        {
            ReplaceSource(_footerItems, change.GetNewValue<IEnumerable<NavigationItem>?>());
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

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs eventArgs)
    {
        base.OnKeyDown(eventArgs);

        if (eventArgs.Handled || eventArgs.KeyModifiers != KeyModifiers.None || FindItem(eventArgs.Source) is not { } focused)
        {
            return;
        }

        switch (eventArgs.Key)
        {
            case Key.Up or Key.Down or Key.Home or Key.End:
                MoveFocus(focused, eventArgs.Key);
                eventArgs.Handled = true;
                break;
            case Key.Enter or Key.Space:
                Open(focused);
                eventArgs.Handled = true;
                break;
        }
    }

    private void ReplaceSource(EntryList entries, IEnumerable<NavigationItem>? source)
    {
        if (!this.IsAttachedToVisualTree())
        {
            return;
        }

        entries.StopObserving();
        entries.Observe(source);
        Synchronize();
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

    private void OnListSelectionChanged(object? sender, SelectionChangedEventArgs eventArgs)
    {
        if (_isSynchronizing || eventArgs.Source is not ListBox list)
        {
            return;
        }

        if (list.SelectedItem is NavigationItem { PageType: not null } selected)
        {
            Select(selected);
        }
        else
        {
            Synchronize();
        }
    }

    // A second click within the double-click time raises DoubleTapped in place of Tapped.
    // Each click toggles the category.
    private void OnEntryTapped(object? sender, TappedEventArgs eventArgs)
    {
        if (FindItem(eventArgs.Source) is { HasChildren: true } category)
        {
            ToggleCategory(category);
        }
    }

    private static NavigationItem? FindItem(object? source)
    {
        return (source as Visual)?.FindAncestorOfType<ListBoxItem>(includeSelf: true)?.DataContext as NavigationItem;
    }

    private void MoveFocus(NavigationItem focused, Key key)
    {
        List<NavigationItem> visible = [.. _items.VisibleItems, .. _footerItems.VisibleItems];
        var index = visible.IndexOf(focused);
        var target = key switch
        {
            Key.Up => int.Max(index - 1, 0),
            Key.Down => int.Min(index + 1, visible.Count - 1),
            Key.Home => 0,
            _ => visible.Count - 1
        };

        var entries = target < _items.VisibleItems.Count ? _items : _footerItems;
        entries.Focus(visible[target]);
    }

    private void Open(NavigationItem item)
    {
        if (item.PageType is not null)
        {
            Select(item);
        }

        if (item.HasChildren)
        {
            ToggleCategory(item);
        }
    }

    private void Select(NavigationItem item)
    {
        SetCurrentValue(SelectedItemProperty, item);

        if (_drawer is { IsOpen: true, DisplayMode: SplitViewDisplayMode.Overlay or SplitViewDisplayMode.CompactOverlay })
        {
            _drawer.IsOpen = false;
        }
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

    private static void ExpandAncestors(NavigationItem? item)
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
            _items.Update(IsCompact);
            _footerItems.Update(IsCompact);

            var isSelected = _items.Highlight(SelectedItem);
            _footerItems.Highlight(isSelected ? null : SelectedItem);
        }
        finally
        {
            _isSynchronizing = false;
        }
    }

    /// <summary>
    ///     Represents the entries of one source of the menu and the list box that shows them.
    /// </summary>
    /// <param name="synchronize">The action that updates the menu after a change of the entries.</param>
    private sealed class EntryList(Action synchronize)
    {
        /// <summary>
        ///     The entries that the list box shows in the current state of the menu.
        /// </summary>
        private readonly ObservableCollection<NavigationItem> _visibleItems = [];

        /// <summary>
        ///     The top-level entries whose trees the list observes for changes of expansion.
        /// </summary>
        private IReadOnlyList<NavigationItem> _items = [];

        /// <summary>
        ///     The source of the top-level entries, while the list observes it.
        /// </summary>
        private IEnumerable<NavigationItem>? _source;

        /// <summary>
        ///     Gets the entries that the list box shows in the current state of the menu.
        /// </summary>
        public IReadOnlyList<NavigationItem> VisibleItems => _visibleItems;

        /// <summary>
        ///     Gets or sets the list box of the template that shows the visible entries.
        /// </summary>
        public ListBox? ListBox
        {
            get;
            set
            {
                field?.ItemsSource = null;
                field = value;
                field?.ItemsSource = _visibleItems;
            }
        }

        public void Observe(IEnumerable<NavigationItem>? source)
        {
            _source = source;
            (_source as INotifyCollectionChanged)?.CollectionChanged += OnSourceChanged;
            ObserveItems();
        }

        public void StopObserving()
        {
            StopObservingItems();
            (_source as INotifyCollectionChanged)?.CollectionChanged -= OnSourceChanged;
            _source = null;
        }

        public void Update(bool isCompact)
        {
            var visible = _items.SelectMany(item => EnumerateVisible(item, isCompact)).ToList();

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

            while (_visibleItems.Count > visible.Count)
            {
                _visibleItems.RemoveAt(_visibleItems.Count - 1);
            }
        }

        /// <summary>
        ///     Selects the specified entry in the list box, or its closest visible category.
        /// </summary>
        /// <param name="selected">The entry of the visible page.</param>
        /// <returns><see langword="true" /> if the list box shows the entry or its category; otherwise, <see langword="false" />.</returns>
        public bool Highlight(NavigationItem? selected)
        {
            while (selected is not null && !_visibleItems.Contains(selected))
            {
                selected = selected.Parent;
            }

            ListBox?.SelectedItem = selected;

            return selected is not null;
        }

        public void Focus(NavigationItem item)
        {
            ListBox?.ScrollIntoView(item);
            ListBox?.ContainerFromItem(item)?.Focus(NavigationMethod.Directional);
        }

        private void ObserveItems()
        {
            _items = _source?.ToList() ?? [];
            foreach (var item in _items.SelectMany(root => root.EnumerateTree()))
            {
                item.PropertyChanged += OnItemPropertyChanged;
            }
        }

        private void StopObservingItems()
        {
            foreach (var item in _items.SelectMany(root => root.EnumerateTree()))
            {
                item.PropertyChanged -= OnItemPropertyChanged;
            }
        }

        private void OnSourceChanged(object? sender, NotifyCollectionChangedEventArgs eventArgs)
        {
            StopObservingItems();
            ObserveItems();
            synchronize();
        }

        private void OnItemPropertyChanged(object? sender, PropertyChangedEventArgs eventArgs)
        {
            if (eventArgs.PropertyName == nameof(NavigationItem.IsExpanded))
            {
                synchronize();
            }
        }

        private static IEnumerable<NavigationItem> EnumerateVisible(NavigationItem item, bool isCompact)
        {
            yield return item;

            if (isCompact || !item.IsExpanded)
            {
                yield break;
            }

            foreach (var descendant in item.Children.SelectMany(child => EnumerateVisible(child, isCompact)))
            {
                yield return descendant;
            }
        }
    }
}
