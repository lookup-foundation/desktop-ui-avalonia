using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Styles;

/// <summary>
///     Tests the style classes that remove the fill and the border of a control.
/// </summary>
[TestExecutor<HeadlessTestExecutor>]
public sealed class FramelessClassTests
{
    /// <summary>
    ///     The space around the control, which contains its focus frame.
    /// </summary>
    private const int Space = 12;

    /// <summary>
    ///     The smallest contrast of a focus frame to the page, from the success criterion 1.4.11 of WCAG 2.2.
    /// </summary>
    private const double FrameContrast = 3;

    [Test]
    [MatrixDataSource]
    public async Task Control_AtRestOrDisabled_DrawsNoFillAndNoBorder([Matrix("Light", "Dark")] string variantName, [Matrix("Button transparent", "ToggleButton transparent", "ComboBox subtle", "DropDownButton subtle", "SplitButton subtle", "ToggleSplitButton subtle")] string look, [Matrix(true, false)] bool isEnabled)
    {
        // Arrange
        using var colors = ThemeColors.Open(ParseVariant(variantName));
        var control = CreateControl(look);
        control.IsEnabled = isEnabled;

        // Act
        using var window = ShowOnPage(control, variantName);

        // Assert
        await Assert.That(ReadColors(window, RowsAboveText(control)).Distinct()).IsEquivalentTo([colors.Page]);
    }

    [Test]
    [MatrixDataSource]
    public async Task SubtleControl_UnderThePointer_HasTheFillOfASubtleButton([Matrix("Light", "Dark")] string variantName, [Matrix("ComboBox subtle", "DropDownButton subtle", "SplitButton subtle", "ToggleSplitButton subtle")] string look, [Matrix(true, false)] bool isPressed)
    {
        // Act
        var expectedFill = ReadFillUnderThePointer(CreateControl("Button subtle"), variantName, isPressed);
        var fill = ReadFillUnderThePointer(CreateControl(look), variantName, isPressed);

        // Assert
        await Assert.That(fill).IsEqualTo(expectedFill);
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task SubtleToggleSplitButton_SwitchedOn_HasTheFillOfASubtleToggleButton(string variantName)
    {
        // Arrange
        var toggleButton = new ToggleButton { Classes = { "subtle" }, Content = "Text", IsChecked = true };
        var splitButton = new ToggleSplitButton { Classes = { "subtle" }, Content = "Text", IsChecked = true };

        // Act
        using var toggleButtonWindow = ShowOnPage(toggleButton, variantName);
        using var splitButtonWindow = ShowOnPage(splitButton, variantName);

        // Assert
        var fill = ReadColors(toggleButtonWindow, FillPoint(toggleButton)).Single();
        await Assert.That(ReadColors(splitButtonWindow, FillPoint(splitButton)).Single()).IsEqualTo(fill);
    }

    [Test]
    [MatrixDataSource]
    public async Task Control_KeyboardFocus_DrawsAVisibleFrame([Matrix("Light", "Dark")] string variantName, [Matrix("Button transparent", "ToggleButton transparent", "ComboBox subtle", "DropDownButton subtle", "SplitButton subtle", "ToggleSplitButton subtle")] string look)
    {
        // Arrange
        using var colors = ThemeColors.Open(ParseVariant(variantName));
        var control = CreateControl(look);
        using var window = ShowOnPage(control, variantName);

        // Act
        window.Press(Key.Tab);

        // Assert
        var bounds = PixelRect.FromRect(control.Bounds, scale: 1);
        var aboveControl = new PixelRect(bounds.Center.X, y: 0, width: 1, bounds.Y + 1);
        await Assert.That(ReadColors(window, aboveControl).Max(color => ThemeColors.ContrastRatio(color, colors.Page))).IsGreaterThanOrEqualTo(FrameContrast);
    }

    [Test]
    [MatrixDataSource]
    public async Task Control_EachDensity_HasTheSizeOfTheControlWithoutAClass([Matrix(DensityStyle.Normal, DensityStyle.Compact)] DensityStyle density, [Matrix("Button transparent", "ToggleButton transparent", "ComboBox subtle", "DropDownButton subtle", "SplitButton subtle", "ToggleSplitButton subtle")] string look)
    {
        // Arrange
        ThemeLookup.FindTheme(Application.Current!).DensityStyle = density;
        var control = CreateControl(look);
        var defaultControl = CreateControl(look);
        defaultControl.Classes.Clear();

        // Act
        using var window = ControlWindow.Show(new StackPanel { Orientation = Orientation.Horizontal, Children = { control, defaultControl } });

        // Assert
        await Assert.That(control.Bounds.Size).IsEqualTo(defaultControl.Bounds.Size);
    }

    [Test]
    [MatrixDataSource]
    public async Task SubtleComboBox_WithAnError_HasTheErrorBorder([Matrix("Light", "Dark")] string variantName, [Matrix(true, false)] bool isPointerOver)
    {
        // Arrange
        using var colors = ThemeColors.Open(ParseVariant(variantName));
        var comboBox = CreateControl("ComboBox subtle");
        using var window = ShowOnPage(comboBox, variantName);

        // Act
        DataValidationErrors.SetErrors(comboBox, ["Select a color"]);
        window.Window.MouseMove(isPointerOver ? comboBox.Bounds.Center : default);
        Dispatcher.UIThread.RunJobs();

        // Assert
        var border = comboBox.GetVisualDescendants().OfType<Border>().First(border => border.Name == "Background");
        await Assert.That((border.BorderBrush as ISolidColorBrush)?.Color).IsEqualTo(colors.Resolve("SystemControlErrorTextForegroundBrush").Color);
    }

    private static Color ReadFillUnderThePointer(Control control, string variantName, bool isPressed)
    {
        using var window = ShowOnPage(control, variantName);
        var pointer = control.Bounds.TopLeft + new Point(x: 16, y: 16);

        window.Window.MouseMove(pointer);
        if (isPressed)
        {
            window.Window.MouseDown(pointer, MouseButton.Left);
        }

        Dispatcher.UIThread.RunJobs();

        return ReadColors(window, FillPoint(control)).Single();
    }

    private static ControlWindow ShowOnPage(Control control, string variantName)
    {
        control.Margin = new Thickness(Space);
        var window = ControlWindow.Show(control);
        window.Window.RequestedThemeVariant = ParseVariant(variantName);
        window.Window[!TemplatedControl.BackgroundProperty] = new DynamicResourceExtension("SolidBackgroundFillColorBaseBrush");

        // No time passes in the test: the fade to the color of a state never ends
        foreach (var part in control.GetVisualDescendants().OfType<Animatable>())
        {
            part.Transitions = null;
        }

        Dispatcher.UIThread.RunJobs();

        return window;
    }

    /// <summary>
    ///     Gets the rows of pixels above the text of the specified control, which cross its border, its fill, and the separator of a split button.
    /// </summary>
    private static PixelRect RowsAboveText(Control control)
    {
        return PixelRect.FromRect(control.Bounds, scale: 1).WithHeight(5);
    }

    private static PixelRect FillPoint(Control control)
    {
        var bounds = PixelRect.FromRect(control.Bounds, scale: 1);

        return new PixelRect(bounds.X + 8, bounds.Y + 4, width: 1, height: 1);
    }

    private static IReadOnlyList<Color> ReadColors(ControlWindow window, PixelRect area)
    {
        var (pixels, stride) = window.Capture();

        return
        [
            ..from y in Enumerable.Range(area.Y, area.Height)
            from x in Enumerable.Range(area.X, area.Width)
            let offset = y * stride + x * 4
            select Color.FromRgb(pixels[offset + 2], pixels[offset + 1], pixels[offset])
        ];
    }

    private static Control CreateControl(string look)
    {
        var names = look.Split(' ');
        Control control = names[0] switch
        {
            "Button" => new Button { Content = "Text" },
            "ToggleButton" => new ToggleButton { Content = "Text" },
            "ComboBox" => new ComboBox { Items = { "Text" }, SelectedIndex = 0 },
            "DropDownButton" => new DropDownButton { Content = "Text" },
            "SplitButton" => new SplitButton { Content = "Text" },
            "ToggleSplitButton" => new ToggleSplitButton { Content = "Text" },
            _ => throw new ArgumentOutOfRangeException(nameof(look), look, message: null)
        };

        control.Classes.Add(names[1]);

        return control;
    }

    private static ThemeVariant ParseVariant(string variantName)
    {
        return variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light;
    }
}
