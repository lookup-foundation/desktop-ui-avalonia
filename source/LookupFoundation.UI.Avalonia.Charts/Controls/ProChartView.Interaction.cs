using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Primitives.PopupPositioning;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Utilities;

namespace ProCharts.Avalonia;

public sealed partial class ProChartView
{
    /// <summary>
    ///     Defines the <see cref="ItemClicked" /> event.
    /// </summary>
    public static readonly RoutedEvent<ChartItemClickedEventArgs> ItemClickedEvent = RoutedEvent.Register<ProChartView, ChartItemClickedEventArgs>(nameof(ItemClicked), RoutingStrategies.Bubble);

    private const double ToolTipOffset = 4;

    /// <summary>
    ///     The elements of the items, created when the chart takes the focus or assistive technology requests them.
    /// </summary>
    private readonly List<ChartItem> _items = [];

    private int? _hoveredIndex;
    private int? _pressedIndex;

    /// <summary>
    ///     Gets or sets a value indicating whether a column and a bar react to a click and take the focus.
    /// </summary>
    /// <value>Defaults to <see langword="false" />.</value>
    [GeneratedStyledProperty]
    public partial bool IsItemClickEnabled { get; set; }

    /// <summary>
    ///     An event that is raised when the user clicks a column or a bar, or invokes it from the keyboard or from assistive technology.
    /// </summary>
    /// <remarks>The event requires <see cref="IsItemClickEnabled" />.</remarks>
    public event EventHandler<ChartItemClickedEventArgs>? ItemClicked
    {
        add => AddHandler(ItemClickedEvent, value);
        remove => RemoveHandler(ItemClickedEvent, value);
    }

    /// <summary>
    ///     Raises <see cref="ItemClicked" /> for the item at the specified position.
    /// </summary>
    /// <param name="index">The position of the item.</param>
    /// <param name="keyModifiers">The modifier keys held down.</param>
    internal void InvokeItem(int index, KeyModifiers keyModifiers)
    {
        if (!IsItemClickEnabled || GetItemSeries() is not { } series || series.Values[index] is null)
        {
            return;
        }

        RaiseEvent(new ChartItemClickedEventArgs(CreateHit(series, index, location: default), keyModifiers)
        {
            RoutedEvent = ItemClickedEvent,
            Source = this
        });
    }

    internal void RealizeItems()
    {
        if (_items.Count > 0 || GetItemSeries() is not { } series)
        {
            return;
        }

        for (var index = 0; index < series.Values.Count; index++)
        {
            _items.Add(new ChartItem(this, index));
        }

        LogicalChildren.AddRange(_items);
        VisualChildren.AddRange(_items);
        Focusable = false;
        InvalidateArrange();
    }

    /// <summary>
    ///     Moves the focus from the item at the specified position.
    /// </summary>
    /// <param name="index">The position of the item with the focus.</param>
    /// <param name="key">The pressed key.</param>
    /// <returns><see langword="true" /> when another item takes the focus; otherwise <see langword="false" />.</returns>
    internal bool MoveFocus(int index, Key key)
    {
        var target = key switch
        {
            Key.Left or Key.Up => index - 1,
            Key.Right or Key.Down => index + 1,
            Key.Home => 0,
            Key.End => _items.Count - 1,
            _ => -1
        };

        return target >= 0 && target < _items.Count && _items[target].Focus(NavigationMethod.Directional);
    }

    /// <summary>
    ///     Places a tooltip above the column at the specified position.
    /// </summary>
    /// <param name="placement">The placement of the tooltip.</param>
    /// <param name="index">The position of the column.</param>
    /// <param name="origin">The position of the placement target in the chart.</param>
    internal void PlaceToolTip(CustomPopupPlacement placement, int index, Point origin)
    {
        if (GetItemSeries() is not { } series || index >= series.Values.Count || !TryGetPlot(Bounds.Size, out var plot))
        {
            return;
        }

        var slot = GetSlot(plot, index, series.Values.Count);
        if (!plot.BarOnly && plot.MaxValue > plot.MinValue)
        {
            var share = Math.Clamp(((series.Values[index] ?? 0) - plot.MinValue) / (plot.MaxValue - plot.MinValue), min: 0, max: 1);
            slot = slot.WithY(slot.Bottom - slot.Height * share).WithHeight(slot.Height * share);
        }

        placement.AnchorRectangle = slot.Translate(placement.AnchorRectangle.TopLeft - origin);
        placement.Anchor = PopupAnchor.Top;
        placement.Gravity = PopupGravity.Top;
        placement.Offset = new Point(x: 0, -ToolTipOffset);
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new ProChartViewAutomationPeer(this);
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs eventArgs)
    {
        base.OnAttachedToVisualTree(eventArgs);
        ResetItems();
    }

    /// <inheritdoc />
    protected override void OnGotFocus(FocusChangedEventArgs eventArgs)
    {
        base.OnGotFocus(eventArgs);

        if (eventArgs.Source is ChartItem item)
        {
            KeyboardNavigation.SetTabOnceActiveElement(this, item);
        }
        else if (IsItemClickEnabled)
        {
            RealizeItems();
            _items.FirstOrDefault()?.Focus(eventArgs.NavigationMethod, eventArgs.KeyModifiers);
        }
    }

    private static void RegisterItemHandlers()
    {
        RegisterThemeProperties();
        AffectsMeasure<ProChartView>(BarHeightProperty);
        ToolTip.PlacementProperty.OverrideDefaultValue<ProChartView>(PlacementMode.Custom);
        ToolTip.CustomPopupPlacementCallbackProperty.OverrideDefaultValue<ProChartView>(PlaceToolTip);

        ChartModelProperty.Changed.AddClassHandler<ProChartView>((chart, change) => chart.ObserveModel(change));
        IsItemClickEnabledProperty.Changed.AddClassHandler<ProChartView>((chart, _) => chart.ResetItems());
        EnableKeyboardNavigationProperty.Changed.AddClassHandler<ProChartView>((chart, _) => chart.ResetItems());
        StartTextProperty.Changed.AddClassHandler<ProChartView>((chart, _) => chart.InvalidateChart());
        EndTextProperty.Changed.AddClassHandler<ProChartView>((chart, _) => chart.InvalidateChart());

        // The upstream handler of a press starts a pan
        PointerPressedEvent.AddClassHandler<ProChartView>((chart, eventArgs) => chart.PressItem(eventArgs), RoutingStrategies.Tunnel);
        PointerReleasedEvent.AddClassHandler<ProChartView>((chart, eventArgs) => chart.ReleaseItem(eventArgs), RoutingStrategies.Tunnel);
        PointerMovedEvent.AddClassHandler<ProChartView>((chart, eventArgs) => chart.HoverItem(eventArgs));
        PointerExitedEvent.AddClassHandler<ProChartView>((chart, _) => chart.SetHoveredIndex(null));
        PointerCaptureLostEvent.AddClassHandler<ProChartView>((chart, _) => chart.CancelPress());
    }

    private static void PlaceToolTip(CustomPopupPlacement placement)
    {
        if (placement.Target is ProChartView { _hoveredIndex: { } index } chart)
        {
            chart.PlaceToolTip(placement, index, origin: default);
        }
    }

    private void PressItem(PointerPressedEventArgs eventArgs)
    {
        var point = eventArgs.GetCurrentPoint(this);
        if (!IsItemClickEnabled || !point.Properties.IsLeftButtonPressed || GetItemIndex(point.Position) is not { } index)
        {
            return;
        }

        _hoveredIndex = index;
        _pressedIndex = index;
        eventArgs.Pointer.Capture(this);
        eventArgs.Handled = true;
        InvalidateChart();

        RealizeItems();
        _items[index].Focus(NavigationMethod.Pointer, eventArgs.KeyModifiers);
    }

    private void ReleaseItem(PointerReleasedEventArgs eventArgs)
    {
        if (_pressedIndex is not { } index)
        {
            return;
        }

        var releasedIndex = GetItemIndex(eventArgs.GetPosition(this));
        CancelPress();
        SetHoveredIndex(releasedIndex);
        eventArgs.Pointer.Capture(null);
        eventArgs.Handled = true;

        if (releasedIndex == index)
        {
            InvokeItem(index, eventArgs.KeyModifiers);
        }
    }

    private void HoverItem(PointerEventArgs eventArgs)
    {
        if (EnableHoverTracking && _pressedIndex is null)
        {
            SetHoveredIndex(GetItemIndex(eventArgs.GetPosition(this)));
        }
    }

    private void CancelPress()
    {
        if (_pressedIndex is not null)
        {
            _pressedIndex = null;
            InvalidateChart();
        }
    }

    private int? GetItemIndex(Point position)
    {
        return GetItemSeries() is { } series ? HitTestItem(series, position)?.PointIndex : null;
    }

    private void SetHoveredIndex(int? index)
    {
        if (_hoveredIndex == index)
        {
            return;
        }

        _hoveredIndex = index;
        InvalidateChart();

        // Avalonia places a tooltip only when it opens
        if (index is not null && ToolTip.GetIsOpen(this))
        {
            ToolTip.SetIsOpen(this, value: false);
            ToolTip.SetIsOpen(this, value: true);
        }
    }

    private void ObserveModel(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.OldValue is ChartModel oldModel)
        {
            WeakEventHandlerManager.Unsubscribe<ChartDataUpdateEventArgs, ProChartView>(oldModel, nameof(ChartModel.SnapshotUpdated), OnItemsChanged);
        }

        if (change.NewValue is ChartModel newModel)
        {
            WeakEventHandlerManager.Subscribe<ChartModel, ChartDataUpdateEventArgs, ProChartView>(newModel, nameof(ChartModel.SnapshotUpdated), OnItemsChanged);
        }

        ResetItems();
    }

    private void OnItemsChanged(object? sender, ChartDataUpdateEventArgs eventArgs)
    {
        // The removal of an element removes its focus
        if (_items.Count > 0 && _items.Count == GetItemSeries()?.Values.Count)
        {
            return;
        }

        ResetItems();
    }

    private void ResetItems()
    {
        VisualChildren.RemoveAll(_items);
        LogicalChildren.RemoveAll(_items);
        _items.Clear();
        _hoveredIndex = null;
        _pressedIndex = null;

        var series = GetItemSeries();
        PseudoClasses.Set(BarPseudoClass, series is { Kind: ChartSeriesKind.Bar });
        Focusable = EnableKeyboardNavigation || (IsItemClickEnabled && series is not null);
        InvalidateMeasure();
    }
}
