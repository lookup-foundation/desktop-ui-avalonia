using System.Globalization;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Humanizer;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

/// <summary>
///     Represents the view model of the button page: the options of each example, the XAML they produce, and the output of the clicks.
/// </summary>
[UsedImplicitly]
public sealed partial class ButtonViewModel : ObservableObject
{
    /// <summary>
    ///     The style of a button without a style class.
    /// </summary>
    public const string DefaultStyle = "Default";

    /// <summary>
    ///     The placement of an icon before the text of a button.
    /// </summary>
    public const string IconBeforeText = "Before the text";

    /// <summary>
    ///     The placement of an icon after the text of a button.
    /// </summary>
    public const string IconAfterText = "After the text";

    /// <summary>
    ///     The placement of an icon without text, named by a tooltip.
    /// </summary>
    public const string IconOnly = "Icon only";

    /// <summary>
    ///     The label of the icon example: the text beside the icon, or the tooltip and the automation name of a button without text.
    /// </summary>
    private const string IconLabel = "Download";

    /// <summary>
    ///     Gets the styles the first example offers: the default style and the style classes of the button.
    /// </summary>
    public IReadOnlyList<string> Styles { get; } = [DefaultStyle, "accent", "subtle", "transparent", "danger"];

    /// <summary>
    ///     Gets the click modes the first example offers.
    /// </summary>
    public IReadOnlyList<ClickMode> ClickModes { get; } = [ClickMode.Release, ClickMode.Press];

    /// <summary>
    ///     Gets the placements the icon example offers.
    /// </summary>
    public IReadOnlyList<string> IconPlacements { get; } = [IconBeforeText, IconAfterText, IconOnly];

    /// <summary>
    ///     Gets or sets the content of the button of the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial string StandardContent { get; set; } = "Send";

    /// <summary>
    ///     Gets or sets the style of the button of the first example: <see cref="DefaultStyle" />, or the name of a style class.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml), nameof(IsStandardAccent), nameof(IsStandardSubtle), nameof(IsStandardTransparent), nameof(IsStandardDanger))]
    public partial string StandardStyle { get; set; } = DefaultStyle;

    /// <summary>
    ///     Gets or sets the moment of a click of the button of the first example: the release or the press.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial ClickMode StandardClickMode { get; set; } = ClickMode.Release;

    /// <summary>
    ///     Gets or sets a value indicating whether the button of the first example is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial bool IsStandardEnabled { get; set; } = true;

    /// <summary>
    ///     Gets the number of clicks on the button of the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardOutput))]
    public partial int StandardClickCount { get; private set; }

    /// <summary>
    ///     Gets or sets the placement of the icon of the icon example: one of <see cref="IconPlacements" />.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IconXaml), nameof(IsLeadingIconVisible), nameof(IsTrailingIconVisible), nameof(IsIconLabelVisible), nameof(IconToolTip))]
    public partial string IconPlacement { get; set; } = IconBeforeText;

    /// <summary>
    ///     Gets or sets a value indicating whether the icon button has the subtle class of a toolbar action.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IconXaml))]
    public partial bool IsIconSubtle { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the button of the keyboard example clicks on Enter.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(KeyboardXaml))]
    public partial bool IsKeyboardDefault { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the button of the keyboard example clicks on Esc.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(KeyboardXaml))]
    public partial bool IsKeyboardCancel { get; set; }

    /// <summary>
    ///     Gets the number of clicks on the button of the keyboard example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(KeyboardOutput))]
    public partial int KeyboardClickCount { get; private set; }

    /// <summary>
    ///     Gets or sets the time, in milliseconds, that the repeat button waits before it starts to repeat.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RepeatXaml))]
    public partial int RepeatDelay { get; set; } = 300;

    /// <summary>
    ///     Gets or sets the time in milliseconds between the repeats of the repeat button.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RepeatXaml))]
    public partial int RepeatInterval { get; set; } = 100;

    /// <summary>
    ///     Gets the number of commands the repeat button raised.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RepeatOutput))]
    public partial int RepeatCount { get; private set; }

    /// <summary>
    ///     Gets a value indicating whether the button of the first example has the accent class of the primary action.
    /// </summary>
    public bool IsStandardAccent => StandardStyle == "accent";

    /// <summary>
    ///     Gets a value indicating whether the button of the first example has the subtle class of an action without a fill.
    /// </summary>
    public bool IsStandardSubtle => StandardStyle == "subtle";

    /// <summary>
    ///     Gets a value indicating whether the button of the first example has the transparent class of an action that looks like a text.
    /// </summary>
    public bool IsStandardTransparent => StandardStyle == "transparent";

    /// <summary>
    ///     Gets a value indicating whether the button of the first example has the danger class of a destructive action.
    /// </summary>
    public bool IsStandardDanger => StandardStyle == "danger";

    /// <summary>
    ///     Gets the report of the clicks on the button of the first example.
    /// </summary>
    /// <value>An empty string until the first click.</value>
    public string StandardOutput => FormatClicks(StandardClickCount);

    /// <summary>
    ///     Gets the XAML of the button of the first example with the current options.
    /// </summary>
    /// <remarks>The XAML omits the class of the <see cref="DefaultStyle" />.</remarks>
    public string StandardXaml => XamlSnippet.WriteElement("Button",
    [
        ("Classes", StandardStyle == DefaultStyle ? null : StandardStyle),
        ("Content", StandardContent),
        XamlSnippet.Attribute("ClickMode", StandardClickMode, ClickMode.Release),
        XamlSnippet.Attribute("IsEnabled", IsStandardEnabled, defaultValue: true),
        ("Command", "{Binding ClickCommand}")
    ]);

    /// <summary>
    ///     Gets a value indicating whether the icon is before the text.
    /// </summary>
    public bool IsLeadingIconVisible => IconPlacement != IconAfterText;

    /// <summary>
    ///     Gets a value indicating whether the icon is after the text.
    /// </summary>
    public bool IsTrailingIconVisible => IconPlacement == IconAfterText;

    /// <summary>
    ///     Gets a value indicating whether the button shows its text.
    /// </summary>
    public bool IsIconLabelVisible => IconPlacement != IconOnly;

    /// <summary>
    ///     Gets the tooltip and the automation name of a button without text.
    /// </summary>
    /// <value><see langword="null" /> while the button shows its text.</value>
    public string? IconToolTip => IconPlacement == IconOnly ? IconLabel : null;

    /// <summary>
    ///     Gets the XAML of the icon example with the current options.
    /// </summary>
    public string IconXaml
    {
        get
        {
            var icon = XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "ArrowDownload")]);
            var label = XamlSnippet.WriteElement("TextBlock", [("Text", IconLabel)]);

            if (IconPlacement == IconOnly)
            {
                return XamlSnippet.WriteElement("Button",
                    [
                        ("Classes", IsIconSubtle ? "subtle icon" : "icon"),
                        ("ToolTip.Tip", IconLabel),
                        ("AutomationProperties.Name", IconLabel)
                    ],
                    icon);
            }

            var children = IconPlacement == IconAfterText ? $"{label}\n{icon}" : $"{icon}\n{label}";
            var panel = XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "8")], children);

            return XamlSnippet.WriteElement("Button", [("Classes", IsIconSubtle ? "subtle" : null)], panel);
        }
    }

    /// <summary>
    ///     Gets the report of the clicks on the button of the keyboard example.
    /// </summary>
    /// <value>An empty string until the first click.</value>
    public string KeyboardOutput => FormatClicks(KeyboardClickCount);

    /// <summary>
    ///     Gets the XAML of the keyboard example with the current options.
    /// </summary>
    public string KeyboardXaml => XamlSnippet.WriteElement("Button",
    [
        ("Content", "Save"),
        ("HotKey", "Ctrl+S"),
        XamlSnippet.Attribute("IsDefault", IsKeyboardDefault, defaultValue: false),
        XamlSnippet.Attribute("IsCancel", IsKeyboardCancel, defaultValue: false),
        ("Click", "OnSaveButtonClick")
    ]);

    /// <summary>
    ///     Gets the report of the commands the repeat button raised.
    /// </summary>
    /// <value>An empty string until the first command.</value>
    public string RepeatOutput => RepeatCount == 0 ? string.Empty : $"Ran {"time".ToQuantity(RepeatCount)}";

    /// <summary>
    ///     Gets the XAML of the repeat button with the current options.
    /// </summary>
    public string RepeatXaml => XamlSnippet.WriteElement("RepeatButton",
    [
        ("Content", "Hold to repeat"),
        ("Delay", RepeatDelay.ToString(CultureInfo.InvariantCulture)),
        ("Interval", RepeatInterval.ToString(CultureInfo.InvariantCulture)),
        ("Command", "{Binding RepeatCommand}")
    ]);

    /// <summary>
    ///     Counts a click on the button of the keyboard example.
    /// </summary>
    public void ClickKeyboardButton()
    {
        KeyboardClickCount++;
    }

    [RelayCommand]
    private void ClickStandard()
    {
        StandardClickCount++;
    }

    [RelayCommand]
    private void Repeat()
    {
        RepeatCount++;
    }

    private static string FormatClicks(int count)
    {
        return count == 0 ? string.Empty : $"Clicked {"time".ToQuantity(count)}";
    }
}
