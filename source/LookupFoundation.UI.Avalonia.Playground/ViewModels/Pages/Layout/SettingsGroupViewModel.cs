using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

/// <summary>
///     Represents the view model of the settings group page: the options of the first example, the settings of the examples, and the XAML of each example.
/// </summary>
[UsedImplicitly]
public sealed partial class SettingsGroupViewModel : ObservableObject
{
    /// <summary>
    ///     Gets the settings that the items source example shows as rows.
    /// </summary>
    public IReadOnlyList<SettingsOption> Options { get; } =
    [
        new() { Header = "Notifications", Description = "Show banners for new messages" },
        new() { Header = "Sounds", Description = "Play a sound for new messages" },
        new() { Header = "Badges", Description = "Show the number of unread messages" }
    ];

    /// <summary>
    ///     Gets or sets a value indicating whether the first example shows its header.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml), nameof(Header))]
    public partial bool HasHeader { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the first example shows its description.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml), nameof(Description))]
    public partial bool HasDescription { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the first example is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial bool IsEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the reminder of the example with a dependent setting is on.
    /// </summary>
    [ObservableProperty]
    public partial bool HasReminder { get; set; }

    /// <summary>
    ///     Gets the header of the first example, or <see langword="null" /> when the example shows none.
    /// </summary>
    public string? Header => HasHeader ? "Window" : null;

    /// <summary>
    ///     Gets the description of the first example, or <see langword="null" /> when the example shows none.
    /// </summary>
    public string? Description => HasDescription ? "Applies to every window of the app" : null;

    /// <summary>
    ///     Gets the XAML of the first example with the current options.
    /// </summary>
    public string Xaml => XamlSnippet.WriteElement("ui:SettingsGroup",
        [
            ("Header", Header),
            ("Description", Description),
            XamlSnippet.Attribute("IsEnabled", IsEnabled, defaultValue: true)
        ],
        XamlSnippet.WriteElement("ui:SettingsCard", [("Header", "Always on top")],
            XamlSnippet.WriteElement("ToggleSwitch", [])),
        XamlSnippet.WriteElement("ui:SettingsCard", [("Header", "Opening size"), ("Description", "The size of a window when it opens")],
            XamlSnippet.WriteElement("ComboBox", [("SelectedIndex", "0")],
                XamlSnippet.WriteElement("ComboBoxItem", [("Content", "Last size")]),
                XamlSnippet.WriteElement("ComboBoxItem", [("Content", "Full screen")]))),
        XamlSnippet.WriteElement("ui:SettingsCard", [("Header", "Keyboard shortcuts"), ("IsClickEnabled", "True")]));

    /// <summary>
    ///     Gets the XAML of the items source example.
    /// </summary>
    public string ItemsSourceXaml { get; } = XamlSnippet.WriteElement("ui:SettingsGroup", [("Header", "Messages"), ("ItemsSource", "{Binding Options}")],
        XamlSnippet.WriteElement("ui:SettingsGroup.ItemTemplate", [],
            XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "models:SettingsOption")],
                XamlSnippet.WriteElement("ui:SettingsCard", [("Header", "{Binding Header}"), ("Description", "{Binding Description}")],
                    XamlSnippet.WriteElement("ToggleSwitch", [("IsChecked", "True")])))));

    /// <summary>
    ///     Gets the XAML of the example with a dependent setting.
    /// </summary>
    public string DependentSettingXaml { get; } = XamlSnippet.WriteElement("ui:SettingsGroup", [("Header", "Breaks")],
        XamlSnippet.WriteElement("ui:SettingsCard", [("Header", "Remind me to take a break")],
            XamlSnippet.WriteElement("ToggleSwitch", [("IsChecked", "{Binding HasReminder}")])),
        XamlSnippet.WriteElement("ui:SettingsCard", [("Header", "Time between breaks"), ("IsVisible", "{Binding HasReminder}")],
            XamlSnippet.WriteElement("ComboBox", [("SelectedIndex", "0")],
                XamlSnippet.WriteElement("ComboBoxItem", [("Content", "30 minutes")]),
                XamlSnippet.WriteElement("ComboBoxItem", [("Content", "1 hour")]))),
        XamlSnippet.WriteElement("ui:SettingsCard", [("Header", "Show the length of my workday")],
            XamlSnippet.WriteElement("ToggleSwitch", [])));

    /// <summary>
    ///     Gets the XAML of the example with a settings expander.
    /// </summary>
    public string ExpanderXaml { get; } = XamlSnippet.WriteElement("ui:SettingsGroup", [("Header", "Files")],
        XamlSnippet.WriteElement("ui:SettingsCard", [("Header", "Save changes automatically")],
            XamlSnippet.WriteElement("ToggleSwitch", [("IsChecked", "True")])),
        XamlSnippet.WriteElement("ui:SettingsExpander", [("Header", "Backups"), ("Description", "A copy of every file on a second drive")],
            XamlSnippet.WriteElement("ToggleSwitch", [("IsChecked", "True")]),
            XamlSnippet.WriteElement("ui:SettingsExpander.Items", [],
                XamlSnippet.WriteElement("ui:SettingsCard", [("Header", "Include hidden files")], XamlSnippet.WriteElement("CheckBox", [("IsChecked", "True")])),
                XamlSnippet.WriteElement("ui:SettingsCard", [("Header", "Backup history"), ("IsClickEnabled", "True")]))));

    /// <summary>
    ///     Gets the XAML of the example without a surface.
    /// </summary>
    public string SubtleXaml { get; } = XamlSnippet.WriteElement("ui:SettingsGroup", [("Classes", "subtle"), ("Header", "Storage"), ("Description", "Deleted files use space for 30 days")],
        XamlSnippet.WriteElement("UniformGrid", [("Columns", "3"), ("ColumnSpacing", "8")],
            WriteCard("Photos", "12 GB"),
            WriteCard("Documents", "3 GB"),
            WriteCard("Deleted files", "1 GB")));

    private static string WriteCard(string footer, string size)
    {
        return XamlSnippet.WriteElement("ui:Card", [("Footer", footer)],
            XamlSnippet.WriteElement("TextBlock", [("Theme", "{StaticResource SubtitleTextBlockStyle}"), ("Text", size)]));
    }
}
