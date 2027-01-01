using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives.Converters;
using Avalonia.Data;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace LookupFoundation.UI.Avalonia.ColorPicker;

/// <summary>
///     Represents a button that shows a lighter or a darker shade of a color and selects the shade after a click.
/// </summary>
/// <remarks>The tooltip and the automation name are the code of the shade.</remarks>
internal sealed partial class ColorShadeButton : Button
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ColorShadeButton" /> class.
    /// </summary>
    public ColorShadeButton()
    {
        UpdateShade();
    }

    /// <summary>
    ///     Gets or sets the color whose shade the button shows.
    /// </summary>
    [GeneratedStyledProperty(DefaultBindingMode = BindingMode.TwoWay)]
    public partial Color Color { get; set; }

    /// <summary>
    ///     Gets or sets the number of steps between the color and the shade.
    /// </summary>
    /// <remarks>A positive number is a lighter shade.</remarks>
    [GeneratedStyledProperty]
    public partial int Steps { get; set; }

    /// <summary>
    ///     Gets or sets the position of the opacity in the code of the shade.
    /// </summary>
    [GeneratedStyledProperty]
    public partial AlphaComponentPosition AlphaPosition { get; set; }

    /// <inheritdoc />
    protected override void OnClick()
    {
        SetCurrentValue(ColorProperty, GetShade());
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ColorProperty || change.Property == StepsProperty || change.Property == AlphaPositionProperty)
        {
            UpdateShade();
        }
    }

    private void UpdateShade()
    {
        var shade = GetShade();
        var code = ColorShadesConverters.FormatCode(shade, AlphaPosition);

        Background = new ImmutableSolidColorBrush(shade);
        ToolTip.SetTip(this, code);
        AutomationProperties.SetName(this, code);
    }

    /// <summary>
    ///     Calculates the shade of the color.
    /// </summary>
    /// <returns>The shade with the opacity of the color.</returns>
    /// <remarks>If the shade exceeds the full brightness, its saturation decreases by the same proportion.</remarks>
    private Color GetShade()
    {
        var components = Color.ToHsv();
        var value = components.V + Steps * AccentColorConverter.ValueDelta;
        var saturation = value > 1 ? components.S * (2 - value) : components.S;

        return HsvColor.ToRgb(components.H, saturation, Math.Clamp(value, min: 0, max: 1), components.A);
    }
}
