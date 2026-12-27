using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace LookupFoundation.UI.Avalonia.Tests.ColorPicker;

// The namespace LookupFoundation.UI.Avalonia.ColorPicker hides the control type of the same name.
using ColorPicker = global::Avalonia.Controls.ColorPicker;

/// <summary>
///     Represents a window that includes the color picker theme and shows a color picker with an open flyout.
/// </summary>
internal sealed class ColorPickerWindow : IDisposable
{
    /// <summary>
    ///     The styles entry point of the color picker theme package.
    /// </summary>
    public static readonly Uri StylesSource = new("avares://LookupFoundation.UI.Avalonia.ColorPicker/Styles/Styles.axaml");

    private readonly ControlWindow _window;
    private readonly StackPanel _panel;

    private ColorPickerWindow(ControlWindow window, StackPanel panel)
    {
        _window = window;
        _panel = panel;
    }

    /// <summary>
    ///     Gets the spectrum of the flyout.
    /// </summary>
    public ColorSpectrum Spectrum => _panel.Children.OfType<ColorSpectrum>().Single();

    /// <summary>
    ///     Gets the bar for the hue.
    /// </summary>
    public ColorSlider HueSlider => _panel.Children.OfType<ColorSlider>().Single(slider => slider.ColorComponent == ColorComponent.Component1);

    /// <summary>
    ///     Gets the bar for the opacity.
    /// </summary>
    public ColorSlider AlphaSlider => _panel.Children.OfType<ColorSlider>().Single(slider => slider.ColorComponent == ColorComponent.Alpha);

    /// <summary>
    ///     Gets the field for the code of the color.
    /// </summary>
    public TextBox HexTextBox => _panel.Children.OfType<TextBox>().Single();

    public void Dispose()
    {
        _window.Dispose();
    }

    /// <summary>
    ///     Shows a control in a window that includes the color picker theme.
    /// </summary>
    /// <param name="content">The control to show.</param>
    /// <param name="variant">The theme variant of the window, or <see langword="null" /> for the variant of the application.</param>
    /// <returns>The shown window.</returns>
    /// <remarks>The window includes the theme as an application does.</remarks>
    public static ControlWindow Show(Control content, ThemeVariant? variant = null)
    {
        content.Styles.Add(new StyleInclude(StylesSource)
        {
            Source = StylesSource
        });

        var window = ControlWindow.Show(content, width: 400, height: 500);
        window.Window.RequestedThemeVariant = variant;
        Dispatcher.UIThread.RunJobs();

        return window;
    }

    /// <summary>
    ///     Shows a color picker and opens its flyout with a click.
    /// </summary>
    /// <param name="picker">The color picker to show.</param>
    /// <param name="variant">The theme variant of the window, or <see langword="null" /> for the variant of the application.</param>
    /// <returns>The window with the open flyout.</returns>
    public static ColorPickerWindow Open(ColorPicker picker, ThemeVariant? variant = null)
    {
        // The tooltip with the name of the color covers the spectrum if the window has no space above it.
        picker.Margin = new Thickness(0, 40, 0, 0);

        var window = Show(picker, variant);
        window.Click(picker);

        var button = picker.GetVisualDescendants().OfType<DropDownButton>().Single();
        return new ColorPickerWindow(window, (StackPanel)((Flyout)button.Flyout!).Content!);
    }

    /// <summary>
    ///     Clicks a part of the flyout at the specified fractions of its size.
    /// </summary>
    /// <param name="part">The part to click.</param>
    /// <param name="horizontal">The distance from the left edge as a fraction of the width.</param>
    /// <param name="vertical">The distance from the top edge as a fraction of the height.</param>
    public void Click(Control part, double horizontal, double vertical)
    {
        _window.Click(FindPoint(part, horizontal, vertical));
    }

    /// <summary>
    ///     Types a code in the field in place of its text.
    /// </summary>
    /// <param name="code">The code to type.</param>
    public void TypeCode(string code)
    {
        HexTextBox.Focus();
        HexTextBox.Text = code;
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>
    ///     Presses and releases the specified key.
    /// </summary>
    /// <param name="key">The key to press.</param>
    public void Press(Key key)
    {
        _window.Press(key);
    }

    /// <summary>
    ///     Renders the window and reads the colors of a part at the specified fractions of its size.
    /// </summary>
    /// <param name="part">The part to read.</param>
    /// <param name="points">The distances from the left and the top edge as fractions of the width and the height.</param>
    /// <returns>The colors in the order of the points.</returns>
    public Color[] ReadColors(Control part, params ReadOnlySpan<Point> points)
    {
        var (pixels, stride) = _window.Capture();
        var colors = new Color[points.Length];

        for (var index = 0; index < points.Length; index++)
        {
            var point = FindPoint(part, points[index].X, points[index].Y);
            var offset = (int)point.Y * stride + (int)point.X * 4;
            colors[index] = Color.FromRgb(pixels[offset + 2], pixels[offset + 1], pixels[offset]);
        }

        return colors;
    }

    private Point FindPoint(Control part, double horizontal, double vertical)
    {
        return part.TranslatePoint(new Point(part.Bounds.Width * horizontal, part.Bounds.Height * vertical), _window.Window)!.Value;
    }
}
