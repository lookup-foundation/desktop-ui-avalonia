using Avalonia.Automation;
using Avalonia.Automation.Peers;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents the automation peer that exposes a <see cref="SettingsGroup" /> to assistive technology as a group named after its header.
/// </summary>
/// <remarks>A name set through <see cref="AutomationProperties.NameProperty" /> takes precedence over the header.</remarks>
[PublicAPI]
public class SettingsGroupAutomationPeer : ItemsControlAutomationPeer
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="SettingsGroupAutomationPeer" /> class.
    /// </summary>
    /// <param name="owner">The group the peer exposes.</param>
    public SettingsGroupAutomationPeer(SettingsGroup owner) : base(owner)
    {
    }

    /// <summary>
    ///     Gets the group the peer exposes.
    /// </summary>
    public new SettingsGroup Owner => (SettingsGroup)base.Owner;

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
    {
        return AutomationControlType.Group;
    }

    /// <inheritdoc />
    protected override string GetClassNameCore()
    {
        return Owner.GetType().Name;
    }

    /// <inheritdoc />
    protected override string? GetNameCore()
    {
        var name = AutomationProperties.GetName(Owner);
        if (!string.IsNullOrEmpty(name))
        {
            return name;
        }

        return Owner.Header is string { Length: > 0 } header ? header : base.GetNameCore();
    }
}
