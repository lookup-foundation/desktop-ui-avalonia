using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents the automation peer that exposes an <see cref="InfoBar" /> to UI automation as a status bar that announces its message.
/// </summary>
/// <remarks>
///     <para>
///         When the info bar opens, its name changes to the severity, the title, and the message.
///         A live region announces the name.
///         When it closes, its name changes to the text of the <c>InfoBarClosedNotification</c> resource.
///         A name set through <see cref="AutomationProperties.NameProperty" /> takes precedence over both.
///     </para>
///     <para>
///         The announcement of an error or a warning is assertive.
///         The announcement of any other severity is polite.
///         A closed info bar is neither a control nor a content element.
///     </para>
/// </remarks>
[PublicAPI]
public class InfoBarAutomationPeer : ControlAutomationPeer
{
    /// <summary>
    ///     The key of the resource whose text names a closed info bar.
    /// </summary>
    private const string ClosedNotificationResourceKey = "InfoBarClosedNotification";

    /// <summary>
    ///     Initializes a new instance of the <see cref="InfoBarAutomationPeer" /> class.
    /// </summary>
    /// <param name="owner">The info bar the peer exposes.</param>
    public InfoBarAutomationPeer(InfoBar owner) : base(owner)
    {
    }

    /// <summary>
    ///     Gets the info bar the peer exposes.
    /// </summary>
    public new InfoBar Owner => (InfoBar)base.Owner;

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
    {
        return AutomationControlType.StatusBar;
    }

    /// <inheritdoc />
    protected override string GetClassNameCore()
    {
        return nameof(InfoBar);
    }

    /// <inheritdoc />
    protected override string? GetNameCore()
    {
        var name = AutomationProperties.GetName(Owner);
        if (!string.IsNullOrEmpty(name))
        {
            return name;
        }

        if (!Owner.IsOpen)
        {
            return FindString(ClosedNotificationResourceKey);
        }

        var parts = new[] { FindString(GetSeverityResourceKey(Owner.Severity)), Owner.Title, Owner.Message };

        return string.Join(separator: ' ', parts.Where(part => !string.IsNullOrEmpty(part)));
    }

    /// <inheritdoc />
    protected override AutomationLiveSetting GetLiveSettingCore()
    {
        return Owner.Severity is InfoBarSeverity.Error or InfoBarSeverity.Warning ? AutomationLiveSetting.Assertive : AutomationLiveSetting.Polite;
    }

    /// <inheritdoc />
    protected override bool IsContentElementCore()
    {
        return Owner.IsOpen;
    }

    /// <inheritdoc />
    protected override bool IsControlElementCore()
    {
        return Owner.IsOpen;
    }

    /// <summary>
    ///     Raises the change of the name.
    /// </summary>
    /// <remarks>A live region announces the name.</remarks>
    internal void AnnounceName()
    {
        RaisePropertyChangedEvent(AutomationElementIdentifiers.NameProperty, oldValue: null, GetName());
    }

    /// <summary>
    ///     Gets the key of the resource that names the icon of a severity.
    /// </summary>
    /// <param name="severity">The severity of the info bar.</param>
    /// <returns>The resource key, such as <c>InfoBarIconSeverityErrorName</c>.</returns>
    internal static string GetSeverityResourceKey(InfoBarSeverity severity)
    {
        return severity switch
        {
            InfoBarSeverity.Success => "InfoBarIconSeveritySuccessName",
            InfoBarSeverity.Warning => "InfoBarIconSeverityWarningName",
            InfoBarSeverity.Error => "InfoBarIconSeverityErrorName",
            _ => "InfoBarIconSeverityInformationalName"
        };
    }

    private string? FindString(string resourceKey)
    {
        return Owner.TryFindResource(resourceKey, out var value) ? value as string : null;
    }
}
