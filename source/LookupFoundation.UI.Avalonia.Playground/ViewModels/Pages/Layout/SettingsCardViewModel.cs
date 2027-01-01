using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Humanizer;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

/// <summary>
///     Represents the view model of the settings card page: the options of the configurable example, the XAML of each example, and the output of the clicks.
/// </summary>
[UsedImplicitly]
public sealed partial class SettingsCardViewModel : ObservableObject
{
    /// <summary>
    ///     The width of the example at start.
    /// </summary>
    private const int DefaultWidth = 520;

    /// <summary>
    ///     The width in pixels below which a card moves its content under the header by default.
    /// </summary>
    private const double DefaultWrapThreshold = 476;

    /// <summary>
    ///     The width in pixels below which a card hides its header icon by default.
    /// </summary>
    private const double DefaultWrapNoIconThreshold = 286;

    /// <summary>
    ///     The description that the example shows under its header while <see cref="HasDescription" /> is <see langword="true" />.
    /// </summary>
    private const string CardDescription = "Choose light, dark, or the system setting";

    /// <summary>
    ///     The number of clicks on the configurable example.
    /// </summary>
    private int _clickCount;

    /// <summary>
    ///     Initializes a new instance of the <see cref="SettingsCardViewModel" /> class with the values of the examples drawn from the sample data.
    /// </summary>
    public SettingsCardViewModel()
    {
        var faker = SampleFaker.Create();
        var freeSpace = faker.Random.Long((long)8.Gigabytes().Bytes, (long)200.Gigabytes().Bytes);
        FreeSpace = $"{freeSpace.Bytes().Humanize("0")} free";
        SignatureName = faker.Name.FullName();
        AppVersion = faker.System.Semver();
    }

    /// <summary>
    ///     Gets the content alignments the example offers.
    /// </summary>
    public IReadOnlyList<SettingsCardContentAlignment> ContentAlignments { get; } = Enum.GetValues<SettingsCardContentAlignment>();

    /// <summary>
    ///     Gets the themes the content of the example offers.
    /// </summary>
    public IReadOnlyList<string> Themes { get; } = ["Light", "Dark", "Use system setting"];

    /// <summary>
    ///     Gets the free space the storage card of the clickable example shows, such as <c>24 GB free</c>.
    /// </summary>
    public string FreeSpace { get; }

    /// <summary>
    ///     Gets the name in the signature box of the alignment example.
    /// </summary>
    public string SignatureName { get; }

    /// <summary>
    ///     Gets the version the settings page example shows, such as <c>2.4.1</c>.
    /// </summary>
    public string AppVersion { get; }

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
    ///     Gets or sets a value indicating whether the example reacts to a click.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial bool IsClickEnabled { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the example is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial bool IsEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets where the example places its content.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial SettingsCardContentAlignment ContentAlignment { get; set; } = SettingsCardContentAlignment.Right;

    /// <summary>
    ///     Gets or sets the largest width of the example in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial double Width { get; set; } = DefaultWidth;

    /// <summary>
    ///     Gets or sets the width in pixels below which the example moves its content under the header.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial double WrapThreshold { get; set; } = DefaultWrapThreshold;

    /// <summary>
    ///     Gets or sets the width in pixels below which the example hides its header icon.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial double WrapNoIconThreshold { get; set; } = DefaultWrapNoIconThreshold;

    /// <summary>
    ///     Gets or sets the position of the font size slider in the settings page example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RoundedFontSize), nameof(PageXaml))]
    public partial double FontSize { get; set; } = 13;

    /// <summary>
    ///     Gets the font size in the settings page example, in whole pixels.
    /// </summary>
    public double RoundedFontSize => Math.Round(FontSize);

    /// <summary>
    ///     Gets the report of the clicks on the example.
    /// </summary>
    /// <value>An empty string until the first click.</value>
    [ObservableProperty]
    public partial string Output { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the report of the latest click on a card of the clickable example.
    /// </summary>
    /// <value>An empty string until the first click.</value>
    [ObservableProperty]
    public partial string ClickableOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the description of the example, or <see langword="null" /> when the example shows none.
    /// </summary>
    public string? Description => HasDescription ? CardDescription : null;

    /// <summary>
    ///     Gets the XAML of the example with the current options.
    /// </summary>
    public string Xaml => XamlSnippet.WriteElement("ui:SettingsCard",
        [
            XamlSnippet.Attribute("MaxWidth", Width, double.NaN),
            ("Header", "Theme"),
            ("Description", Description),
            XamlSnippet.Attribute("ContentAlignment", ContentAlignment, SettingsCardContentAlignment.Right),
            XamlSnippet.Attribute("WrapThreshold", WrapThreshold, DefaultWrapThreshold),
            XamlSnippet.Attribute("WrapNoIconThreshold", WrapNoIconThreshold, DefaultWrapNoIconThreshold),
            XamlSnippet.Attribute("IsClickEnabled", IsClickEnabled, defaultValue: false),
            XamlSnippet.Attribute("IsEnabled", IsEnabled, defaultValue: true),
            ("Command", IsClickEnabled ? "{Binding ClickCommand}" : null)
        ],
        HasHeaderIcon ? WriteHeaderIcon("Color") : null,
        XamlSnippet.WriteElement("ComboBox", [("SelectedIndex", "0")],
            Themes.Select(theme => XamlSnippet.WriteElement("ComboBoxItem", [("Content", theme)]))));

    /// <summary>
    ///     Gets the XAML of the clickable example.
    /// </summary>
    public string ClickableXaml => XamlSnippet.WriteElement("StackPanel", [("Spacing", "4")],
        XamlSnippet.WriteElement("ui:SettingsCard",
            [
                ("Header", "Notifications"),
                ("Description", "Choose which events show a notification"),
                ("IsClickEnabled", "True"),
                ("Command", "{Binding OpenCommand}"),
                ("CommandParameter", "Notifications")
            ],
            WriteHeaderIcon("Alert")),
        XamlSnippet.WriteElement("ui:SettingsCard",
            [
                ("Header", "Online help"),
                ("ActionIconToolTip", "Opens in the browser"),
                ("IsClickEnabled", "True"),
                ("Command", "{Binding OpenCommand}"),
                ("CommandParameter", "Online help")
            ],
            WriteHeaderIcon("QuestionCircle"),
            XamlSnippet.WriteElement("ui:SettingsCard.ActionIcon", [], XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Open")]))),
        XamlSnippet.WriteElement("ui:SettingsCard",
            [
                ("Header", "Storage"),
                ("Description", "See what takes up space on this device"),
                ("IsActionIconVisible", "False"),
                ("IsClickEnabled", "True"),
                ("Command", "{Binding OpenCommand}"),
                ("CommandParameter", "Storage")
            ],
            WriteHeaderIcon("Storage"),
            XamlSnippet.WriteElement("TextBlock", [("Foreground", "{DynamicResource TextFillColorSecondaryBrush}"), ("Text", FreeSpace)])));

    /// <summary>
    ///     Gets the XAML of the alignment example.
    /// </summary>
    public string AlignmentXaml => XamlSnippet.WriteElement("StackPanel", [("Spacing", "4")],
        XamlSnippet.WriteElement("ui:SettingsCard",
            [
                ("HorizontalContentAlignment", "Stretch"),
                ("Header", "Signature"),
                ("Description", "Added to the end of every message"),
                ("ContentAlignment", "Vertical")
            ],
            WriteHeaderIcon("Signature"),
            XamlSnippet.WriteElement("TextBox", [("Height", "64"), ("AcceptsReturn", "True"), ("Text", SignatureName)])),
        XamlSnippet.WriteElement("ui:SettingsCard", [("ContentAlignment", "Left")],
            XamlSnippet.WriteElement("CheckBox", [("Content", "Show the tips on startup"), ("IsChecked", "True")])));

    /// <summary>
    ///     Gets the XAML of the settings page example.
    /// </summary>
    public string PageXaml => XamlSnippet.WriteElement("StackPanel", [("Spacing", "4")],
        WriteSection("Appearance", "1,0,0,6"),
        XamlSnippet.WriteElement("ui:SettingsCard", [("Header", $"Font size: {RoundedFontSize}"), ("Description", "Text size in the editor")],
            WriteHeaderIcon("TextFont"),
            XamlSnippet.WriteElement("Slider", [("Minimum", "10"), ("Maximum", "20"), ("TickFrequency", "1"), ("TickPlacement", "BottomRight"), XamlSnippet.Attribute("Value", RoundedFontSize, double.NaN)])),
        XamlSnippet.WriteElement("ui:SettingsCard", [("Header", "Compact mode"), ("Description", "Show more content on the screen")],
            WriteHeaderIcon("ArrowMinimize"),
            XamlSnippet.WriteElement("ToggleSwitch", [])),
        WriteSection("About", "1,30,0,6"),
        XamlSnippet.WriteElement("ui:SettingsCard", [("Header", "Version"), ("Description", "Include the version in a support request")],
            WriteHeaderIcon("Info"),
            XamlSnippet.WriteElement("TextBlock", [("Foreground", "{DynamicResource TextFillColorSecondaryBrush}"), ("Text", AppVersion)])));

    private static string WriteHeaderIcon(string symbol)
    {
        return XamlSnippet.WriteElement("ui:SettingsCard.HeaderIcon", [], XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", symbol)]));
    }

    private static string WriteSection(string text, string margin)
    {
        return XamlSnippet.WriteElement("TextBlock", [("Theme", "{StaticResource BodyStrongTextBlockStyle}"), ("Margin", margin), ("Text", text)]);
    }

    [RelayCommand]
    private void Click()
    {
        _clickCount++;
        Output = $"Clicked {"time".ToQuantity(_clickCount)}";
    }

    [RelayCommand]
    private void Open(string header)
    {
        ClickableOutput = $"Opened {header}";
    }
}
