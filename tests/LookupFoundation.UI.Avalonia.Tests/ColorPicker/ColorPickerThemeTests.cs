using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.ColorPicker;

using ColorPicker = global::Avalonia.Controls.ColorPicker;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class ColorPickerThemeTests
{
    private static readonly Color DodgerBlue = Color.Parse("#C01E90FF");

    public static IEnumerable<Func<(ThemeVariant Variant, DensityStyle Density)>> GetAppearances()
    {
        yield return () => (ThemeVariant.Light, DensityStyle.Normal);
        yield return () => (ThemeVariant.Light, DensityStyle.Compact);
        yield return () => (ThemeVariant.Dark, DensityStyle.Normal);
        yield return () => (ThemeVariant.Dark, DensityStyle.Compact);
    }

    [Test]
    [MethodDataSource(nameof(GetAppearances))]
    public async Task Open_EveryAppearance_DrawsEveryPart(ThemeVariant variant, DensityStyle density, CancellationToken cancellationToken)
    {
        // Arrange
        ThemeLookup.FindTheme(Application.Current!).DensityStyle = density;

        // Act
        using var window = ColorPickerWindow.Open(new ColorPicker { Color = DodgerBlue }, variant);
        await WaitForBitmapsAsync(window, cancellationToken);
        var spectrum = window.ReadColors(window.Spectrum, new Point(0.02, 0.02), new Point(0.98, 0.02), new Point(0.5, 0.98));
        var hues = window.ReadColors(window.HueSlider, new Point(1 / 3d, 0.5), new Point(2 / 3d, 0.5), new Point(0.98, 0.5));
        var opacities = window.ReadColors(window.AlphaSlider, new Point(0.05, 0.5), new Point(0.95, 0.5));

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(spectrum[0]).Satisfies(color => color is { R: > 240, G: > 240, B: > 240 }).Because("the top left corner of the spectrum is white");
            await Assert.That(spectrum[1]).Satisfies(color => color is { R: < 20, B: > 240 }).Because("the top right corner is the pure hue");
            await Assert.That(spectrum[2]).Satisfies(color => color is { R: < 20, G: < 20, B: < 20 }).Because("the bottom is black");
            await Assert.That(hues[0]).Satisfies(color => color is { R: < 20, G: > 240, B: < 20 });
            await Assert.That(hues[1]).Satisfies(color => color is { R: < 20, G: < 20, B: > 240 });
            await Assert.That(hues[2]).Satisfies(color => color is { R: > 240, G: < 20 });
            await Assert.That(opacities[1]).Satisfies(color => color is { R: < 60, B: > 230 }).Because("the right end of the opacity bar is the opaque color");
            await Assert.That(int.Abs(opacities[0].R - opacities[0].B)).IsLessThan(40).Because("the left end shows the surface under the bar");
            await Assert.That(window.HexTextBox.IsEffectivelyVisible).IsTrue();
            await Assert.That(window.HexTextBox.Text).IsEqualTo("C01E90FF");
        }
    }

    [Test]
    [Arguments("FF0000", "#FFFF0000", 0d, 100d)]
    [Arguments("#8000ff00", "#8000FF00", 120d, 50d)]
    [Arguments("0F0", "#FF00FF00", 120d, 100d)]
    public async Task HexTextBox_CodeAndEnter_MovesTheSpectrumAndTheBars(string code, string expectedColor, double expectedHue, double expectedOpacity)
    {
        // Arrange
        var picker = new ColorPicker { Color = DodgerBlue };
        using var window = ColorPickerWindow.Open(picker);

        // Act
        window.TypeCode(code);
        window.Press(Key.Enter);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(picker.Color).IsEqualTo(Color.Parse(expectedColor));
            await Assert.That(window.Spectrum.Color).IsEqualTo(Color.Parse(expectedColor));
            await Assert.That(window.HueSlider.Value).IsEqualTo(expectedHue).Within(0.5);
            await Assert.That(window.AlphaSlider.Value).IsEqualTo(expectedOpacity).Within(0.5);
        }
    }

    [Test]
    [Arguments("blue")]
    [Arguments("12345")]
    [Arguments("")]
    public async Task HexTextBox_InvalidCodeAndFocusLost_RestoresTheColor(string code)
    {
        // Arrange
        var picker = new ColorPicker { Color = DodgerBlue };
        using var window = ColorPickerWindow.Open(picker);

        // Act
        window.TypeCode(code);
        window.Press(Key.Tab);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(window.HexTextBox.IsFocused).IsFalse();
            await Assert.That(window.HexTextBox.Text).IsEqualTo("C01E90FF");
            await Assert.That(picker.Color).IsEqualTo(DodgerBlue);
        }
    }

    [Test]
    public async Task Spectrum_Clicked_UpdatesTheCodeButNotTheHueAndTheOpacity(CancellationToken cancellationToken)
    {
        // Arrange
        var picker = new ColorPicker { Color = DodgerBlue };
        using var window = ColorPickerWindow.Open(picker);
        await WaitForBitmapsAsync(window, cancellationToken);

        // Act
        window.Click(window.Spectrum, horizontal: 0.5, vertical: 0.5);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(picker.HsvColor.S).IsEqualTo(0.5).Within(0.02);
            await Assert.That(picker.HsvColor.V).IsEqualTo(0.5).Within(0.02);
            await Assert.That(window.HueSlider.Value).IsEqualTo(DodgerBlue.ToHsv().H).Within(0.5);
            await Assert.That(window.AlphaSlider.Value).IsEqualTo(DodgerBlue.ToHsv().A * 100).Within(0.5);
            await Assert.That(window.HexTextBox.Text).IsEqualTo(FormatCode(picker.Color));
        }
    }

    [Test]
    public async Task HueSlider_Clicked_UpdatesTheSpectrumAndTheCode()
    {
        // Arrange
        var picker = new ColorPicker { Color = DodgerBlue };
        using var window = ColorPickerWindow.Open(picker);

        // Act
        window.Click(window.HueSlider, horizontal: 0.25, vertical: 0.5);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(picker.HsvColor.H).IsEqualTo(90).Within(10);
            await Assert.That(window.Spectrum.HsvColor.H).IsEqualTo(picker.HsvColor.H);
            await Assert.That(window.HexTextBox.Text).IsEqualTo(FormatCode(picker.Color));
        }
    }

    [Test]
    public async Task AlphaSlider_Clicked_ChangesOnlyTheOpacity()
    {
        // Arrange
        var picker = new ColorPicker { Color = DodgerBlue };
        using var window = ColorPickerWindow.Open(picker);

        // Act
        window.Click(window.AlphaSlider, horizontal: 0.25, vertical: 0.5);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(picker.Color.A).IsBetween((byte)48, (byte)80);
            await Assert.That(window.HexTextBox.Text).IsEqualTo($"{picker.Color.A:X2}1E90FF");
        }
    }

    [Test]
    public async Task IsAlphaVisible_False_HidesTheOpacityInTheFlyoutAndTheCode()
    {
        // Arrange
        var picker = new ColorPicker { Color = DodgerBlue, IsAlphaVisible = false };

        // Act
        using var window = ColorPickerWindow.Open(picker);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(window.AlphaSlider.IsVisible).IsFalse();
            await Assert.That(window.HexTextBox.Text).IsEqualTo("1E90FF");
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task Height_EveryDensityAndScaling_IsTheHeightOfTheDensity([Matrix(DensityStyle.Normal, DensityStyle.Compact)] DensityStyle density, [Matrix(1d, 1.5d, 2d)] double scaling)
    {
        // Arrange
        ThemeLookup.FindTheme(Application.Current!).DensityStyle = density;
        var picker = new ColorPicker { Color = DodgerBlue };
        using var window = ColorPickerWindow.Show(picker);

        // Act
        window.Window.SetRenderScaling(scaling);
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(picker.Bounds.Height).IsEqualTo(density == DensityStyle.Compact ? 28 : 32);
    }

    [Test]
    public async Task AutomationName_PickerWithAName_IsTheNameOfTheButton()
    {
        // Arrange
        var picker = new ColorPicker();
        AutomationProperties.SetName(picker, "Pen color");

        // Act
        using var window = ColorPickerWindow.Show(picker);

        // Assert
        await Assert.That(AutomationProperties.GetName(picker.GetVisualDescendants().OfType<DropDownButton>().Single())).IsEqualTo("Pen color");
    }

    [Test]
    [MethodDataSource(nameof(GetAppearances))]
    public async Task ColorView_EveryAppearance_DrawsTheOutlineOfTheSpectrum(ThemeVariant variant, DensityStyle density)
    {
        // Arrange
        ThemeLookup.FindTheme(Application.Current!).DensityStyle = density;
        var view = new ColorView { Color = DodgerBlue };

        // Act
        using var window = ColorPickerWindow.Show(view, variant);
        var outline = view.GetVisualDescendants().OfType<Rectangle>().Single(rectangle => rectangle.Name == "BorderRectangle");

        // Assert
        await Assert.That(outline.Stroke).IsSameReferenceAs(window.Window.FindResource(variant, "ControlStrokeColorDefaultBrush"));
    }

    [Test]
    public async Task ColorView_TranslucentColor_ShowsTheCodeInXaml()
    {
        // Arrange
        var view = new ColorView { Color = DodgerBlue, SelectedIndex = (int)ColorViewTab.Components };

        // Act
        using var window = ColorPickerWindow.Show(view);

        // Assert
        var code = view.GetVisualDescendants().OfType<TextBox>().Single(static textBox => textBox.Name is "PART_HexTextBox");
        await Assert.That(Color.Parse($"#{code.Text}")).IsEqualTo(DodgerBlue);
    }

    private static string FormatCode(Color color)
    {
        return $"{color.A:X2}{color.R:X2}{color.G:X2}{color.B:X2}";
    }

    /// <summary>
    ///     Waits until the thread pool has computed the bitmaps of the spectrum and the bars.
    /// </summary>
    /// <remarks>The spectrum ignores a click before its bitmap is ready.</remarks>
    private static async Task WaitForBitmapsAsync(ColorPickerWindow window, CancellationToken cancellationToken)
    {
        var rectangle = window.Spectrum.GetVisualDescendants().OfType<Rectangle>().Single(rectangle => rectangle.Name == "PART_SpectrumRectangle");

        while (rectangle.Fill is not ImageBrush || window.HueSlider.Background is not ImageBrush || window.AlphaSlider.Background is not ImageBrush)
        {
            await Task.Yield();
            Dispatcher.UIThread.RunJobs();
            cancellationToken.ThrowIfCancellationRequested();
        }
    }
}
