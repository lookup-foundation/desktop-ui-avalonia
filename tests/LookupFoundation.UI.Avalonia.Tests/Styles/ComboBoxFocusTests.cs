using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Styles;

[TestExecutor<HeadlessTestExecutor>]
public sealed class ComboBoxFocusTests
{
    /// <summary>
    ///     The smallest contrast of a focus frame to the page, from the success criterion 1.4.11 of WCAG 2.2.
    /// </summary>
    private const double FrameContrast = 3;

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task ComboBox_KeyboardFocus_DrawsAVisibleFrameAroundTheControl(string variantName)
    {
        // Arrange
        var variant = variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light;
        using var colors = ThemeColors.Open(variant);
        var comboBox = CreateComboBox();
        using var window = ControlWindow.Show(comboBox);
        window.Window.RequestedThemeVariant = variant;
        window.Window[!TemplatedControl.BackgroundProperty] = new DynamicResourceExtension("SolidBackgroundFillColorBaseBrush");

        // Act
        window.Press(Key.Tab);

        // Assert
        var (pixels, stride) = window.Capture();
        var contrasts = Enumerable.Range(0, (int)comboBox.Bounds.Top)
            .Select(y => y * stride + (int)comboBox.Bounds.Center.X * 4)
            .Select(offset => Color.FromRgb(pixels[offset + 2], pixels[offset + 1], pixels[offset]))
            .Select(color => ThemeColors.ContrastRatio(color, colors.Page));
        await Assert.That(contrasts.Max()).IsGreaterThanOrEqualTo(FrameContrast);
    }

    [Test]
    public async Task ComboBox_PointerOnTheFocusFrame_IsOutsideTheComboBox()
    {
        // Arrange
        var comboBox = CreateComboBox();
        using var window = ControlWindow.Show(comboBox);
        window.Press(Key.Tab);

        // Act
        window.Window.MouseMove(new Point(comboBox.Bounds.Center.X, comboBox.Bounds.Top - 2));
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(comboBox.IsPointerOver).IsFalse();
    }

    private static ComboBox CreateComboBox()
    {
        return new ComboBox { Items = { "Text" }, SelectedIndex = 0, Margin = new Thickness(12) };
    }
}
