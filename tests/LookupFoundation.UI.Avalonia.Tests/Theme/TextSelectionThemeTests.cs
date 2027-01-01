using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Input;
using Avalonia.Styling;
using Avalonia.VisualTree;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Theme;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class TextSelectionThemeTests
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
        window.Window.RequestedThemeVariant = ThemeVariant.Parse(variantName);

        // Act
        var textBounds = SelectText(control, window.Window);
        var frame = window.Capture();

        // Assert
        // The pixels at the edges also contain the color of the control
        var pixels = frame.GetPixels(PixelRect.FromRect(textBounds.Deflate(2), scale: 1));
        await Assert.That(pixels).Contains(static pixel => pixel is { R: >= 240, G: >= 240, B: >= 240 });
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
}
