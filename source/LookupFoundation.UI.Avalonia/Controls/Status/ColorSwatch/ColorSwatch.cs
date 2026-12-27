using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a small sample of a color.
/// </summary>
/// <remarks>
///     <para>
///         The theme draws a border around the color.
///         A translucent color has a checkerboard under it.
///         A missing color is a checkerboard with a diagonal line.
///     </para>
///     <para>
///         The swatch is 32 pixels wide and 20 pixels high.
///     </para>
/// </remarks>
[PseudoClasses(NoColorPseudoClass, TranslucentPseudoClass)]
[PublicAPI]
public partial class ColorSwatch : TemplatedControl
{
    /// <summary>
    ///     The pseudo-class that a swatch takes when its <see cref="Color" /> is <see langword="null" />.
    /// </summary>
    private const string NoColorPseudoClass = ":no-color";

    /// <summary>
    ///     The pseudo-class that a swatch takes when its <see cref="Color" /> is translucent.
    /// </summary>
    private const string TranslucentPseudoClass = ":translucent";

    /// <summary>
    ///     Initializes a new instance of the <see cref="ColorSwatch" /> class.
    /// </summary>
    public ColorSwatch()
    {
        UpdatePseudoClasses();
    }

    /// <summary>
    ///     Gets or sets the color that the swatch shows.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the swatch shows a missing color.</value>
    [GeneratedStyledProperty]
    public partial Color? Color { get; set; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(ColorSwatch);

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new ColorSwatchAutomationPeer(this);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ColorProperty)
        {
            UpdatePseudoClasses();
        }
    }

    private void UpdatePseudoClasses()
    {
        PseudoClasses.Set(NoColorPseudoClass, Color is null);
        PseudoClasses.Set(TranslucentPseudoClass, Color is { A: < byte.MaxValue });
    }
}
