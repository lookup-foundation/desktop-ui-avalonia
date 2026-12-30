using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Converters;
using Avalonia.Data.Converters;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace LookupFoundation.UI.Avalonia.ColorPicker;

/// <summary>
///     Represents the content of a color picker with the class <c>shades</c>: the code of the color between its lighter and darker shades.
/// </summary>
/// <remarks>Escape in the palette of the picker restores the color from before the palette opened.</remarks>
internal sealed class ColorShades : Grid
{
    /// <summary>
    ///     The opacity below which the surface under a color determines the contrast of a text, the default of <c>ContrastBrushConverter</c> of Avalonia.
    /// </summary>
    private const byte OpaqueThreshold = 128;

    private Flyout? _palette;
    private HsvColor _previousColor;

    /// <summary>
    ///     Gets the converter from a color to a value indicating whether the surface under the color is visible.
    /// </summary>
    public static IValueConverter IsTranslucent { get; } = new FuncValueConverter<Color, bool>(static color => color.A < byte.MaxValue);

    /// <summary>
    ///     Gets the converter from a color and the position of the opacity to the code of the color.
    /// </summary>
    public static IMultiValueConverter ToCode { get; } = new FuncMultiValueConverter<object, string?>(static values => values switch
    {
        [Color color, AlphaComponentPosition alphaPosition] => FormatCode(color, alphaPosition),
        _ => null
    });

    /// <summary>
    ///     Gets the converter from a color and the text brush of the theme to the brush of a text on the color.
    /// </summary>
    /// <remarks>The text is black or white, and on an almost transparent color it has the brush of the theme.</remarks>
    public static IMultiValueConverter ToTextBrush { get; } = new FuncMultiValueConverter<object, object?>(static values => values switch
    {
        [Color { A: < OpaqueThreshold }, var themeBrush] => themeBrush,
        [Color color, _] => HasDarkText(color) ? Brushes.Black : Brushes.White,
        _ => null
    });

    /// <summary>
    ///     Formats a color as the code that the palette shows.
    /// </summary>
    /// <param name="color">The color.</param>
    /// <param name="alphaPosition">The position of the opacity in the code of a translucent color.</param>
    /// <returns>The code, for example <c>#1E90FF</c>, or <c>#801E90FF</c> with the leading opacity.</returns>
    public static string FormatCode(Color color, AlphaComponentPosition alphaPosition)
    {
        return ColorToHexConverter.ToHexString(color, alphaPosition, includeAlpha: color.A < byte.MaxValue, includeSymbol: true);
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs eventArgs)
    {
        base.OnAttachedToVisualTree(eventArgs);

        _palette = this.FindAncestorOfType<DropDownButton>()?.Flyout as Flyout;
        _palette?.Opened += OnPaletteOpened;
        (_palette?.Content as Control)?.AddHandler(KeyDownEvent, OnPaletteKeyDown, RoutingStrategies.Tunnel);
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs eventArgs)
    {
        base.OnDetachedFromVisualTree(eventArgs);

        _palette?.Opened -= OnPaletteOpened;
        (_palette?.Content as Control)?.RemoveHandler(KeyDownEvent, OnPaletteKeyDown);
        _palette = null;
    }

    // The contrast of black is higher than the contrast of white above this luminance: https://www.w3.org/TR/WCAG22/#dfn-contrast-ratio
    private static bool HasDarkText(Color color)
    {
        return 0.2126 * GetLinear(color.R) + 0.7152 * GetLinear(color.G) + 0.0722 * GetLinear(color.B) > Math.Sqrt(1.05 * 0.05) - 0.05;

        static double GetLinear(byte value)
        {
            var channel = value / 255.0;

            return channel <= 0.04045 ? channel / 12.92 : Math.Pow((channel + 0.055) / 1.055, 2.4);
        }
    }

    private void OnPaletteOpened(object? sender, EventArgs eventArgs)
    {
        _previousColor = ((ColorView)TemplatedParent!).HsvColor;
    }

    private void OnPaletteKeyDown(object? sender, KeyEventArgs eventArgs)
    {
        if (eventArgs.Key is Key.Escape)
        {
            TemplatedParent!.SetCurrentValue(ColorView.HsvColorProperty, _previousColor);
        }
    }
}
