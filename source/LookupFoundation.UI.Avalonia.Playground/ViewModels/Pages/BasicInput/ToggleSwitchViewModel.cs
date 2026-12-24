using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

/// <summary>
///     Represents the view model of the toggle switch page: the options of the first example and the XAML of each example.
/// </summary>
[UsedImplicitly]
public sealed partial class ToggleSwitchViewModel : ObservableObject
{
    /// <summary>
    ///     The default text of the toggle switch while it is on.
    /// </summary>
    /// <remarks>The XAML omits the default text.</remarks>
    private const string DefaultOnContent = "On";

    /// <summary>
    ///     The default text of the toggle switch while it is off.
    /// </summary>
    /// <remarks>The XAML omits the default text.</remarks>
    private const string DefaultOffContent = "Off";

    /// <summary>
    ///     Gets the paragraph that the setting example wraps.
    /// </summary>
    public string Paragraph { get; } = SampleFaker.Create().Lorem.Paragraph(4);

    /// <summary>
    ///     Gets the XAML of the setting example, whose toggle switch applies its setting at once.
    /// </summary>
    public string SettingXaml => XamlSnippet.WriteElement("StackPanel", [("Spacing", "12")],
        XamlSnippet.WriteElement("ToggleSwitch", [("Content", "Wrap long lines"), ("IsChecked", "{Binding IsWrapEnabled}")]),
        XamlSnippet.WriteElement("TextBlock",
        [
            ("TextWrapping", "{Binding TextWrapping}"),
            ("TextTrimming", "CharacterEllipsis"),
            ("Text", Paragraph)
        ]));

    /// <summary>
    ///     Gets or sets the header above the standard toggle switch.
    /// </summary>
    /// <value>An empty string removes the header.</value>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml), nameof(StandardHeader))]
    public partial string Header { get; set; } = "Notifications";

    /// <summary>
    ///     Gets or sets the text next to the standard toggle switch while it is on.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial string OnContent { get; set; } = DefaultOnContent;

    /// <summary>
    ///     Gets or sets the text next to the standard toggle switch while it is off.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial string OffContent { get; set; } = DefaultOffContent;

    /// <summary>
    ///     Gets or sets a value indicating whether the standard toggle switch is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial bool IsStandardEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the setting example wraps its paragraph.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TextWrapping))]
    public partial bool IsWrapEnabled { get; set; } = true;

    /// <summary>
    ///     Gets the header of the standard toggle switch.
    /// </summary>
    /// <value><see langword="null" /> removes the header row when <see cref="Header" /> is empty.</value>
    public string? StandardHeader => string.IsNullOrEmpty(Header) ? null : Header;

    /// <summary>
    ///     Gets the XAML of the standard toggle switch with the current options.
    /// </summary>
    /// <remarks>The XAML omits the default texts of the states, <c>On</c> and <c>Off</c>.</remarks>
    public string StandardXaml => XamlSnippet.WriteElement("ToggleSwitch",
    [
        ("Content", StandardHeader),
        XamlSnippet.Attribute("OnContent", OnContent, DefaultOnContent),
        XamlSnippet.Attribute("OffContent", OffContent, DefaultOffContent),
        XamlSnippet.Attribute("IsEnabled", IsStandardEnabled, defaultValue: true),
        ("IsChecked", "True")
    ]);

    /// <summary>
    ///     Gets the wrapping of the paragraph of the setting example.
    /// </summary>
    public TextWrapping TextWrapping => IsWrapEnabled ? TextWrapping.Wrap : TextWrapping.NoWrap;
}
