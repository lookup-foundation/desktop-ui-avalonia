using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;

/// <summary>
///     Represents the view model of the font icon page: the options of each example, the glyphs they draw, and the XAML they produce.
/// </summary>
[UsedImplicitly]
public sealed partial class FontIconViewModel : ObservableObject
{
    /// <summary>
    ///     The resource key of the regular Fluent System Icons font, the font of a font icon without a font family.
    /// </summary>
    public const string RegularFontFamily = "SymbolRegularFontFamily";

    /// <summary>
    ///     The resource key of the filled Fluent System Icons font.
    /// </summary>
    public const string FilledFontFamily = "SymbolFilledFontFamily";

    /// <summary>
    ///     The default font size of a font icon.
    /// </summary>
    /// <remarks>The XAML omits the default size.</remarks>
    private const double DefaultFontSize = 20;

    /// <summary>
    ///     The symbol whose glyph the first example draws.
    /// </summary>
    private const Symbol IconSymbol = Symbol.Star;

    /// <summary>
    ///     The symbol whose glyph the button example draws.
    /// </summary>
    private const Symbol ButtonSymbol = Symbol.Heart;

    /// <summary>
    ///     The label of the button of the button example.
    /// </summary>
    private const string ButtonLabel = "Add to favorites";

    /// <summary>
    ///     Gets the resource keys of the fonts the first example offers: the fonts of Fluent System Icons that the library packages.
    /// </summary>
    public IReadOnlyList<string> FontFamilies { get; } = [RegularFontFamily, FilledFontFamily];

    /// <summary>
    ///     Gets the font sizes the first example offers, in pixels: the design sizes of the icon set.
    /// </summary>
    public IReadOnlyList<double> FontSizes { get; } = [12, 16, DefaultFontSize, 24, 28, 32, 48];

    /// <summary>
    ///     Gets the glyph of the button example: the regular glyph of the default font size.
    /// </summary>
    public string ButtonGlyph { get; } = ButtonSymbol.GetGlyph(SymbolVariant.Regular, DefaultFontSize);

    /// <summary>
    ///     Gets or sets the resource key of the font of the first example: <see cref="RegularFontFamily" /> or <see cref="FilledFontFamily" />.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsFilled), nameof(Glyph), nameof(IconXaml))]
    public partial string FontFamilyKey { get; set; } = RegularFontFamily;

    /// <summary>
    ///     Gets or sets the font size of the first example, in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Glyph), nameof(IconXaml))]
    public partial double FontSize { get; set; } = 24;

    /// <summary>
    ///     Gets or sets a value indicating whether the button of the button example has the accent class.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ButtonXaml))]
    public partial bool IsButtonAccent { get; set; }

    /// <summary>
    ///     Gets a value indicating whether the first example draws the glyph of the filled font.
    /// </summary>
    public bool IsFilled => FontFamilyKey == FilledFontFamily;

    /// <summary>
    ///     Gets the glyph of the first example: the glyph of the design size nearest to <see cref="FontSize" /> in the font of <see cref="FontFamilyKey" />.
    /// </summary>
    public string Glyph => IconSymbol.GetGlyph(IsFilled ? SymbolVariant.Filled : SymbolVariant.Regular, FontSize);

    /// <summary>
    ///     Gets the XAML of the first example with the current options.
    /// </summary>
    /// <remarks>The XAML omits the default font and the default font size.</remarks>
    public string IconXaml => WriteFontIcon(
    [
        ("Glyph", Glyph),
        ("FontFamily", IsFilled ? $"{{DynamicResource {FilledFontFamily}}}" : null),
        XamlSnippet.Attribute("FontSize", FontSize, DefaultFontSize)
    ]);

    /// <summary>
    ///     Gets the XAML of the button example with the current class of the button.
    /// </summary>
    public string ButtonXaml
    {
        get
        {
            var icon = WriteFontIcon([("Glyph", ButtonGlyph)]);
            var label = XamlSnippet.WriteElement("TextBlock", [("Text", ButtonLabel)]);
            var panel = XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "8")], $"{icon}\n{label}");

            return XamlSnippet.WriteElement("Button", [("Classes", IsButtonAccent ? "accent" : null)], panel);
        }
    }

    /// <summary>
    ///     Writes a font icon with its glyph as a character reference, such as <c>&amp;#xF71A;</c>.
    /// </summary>
    /// <param name="attributes">The attributes of the icon, with the glyph as the character it draws.</param>
    /// <returns>The XAML of the icon.</returns>
    /// <remarks>
    ///     A glyph of Fluent System Icons is a character of the private use area: the XAML names it by its code point.
    ///     <see cref="XamlSnippet.WriteElement" /> escapes the ampersand of a value: the method restores the ampersand of the character reference.
    /// </remarks>
    private static string WriteFontIcon(IEnumerable<(string Name, string? Value)> attributes)
    {
        var references = attributes.Select(attribute => attribute.Name == "Glyph" ? (attribute.Name, WriteCharacterReference(attribute.Value!)) : attribute);

        return XamlSnippet.WriteElement("ui:FontIcon", references).Replace("&amp;#x", "&#x", StringComparison.Ordinal);
    }

    /// <summary>
    ///     Writes the character reference of a glyph, such as <c>&amp;#xF71A;</c>.
    /// </summary>
    /// <param name="glyph">The glyph as a string of one Unicode scalar.</param>
    /// <returns>The hexadecimal character reference of the code point.</returns>
    private static string WriteCharacterReference(string glyph)
    {
        return string.Create(CultureInfo.InvariantCulture, $"&#x{char.ConvertToUtf32(glyph, 0):X};");
    }
}
