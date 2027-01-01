using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;

namespace LookupFoundation.UI.Avalonia.Tests.Theme;

/// <summary>
///     Provides the theme brushes of one theme variant and measures their contrast with the WCAG 2 formula.
/// </summary>
internal sealed class ThemeColors : IDisposable
{
    private readonly Window _window;

    private ThemeColors(Window window)
    {
        _window = window;
    }

    /// <summary>
    ///     Gets the color of the page: the opaque base background of the theme.
    /// </summary>
    public Color Page => Resolve("SolidBackgroundFillColorBaseBrush").Color;

    public void Dispose()
    {
        _window.Close();
    }

    /// <summary>
    ///     Opens a window in the specified theme variant for resolving brushes.
    /// </summary>
    /// <param name="variant">The theme variant of the window.</param>
    /// <returns>The resolver that closes the window when disposed.</returns>
    public static ThemeColors Open(ThemeVariant variant)
    {
        var window = new Window
        {
            RequestedThemeVariant = variant
        };

        window.Show();
        Dispatcher.UIThread.RunJobs();

        return new ThemeColors(window);
    }

    /// <summary>
    ///     Gets the opaque color that a brush paints over the specified background.
    /// </summary>
    /// <param name="brushKey">The resource key of a solid color brush.</param>
    /// <param name="background">The opaque color under the brush.</param>
    /// <returns>The color with the alpha of the color and the opacity of the brush applied.</returns>
    public Color Paint(string brushKey, Color background)
    {
        return Paint(Resolve(brushKey), background);
    }

    /// <summary>
    ///     Gets the opaque color that a brush paints over the specified background.
    /// </summary>
    /// <param name="brush">The solid color brush.</param>
    /// <param name="background">The opaque color under the brush.</param>
    /// <returns>The color with the alpha of the color and the opacity of the brush applied.</returns>
    public static Color Paint(IBrush? brush, Color background)
    {
        var color = GetColor(brush);
        var alpha = color.A / 255d * brush!.Opacity;

        return Color.FromRgb(
            Blend(color.R, background.R, alpha),
            Blend(color.G, background.G, alpha),
            Blend(color.B, background.B, alpha));
    }

    /// <summary>
    ///     Gets the color of a solid color brush.
    /// </summary>
    /// <param name="brush">The brush.</param>
    /// <returns>The color without the opacity of the brush.</returns>
    /// <exception cref="InvalidOperationException">The brush is <see langword="null" /> or isn't a solid color brush.</exception>
    public static Color GetColor(IBrush? brush)
    {
        return brush is ISolidColorBrush solidBrush ? solidBrush.Color : throw new InvalidOperationException($"The control paints {brush?.GetType().Name ?? "no brush"} in place of a solid color brush.");
    }

    /// <summary>
    ///     Shows a control in the window and runs its layout and styling.
    /// </summary>
    /// <param name="content">The control the window shows.</param>
    public void Show(Control content)
    {
        _window.Content = content;
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>
    ///     Gets the solid color brush of the specified key in the theme variant of the window.
    /// </summary>
    /// <param name="brushKey">The resource key of a solid color brush.</param>
    /// <returns>The resolved brush.</returns>
    public ISolidColorBrush Resolve(string brushKey)
    {
        if (!_window.TryFindResource(brushKey, _window.ActualThemeVariant, out var resource) || resource is not ISolidColorBrush brush)
        {
            throw new InvalidOperationException($"The theme defines no solid color brush with the key {brushKey}.");
        }

        return brush;
    }

    /// <summary>
    ///     Gets the color of the specified key in the theme variant of the window.
    /// </summary>
    /// <param name="colorKey">The resource key of a color.</param>
    /// <param name="color">When this method returns, contains the resolved color, or the default color if the key names no color.</param>
    /// <returns><see langword="true" /> if the theme defines a color with the key; otherwise, <see langword="false" />.</returns>
    public bool TryResolveColor(string colorKey, out Color color)
    {
        if (_window.TryFindResource(colorKey, _window.ActualThemeVariant, out var resource) && resource is Color resolved)
        {
            color = resolved;
            return true;
        }

        color = default;
        return false;
    }

    /// <summary>
    ///     Computes the WCAG 2 contrast ratio of two opaque colors.
    /// </summary>
    /// <param name="first">The first color.</param>
    /// <param name="second">The second color.</param>
    /// <returns>A ratio from 1 for equal colors to 21 for black on white.</returns>
    public static double GetContrastRatio(Color first, Color second)
    {
        var firstLuminance = GetRelativeLuminance(first);
        var secondLuminance = GetRelativeLuminance(second);

        return (Math.Max(firstLuminance, secondLuminance) + 0.05) / (Math.Min(firstLuminance, secondLuminance) + 0.05);
    }

    private static byte Blend(byte foreground, byte background, double alpha)
    {
        return (byte)Math.Round(foreground * alpha + background * (1 - alpha));
    }

    private static double GetRelativeLuminance(Color color)
    {
        return 0.2126 * Linearize(color.R) + 0.7152 * Linearize(color.G) + 0.0722 * Linearize(color.B);
    }

    private static double Linearize(byte channel)
    {
        var value = channel / 255d;

        return value <= 0.04045 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, y: 2.4);
    }
}
