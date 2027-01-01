using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Text;

/// <summary>
///     Represents the view model of the text block page: the options of the first example, the text of each example, the XAML they produce, and the selection of the selectable text example.
/// </summary>
[UsedImplicitly]
public sealed partial class TextBlockViewModel : ObservableObject
{
    /// <summary>
    ///     The name of the theme option that sets no theme.
    /// </summary>
    /// <remarks>The XAML omits the theme.</remarks>
    public const string NoTheme = "None";

    /// <summary>
    ///     The width of the trimmed text example in pixels.
    /// </summary>
    /// <remarks>The text ends with an ellipsis at this width.</remarks>
    public const double TrimmedWidth = 160;

    /// <summary>
    ///     The name of the trimming mode that shows the whole text.
    /// </summary>
    private const string NoTrimming = "None";

    /// <summary>
    ///     The name of the trimming mode that every step of the type ramp sets.
    /// </summary>
    private const string RampTrimming = "CharacterEllipsis";

    /// <summary>
    ///     Initializes a new instance of the <see cref="TextBlockViewModel" /> class.
    /// </summary>
    public TextBlockViewModel()
    {
        var faker = SampleFaker.Create();
        var file = faker.File("docx");

        Paragraph = faker.Lorem.Paragraph(6);
        PersonName = faker.Name.FullName();
        FileName = file.Name;
        FileDetails = file.Details;
        Address = faker.Address.FullAddress();
    }

    /// <summary>
    ///     Gets the paragraph the first example shows.
    /// </summary>
    public string Paragraph { get; }

    /// <summary>
    ///     Gets the name of the person that the inline formatting example shows in bold.
    /// </summary>
    public string PersonName { get; }

    /// <summary>
    ///     Gets the name of the file the inline formatting example underlines.
    /// </summary>
    public string FileName { get; }

    /// <summary>
    ///     Gets the kind and the size of the file that the inline formatting example shows in italics.
    /// </summary>
    public string FileDetails { get; }

    /// <summary>
    ///     Gets the address that the trimmed text example and the selectable text example show.
    /// </summary>
    public string Address { get; }

    /// <summary>
    ///     Gets the names of the type ramp themes the first example offers, after the option without a theme.
    /// </summary>
    /// <remarks>Each name is the key of a theme resource of the library.</remarks>
    public IReadOnlyList<string> ThemeNames { get; } =
    [
        NoTheme,
        "CaptionTextBlockStyle",
        "BodyTextBlockStyle",
        "BodyStrongTextBlockStyle",
        "BodyLargeTextBlockStyle",
        "SubtitleTextBlockStyle",
        "TitleTextBlockStyle"
    ];

    /// <summary>
    ///     Gets the names of the themes the selectable text example offers, after the option without a theme.
    /// </summary>
    /// <remarks>Each name is the key of a theme resource of the library.</remarks>
    public IReadOnlyList<string> SelectableThemeNames { get; } =
    [
        NoTheme,
        "CaptionSelectableTextBlockStyle",
        "BodySelectableTextBlockStyle",
        "BodyLargeStrongSelectableTextBlockStyle",
        "TitleSelectableTextBlockStyle"
    ];

    /// <summary>
    ///     Gets the wrapping modes the first example offers.
    /// </summary>
    public IReadOnlyList<TextWrapping> TextWrappings { get; } = Enum.GetValues<TextWrapping>();

    /// <summary>
    ///     Gets the names of the trimming modes the first example offers.
    /// </summary>
    public IReadOnlyList<string> TextTrimmings { get; } =
    [
        NoTrimming,
        RampTrimming,
        "WordEllipsis",
        "PrefixCharacterEllipsis",
        "LeadingCharacterEllipsis",
        "PathSegmentEllipsis"
    ];

    /// <summary>
    ///     Gets the alignments the first example offers.
    /// </summary>
    public IReadOnlyList<TextAlignment> TextAlignments { get; } = Enum.GetValues<TextAlignment>();

    /// <summary>
    ///     Gets or sets the name of the type ramp theme of the first example, or <see cref="NoTheme" />.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TextXaml))]
    public partial string ThemeName { get; set; } = NoTheme;

    /// <summary>
    ///     Gets or sets how the first example breaks a line that is wider than the block.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TextXaml))]
    public partial TextWrapping TextWrapping { get; set; } = TextWrapping.Wrap;

    /// <summary>
    ///     Gets or sets the name of the trimming mode of the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TextXaml), nameof(TextTrimming))]
    public partial string TextTrimmingName { get; set; } = NoTrimming;

    /// <summary>
    ///     Gets or sets the horizontal alignment of the lines of the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TextXaml))]
    public partial TextAlignment TextAlignment { get; set; } = TextAlignment.Start;

    /// <summary>
    ///     Gets or sets the largest number of lines the first example shows.
    /// </summary>
    /// <value>0 shows every line.</value>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TextXaml))]
    public partial int MaxLines { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the trimmed text example has a tooltip.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TrimmedXaml))]
    public partial bool HasTrimmedToolTip { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the texts and the icons of the state example are enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StateXaml))]
    public partial bool IsStateEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets the name of the theme of the selectable text example, or <see cref="NoTheme" />.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectableXaml))]
    public partial string SelectableThemeName { get; set; } = NoTheme;

    /// <summary>
    ///     Gets or sets the index of the first selected character of the selectable text example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectionOutput))]
    public partial int SelectionStart { get; set; }

    /// <summary>
    ///     Gets or sets the index after the last selected character of the selectable text example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectionOutput))]
    public partial int SelectionEnd { get; set; }

    /// <summary>
    ///     Gets the trimming mode of the first example.
    /// </summary>
    /// <remarks><see cref="TextTrimming.Parse" /> doesn't read the name of the leading character ellipsis.</remarks>
    public TextTrimming TextTrimming => TextTrimmingName switch
    {
        RampTrimming => TextTrimming.CharacterEllipsis,
        "WordEllipsis" => TextTrimming.WordEllipsis,
        "PrefixCharacterEllipsis" => TextTrimming.PrefixCharacterEllipsis,
        "LeadingCharacterEllipsis" => TextTrimming.LeadingCharacterEllipsis,
        "PathSegmentEllipsis" => TextTrimming.PathSegmentEllipsis,
        _ => TextTrimming.None
    };

    /// <summary>
    ///     Gets the line under the selectable text example that reports the selected text.
    /// </summary>
    /// <value>An empty string while no text is selected.</value>
    public string SelectionOutput
    {
        get
        {
            var start = Math.Clamp(Math.Min(SelectionStart, SelectionEnd), min: 0, Address.Length);
            var end = Math.Clamp(Math.Max(SelectionStart, SelectionEnd), min: 0, Address.Length);

            return start == end ? string.Empty : $"Selected: {Address[start..end]}";
        }
    }

    /// <summary>
    ///     Gets the XAML of the first example with the current options.
    /// </summary>
    /// <remarks>Every step of the type ramp wraps the text and trims it with a character ellipsis: the XAML writes another mode of a themed block.</remarks>
    public string TextXaml
    {
        get
        {
            var isThemed = ThemeName != NoTheme;
            var defaultWrapping = isThemed ? TextWrapping.Wrap : TextWrapping.NoWrap;
            var defaultTrimming = isThemed ? RampTrimming : NoTrimming;

            return XamlSnippet.WriteElement("TextBlock",
            [
                ("Theme", isThemed ? $"{{StaticResource {ThemeName}}}" : null),
                XamlSnippet.Attribute("TextWrapping", TextWrapping, defaultWrapping),
                XamlSnippet.Attribute("TextTrimming", TextTrimmingName, defaultTrimming),
                XamlSnippet.Attribute("TextAlignment", TextAlignment, TextAlignment.Start),
                XamlSnippet.Attribute("MaxLines", MaxLines, defaultValue: 0),
                ("Text", Paragraph)
            ]);
        }
    }

    /// <summary>
    ///     Gets the XAML of the trimmed text example with the current options.
    /// </summary>
    public string TrimmedXaml => XamlSnippet.WriteElement("TextBlock",
    [
        XamlSnippet.Attribute("Width", TrimmedWidth, double.NaN),
        ("Text", Address),
        ("TextTrimming", "CharacterEllipsis"),
        XamlSnippet.Attribute("ui:TrimmedText.HasToolTip", HasTrimmedToolTip, defaultValue: false)
    ]);

    /// <summary>
    ///     Gets the XAML of the inline formatting example.
    /// </summary>
    public string InlineXaml => XamlSnippet.WriteElement("TextBlock", [("TextWrapping", "Wrap")],
        $"<Bold>{PersonName}</Bold>",
        XamlSnippet.WriteElement("Run", [("Text", "shared")]),
        $"<Underline>{FileName}</Underline>",
        XamlSnippet.WriteElement("Run", [("Text", "with you.")]),
        "<LineBreak />",
        $"<Italic Foreground=\"{{DynamicResource TextFillColorSecondaryBrush}}\">{FileDetails}</Italic>");

    /// <summary>
    ///     Gets the XAML of the state example with the current options.
    /// </summary>
    public string StateXaml => XamlSnippet.WriteElement("StackPanel", [XamlSnippet.Attribute("IsEnabled", IsStateEnabled, defaultValue: true), ("Spacing", "8")],
        WriteState("secondary", "Clock", "Edited yesterday"),
        WriteState("accent", "Sparkle", "New version available"),
        WriteState("success", "CheckmarkCircle", "Saved"),
        WriteState("caution", "Warning", "The disk is almost full"),
        WriteState("critical", "ErrorCircle", "The file isn't available"));

    /// <summary>
    ///     Gets the XAML of the selectable text example with the current options.
    /// </summary>
    /// <remarks>The themes wrap the text: the XAML sets the wrapping only without a theme.</remarks>
    public string SelectableXaml => XamlSnippet.WriteElement("SelectableTextBlock",
    [
        SelectableThemeName == NoTheme ? ("TextWrapping", "Wrap") : ("Theme", $"{{StaticResource {SelectableThemeName}}}"),
        ("Text", Address)
    ]);

    private static string WriteState(string className, string symbol, string text)
    {
        return XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "8")],
            XamlSnippet.WriteElement("ui:SymbolIcon", [("Classes", className), ("Symbol", symbol)]),
            XamlSnippet.WriteElement("TextBlock", [("Classes", className), ("VerticalAlignment", "Center"), ("Text", text)]));
    }
}
