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
internal sealed class FramelessClassTests
{
    [Test]
    [MatrixDataSource]
    public async Task Control_AtRestOrDisabled_DrawsNoFillAndNoBorder([Matrix("Light", "Dark")] string variantName, [Matrix("Button transparent", "ToggleButton transparent", "ComboBox subtle", "DropDownButton subtle", "SplitButton subtle", "ToggleSplitButton subtle")] string controlName, [Matrix(true, false)] bool isEnabled)
    {
        // Arrange
        using var colors = ThemeColors.Open(ThemeVariant.Parse(variantName));
        var control = CreateControl(controlName);
        control.IsEnabled = isEnabled;

        // Act
        using var window = ShowOnPage(control, variantName);

        // Assert
        await Assert.That(window.Capture().GetPixels(GetRowsAboveText(control)).Distinct()).IsEquivalentTo([colors.Page]);
    }

    [Test]
    [MatrixDataSource]
    public async Task SubtleControl_UnderThePointer_HasTheFillOfASubtleButton([Matrix("Light", "Dark")] string variantName, [Matrix("ComboBox subtle", "DropDownButton subtle", "SplitButton subtle", "ToggleSplitButton subtle")] string controlName, [Matrix(true, false)] bool isPressed)
    {
        // Act
        var expectedFill = ReadPointerOverFill(CreateControl("Button subtle"), variantName, isPressed);
        var fill = ReadPointerOverFill(CreateControl(controlName), variantName, isPressed);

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
        var fill = toggleButtonWindow.Capture().GetPixel(GetFillPixel(toggleButton));
        await Assert.That(splitButtonWindow.Capture().GetPixel(GetFillPixel(splitButton))).IsEqualTo(fill);
    }

    [Test]
    [MatrixDataSource]
    public async Task Control_EachDensity_HasTheSizeOfTheControlWithoutAClass([Matrix(DensityStyle.Normal, DensityStyle.Compact)] DensityStyle density, [Matrix("Button transparent", "ToggleButton transparent", "ComboBox subtle", "DropDownButton subtle", "SplitButton subtle", "ToggleSplitButton subtle")] string controlName)
    {
        // Arrange
        ThemeLookup.FindTheme(Application.Current!).DensityStyle = density;
        var control = CreateControl(controlName);
        var defaultControl = CreateControl(controlName);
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
        using var colors = ThemeColors.Open(ThemeVariant.Parse(variantName));
        var comboBox = CreateControl("ComboBox subtle");
        using var window = ShowOnPage(comboBox, variantName);

        // Act
        DataValidationErrors.SetErrors(comboBox, ["Select a color"]);
        window.Window.MouseMove(isPointerOver ? comboBox.Bounds.Center : default);
        Dispatcher.UIThread.RunJobs();

        // Assert
        var border = comboBox.GetVisualDescendants().OfType<Border>().First(border => border.Name == "Background");
        await Assert.That(ThemeColors.GetColor(border.BorderBrush)).IsEqualTo(colors.Resolve("SystemControlErrorTextForegroundBrush").Color);
    }

    private static Color ReadPointerOverFill(Control control, string variantName, bool isPressed)
    {
        using var window = ShowOnPage(control, variantName);
        var pointer = control.Bounds.TopLeft + new Point(x: 16, y: 16);

        window.Window.MouseMove(pointer);
        if (isPressed)
        {
            window.Window.MouseDown(pointer, MouseButton.Left);
        }

        Dispatcher.UIThread.RunJobs();

        return window.Capture().GetPixel(GetFillPixel(control));
    }

    private static ControlWindow ShowOnPage(Control control, string variantName)
    {
        var window = ControlWindow.Show(control);
        window.Window.RequestedThemeVariant = ThemeVariant.Parse(variantName);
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
    private static PixelRect GetRowsAboveText(Control control)
    {
        return PixelRect.FromRect(control.Bounds, scale: 1).WithHeight(5);
    }

    private static Point GetFillPixel(Control control)
    {
        return control.Bounds.TopLeft + new Point(x: 8, y: 4);
    }

    private static Control CreateControl(string controlName)
    {
        var names = controlName.Split(' ');
        Control control = names[0] switch
        {
            "Button" => new Button { Content = "Text" },
            "ToggleButton" => new ToggleButton { Content = "Text" },
            "ComboBox" => new ComboBox { Items = { "Text" }, SelectedIndex = 0 },
            "DropDownButton" => new DropDownButton { Content = "Text" },
            "SplitButton" => new SplitButton { Content = "Text" },
            "ToggleSplitButton" => new ToggleSplitButton { Content = "Text" },
            _ => throw new ArgumentOutOfRangeException(nameof(controlName), controlName, message: null)
        };

        control.Classes.Add(names[1]);

        return control;
    }
}
