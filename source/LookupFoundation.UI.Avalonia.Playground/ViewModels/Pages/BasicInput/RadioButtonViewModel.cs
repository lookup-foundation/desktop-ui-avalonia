using Avalonia.Layout;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

/// <summary>
///     Represents the view model of the radio button page: the options of the group example and the XAML of each example.
/// </summary>
[UsedImplicitly]
public sealed partial class RadioButtonViewModel : ObservableObject
{
    /// <summary>
    ///     The radio buttons of the description example: the frequency, the line under it, and whether the button is checked at start.
    /// </summary>
    private static readonly (string Text, string Description, bool IsChecked)[] Frequencies =
    [
        ("Daily", "Runs every night at 2:00", false),
        ("Weekly", "Runs on Sunday night", true),
        ("Manually", "Runs when you start it", false)
    ];

    /// <summary>
    ///     The radio buttons of the group example: the size and whether the button is checked at start.
    /// </summary>
    private static readonly (string Text, bool IsChecked)[] Sizes = [("Small", false), ("Medium", true), ("Large", false)];

    /// <summary>
    ///     Gets the XAML of the example whose radio buttons show a description under their text.
    /// </summary>
    public static string DescriptionXaml { get; } = XamlSnippet.WriteElement("StackPanel", [], Frequencies.Select(FrequencyXaml));

    /// <summary>
    ///     Gets the orientations the group example offers.
    /// </summary>
    public IReadOnlyList<Orientation> Orientations { get; } = [Orientation.Vertical, Orientation.Horizontal];

    /// <summary>
    ///     Gets or sets the axis along which the group example arranges its radio buttons.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(GroupXaml), nameof(GroupSpacing))]
    public partial Orientation Orientation { get; set; } = Orientation.Vertical;

    /// <summary>
    ///     Gets or sets a value indicating whether the radio buttons of the group example are enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(GroupXaml))]
    public partial bool IsGroupEnabled { get; set; } = true;

    /// <summary>
    ///     Gets the space in pixels between the radio buttons of the group example: none in a column, where each radio button is 32 pixels tall, and 16 pixels in a row.
    /// </summary>
    public double GroupSpacing => Orientation == Orientation.Horizontal ? 16 : 0;

    /// <summary>
    ///     Gets the XAML of the group example with the current options.
    /// </summary>
    public string GroupXaml
    {
        get
        {
            var radioButtons = Sizes.Select(size => XamlSnippet.WriteElement("RadioButton",
            [
                ("GroupName", "Size"),
                ("Content", size.Text),
                XamlSnippet.Attribute("IsEnabled", IsGroupEnabled, defaultValue: true),
                XamlSnippet.Attribute("IsChecked", size.IsChecked, defaultValue: false)
            ]));

            return XamlSnippet.WriteElement("StackPanel",
                [
                    XamlSnippet.Attribute("Orientation", Orientation, Orientation.Vertical),
                    ("Spacing", Orientation == Orientation.Horizontal ? "16" : null)
                ],
                radioButtons);
        }
    }

    private static string FrequencyXaml((string Text, string Description, bool IsChecked) frequency)
    {
        var text = XamlSnippet.WriteElement("TextBlock", [("Text", frequency.Text)]);
        var description = XamlSnippet.WriteElement("TextBlock",
        [
            ("Theme", "{StaticResource CaptionTextBlockStyle}"),
            ("Foreground", "{DynamicResource TextFillColorSecondaryBrush}"),
            ("Text", frequency.Description)
        ]);

        return XamlSnippet.WriteElement("RadioButton",
            [
                ("GroupName", "Backup"),
                XamlSnippet.Attribute("IsChecked", frequency.IsChecked, defaultValue: false)
            ],
            XamlSnippet.WriteElement("StackPanel", [], $"{text}\n{description}"));
    }
}
