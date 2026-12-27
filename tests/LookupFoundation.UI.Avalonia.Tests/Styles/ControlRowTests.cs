using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Styles;

[TestExecutor<HeadlessTestExecutor>]
public sealed class ControlRowTests
{
    /// <summary>
    ///     The largest difference of two sizes that the renderer draws on the same pixels.
    /// </summary>
    private const double SamePixels = 0.01;

    [Test]
    [MatrixDataSource]
    public async Task Height_ControlsOfASingleLine_IsTheHeightOfTheDensity(
        [Matrix(DensityStyle.Normal, DensityStyle.Compact)] DensityStyle density,
        [Matrix(1d, 1.25, 1.5, 2d)] double scaling)
    {
        // Arrange
        ThemeLookup.FindTheme(Application.Current!).DensityStyle = density;
        var row = CreateRow();

        // Act
        using var window = ShowScaled(row, scaling);

        // Assert
        await AssertHeights(row, GetHeight(density));
    }

    [Test]
    [MatrixDataSource]
    public async Task Height_DensityChangesInAnOpenWindow_IsTheHeightOfTheOtherDensity(
        [Matrix(DensityStyle.Normal, DensityStyle.Compact)] DensityStyle density,
        [Matrix(1d, 1.25, 1.5, 2d)] double scaling)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        theme.DensityStyle = density == DensityStyle.Compact ? DensityStyle.Normal : DensityStyle.Compact;
        var row = CreateRow();
        using var window = ShowScaled(row, scaling);

        // Act
        theme.DensityStyle = density;
        Dispatcher.UIThread.RunJobs();

        // Assert
        await AssertHeights(row, GetHeight(density));
    }

    [Test]
    [MatrixDataSource]
    public async Task Text_ControlsOfASingleLine_IsOnOneLine(
        [Matrix(DensityStyle.Normal, DensityStyle.Compact)] DensityStyle density,
        [Matrix(1d, 1.25, 1.5, 2d)] double scaling)
    {
        // Arrange
        ThemeLookup.FindTheme(Application.Current!).DensityStyle = density;
        var row = CreateRow();

        // Act
        using var window = ShowScaled(row, scaling);

        // Assert
        var devicePixel = 1 / scaling + SamePixels;
        var buttonBaseline = TextBaseline.Find(row.Children[0], row);
        using (Assert.Multiple())
        {
            foreach (var control in row.Children)
            {
                await Assert.That(TextBaseline.Find(control, row)).IsEqualTo(buttonBaseline).Within(devicePixel).Because($"{control.GetType().Name} stands beside a button");
            }
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task Position_RowTallerThanTheControl_IsTheVerticalCenter(
        [Matrix("Button", "AutoCompleteBox", "ComboBox", "EditableComboBox")] string controlName,
        [Matrix(DensityStyle.Normal, DensityStyle.Compact)] DensityStyle density)
    {
        // Arrange
        ThemeLookup.FindTheme(Application.Current!).DensityStyle = density;
        var control = CreateControl(controlName);

        // Act
        using var window = ControlWindow.Show(new StackPanel { Height = 60, Orientation = Orientation.Horizontal, Children = { control } });

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(control.Bounds.Height).IsEqualTo(GetHeight(density));
            await Assert.That(control.Bounds.Center.Y).IsEqualTo(30);
        }
    }

    [Test]
    [Arguments("Button")]
    [Arguments("ToggleButton")]
    [Arguments("HyperlinkButton")]
    public async Task Height_ButtonWithALowerHeight_IsTheHeightOfTheApplication(string controlName)
    {
        // Arrange
        var button = CreateControl(controlName);
        button.Height = 20;

        // Act
        using var window = ControlWindow.Show(button);

        // Assert
        await Assert.That(button.Bounds.Height).IsEqualTo(20);
    }

    [Test]
    [Arguments("Button")]
    [Arguments("ToggleButton")]
    [Arguments("HyperlinkButton")]
    public async Task Height_ButtonWithoutAPadding_IsTheHeightOfItsText(string controlName)
    {
        // Arrange
        var button = CreateControl(controlName);
        button.SetValue(TemplatedControl.PaddingProperty, new Thickness(0));

        // Act
        using var window = ControlWindow.Show(button);

        // Assert
        var text = button.GetVisualDescendants().OfType<TextBlock>().Single();
        var border = button.GetValue(TemplatedControl.BorderThicknessProperty);
        await Assert.That(button.Bounds.Height).IsEqualTo(text.Bounds.Height + border.Top + border.Bottom);
    }

    [Test]
    [Arguments("Button")]
    [Arguments("ToggleButton")]
    [Arguments("RepeatButton")]
    [Arguments("HyperlinkButton")]
    [Arguments("DropDownButton")]
    public async Task Height_ApplicationReplacesTheButtonPadding_IsTheHeightOfTheDensity(string controlName)
    {
        // Arrange
        var button = CreateControl(controlName);
        var row = new StackPanel { Orientation = Orientation.Horizontal, Children = { button }, Resources = { ["ButtonPadding"] = new Thickness(20, 2) } };

        // Act
        using var window = ControlWindow.Show(row);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(button.GetValue(TemplatedControl.PaddingProperty)).IsEqualTo(new Thickness(20, 2));
            await Assert.That(button.Bounds.Height).IsEqualTo(32);
        }
    }

    private static double GetHeight(DensityStyle density)
    {
        return density == DensityStyle.Compact ? 28 : 32;
    }

    private static async Task AssertHeights(StackPanel row, double expectedHeight)
    {
        using (Assert.Multiple())
        {
            await Assert.That(row.Bounds.Height).IsEqualTo(expectedHeight).Within(SamePixels);
            foreach (var control in row.Children)
            {
                await Assert.That(control.Bounds.Height).IsEqualTo(expectedHeight).Within(SamePixels).Because($"{control.GetType().Name} is a control of a single line");
            }
        }
    }

    private static StackPanel CreateRow()
    {
        string[] controlNames =
        [
            "Button", "ToggleButton", "RepeatButton", "HyperlinkButton", "DropDownButton", "SplitButton", "ToggleSplitButton", "Segmented",
            "TextBox", "AutoCompleteBox", "ComboBox", "EditableComboBox", "NumericUpDown", "CalendarDatePicker", "DatePicker", "TimePicker"
        ];

        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        row.Children.AddRange(controlNames.Select(CreateControl));
        row.Children.AddRange(controlNames.Select(CreateControl).OfType<ContentControl>().Select(AddIcon));

        return row;
    }

    private static ContentControl AddIcon(ContentControl button)
    {
        var text = new TextBlock { Text = "Text", VerticalAlignment = VerticalAlignment.Center };
        button.Content = new StackPanel { Orientation = Orientation.Horizontal, Children = { new SymbolIcon { Symbol = Symbol.Link }, text } };

        return button;
    }

    private static ControlWindow ShowScaled(Control content, double scaling)
    {
        var window = ControlWindow.Show(content, width: 3200);
        window.Window.SetRenderScaling(scaling);
        Dispatcher.UIThread.RunJobs();

        return window;
    }

    private static Control CreateControl(string controlName)
    {
        return controlName switch
        {
            "Button" => new Button { Content = "Text" },
            "ToggleButton" => new ToggleButton { Content = "Text" },
            "RepeatButton" => new RepeatButton { Content = "Text" },
            "HyperlinkButton" => new HyperlinkButton { Content = "Text" },
            "DropDownButton" => new DropDownButton { Content = "Text" },
            "SplitButton" => new SplitButton { Content = "Text" },
            "ToggleSplitButton" => new ToggleSplitButton { Content = "Text" },
            "Segmented" => new Segmented { Items = { "Day", "Week" } },
            "TextBox" => new TextBox { Text = "Text" },
            "AutoCompleteBox" => new AutoCompleteBox { Text = "Text" },
            "ComboBox" => new ComboBox { Items = { "Text" }, SelectedIndex = 0 },
            "EditableComboBox" => new ComboBox { IsEditable = true, Text = "Text" },
            "NumericUpDown" => new NumericUpDown { Value = 1 },
            "CalendarDatePicker" => new CalendarDatePicker { SelectedDate = new DateTime(2026, 3, 14) },
            "DatePicker" => new DatePicker { SelectedDate = new DateTimeOffset(2026, 3, 14, 0, 0, 0, TimeSpan.Zero) },
            "TimePicker" => new TimePicker { SelectedTime = new TimeSpan(9, 30, 0) },
            _ => throw new ArgumentOutOfRangeException(nameof(controlName), controlName, message: null)
        };
    }
}
