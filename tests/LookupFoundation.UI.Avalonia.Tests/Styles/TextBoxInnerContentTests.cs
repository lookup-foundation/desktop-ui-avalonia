using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Styles;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class TextBoxInnerContentTests
{
    [Test]
    [Arguments(nameof(TextBox), "Left", DensityStyle.Normal, 32d)]
    [Arguments(nameof(TextBox), "Left", DensityStyle.Compact, 28d)]
    [Arguments(nameof(TextBox), "Right", DensityStyle.Normal, 32d)]
    [Arguments(nameof(TextBox), "Right", DensityStyle.Compact, 28d)]
    [Arguments("FocusedTextBoxWithClearButton", "Left", DensityStyle.Normal, 32d)]
    [Arguments("FocusedTextBoxWithClearButton", "Left", DensityStyle.Compact, 28d)]
    [Arguments(nameof(AutoCompleteBox), "Right", DensityStyle.Normal, 32d)]
    [Arguments(nameof(AutoCompleteBox), "Right", DensityStyle.Compact, 28d)]
    [Arguments(nameof(NumericUpDown), "Left", DensityStyle.Normal, 32d)]
    [Arguments(nameof(NumericUpDown), "Left", DensityStyle.Compact, 28d)]
    public async Task InnerContent_IconInEachDensity_KeepsTheRowHeight(string controlName, string side, DensityStyle density, double expectedHeight)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var control = CreateControl(controlName, side, new SymbolIcon { Symbol = Symbol.Search });
        var window = new Window
        {
            Content = new StackPanel
            {
                Children = { control }
            }
        };

        theme.DensityStyle = density;

        // Act
        window.Show();
        if (controlName == "FocusedTextBoxWithClearButton")
        {
            control.Focus();
        }

        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(control.Bounds.Height).IsEqualTo(expectedHeight);

        window.Close();
        theme.DensityStyle = DensityStyle.Normal;
    }

    [Test]
    [Arguments(nameof(TextBox), "Left", 10d, 0d)]
    [Arguments(nameof(TextBox), "Right", 0d, 10d)]
    [Arguments(nameof(AutoCompleteBox), "Left", 10d, 0d)]
    [Arguments(nameof(AutoCompleteBox), "Right", 0d, 10d)]
    [Arguments(nameof(NumericUpDown), "Left", 10d, 0d)]
    [Arguments(nameof(NumericUpDown), "Right", 0d, 10d)]
    public async Task InnerContent_IconWithoutFontSize_TakesTheDesignSizeAndSitsTenPixelsFromItsEdge(string controlName, string side, double expectedLeftMargin, double expectedRightMargin)
    {
        // Arrange
        var icon = new SymbolIcon
        {
            Symbol = Symbol.Search
        };

        var window = new Window
        {
            Content = CreateControl(controlName, side, icon)
        };

        // Act
        window.Show();
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That((icon.FontSize, icon.Margin)).IsEqualTo((16d, new Thickness(expectedLeftMargin, top: 0, expectedRightMargin, bottom: 0)));

        window.Close();
    }

    [Test]
    public async Task InnerContent_IconWithAFontSize_KeepsItsOwnSize()
    {
        // Arrange
        var icon = new SymbolIcon
        {
            Symbol = Symbol.Search,
            FontSize = 20
        };

        var window = new Window
        {
            Content = CreateControl(nameof(TextBox), "Left", icon)
        };

        // Act
        window.Show();
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(icon.FontSize).IsEqualTo(20d).Because("a local value outranks the style of the inner content");

        window.Close();
    }

    [Test]
    [Arguments(nameof(TextBox), DensityStyle.Normal)]
    [Arguments(nameof(TextBox), DensityStyle.Compact)]
    [Arguments(nameof(AutoCompleteBox), DensityStyle.Normal)]
    [Arguments(nameof(AutoCompleteBox), DensityStyle.Compact)]
    public async Task SearchClass_InEachDensity_AddsOnlyTheSearchIconBeforeTheText(string controlName, DensityStyle density)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var plainField = CreateField(controlName);
        var searchField = CreateField(controlName);
        searchField.Classes.Add("search");
        theme.DensityStyle = density;

        // Act
        using var window = ControlWindow.Show(new StackPanel { Children = { plainField, searchField } });

        // Assert
        var icon = searchField.GetVisualDescendants().OfType<SymbolIcon>().Single();
        var text = searchField.GetVisualDescendants().OfType<TextPresenter>().Single();
        using (Assert.Multiple())
        {
            await Assert.That((icon.Symbol, icon.FontSize, icon.Margin)).IsEqualTo((Symbol.Search, 16d, new Thickness(left: 10, top: 0, right: 0, bottom: 0)));
            await Assert.That(icon.TranslatePoint(new Point(icon.Bounds.Width, y: 0), searchField)!.Value.X).IsLessThanOrEqualTo(text.TranslatePoint(point: default, searchField)!.Value.X);
            await Assert.That(GetFieldStyle(searchField)).IsEqualTo(GetFieldStyle(plainField));
        }

        theme.DensityStyle = DensityStyle.Normal;

        static (double Height, double FontSize, CornerRadius CornerRadius, Thickness BorderThickness, IBrush? BorderBrush) GetFieldStyle(TemplatedControl field)
        {
            return (field.Bounds.Height, field.FontSize, field.CornerRadius, field.BorderThickness, field.BorderBrush);
        }
    }

    [Test]
    public async Task SearchClass_FocusedTextBoxWithClearButton_ShowsTheIconAndTheButton()
    {
        // Arrange
        var textBox = new TextBox { Text = "Text", Classes = { "search", "clearButton" } };
        using var window = ControlWindow.Show(textBox);

        // Act
        textBox.Focus();
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(textBox.InnerLeftContent).IsTypeOf<SymbolIcon>();
            await Assert.That(textBox.InnerRightContent).IsTypeOf<Button>();
        }
    }

    [Test]
    [Arguments(nameof(TextBox))]
    [Arguments(nameof(AutoCompleteBox))]
    public async Task SearchClass_FieldWithItsOwnIcon_ShowsTheOwnIcon(string controlName)
    {
        // Arrange
        var field = CreateControl(controlName, "Left", new SymbolIcon { Symbol = Symbol.Filter });
        field.Classes.Add("search");

        // Act
        using var window = ControlWindow.Show(field);

        // Assert
        await Assert.That(field.GetVisualDescendants().OfType<SymbolIcon>().Single().Symbol).IsEqualTo(Symbol.Filter);
    }

    private static TemplatedControl CreateField(string controlName)
    {
        return controlName switch
        {
            nameof(TextBox) => new TextBox { Width = 200 },
            nameof(AutoCompleteBox) => new AutoCompleteBox { Width = 200 },
            _ => throw new ArgumentOutOfRangeException(nameof(controlName), controlName, message: null)
        };
    }

    private static Control CreateControl(string controlName, string side, IconElement icon)
    {
        return (controlName, side) switch
        {
            (nameof(TextBox), "Left") => new TextBox { InnerLeftContent = icon },
            (nameof(TextBox), "Right") => new TextBox { InnerRightContent = icon },
            ("FocusedTextBoxWithClearButton", "Left") => new TextBox { InnerLeftContent = icon, Text = "Text", Classes = { "clearButton" } },
            (nameof(AutoCompleteBox), "Left") => new AutoCompleteBox { InnerLeftContent = icon },
            (nameof(AutoCompleteBox), "Right") => new AutoCompleteBox { InnerRightContent = icon },
            (nameof(NumericUpDown), "Left") => new NumericUpDown { InnerLeftContent = icon },
            (nameof(NumericUpDown), "Right") => new NumericUpDown { InnerRightContent = icon },
            _ => throw new ArgumentOutOfRangeException(nameof(controlName), $"{controlName} with an icon on the {side}", message: null)
        };
    }
}
