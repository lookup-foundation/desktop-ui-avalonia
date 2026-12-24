using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace LookupFoundation.UI.Avalonia.Icons;

/// <summary>
///     Represents an icon that draws a Fluent System Icons symbol.
/// </summary>
/// <remarks>
///     <para>
///         The icon draws the glyph of the design size closest to <see cref="TemplatedControl.FontSize" />, as <see cref="SymbolExtensions.GetGlyph" /> selects it.
///         A font size equal to a design size of the symbol, such as 16, 20, 24, or 32, draws the glyph on the pixel grid of that design size.
///     </para>
///     <para>
///         The icon occupies the em square of the glyph, <see cref="TemplatedControl.FontSize" /> wide and high.
///         It does not inherit the font size of its parent.
///         The theme sets the font of <see cref="Variant" /> and a font size of 20.
///         The <c>IconElementThemeHeight</c> resource sets another default size.
///     </para>
/// </remarks>
[PublicAPI]
public partial class SymbolIcon : IconElement
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="SymbolIcon" /> class.
    /// </summary>
    public SymbolIcon()
    {
        Glyph = string.Empty;
    }

    /// <summary>
    ///     Gets or sets the symbol the icon draws.
    /// </summary>
    /// <value>Defaults to the default value of <see cref="Icons.Symbol" />: the icon draws nothing.</value>
    [GeneratedStyledProperty]
    public partial Symbol Symbol { get; set; }

    /// <summary>
    ///     Gets or sets the variant of the symbol.
    /// </summary>
    /// <value>Defaults to <see cref="SymbolVariant.Regular" />.</value>
    [GeneratedStyledProperty]
    public partial SymbolVariant Variant { get; set; }

    /// <summary>
    ///     Gets the glyph that draws <see cref="Symbol" /> in <see cref="Variant" /> at <see cref="TemplatedControl.FontSize" />.
    /// </summary>
    /// <value>
    ///     <see cref="string.Empty" /> when the icon set does not draw the symbol in the variant.
    /// </value>
    [GeneratedDirectProperty]
    public partial string Glyph { get; private set; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(SymbolIcon);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (IsGlyphProperty(change.Property))
        {
            Glyph = Symbol.GetGlyph(Variant, FontSize);
        }
    }

    private static bool IsGlyphProperty(AvaloniaProperty property)
    {
        return property == SymbolProperty || property == VariantProperty || property == FontSizeProperty;
    }
}
