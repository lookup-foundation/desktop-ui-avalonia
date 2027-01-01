using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

/// <summary>
///     Represents the view model of the toggle button page: the options of the first example and the XAML of each example.
/// </summary>
[UsedImplicitly]
public sealed partial class ToggleButtonViewModel : ObservableObject
{
    /// <summary>
    ///     The style of a toggle button without a style class.
    /// </summary>
    public const string DefaultStyle = "Default";

    /// <summary>
    ///     The toggle buttons of the toolbar example: the name of the format, its symbol, and whether the button is checked at start.
    /// </summary>
    private static readonly (string Name, string Symbol, bool IsChecked)[] Formats =
    [
        ("Bold", "TextBold", true),
        ("Italic", "TextItalic", false),
        ("Underline", "TextUnderline", false)
    ];

    /// <summary>
    ///     Gets the XAML of the toolbar example: a row of toggle buttons with only an icon.
    /// </summary>
    public static string ToolbarXaml { get; } = XamlSnippet.WriteElement("StackPanel",
        [("Orientation", "Horizontal"), ("Spacing", "4")],
        Formats.Select(format => XamlSnippet.WriteElement("ToggleButton",
            [
                ("Classes", "subtle icon"),
                ("ToolTip.Tip", format.Name),
                ("AutomationProperties.Name", format.Name),
                XamlSnippet.Attribute("IsChecked", format.IsChecked, defaultValue: false)
            ],
            XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", format.Symbol)]))));

    /// <summary>
    ///     Gets the styles that the first example offers: the default style and the style classes of the toggle button.
    /// </summary>
    public IReadOnlyList<string> Styles { get; } = [DefaultStyle, "subtle", "transparent"];

    /// <summary>
    ///     Gets or sets the content of the standard toggle button.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial string StandardContent { get; set; } = "Mute";

    /// <summary>
    ///     Gets or sets the style of the standard toggle button: <see cref="DefaultStyle" />, or the name of a style class.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml), nameof(IsStandardSubtle), nameof(IsStandardTransparent))]
    public partial string StandardStyle { get; set; } = DefaultStyle;

    /// <summary>
    ///     Gets or sets a value indicating whether the standard toggle button cycles through the indeterminate state.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial bool IsStandardThreeState { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the standard toggle button is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial bool IsStandardEnabled { get; set; } = true;

    /// <summary>
    ///     Gets a value indicating whether the standard toggle button has the subtle class of a button without a frame.
    /// </summary>
    public bool IsStandardSubtle => StandardStyle == "subtle";

    /// <summary>
    ///     Gets a value indicating whether the standard toggle button has the transparent class of a button that looks like a text.
    /// </summary>
    public bool IsStandardTransparent => StandardStyle == "transparent";

    /// <summary>
    ///     Gets the XAML of the standard toggle button with the current options.
    /// </summary>
    /// <remarks>The XAML omits the class of the <see cref="DefaultStyle" />.</remarks>
    public string StandardXaml => XamlSnippet.WriteElement("ToggleButton",
    [
        ("Classes", StandardStyle == DefaultStyle ? null : StandardStyle),
        ("Content", StandardContent),
        XamlSnippet.Attribute("IsThreeState", IsStandardThreeState, defaultValue: false),
        XamlSnippet.Attribute("IsEnabled", IsStandardEnabled, defaultValue: true)
    ]);
}
