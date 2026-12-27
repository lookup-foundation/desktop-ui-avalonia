using Avalonia.Automation.Peers;

namespace ProCharts.Avalonia;

/// <summary>
///     Represents the automation peer that exposes a <see cref="ProChartView" /> to UI automation as a list with one item for each column or bar.
/// </summary>
[PublicAPI]
public class ProChartViewAutomationPeer : ControlAutomationPeer
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ProChartViewAutomationPeer" /> class.
    /// </summary>
    /// <param name="owner">The chart the peer exposes.</param>
    public ProChartViewAutomationPeer(ProChartView owner) : base(owner)
    {
    }

    /// <summary>
    ///     Gets the chart the peer exposes.
    /// </summary>
    public new ProChartView Owner => (ProChartView)base.Owner;

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
    {
        return AutomationControlType.List;
    }

    /// <inheritdoc />
    protected override IReadOnlyList<AutomationPeer>? GetChildrenCore()
    {
        Owner.RealizeItems();

        return base.GetChildrenCore();
    }

    /// <inheritdoc />
    protected override bool IsContentElementCore()
    {
        return true;
    }

    /// <inheritdoc />
    protected override bool IsControlElementCore()
    {
        return true;
    }
}
