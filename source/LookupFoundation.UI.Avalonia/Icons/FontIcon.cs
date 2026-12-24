using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace LookupFoundation.UI.Avalonia.Icons;

/// <summary>
///     Represents an icon that draws a glyph from a font.
/// </summary>
/// <remarks>
///     <para>
///         The icon occupies the em square of the glyph, <see cref="TemplatedControl.FontSize" /> wide and high.
///         It does not inherit the font family, size, weight, or style of its parent.
///         The theme sets the regular Fluent System Icons font and the normal weight and style.
///         The default font size is 20.
///         The <c>IconElementThemeHeight</c> resource sets another default size.
///     </para>
///     <para>
///         <see cref="SymbolIcon" /> selects the glyph of a Fluent System Icons symbol by name and is the preferred icon for the icon set.
///     </para>
/// </remarks>
[PublicAPI]
public partial class FontIcon : IconElement
{
    /// <summary>
    ///     Gets or sets the character code that identifies the glyph in <see cref="TemplatedControl.FontFamily" />.
    /// </summary>
    /// <value>Defaults to <see cref="string.Empty" />: the icon draws nothing.</value>
    [GeneratedStyledProperty(DefaultValue = "")]
    public partial string Glyph { get; set; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(FontIcon);
}
