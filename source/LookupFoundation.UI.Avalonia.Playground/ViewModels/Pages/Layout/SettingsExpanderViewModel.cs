using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

/// <summary>
///     Represents the view model of the settings expander page: the options of the configurable example, the settings of the items source example, and the XAML of each example.
/// </summary>
[UsedImplicitly]
public sealed partial class SettingsExpanderViewModel : ObservableObject
{
    /// <summary>
    ///     Gets the settings that the items source example shows as nested cards.
    /// </summary>
    public IReadOnlyList<SettingsOption> Options { get; } =
    [
        new() { Header = "Notifications", Description = "Show banners for new messages" },
        new() { Header = "Sounds", Description = "Play a sound for new messages" },
        new() { Header = "Badges", Description = "Show the number of unread messages" }
    ];

    /// <summary>
    ///     Gets or sets a value indicating whether the example shows its header icon.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial bool HasHeaderIcon { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the example shows its description.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml), nameof(Description))]
    public partial bool HasDescription { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the example shows its nested settings.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial bool IsExpanded { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the example is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial bool IsEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the example shows an element above its nested settings.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial bool HasItemsHeader { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the example shows an element below its nested settings.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial bool HasItemsFooter { get; set; }

    /// <summary>
    ///     Gets the message of the info bar above the nested settings of the example, with the time of the next backup drawn from the sample data.
    /// </summary>
    public string NextBackupMessage { get; } = $"The next backup starts at {SampleFaker.Create().Random.Int(min: 17, max: 23)}:00";

    /// <summary>
    ///     Gets the description of the example, or <see langword="null" /> when the example shows none.
    /// </summary>
    public string? Description => HasDescription ? "Copy your files to a second drive every day" : null;

    /// <summary>
    ///     Gets the XAML of the example with the current options.
    /// </summary>
    public string Xaml => XamlSnippet.WriteElement("ui:SettingsExpander",
        [
            ("Header", "Backups"),
            ("Description", Description),
            XamlSnippet.Attribute("IsExpanded", IsExpanded, defaultValue: false),
            XamlSnippet.Attribute("IsEnabled", IsEnabled, defaultValue: true)
        ],
        HasHeaderIcon
            ? XamlSnippet.WriteElement("ui:SettingsExpander.HeaderIcon", [], XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Storage")]))
            : null,
        XamlSnippet.WriteElement("ToggleSwitch", [("IsChecked", "True")]),
        HasItemsHeader
            ? XamlSnippet.WriteElement("ui:SettingsExpander.ItemsHeader", [],
                XamlSnippet.WriteElement("ui:InfoBar",
                [
                    ("CornerRadius", "0"),
                    ("BorderThickness", "0"),
                    ("IsClosable", "False"),
                    ("IsOpen", "True"),
                    ("Message", NextBackupMessage)
                ]))
            : null,
        XamlSnippet.WriteElement("ui:SettingsExpander.Items", [],
            XamlSnippet.WriteElement("ui:SettingsCard", [("Header", "Include hidden files")], XamlSnippet.WriteElement("CheckBox", [("IsChecked", "True")])),
            XamlSnippet.WriteElement("ui:SettingsCard", [("Header", "Backup history"), ("IsClickEnabled", "True")])),
        HasItemsFooter
            ? XamlSnippet.WriteElement("ui:SettingsExpander.ItemsFooter", [],
                XamlSnippet.WriteElement("HyperlinkButton", [("Margin", "{DynamicResource SettingsExpanderItemPadding}"), ("Content", "Learn more about backups")]))
            : null);

    /// <summary>
    ///     Gets the XAML of the items source example.
    /// </summary>
    public string ItemsSourceXaml { get; } = XamlSnippet.WriteElement("ui:SettingsExpander",
        [
            ("Header", "Messages"),
            ("Description", "Choose how new messages get your attention"),
            ("ItemsSource", "{Binding Options}")
        ],
        XamlSnippet.WriteElement("ui:SettingsExpander.HeaderIcon", [], XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Mail")])),
        XamlSnippet.WriteElement("ui:SettingsExpander.ItemTemplate", [],
            XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "models:SettingsOption")],
                XamlSnippet.WriteElement("ui:SettingsCard", [("Header", "{Binding Header}"), ("Description", "{Binding Description}")],
                    XamlSnippet.WriteElement("ToggleSwitch", [("IsChecked", "True")])))));
}
