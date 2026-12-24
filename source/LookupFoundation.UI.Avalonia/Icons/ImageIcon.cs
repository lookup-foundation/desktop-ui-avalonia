using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace LookupFoundation.UI.Avalonia.Icons;

/// <summary>
///     Represents an icon that draws an image in its original colors.
/// </summary>
/// <remarks>
///     The icon ignores <see cref="global::Avalonia.Controls.Primitives.TemplatedControl.Foreground" />.
///     The theme sizes the icon to 20 by 20 and scales the image uniformly into it.
///     The <c>IconElementThemeWidth</c> and <c>IconElementThemeHeight</c> resources set another default size.
/// </remarks>
[PublicAPI]
public partial class ImageIcon : IconElement
{
    /// <summary>
    ///     Gets or sets the image the icon draws.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the icon draws nothing.</value>
    [GeneratedStyledProperty]
    public partial IImage? Source { get; set; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(ImageIcon);
}
