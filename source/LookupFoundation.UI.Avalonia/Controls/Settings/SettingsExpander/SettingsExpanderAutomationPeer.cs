// Portions of this file derive from the Windows Community Toolkit (https://github.com/CommunityToolkit/Windows), copyright .NET Foundation and Contributors, licensed under the MIT license.
// See THIRD-PARTY-NOTICES.md in the repository root.

using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents the automation peer that exposes a <see cref="SettingsExpander" /> to assistive technology as a group named after its header that expands and collapses.
/// </summary>
[PublicAPI]
public class SettingsExpanderAutomationPeer : ItemsControlAutomationPeer, IExpandCollapseProvider
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="SettingsExpanderAutomationPeer" /> class.
    /// </summary>
    /// <param name="owner">The expander the peer exposes.</param>
    public SettingsExpanderAutomationPeer(SettingsExpander owner) : base(owner)
    {
        owner.PropertyChanged += OnOwnerPropertyChanged;
    }

    /// <summary>
    ///     Gets the expander the peer exposes.
    /// </summary>
    public new SettingsExpander Owner => (SettingsExpander)base.Owner;

    /// <inheritdoc />
    public ExpandCollapseState ExpandCollapseState => ToState(Owner.IsExpanded);

    /// <inheritdoc />
    public bool ShowsMenu => false;

    /// <inheritdoc />
    public void Expand()
    {
        Owner.SetCurrentValue(SettingsExpander.IsExpandedProperty, value: true);
    }

    /// <inheritdoc />
    public void Collapse()
    {
        Owner.SetCurrentValue(SettingsExpander.IsExpandedProperty, value: false);
    }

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

    private void OnOwnerPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs eventArgs)
    {
        if (eventArgs.Property == SettingsExpander.IsExpandedProperty)
        {
            RaisePropertyChangedEvent(ExpandCollapsePatternIdentifiers.ExpandCollapseStateProperty, ToState((bool)eventArgs.OldValue!), ToState((bool)eventArgs.NewValue!));
        }
    }

    private static ExpandCollapseState ToState(bool isExpanded)
    {
        return isExpanded ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed;
    }
}
