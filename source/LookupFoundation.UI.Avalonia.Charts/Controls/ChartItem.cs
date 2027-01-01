using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Controls.Primitives.PopupPositioning;
using Avalonia.Input;

namespace ProCharts.Avalonia;

/// <summary>
///     Represents a column or a bar of a <see cref="ProChartView" /> for the keyboard and for assistive technology.
/// </summary>
/// <remarks>
///     The chart draws the column and receives the pointer events.
///     The element takes the focus and opens a tooltip with the name and the number of the column.
/// </remarks>
internal sealed class ChartItem : Control
{
    private readonly ProChartView _chart;

    static ChartItem()
    {
        IsHitTestVisibleProperty.OverrideDefaultValue<ChartItem>(false);
        ToolTip.PlacementProperty.OverrideDefaultValue<ChartItem>(PlacementMode.Custom);
        ToolTip.CustomPopupPlacementCallbackProperty.OverrideDefaultValue<ChartItem>(PlaceToolTip);
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ChartItem" /> class.
    /// </summary>
    /// <param name="chart">The chart that draws the column.</param>
    /// <param name="index">The position of the column.</param>
    public ChartItem(ProChartView chart, int index)
    {
        _chart = chart;
        Index = index;
        Focusable = chart.IsItemClickEnabled;
    }

    /// <summary>
    ///     Gets the position of the column.
    /// </summary>
    public int Index { get; }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new ChartItemAutomationPeer(this);
    }

    /// <inheritdoc />
    protected override void OnGotFocus(FocusChangedEventArgs eventArgs)
    {
        base.OnGotFocus(eventArgs);

        if (eventArgs.NavigationMethod is NavigationMethod.Tab or NavigationMethod.Directional)
        {
            ToolTip.SetTip(this, _chart.GetItemText(Index));
            ToolTip.SetIsOpen(this, value: true);
        }
    }

    /// <inheritdoc />
    protected override void OnLostFocus(FocusChangedEventArgs eventArgs)
    {
        base.OnLostFocus(eventArgs);
        ToolTip.SetIsOpen(this, value: false);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs eventArgs)
    {
        base.OnKeyDown(eventArgs);

        if (eventArgs.Key is Key.Enter or Key.Space)
        {
            _chart.InvokeItem(Index, eventArgs.KeyModifiers);
            eventArgs.Handled = true;
        }
        else if (!eventArgs.Handled)
        {
            eventArgs.Handled = _chart.MoveFocus(Index, eventArgs.Key);
        }
    }

    private static void PlaceToolTip(CustomPopupPlacement placement)
    {
        if (placement.Target is ChartItem item)
        {
            item._chart.PlaceToolTip(placement, item.Index, item.Bounds.Position);
        }
    }

    private sealed class ChartItemAutomationPeer(ChartItem owner) : ControlAutomationPeer(owner), IInvokeProvider
    {
        private new ChartItem Owner => (ChartItem)base.Owner;

        public void Invoke()
        {
            EnsureEnabled();
            Owner._chart.InvokeItem(Owner.Index, KeyModifiers.None);
        }

        protected override AutomationControlType GetAutomationControlTypeCore()
        {
            return AutomationControlType.ListItem;
        }

        protected override string? GetNameCore()
        {
            return Owner._chart.GetItemText(Owner.Index);
        }

        protected override object? GetProviderCore(Type providerType)
        {
            return providerType == typeof(IInvokeProvider) && !Owner._chart.IsItemClickEnabled ? null : base.GetProviderCore(providerType);
        }

        protected override bool IsContentElementCore()
        {
            return true;
        }

        protected override bool IsControlElementCore()
        {
            return true;
        }
    }
}
