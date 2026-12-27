using Avalonia.Automation;
using Avalonia.Automation.Peers;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents the automation peer that exposes an <see cref="EmptyState" /> to UI automation as a group named after its header and its description.
/// </summary>
/// <remarks>
///     The group is a live region with a polite announcement.
///     A name set through <see cref="AutomationProperties.NameProperty" /> takes precedence over the header and the description.
/// </remarks>
[PublicAPI]
public class EmptyStateAutomationPeer : ControlAutomationPeer
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="EmptyStateAutomationPeer" /> class.
    /// </summary>
    /// <param name="owner">The empty state the peer exposes.</param>
    public EmptyStateAutomationPeer(EmptyState owner) : base(owner)
    {
    }

    /// <summary>
    ///     Gets the empty state the peer exposes.
    /// </summary>
    public new EmptyState Owner => (EmptyState)base.Owner;

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
    {
        return AutomationControlType.Group;
    }

    /// <inheritdoc />
    protected override string GetClassNameCore()
    {
        return nameof(EmptyState);
    }

    /// <inheritdoc />
    protected override string GetNameCore()
    {
        var name = AutomationProperties.GetName(Owner);
        if (!string.IsNullOrEmpty(name))
        {
            return name;
        }

        var parts = new[] { Owner.Header, Owner.Description };

        return string.Join(separator: ' ', parts.Where(part => !string.IsNullOrEmpty(part)));
    }

    /// <inheritdoc />
    protected override AutomationLiveSetting GetLiveSettingCore()
    {
        return AutomationLiveSetting.Polite;
    }

    /// <summary>
    ///     Raises the change of the name.
    /// </summary>
    /// <remarks>A live region announces the name.</remarks>
    internal void AnnounceName()
    {
        RaisePropertyChangedEvent(AutomationElementIdentifiers.NameProperty, oldValue: null, GetName());
    }
}
