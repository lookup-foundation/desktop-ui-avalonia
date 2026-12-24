using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.Navigation;

/// <summary>
///     Represents the automation peer that exposes a <see cref="BreadcrumbBarItem" /> to UI automation as a button that can be invoked.
/// </summary>
/// <remarks>
///     The name of an entry is the text of its content.
///     The name of the ellipsis is the text of the <c>BreadcrumbBarEllipsisItemName</c> resource.
/// </remarks>
[PublicAPI]
public class BreadcrumbBarItemAutomationPeer : ContentControlAutomationPeer, IInvokeProvider
{
    /// <summary>
    ///     The resource key of the localized control type that the peer reports for the item.
    /// </summary>
    private const string LocalizedControlTypeResourceKey = "BreadcrumbBarItemLocalizedControlType";

    /// <summary>
    ///     Initializes a new instance of the <see cref="BreadcrumbBarItemAutomationPeer" /> class.
    /// </summary>
    /// <param name="owner">The breadcrumb bar item the peer exposes.</param>
    public BreadcrumbBarItemAutomationPeer(BreadcrumbBarItem owner) : base(owner)
    {
    }

    /// <summary>
    ///     Gets the breadcrumb bar item the peer exposes.
    /// </summary>
    public new BreadcrumbBarItem Owner => (BreadcrumbBarItem)base.Owner;

    /// <inheritdoc />
    public void Invoke()
    {
        Owner.Invoke();
    }

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
    {
        return AutomationControlType.Button;
    }

    /// <inheritdoc />
    protected override string GetClassNameCore()
    {
        return nameof(BreadcrumbBarItem);
    }

    /// <inheritdoc />
    protected override string GetLocalizedControlTypeCore()
    {
        return Owner.TryFindResource(LocalizedControlTypeResourceKey, out var value) && value is string text ? text : base.GetLocalizedControlTypeCore();
    }
}
