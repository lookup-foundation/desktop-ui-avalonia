using System.Collections.Specialized;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Generators;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a <see cref="VirtualizingStackPanel" /> that shows the header of the current group at the top of a scrolled list.
/// </summary>
/// <remarks>
///     <para>
///         The headers and the items of the groups are items of one list.
///         An item of the type <see cref="GroupHeaderType" /> is the header of the items after it, up to the next header.
///         The header of the first visible item is sticky.
///         The next header pushes it out of view.
///         A header that is visible in its own place isn't repeated.
///     </para>
///     <para>
///         A click on the sticky header selects its item and scrolls to it.
///         A click on a button in the sticky header also scrolls to the item.
///         An item that the keyboard or <see cref="ItemsControl.ScrollIntoView(int)" /> scrolls into view is below the sticky header.
///         Page Up and Page Down scroll by the height of the list without the sticky header, and no item is skipped.
///     </para>
///     <para>
///         The sticky header is a container in addition to the one in its own place, with the same template and the same theme.
///         The list raises <see cref="ItemsControl.ContainerIndexChanged" /> and <see cref="ItemsControl.ContainerClearing" /> for it, and doesn't raise <see cref="ItemsControl.ContainerPrepared" />.
///         The panel sets <see cref="Visual.Clip" /> of the rows under the sticky header.
///     </para>
///     <para>
///         Only a vertical panel has a sticky header.
///         An item that is itself a control can't be sticky, because a control has one place.
///     </para>
/// </remarks>
/// <example>
///     <code lang="xml">
///         &lt;ListBox ItemsSource="{Binding Rows}"&gt;
///             &lt;ListBox.ItemsPanel&gt;
///                 &lt;ItemsPanelTemplate&gt;
///                     &lt;ui:ItemsStackPanel GroupHeaderType="models:Continent" /&gt;
///                 &lt;/ItemsPanelTemplate&gt;
///             &lt;/ListBox.ItemsPanel&gt;
///         &lt;/ListBox&gt;
///     </code>
/// </example>
[PublicAPI]
public sealed partial class ItemsStackPanel : VirtualizingStackPanel
{
    /// <summary>
    ///     The line at the bottom of the sticky header.
    /// </summary>
    private readonly Border _separator = new() { Height = 1, IsHitTestVisible = false, IsVisible = false, ZIndex = 1 };

    /// <summary>
    ///     The rows with a clip, because the sticky header covers them completely or in part.
    /// </summary>
    private readonly List<Control> _coveredRows = [];

    /// <summary>
    ///     The visible part of the panel.
    /// </summary>
    private Rect _viewport;

    /// <summary>
    ///     The index of the first visible row at the last arrangement, or -1 if the items changed after it.
    /// </summary>
    private int _firstVisibleIndex = -1;

    /// <summary>
    ///     The index of the header of the first visible row, or -1 if the row is before the first group.
    /// </summary>
    private int _groupIndex = -1;

    /// <summary>
    ///     The bottom of the sticky header, or the top of the visible part without a sticky header.
    /// </summary>
    private double _headerBottom;

    private Control? _header;
    private object? _headerRecycleKey;
    private object? _headerItem;
    private int _headerIndex = -1;

    static ItemsStackPanel()
    {
        AffectsArrange<ItemsStackPanel>(AreStickyGroupHeadersEnabledProperty, GroupHeaderTypeProperty);
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ItemsStackPanel" /> class.
    /// </summary>
    public ItemsStackPanel()
    {
        _separator.Bind(Border.BackgroundProperty, new DynamicResourceExtension("TabularSurfaceGridLine"));
        LogicalChildren.Add(_separator);
        VisualChildren.Add(_separator);

        EffectiveViewportChanged += OnEffectiveViewportChanged;
        AddHandler(RequestBringIntoViewEvent, OnBringIntoViewRequested);
        AddHandler(GettingFocusEvent, OnGettingFocus);
        AddHandler(PointerPressedEvent, OnPointerPressed, handledEventsToo: true);
        AddHandler(TappedEvent, OnTapped);
        AddHandler(Button.ClickEvent, OnButtonClick);
    }

    /// <summary>
    ///     Gets or sets a value indicating whether the header of the current group is sticky.
    /// </summary>
    /// <value>Defaults to <see langword="true" />.</value>
    [GeneratedStyledProperty(DefaultValue = true)]
    public partial bool AreStickyGroupHeadersEnabled { get; set; }

    /// <summary>
    ///     Gets or sets the type of the items that are headers of a group.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the list has no groups.</value>
    /// <remarks>An item of a derived type, or of a type that implements this interface, is also a header.</remarks>
    [GeneratedStyledProperty]
    public partial Type? GroupHeaderType { get; set; }

    private bool HasGroups => AreStickyGroupHeadersEnabled && GroupHeaderType is not null && Orientation == Orientation.Vertical && LastRealizedIndex >= 0;

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var size = base.ArrangeOverride(finalSize);

        ArrangeStickyHeader(finalSize.Width);

        return size;
    }

    /// <inheritdoc />
    protected override int IndexFromContainer(Control container)
    {
        return ReferenceEquals(container, _header) ? _headerIndex : base.IndexFromContainer(container);
    }

    /// <inheritdoc />
    /// <remarks>
    ///     The panel estimates the position of a row without a container. Near the start of the list, the space for the sticky header above the row can end above the first row.
    ///     The panel corrects the position of the first row only after the next scroll, and a person can't scroll up from the start.
    /// </remarks>
    protected override Control? ScrollIntoView(int index)
    {
        var row = base.ScrollIntoView(index);

        if (row is not null && _viewport.Top <= 0 && FirstRealizedIndex == 0 && ContainerFromIndex(0) is { Bounds.Top: not 0 })
        {
            InvalidateMeasure();
            UpdateLayout();
        }

        return row;
    }

    /// <inheritdoc />
    protected override void OnItemsControlChanged(ItemsControl? oldValue)
    {
        base.OnItemsControlChanged(oldValue);

        oldValue?.RemoveHandler(SelectingItemsControl.SelectionChangedEvent, OnSelectionChanged);
        ItemsControl?.AddHandler(SelectingItemsControl.SelectionChangedEvent, OnSelectionChanged);

        UncoverRows();
        _firstVisibleIndex = -1;
        _header = null;
        _headerItem = null;
        _headerIndex = -1;
    }

    /// <inheritdoc />
    protected override void OnItemsChanged(IReadOnlyList<object?> items, NotifyCollectionChangedEventArgs eventArgs)
    {
        _firstVisibleIndex = -1;

        // The list resets the items also for a new template or a new theme of the containers
        if (eventArgs.Action == NotifyCollectionChangedAction.Reset)
        {
            ClearHeader();
        }

        base.OnItemsChanged(items, eventArgs);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == GroupHeaderTypeProperty)
        {
            _firstVisibleIndex = -1;
        }
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs eventArgs)
    {
        if (eventArgs.Key is Key.PageUp or Key.PageDown && TryScrollPage(eventArgs.Key))
        {
            eventArgs.Handled = true;
        }

        base.OnKeyDown(eventArgs);
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new ItemsStackPanelAutomationPeer(this);
    }

    private void OnEffectiveViewportChanged(object? sender, EffectiveViewportChangedEventArgs eventArgs)
    {
        _viewport = eventArgs.EffectiveViewport;

        InvalidateArrange();
    }

    private void OnSelectionChanged(object? sender, SelectionChangedEventArgs eventArgs)
    {
        // The list marks only the container in its own place
        if (_header is not null && _headerIndex >= 0 && ReferenceEquals(eventArgs.Source, ItemsControl))
        {
            ItemContainerGenerator?.ItemContainerIndexChanged(_header, _headerIndex, _headerIndex);
        }
    }

    /// <summary>
    ///     Adds the height of the sticky header above a row that scrolls into view.
    /// </summary>
    private void OnBringIntoViewRequested(object? sender, RequestBringIntoViewEventArgs eventArgs)
    {
        if (!HasGroups || FindRow(eventArgs.TargetObject) is not { } row || IndexFromContainer(row) is not (>= 0 and var index) || IsGroupHeader(index))
        {
            return;
        }

        var target = eventArgs.TargetRect;
        var headerHeight = FindHeaderHeight(FindGroup(index));

        eventArgs.TargetRect = new Rect(target.X, target.Y - headerHeight, target.Width, target.Height + headerHeight);
    }

    /// <summary>
    ///     Cancels a move of the focus to the sticky header: the header in its own place takes the focus.
    /// </summary>
    private void OnGettingFocus(object? sender, FocusChangingEventArgs eventArgs)
    {
        if (IsInHeader(eventArgs.NewFocusedElement))
        {
            eventArgs.TryCancel();
        }
    }

    /// <summary>
    ///     Scrolls to the header when a person presses the mouse button above it.
    /// </summary>
    /// <remarks>
    ///     A list also selects an item at this moment, and scrolls to it. The list raises no <see cref="InputElement.TappedEvent" />, because the button is released above another container.
    /// </remarks>
    private void OnPointerPressed(object? sender, PointerPressedEventArgs eventArgs)
    {
        if (eventArgs is { KeyModifiers: KeyModifiers.None, Pointer.Type: PointerType.Mouse, Properties.IsLeftButtonPressed: true } && IsInHeader(eventArgs.Source) && !IsInButton(eventArgs.Source))
        {
            ScrollToHeader();
        }
    }

    private void OnTapped(object? sender, TappedEventArgs eventArgs)
    {
        if (eventArgs.KeyModifiers == KeyModifiers.None && IsInHeader(eventArgs.Source) && !IsInButton(eventArgs.Source))
        {
            ScrollToHeader();
        }
    }

    private void OnButtonClick(object? sender, RoutedEventArgs eventArgs)
    {
        if (IsInHeader(eventArgs.Source))
        {
            ScrollToHeader();
        }
    }

    /// <summary>
    ///     Scrolls to the sticky header in its own place and moves the focus there.
    /// </summary>
    private void ScrollToHeader()
    {
        ScrollIntoView(_headerIndex)?.Focus(NavigationMethod.Pointer);
    }

    /// <summary>
    ///     Scrolls by a page that is shorter by the height of the sticky header.
    /// </summary>
    /// <returns><see langword="true" /> if the method scrolled the list; <see langword="false" /> if no header covers a row of the page.</returns>
    /// <remarks>
    ///     A page of a <see cref="ScrollViewer" /> is as high as its visible part. The rows under the sticky header would be on no page.
    /// </remarks>
    private bool TryScrollPage(Key key)
    {
        if (!HasGroups || this.FindAncestorOfType<ScrollViewer>() is not { } scrollViewer)
        {
            return false;
        }

        var headerHeight = key == Key.PageUp ? _headerBottom - _viewport.Top : FindHeaderHeight(FindGroup(FindLastVisibleIndex()));
        var pageHeight = scrollViewer.Viewport.Height - headerHeight;
        if (headerHeight <= 0 || pageHeight <= 0)
        {
            return false;
        }

        var offset = scrollViewer.Offset;
        scrollViewer.SetCurrentValue(ScrollViewer.OffsetProperty, offset.WithY(key == Key.PageUp ? offset.Y - pageHeight : offset.Y + pageHeight));
        return true;
    }

    /// <summary>
    ///     Finds the sticky header for the current offset and arranges it at the top of the visible part.
    /// </summary>
    private void ArrangeStickyHeader(double width)
    {
        UncoverRows();

        var top = RoundToPixel(_viewport.Top);
        var header = HasGroups ? ShowHeader(top) : null;

        _separator.IsVisible = header is not null;
        if (header is null)
        {
            _header?.SetCurrentValue(IsVisibleProperty, value: false);
            _headerBottom = top;
        }
        else
        {
            header.Measure(new Size(width, double.PositiveInfinity));

            var height = header.DesiredSize.Height;
            _headerBottom = FindNextHeaderTop(RoundToPixel(top + height));
            header.Arrange(new Rect(x: 0, _headerBottom - height, width, height));

            _separator.Measure(new Size(width, height));
            _separator.Arrange(new Rect(x: 0, _headerBottom - _separator.DesiredSize.Height, width, _separator.DesiredSize.Height));

            CoverRows();
        }
    }

    /// <summary>
    ///     Shows the header of the first visible row if the header in its own place is above the visible part.
    /// </summary>
    /// <returns>The sticky header, or <see langword="null" /> if the list doesn't need one.</returns>
    private Control? ShowHeader(double top)
    {
        var firstVisibleIndex = FindFirstVisibleIndex(top);

        _groupIndex = FindGroup(firstVisibleIndex);
        _firstVisibleIndex = firstVisibleIndex;

        if (_groupIndex < 0 || ContainerFromIndex(_groupIndex)?.Bounds.Top >= top || !TryPrepareHeader(_groupIndex))
        {
            return null;
        }

        _header!.SetCurrentValue(IsVisibleProperty, value: true);
        return _header;
    }

    /// <summary>
    ///     Prepares the sticky header for an item.
    /// </summary>
    /// <returns><see langword="false" /> if the item is itself a control; otherwise, <see langword="true" />.</returns>
    private bool TryPrepareHeader(int index)
    {
        var generator = ItemContainerGenerator!;
        var item = Items[index];

        if (_header is not null && IsSameItem(item, _headerItem))
        {
            if (index != _headerIndex)
            {
                generator.ItemContainerIndexChanged(_header, _headerIndex, index);
                _headerIndex = index;
            }

            return true;
        }

        if (!generator.NeedsContainer(item, index, out var recycleKey))
        {
            return false;
        }

        ClearHeader();

        // A list can have several types of containers
        if (_header is not null && (recycleKey is null || !recycleKey.Equals(_headerRecycleKey)))
        {
            RemoveInternalChild(_header);
            _header = null;
        }

        var isNew = _header is null;
        var header = _header ??= CreateHeader(generator, item, index, recycleKey);
        _headerRecycleKey = recycleKey;
        _headerItem = item;
        _headerIndex = index;

        generator.PrepareItemContainer(header, item, index);
        if (isNew)
        {
            AddInternalChild(header);
        }

        // ItemContainerPrepared would also make the sticky header of the current item the tab stop of the list, and the list would recycle the focused row
        generator.ItemContainerIndexChanged(header, oldIndex: -1, index);
        return true;
    }

    private static Control CreateHeader(ItemContainerGenerator generator, object? item, int index, object? recycleKey)
    {
        var header = generator.CreateContainer(item, index, recycleKey);

        header.ZIndex = 1;
        KeyboardNavigation.SetIsTabStop(header, value: false);
        KeyboardNavigation.SetTabNavigation(header, KeyboardNavigationMode.None);

        return header;
    }

    private void ClearHeader()
    {
        if (_header is null || _headerIndex < 0)
        {
            return;
        }

        ItemContainerGenerator!.ClearItemContainer(_header);
        _headerItem = null;
        _headerIndex = -1;
    }

    /// <summary>
    ///     Clips the rows at the bottom of the sticky header.
    /// </summary>
    /// <remarks>
    ///     An opaque background of the sticky header would hide a translucent material behind the list.
    /// </remarks>
    private void CoverRows()
    {
        for (var index = _firstVisibleIndex; index <= LastRealizedIndex && ContainerFromIndex(index) is { } row && row.Bounds.Top < _headerBottom; index++)
        {
            var coveredHeight = _headerBottom - row.Bounds.Top;

            row.Clip = new RectangleGeometry(new Rect(x: 0, coveredHeight, row.Bounds.Width, Math.Max(row.Bounds.Height - coveredHeight, val2: 0)));
            _coveredRows.Add(row);
        }
    }

    private void UncoverRows()
    {
        foreach (var row in _coveredRows)
        {
            row.ClearValue(ClipProperty);
        }

        _coveredRows.Clear();
    }

    private int FindFirstVisibleIndex(double top)
    {
        var index = FirstRealizedIndex;

        while (index < LastRealizedIndex && ContainerFromIndex(index)?.Bounds.Bottom <= top)
        {
            index++;
        }

        return index;
    }

    private int FindLastVisibleIndex()
    {
        var index = LastRealizedIndex;

        while (index > FirstRealizedIndex && ContainerFromIndex(index)?.Bounds.Top >= _viewport.Bottom)
        {
            index--;
        }

        return index;
    }

    /// <summary>
    ///     Finds the header of the group of a row.
    /// </summary>
    /// <returns>The index of the header, or -1 if the row is before the first group.</returns>
    /// <remarks>
    ///     The method reads only the items between the row and the first visible row of the last arrangement. A group can have hundreds of thousands of items.
    /// </remarks>
    private int FindGroup(int rowIndex)
    {
        if (rowIndex < _firstVisibleIndex && rowIndex >= _groupIndex)
        {
            return _groupIndex;
        }

        var isBelow = _firstVisibleIndex >= 0 && rowIndex >= _firstVisibleIndex;
        var lastIndex = isBelow ? _firstVisibleIndex + 1 : 0;

        for (var index = rowIndex; index >= lastIndex; index--)
        {
            if (IsGroupHeader(index))
            {
                return index;
            }
        }

        return isBelow ? _groupIndex : -1;
    }

    /// <summary>
    ///     Finds the top of the next header if it is above the specified position.
    /// </summary>
    /// <returns>The top of the header, or the position.</returns>
    private double FindNextHeaderTop(double position)
    {
        for (var index = _firstVisibleIndex + 1; index <= LastRealizedIndex && ContainerFromIndex(index) is { } row && row.Bounds.Top < position; index++)
        {
            if (IsGroupHeader(index))
            {
                return row.Bounds.Top;
            }
        }

        return position;
    }

    /// <summary>
    ///     Finds the height of a header in its own place, or of the sticky header if the header has no container.
    /// </summary>
    /// <remarks>
    ///     The headers of a list usually have the same height.
    /// </remarks>
    private double FindHeaderHeight(int index)
    {
        return index < 0 ? 0 : (ContainerFromIndex(index) ?? _header)?.DesiredSize.Height ?? 0;
    }

    private bool IsGroupHeader(int index)
    {
        return GroupHeaderType?.IsInstanceOfType(Items[index]) == true;
    }

    /// <summary>
    ///     Finds the container of this panel that contains an element.
    /// </summary>
    private Control? FindRow(object? element)
    {
        return (element as Visual)?.GetSelfAndVisualAncestors().FirstOrDefault(ancestor => ReferenceEquals(ancestor.GetVisualParent(), this)) as Control;
    }

    private bool IsInHeader(object? element)
    {
        return _header is not null && ReferenceEquals(FindRow(element), _header);
    }

    private bool IsInButton(object? element)
    {
        return (element as Visual)?.GetSelfAndVisualAncestors().TakeWhile(ancestor => !ReferenceEquals(ancestor, _header)).Any(ancestor => ancestor is Button) == true;
    }

    private double RoundToPixel(double position)
    {
        return UseLayoutRounding ? LayoutHelper.RoundLayoutValue(position, LayoutHelper.GetLayoutScale(this)) : position;
    }

    /// <remarks>
    ///     A list of values creates a new object at each read of an item.
    /// </remarks>
    private static bool IsSameItem(object? item, object? other)
    {
        return ReferenceEquals(item, other) || (item is ValueType && item.Equals(other));
    }

    /// <summary>
    ///     Exposes only the rows in their own places to assistive technology.
    /// </summary>
    private sealed class ItemsStackPanelAutomationPeer(ItemsStackPanel owner) : NoneAutomationPeer(owner)
    {
        /// <inheritdoc />
        protected override IReadOnlyList<AutomationPeer>? GetChildrenCore()
        {
            return base.GetChildrenCore()?.Where(peer => peer is not ControlAutomationPeer { Owner: var control } || !ReferenceEquals(control, owner._header)).ToList();
        }
    }
}
