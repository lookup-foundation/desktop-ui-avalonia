using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Styles;

[TestExecutor<HeadlessTestExecutor>]
public sealed class TextBoxInnerContentTests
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
    [Arguments(nameof(AutoCompleteBox), "Right", 0d, 10d)]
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

    private static Control CreateControl(string controlName, string side, IconElement icon)
    {
        return (controlName, side) switch
        {
            (nameof(TextBox), "Left") => new TextBox { InnerLeftContent = icon },
            (nameof(TextBox), "Right") => new TextBox { InnerRightContent = icon },
            ("FocusedTextBoxWithClearButton", "Left") => new TextBox { InnerLeftContent = icon, Text = "Text", Classes = { "clearButton" } },
            (nameof(AutoCompleteBox), "Right") => new AutoCompleteBox { InnerRightContent = icon },
            (nameof(NumericUpDown), "Left") => new NumericUpDown { InnerLeftContent = icon },
            _ => throw new ArgumentOutOfRangeException(nameof(controlName), $"{controlName} with an icon on the {side}", message: null)
        };
    }
}
