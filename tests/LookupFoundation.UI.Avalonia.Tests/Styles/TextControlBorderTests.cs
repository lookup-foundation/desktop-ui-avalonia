using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Styles;

[TestExecutor<HeadlessTestExecutor>]
public sealed class TextControlBorderTests
{
    /// <summary>
    ///     The width of a control, with the text at the left edge and the buttons at the right edge.
    /// </summary>
    private const int ControlWidth = 170;

    /// <summary>
    ///     The height of a control of a single line in the normal density.
    /// </summary>
    private const int ControlHeight = 32;

    /// <summary>
    ///     A column of the control between its text and its buttons.
    /// </summary>
    private const int EmptyColumn = 80;

    /// <summary>
    ///     A column of a combo box between its arrow and its right edge.
    /// </summary>
    private const int ArrowColumn = 164;

    /// <summary>
    ///     The contrast that WCAG 2 requires of the visual information that identifies a state of a control.
    /// </summary>
    private const double MinimumContrast = 3;

    [Test]
    [MatrixDataSource]
    public async Task Border_AtRestAndUnderThePointer_HasTheColorsOfAComboBox(
        [Matrix("TextBox", "ReadOnlyTextBox", "AutoCompleteBox", "NumericUpDown", "ButtonSpinner", "CalendarDatePicker", "EditableComboBox")] string controlName,
        [Matrix("Light", "Dark")] string variantName,
        [Matrix(false, true)] bool isPointerOver)
    {
        // Arrange
        using var comboBox = ShowControl(new ComboBox { Width = ControlWidth }, variantName);
        using var control = ShowControl(CreateControl(controlName), variantName);

        // Act
        if (isPointerOver)
        {
            MovePointerOver(comboBox);
            MovePointerOver(control);
        }

        // Assert
        await Assert.That(ReadBorder(control)).IsEqualTo(ReadBorder(comboBox));
    }

    [Test]
    [MatrixDataSource]
    public async Task Border_Focused_IsOnePixelOfTheStrongStrokeOnEachSide(
        [Matrix("TextBox", "ReadOnlyTextBox", "AutoCompleteBox", "NumericUpDown", "ButtonSpinner", "CalendarDatePicker", "EditableComboBox")] string controlName,
        [Matrix("Light", "Dark")] string variantName)
    {
        // Arrange
        using var colors = ThemeColors.Open(ParseVariant(variantName));
        using var window = ShowControl(CreateControl(controlName), variantName);
        var expectedColor = colors.Paint("ControlStrongStrokeColorDefaultBrush", colors.Page);

        // Act
        FocusControl(window);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(ReadBorder(window).IsEvenlyDrawnIn(expectedColor)).IsTrue();
            await Assert.That(ReadPixel(window, EmptyColumn, ControlHeight - 2)).IsEqualTo(ReadPixel(window, EmptyColumn, ControlHeight - 4)).Because("the pixel over the bottom border belongs to the fill");
            await Assert.That(ThemeColors.ContrastRatio(expectedColor, colors.Page)).IsGreaterThanOrEqualTo(MinimumContrast);
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task Border_Focused_StandsOutFromThePageMoreThanAtRest(
        [Matrix("TextBox", "AutoCompleteBox", "NumericUpDown", "CalendarDatePicker", "EditableComboBox")] string controlName,
        [Matrix("Light", "Dark")] string variantName)
    {
        // Arrange
        using var colors = ThemeColors.Open(ParseVariant(variantName));
        using var window = ShowControl(CreateControl(controlName), variantName);
        var rest = ReadBorder(window);

        // Act
        FocusControl(window);

        // Assert
        var focused = ReadBorder(window);
        using (Assert.Multiple())
        {
            await Assert.That(ThemeColors.ContrastRatio(focused.Left, colors.Page)).IsGreaterThan(ThemeColors.ContrastRatio(rest.Left, colors.Page));
            await Assert.That(ThemeColors.ContrastRatio(focused.Top, colors.Page)).IsGreaterThan(ThemeColors.ContrastRatio(rest.Top, colors.Page));
            await Assert.That(ThemeColors.ContrastRatio(focused.Right, colors.Page)).IsGreaterThan(ThemeColors.ContrastRatio(rest.Right, colors.Page));
            await Assert.That(ThemeColors.ContrastRatio(focused.Bottom, colors.Page)).IsGreaterThan(ThemeColors.ContrastRatio(rest.Bottom, colors.Page));
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task Border_ValidationError_HasTheColorOfTheErrorAtRestAndWithTheFocus(
        [Matrix("TextBox", "AutoCompleteBox", "NumericUpDown", "CalendarDatePicker", "EditableComboBox")] string controlName,
        [Matrix("Light", "Dark")] string variantName)
    {
        // Arrange
        using var colors = ThemeColors.Open(ParseVariant(variantName));
        var control = CreateControl(controlName);
        DataValidationErrors.SetErrors(control, ["Enter a number"]);
        using var window = ShowControl(control, variantName);
        var errorColor = colors.Paint("SystemFillColorCriticalBrush", colors.Page);
        var rest = ReadBorder(window);

        // Act
        FocusControl(window);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(rest.IsEvenlyDrawnIn(errorColor)).IsTrue();
            await Assert.That(ReadBorder(window).IsEvenlyDrawnIn(errorColor)).IsTrue();
        }
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task Fill_DisabledEditableComboBox_IsTheSameUnderTheTextAndUnderTheArrow(string variantName)
    {
        // Arrange
        var comboBox = CreateControl("EditableComboBox");
        comboBox.IsEnabled = false;

        // Act
        using var window = ShowControl(comboBox, variantName);

        // Assert
        var textFill = ReadPixel(window, EmptyColumn, ControlHeight / 2);
        var arrowFill = ReadPixel(window, ArrowColumn, ControlHeight / 2);
        await Assert.That(textFill).IsEqualTo(arrowFill);
    }

    /// <summary>
    ///     Shows the specified control on the page color of a theme variant, away from the pointer.
    /// </summary>
    /// <param name="control">The control to show.</param>
    /// <param name="variantName">The name of the theme variant.</param>
    /// <returns>The shown window.</returns>
    private static ControlWindow ShowControl(Control control, string variantName)
    {
        using var colors = ThemeColors.Open(ParseVariant(variantName));
        var window = ControlWindow.Show(control);

        // A combo box fades its fill after a change of the theme variant: two frames of the fade have different colors
        foreach (var visual in window.Window.GetVisualDescendants())
        {
            visual.Transitions = null;
        }

        window.Window.RequestedThemeVariant = ParseVariant(variantName);
        window.Window.Background = new SolidColorBrush(colors.Page);
        window.Window.MouseMove(new Point(ControlWidth * 2, ControlHeight * 3));
        Dispatcher.UIThread.RunJobs();

        return window;
    }

    private static void MovePointerOver(ControlWindow window)
    {
        window.Window.MouseMove(new Point(EmptyColumn, ControlHeight / 2d));
        Dispatcher.UIThread.RunJobs();
    }

    private static void FocusControl(ControlWindow window)
    {
        var buttonSpinner = window.Window.GetVisualDescendants().OfType<ButtonSpinner>().FirstOrDefault(spinner => spinner.TemplatedParent is null);
        Control target = buttonSpinner is null ? FindTextBox(window) : buttonSpinner;

        target.Focus();
        Dispatcher.UIThread.RunJobs();
    }

    private static TextBox FindTextBox(ControlWindow window)
    {
        return window.Window.GetVisualDescendants().OfType<TextBox>().First(textBox => textBox.IsEffectivelyVisible);
    }

    private static BorderColors ReadBorder(ControlWindow window)
    {
        return new BorderColors(
            ReadPixel(window, column: 0, ControlHeight / 2),
            ReadPixel(window, EmptyColumn, row: 0),
            ReadPixel(window, ControlWidth - 1, ControlHeight / 2),
            ReadPixel(window, EmptyColumn, ControlHeight - 1));
    }

    private static Color ReadPixel(ControlWindow window, int column, int row)
    {
        var (pixels, stride) = window.Capture();
        var offset = row * stride + column * 4;

        return Color.FromRgb(pixels[offset + 2], pixels[offset + 1], pixels[offset]);
    }

    private static ThemeVariant ParseVariant(string variantName)
    {
        return variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light;
    }

    private static Control CreateControl(string controlName)
    {
        return controlName switch
        {
            "TextBox" => new TextBox { Width = ControlWidth, Text = "Text" },
            "ReadOnlyTextBox" => new TextBox { Width = ControlWidth, Text = "Text", IsReadOnly = true },
            "AutoCompleteBox" => new AutoCompleteBox { Width = ControlWidth, Text = "Text" },
            "NumericUpDown" => new NumericUpDown { Width = ControlWidth, Value = 1 },
            "ButtonSpinner" => new ButtonSpinner { Width = ControlWidth, Content = "Text" },
            "CalendarDatePicker" => new CalendarDatePicker { Width = ControlWidth, SelectedDate = new DateTime(2026, 3, 14) },
            "EditableComboBox" => new ComboBox { Width = ControlWidth, IsEditable = true, Text = "Text" },
            _ => throw new ArgumentOutOfRangeException(nameof(controlName), controlName, message: null)
        };
    }

    /// <summary>
    ///     Represents the rendered color of each side of a border.
    /// </summary>
    private readonly record struct BorderColors(Color Left, Color Top, Color Right, Color Bottom)
    {
        /// <summary>
        ///     Determines whether each side has the specified color.
        /// </summary>
        /// <param name="color">The expected color of each side.</param>
        /// <returns><see langword="true" /> if each side has the color; otherwise, <see langword="false" />.</returns>
        /// <remarks>The renderer rounds a translucent color to a neighboring value of a channel.</remarks>
        public bool IsEvenlyDrawnIn(Color color)
        {
            return new[] { Left, Top, Right, Bottom }.All(side => Math.Abs(side.R - color.R) <= 1 && Math.Abs(side.G - color.G) <= 1 && Math.Abs(side.B - color.B) <= 1);
        }
    }
}
