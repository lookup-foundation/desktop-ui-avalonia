using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

/// <summary>
///     Represents the view model of the group box page: the options of each example and the XAML they produce.
/// </summary>
[UsedImplicitly]
public sealed partial class GroupBoxViewModel : ObservableObject
{
    /// <summary>
    ///     Gets or sets the text above the options of the group box.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeaderXaml))]
    public partial string Header { get; set; } = "Delivery";

    /// <summary>
    ///     Gets or sets a value indicating whether the options of the group box are enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeaderXaml))]
    public partial bool IsHeaderExampleEnabled { get; set; } = true;

    /// <summary>
    ///     Gets the XAML of the group box with a text header with the current options.
    /// </summary>
    public string HeaderXaml => XamlSnippet.WriteElement("GroupBox",
        [
            ("Header", string.IsNullOrEmpty(Header) ? null : Header),
            XamlSnippet.Attribute("IsEnabled", IsHeaderExampleEnabled, defaultValue: true)
        ],
        XamlSnippet.WriteElement("StackPanel", [("Spacing", "8")],
            XamlSnippet.WriteElement("RadioButton", [("Content", "Standard"), ("IsChecked", "True")]),
            XamlSnippet.WriteElement("RadioButton", [("Content", "Express")]),
            XamlSnippet.WriteElement("RadioButton", [("Content", "Pick up at the store")])));

    /// <summary>
    ///     Gets the XAML of the group box with an icon in its header.
    /// </summary>
    public string IconHeaderXaml { get; } = XamlSnippet.WriteElement("GroupBox", [],
        XamlSnippet.WriteElement("GroupBox.Header", [],
            XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "8")],
                XamlSnippet.WriteElement("ui:SymbolIcon", [("FontSize", "20"), ("Symbol", "Mail")]),
                XamlSnippet.WriteElement("TextBlock", [("Text", "Email")]))),
        XamlSnippet.WriteElement("StackPanel", [("Spacing", "8")],
            XamlSnippet.WriteElement("CheckBox", [("Content", "Show a preview of each message"), ("IsChecked", "True")]),
            XamlSnippet.WriteElement("CheckBox", [("Content", "Mark a message as read when you open it")])));
}
