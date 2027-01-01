using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Humanizer;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.StatusAndInfo;

/// <summary>
///     Represents the view model of the info badge page: the options of the badge and of the badge on a button, the XAML they produce, and the output of the button.
/// </summary>
[UsedImplicitly]
public sealed partial class InfoBadgeViewModel : ObservableObject
{
    /// <summary>
    ///     The icon choice of a badge without an icon.
    /// </summary>
    public const string NoIcon = "None";

    /// <summary>
    ///     The icon choice of a badge with a symbol icon.
    /// </summary>
    public const string SymbolIconChoice = "SymbolIcon";

    /// <summary>
    ///     The icon choice of a badge with a font icon.
    /// </summary>
    public const string FontIconChoice = "FontIcon";

    /// <summary>
    ///     The icon choice of a badge that shows the icon of its severity theme.
    /// </summary>
    public const string ThemeIconChoice = "From the theme";

    /// <summary>
    ///     The theme choice of a badge without a severity theme, and the corner radius choice of a badge without a corner radius.
    /// </summary>
    public const string DefaultChoice = "Default";

    /// <summary>
    ///     The size of the icon inside a badge, in pixels: the value of the <c>InfoBadgeIconSize</c> resource.
    /// </summary>
    private const double BadgeIconSize = 12;

    /// <summary>
    ///     The label of the inbox button: its tooltip and its name for assistive technology.
    /// </summary>
    private const string InboxLabel = "Inbox";

    /// <summary>
    ///     Gets the glyph of the font icon of the first example: the regular alert glyph at the size of an icon inside a badge.
    /// </summary>
    public static string FontIconGlyph { get; } = Symbol.Alert.GetGlyph(SymbolVariant.Regular, BadgeIconSize);

    /// <summary>
    ///     Gets the icons the first example offers.
    /// </summary>
    public IReadOnlyList<string> Icons { get; } = [NoIcon, SymbolIconChoice, FontIconChoice, ThemeIconChoice];

    /// <summary>
    ///     Gets the severities of the themes the first example offers, after the default theme.
    /// </summary>
    public IReadOnlyList<string> Severities { get; } = [DefaultChoice, "Attention", "Informational", "Success", "Caution", "Critical"];

    /// <summary>
    ///     Gets the corner radii the first example offers, after the default radius of half the height.
    /// </summary>
    public IReadOnlyList<string> CornerRadii { get; } = [DefaultChoice, "0", "4"];

    /// <summary>
    ///     Gets or sets the number the badge of the first example shows.
    /// </summary>
    /// <remarks>A negative value shows no number.</remarks>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BadgeXaml))]
    public partial int Value { get; set; } = 8;

    /// <summary>
    ///     Gets or sets the icon of the badge of the first example: one of <see cref="Icons" />.
    /// </summary>
    /// <remarks>The badge shows the icon while it shows no number.</remarks>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSymbolIcon), nameof(HasFontIcon), nameof(HasThemeIcon), nameof(BadgeXaml))]
    public partial string Icon { get; set; } = NoIcon;

    /// <summary>
    ///     Gets or sets the severity of the theme of the badge of the first example: <see cref="DefaultChoice" />, or the first word of a severity theme.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsAttention), nameof(IsInformational), nameof(IsSuccess), nameof(IsCaution), nameof(IsCritical), nameof(BadgeXaml))]
    public partial string Severity { get; set; } = DefaultChoice;

    /// <summary>
    ///     Gets or sets the corner radius of the badge of the first example: <see cref="DefaultChoice" />, or a radius in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsSquare), nameof(IsRounded), nameof(BadgeXaml))]
    public partial string CornerRadius { get; set; } = DefaultChoice;

    /// <summary>
    ///     Gets or sets the number of unread messages the badge on the inbox button counts.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasUnreadMessages), nameof(InboxXaml))]
    public partial int UnreadCount { get; set; } = 3;

    /// <summary>
    ///     Gets the report of the last click on the inbox button.
    /// </summary>
    /// <value>An empty string until the first click.</value>
    [ObservableProperty]
    public partial string InboxOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets a value indicating whether the badge of the first example has a symbol icon.
    /// </summary>
    public bool HasSymbolIcon => Icon == SymbolIconChoice;

    /// <summary>
    ///     Gets a value indicating whether the badge of the first example has a font icon.
    /// </summary>
    public bool HasFontIcon => Icon == FontIconChoice;

    /// <summary>
    ///     Gets a value indicating whether the badge of the first example shows the icon of its severity theme.
    /// </summary>
    public bool HasThemeIcon => Icon == ThemeIconChoice;

    /// <summary>
    ///     Gets a value indicating whether the badge of the first example has an attention theme.
    /// </summary>
    public bool IsAttention => Severity == "Attention";

    /// <summary>
    ///     Gets a value indicating whether the badge of the first example has an informational theme.
    /// </summary>
    public bool IsInformational => Severity == "Informational";

    /// <summary>
    ///     Gets a value indicating whether the badge of the first example has a success theme.
    /// </summary>
    public bool IsSuccess => Severity == "Success";

    /// <summary>
    ///     Gets a value indicating whether the badge of the first example has a caution theme.
    /// </summary>
    public bool IsCaution => Severity == "Caution";

    /// <summary>
    ///     Gets a value indicating whether the badge of the first example has a critical theme.
    /// </summary>
    public bool IsCritical => Severity == "Critical";

    /// <summary>
    ///     Gets a value indicating whether the badge of the first example has square corners.
    /// </summary>
    public bool IsSquare => CornerRadius == "0";

    /// <summary>
    ///     Gets a value indicating whether the badge of the first example has corners of 4 pixels.
    /// </summary>
    public bool IsRounded => CornerRadius == "4";

    /// <summary>
    ///     Gets a value indicating whether the inbox has unread messages.
    /// </summary>
    /// <remarks>The badge shows while the value is <see langword="true" />.</remarks>
    public bool HasUnreadMessages => UnreadCount > 0;

    /// <summary>
    ///     Gets the XAML of the badge of the first example with the current options.
    /// </summary>
    /// <remarks>
    ///     A severity theme names the kind of badge it draws: a dot, a value, or an icon.
    ///     The XAML takes the theme of the kind that the badge shows.
    /// </remarks>
    public string BadgeXaml
    {
        get
        {
            var kind = Value >= 0 ? "Value" : Icon == NoIcon ? "Dot" : "Icon";
            var icon = Icon switch
            {
                SymbolIconChoice => WriteSymbolIcon(),
                FontIconChoice => WriteFontIcon(),
                _ => null
            };

            return XamlSnippet.WriteElement("ui:InfoBadge",
                [
                    ("Theme", Severity == DefaultChoice ? null : $"{{StaticResource {Severity}{kind}InfoBadgeTheme}}"),
                    XamlSnippet.Attribute("CornerRadius", CornerRadius, DefaultChoice),
                    ("Value", Value < 0 ? null : Value.ToString(CultureInfo.InvariantCulture))
                ],
                icon is null ? null : XamlSnippet.WriteElement("ui:InfoBadge.Icon", [], icon));
        }
    }

    /// <summary>
    ///     Gets the XAML of the inbox button and its badge with the current count.
    /// </summary>
    /// <remarks>The badge hides while the inbox has no unread messages.</remarks>
    public string InboxXaml
    {
        get
        {
            var button = XamlSnippet.WriteElement("Button",
                [
                    ("Classes", "subtle"),
                    ("Margin", "0,4,4,0"),
                    ("Padding", "8"),
                    ("ToolTip.Tip", InboxLabel),
                    ("AutomationProperties.Name", InboxLabel),
                    ("Command", "{Binding OpenInboxCommand}")
                ],
                XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", nameof(Symbol.Mail)), ("FontSize", "20")]));

            var badge = XamlSnippet.WriteElement("ui:InfoBadge",
            [
                ("HorizontalAlignment", "Right"),
                ("VerticalAlignment", "Top"),
                ("IsHitTestVisible", "False"),
                ("Value", UnreadCount.ToString(CultureInfo.InvariantCulture)),
                XamlSnippet.Attribute("IsVisible", HasUnreadMessages, defaultValue: true)
            ]);

            return XamlSnippet.WriteElement("Grid", [], $"{button}\n{badge}");
        }
    }

    /// <summary>
    ///     Gets the XAML of the dot, the numbers, and the icons.
    /// </summary>
    public string VariantsXaml { get; } = string.Join(separator: '\n',
        XamlSnippet.WriteElement("ui:InfoBadge", []),
        XamlSnippet.WriteElement("ui:InfoBadge", [("Value", "23")]),
        XamlSnippet.WriteElement("ui:InfoBadge", [("Value", "128")]),
        XamlSnippet.WriteElement("ui:InfoBadge", [], XamlSnippet.WriteElement("ui:InfoBadge.Icon", [], WriteSymbolIcon())),
        XamlSnippet.WriteElement("ui:InfoBadge", [], XamlSnippet.WriteElement("ui:InfoBadge.Icon", [], WriteFontIcon())),
        XamlSnippet.WriteElement("ui:InfoBadge", [("Theme", "{StaticResource CriticalValueInfoBadgeTheme}"), ("Value", "3")]));

    [RelayCommand]
    private void OpenInbox()
    {
        InboxOutput = UnreadCount == 0 ? "Opened the inbox" : $"Opened the inbox and read {"message".ToQuantity(UnreadCount)}";
        UnreadCount = 0;
    }

    private static string WriteSymbolIcon()
    {
        return XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", nameof(Symbol.Alert))]);
    }

    private static string WriteFontIcon()
    {
        return string.Create(CultureInfo.InvariantCulture, $"<ui:FontIcon Glyph=\"&#x{char.ConvertToUtf32(FontIconGlyph, 0):X};\" />");
    }
}
