using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Input;
using Avalonia.Styling;
using Avalonia.VisualTree;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Theme;

[TestExecutor<HeadlessTestExecutor>]
public sealed class TextSelectionThemeTests
{
    /// <summary>
    ///     A font size whose strokes are wider than the blended pixels at their edges.
    /// </summary>
    private const double LargeFontSize = 48;

    [Test]
    [MatrixDataSource]
    public async Task SelectedText_EachVariant_IsWhite(
        [Matrix("Light", "Dark")] string variantName,
        [Matrix(nameof(TextBox), nameof(NumericUpDown), nameof(SelectableTextBlock))] string kindName)
    {
        // Arrange
        Control control = kindName switch
        {
            nameof(TextBox) => new TextBox { Text = "1111", FontSize = LargeFontSize },
            nameof(NumericUpDown) => new NumericUpDown { Value = 1111, FormatString = "0", FontSize = LargeFontSize },
            _ => new SelectableTextBlock { Text = "1111", FontSize = LargeFontSize }
        };

        using var window = ControlWindow.Show(control);
        window.Window.RequestedThemeVariant = variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light;

        // Act
        var textBounds = SelectText(control, window.Window);
        var (pixels, stride) = window.Capture();

        // Assert
        await Assert.That(ContainsWhitePixel(pixels, stride, textBounds)).IsTrue();
    }

    /// <summary>
    ///     Selects the complete text of a control and measures the bounds of its letters in the window.
    /// </summary>
    private static Rect SelectText(Control control, Visual window)
    {
        if (control is SelectableTextBlock textBlock)
        {
            textBlock.SelectAll();

            return new Rect(textBlock.TranslatePoint(point: default, window)!.Value, new Size(textBlock.TextLayout.Width, textBlock.Bounds.Height));
        }

        var textBox = control as TextBox ?? control.GetVisualDescendants().OfType<TextBox>().Single();
        textBox.Focus(NavigationMethod.Tab);
        textBox.SelectAll();
        var presenter = textBox.GetVisualDescendants().OfType<TextPresenter>().Single();

        return new Rect(presenter.TranslatePoint(point: default, window)!.Value, new Size(presenter.TextLayout.Width, presenter.TextLayout.Height));
    }

    private static bool ContainsWhitePixel(byte[] pixels, int stride, Rect bounds)
    {
        // The pixels at the edges also contain the color of the control
        var area = bounds.Deflate(2);

        for (var row = (int)Math.Ceiling(area.Top); row < (int)area.Bottom; row++)
        {
            for (var column = (int)Math.Ceiling(area.Left); column < (int)area.Right; column++)
            {
                var offset = row * stride + column * 4;
                if (pixels.AsSpan(offset, length: 3).IndexOfAnyExceptInRange((byte)240, byte.MaxValue) < 0)
                {
                    return true;
                }
            }
        }

        return false;
    }
}
