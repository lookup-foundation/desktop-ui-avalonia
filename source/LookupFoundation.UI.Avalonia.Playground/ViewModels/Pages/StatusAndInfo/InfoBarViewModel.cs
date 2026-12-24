using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Humanizer;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.StatusAndInfo;

/// <summary>
///     Represents the view model of the info bar page: the options of each example, the XAML they produce, and the output of the close and the action.
/// </summary>
[UsedImplicitly]
public sealed partial class InfoBarViewModel : ObservableObject
{
    /// <summary>
    ///     The action of the action example that is a button.
    /// </summary>
    public const string ButtonAction = "Button";

    /// <summary>
    ///     The action of the action example that is a hyperlink button.
    /// </summary>
    public const string HyperlinkAction = "HyperlinkButton";

    /// <summary>
    ///     The number of clicks on the action of the action example.
    /// </summary>
    private int _actionClickCount;

    /// <summary>
    ///     Gets the severities the example offers.
    /// </summary>
    public IReadOnlyList<InfoBarSeverity> Severities { get; } = Enum.GetValues<InfoBarSeverity>();

    /// <summary>
    ///     Gets the kinds of action button the action example offers.
    /// </summary>
    public IReadOnlyList<string> ActionKinds { get; } = [ButtonAction, HyperlinkAction];

    /// <summary>
    ///     Gets or sets a value indicating whether the info bar is open.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial bool IsOpen { get; set; } = true;

    /// <summary>
    ///     Gets or sets the severity of the info bar.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial InfoBarSeverity Severity { get; set; } = InfoBarSeverity.Informational;

    /// <summary>
    ///     Gets or sets the title of the info bar.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial string Title { get; set; } = "Sync paused";

    /// <summary>
    ///     Gets or sets the message of the info bar.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial string Message { get; set; } = "The app saves your changes on this device. It syncs them when the connection returns.";

    /// <summary>
    ///     Gets or sets a value indicating whether the info bar shows its close button.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial bool IsClosable { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the info bar shows its icon.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial bool IsIconVisible { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the info bar shows its own icon in place of the icon of its severity.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial bool HasCustomIcon { get; set; }

    /// <summary>
    ///     Gets the report of the last close of the info bar.
    /// </summary>
    /// <value>An empty string until the info bar first closes.</value>
    [ObservableProperty]
    public partial string Output { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the kind of action button of the action example: <see cref="ButtonAction" /> or <see cref="HyperlinkAction" />.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsButtonAction), nameof(IsHyperlinkAction), nameof(ActionXaml))]
    public partial string ActionKind { get; set; } = ButtonAction;

    /// <summary>
    ///     Gets or sets the message of the action example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ActionXaml))]
    public partial string ActionMessage { get; set; } = "The file changed on another device.";

    /// <summary>
    ///     Gets the report of the clicks on the action button.
    /// </summary>
    /// <value>An empty string until the first click.</value>
    [ObservableProperty]
    public partial string ActionOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the title of the content example.
    /// </summary>
    /// <remarks>Without a title and a message, the content moves up to the row of the icon.</remarks>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ContentXaml))]
    public partial string ContentTitle { get; set; } = "Uploading";

    /// <summary>
    ///     Gets or sets the message of the content example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ContentXaml))]
    public partial string ContentMessage { get; set; } = "3 of 8 files are uploaded.";

    /// <summary>
    ///     Gets a value indicating whether the action of the action example is a button.
    /// </summary>
    public bool IsButtonAction => ActionKind == ButtonAction;

    /// <summary>
    ///     Gets a value indicating whether the action of the action example is a hyperlink button.
    /// </summary>
    public bool IsHyperlinkAction => ActionKind == HyperlinkAction;

    /// <summary>
    ///     Gets the XAML of the info bar with the current options.
    /// </summary>
    public string Xaml => XamlSnippet.WriteElement("ui:InfoBar",
        [
            XamlSnippet.Attribute("IsOpen", IsOpen, defaultValue: false),
            XamlSnippet.Attribute("Severity", Severity, InfoBarSeverity.Informational),
            ("Title", Title),
            ("Message", Message),
            XamlSnippet.Attribute("IsClosable", IsClosable, defaultValue: true),
            XamlSnippet.Attribute("IsIconVisible", IsIconVisible, defaultValue: true),
            ("Closed", "OnInfoBarClosed")
        ],
        HasCustomIcon ? XamlSnippet.WriteElement("ui:InfoBar.Icon", [], XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "CloudOff")])) : null);

    /// <summary>
    ///     Gets the XAML of the action example with the current options.
    /// </summary>
    public string ActionXaml => XamlSnippet.WriteElement("ui:InfoBar",
        [
            ("IsOpen", "True"),
            ("Severity", "Warning"),
            ("Title", "Newer version"),
            ("Message", ActionMessage),
            ("IsClosable", "False")
        ],
        XamlSnippet.WriteElement("ui:InfoBar.ActionButton", [],
            XamlSnippet.WriteElement(ActionKind, [("Content", "Reload"), ("Command", "{Binding ReloadCommand}")])));

    /// <summary>
    ///     Gets the XAML of the content example with the current options.
    /// </summary>
    public string ContentXaml => XamlSnippet.WriteElement("ui:InfoBar",
        [
            ("IsOpen", "True"),
            ("Title", string.IsNullOrEmpty(ContentTitle) ? null : ContentTitle),
            ("Message", string.IsNullOrEmpty(ContentMessage) ? null : ContentMessage),
            ("IsClosable", "False")
        ],
        XamlSnippet.WriteElement("ProgressBar", [("Margin", "0,0,0,16"), ("Value", "38")]));

    /// <summary>
    ///     Reports a close of the info bar of the first example.
    /// </summary>
    /// <param name="reason">The reason the info bar closed.</param>
    public void ReportClose(InfoBarCloseReason reason)
    {
        Output = $"Close reason: {reason}";
    }

    [RelayCommand]
    private void Reload()
    {
        _actionClickCount++;
        ActionOutput = $"Clicked {"time".ToQuantity(_actionClickCount)}";
    }
}
