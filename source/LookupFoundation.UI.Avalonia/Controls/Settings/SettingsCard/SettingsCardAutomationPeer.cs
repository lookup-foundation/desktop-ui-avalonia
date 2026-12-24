// Portions of this file derive from the Windows Community Toolkit (https://github.com/CommunityToolkit/Windows), copyright .NET Foundation and Contributors, licensed under the MIT license.
// See THIRD-PARTY-NOTICES.md in the repository root.

using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents the automation peer that exposes a <see cref="SettingsCard" /> to assistive technology.
/// </summary>
/// <remarks>
///     A clickable card is a button named after its header that supports the invoke pattern.
///     Any other card is a group without the invoke pattern.
/// </remarks>
[PublicAPI]
public class SettingsCardAutomationPeer : ButtonAutomationPeer
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="SettingsCardAutomationPeer" /> class.
    /// </summary>
    /// <param name="owner">The card the peer exposes.</param>
    public SettingsCardAutomationPeer(SettingsCard owner) : base(owner)
    {
    }

    /// <summary>
    ///     Gets the card the peer exposes.
    /// </summary>
    public new SettingsCard Owner => (SettingsCard)base.Owner;

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
    {
        return Owner.IsClickEnabled ? AutomationControlType.Button : AutomationControlType.Group;
    }

    /// <inheritdoc />
    protected override string GetClassNameCore()
    {
        return Owner.GetType().Name;
    }

    /// <inheritdoc />
    protected override string? GetNameCore()
    {
        if (Owner.IsClickEnabled)
        {
            var name = AutomationProperties.GetName(Owner);
            if (!string.IsNullOrEmpty(name))
            {
                return name;
            }

            if (Owner.Header is string { Length: > 0 } header)
            {
                return header;
            }
        }

        return base.GetNameCore();
    }

    /// <inheritdoc />
    protected override object? GetProviderCore(Type providerType)
    {
        if (providerType == typeof(IInvokeProvider) && !Owner.IsClickEnabled)
        {
            return null;
        }

        return base.GetProviderCore(providerType);
    }
}
