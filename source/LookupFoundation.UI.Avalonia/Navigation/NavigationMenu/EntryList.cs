using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Input;

namespace LookupFoundation.UI.Avalonia.Navigation;

/// <summary>
///     Represents the entries of one source of the menu and the list box that shows them.
/// </summary>
/// <param name="synchronize">The action that updates the menu after a change of the entries.</param>
internal sealed class EntryList(Action synchronize)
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
