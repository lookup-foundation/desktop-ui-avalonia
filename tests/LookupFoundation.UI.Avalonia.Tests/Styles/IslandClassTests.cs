using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Styles;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class IslandClassTests
{
    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task Island_OnTheWindow_IsLighterThanTheWindow(string variantName)
    {
        // Arrange
        using var colors = ThemeColors.Open(ThemeVariant.Parse(variantName));
        var border = new Border { Classes = { "island" } };

        // Act
        colors.Show(border);

        // Assert
        var fill = ThemeColors.GetColor(border.Background);
        using (Assert.Multiple())
        {
            await Assert.That(fill.A).IsEqualTo(byte.MaxValue);
            await Assert.That(fill.R).IsGreaterThan(colors.Page.R);
        }
    }

    [Test]
    public async Task Island_ChildWithAFill_IsCutAtTheRoundedCorner()
    {
        // Arrange
        var border = new Border
        {
            Classes = { "island" },
            Width = 80,
            Height = 80,
            Child = new Border { Background = Brushes.Red }
        };

        // Act
        using var window = ControlWindow.Show(border);
        var frame = window.Capture();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(frame.GetPixel(column: 1, row: 1)).IsEqualTo(Colors.White).Because("the corner has a radius of 8 pixels");
            await Assert.That(frame.GetPixel(column: 40, row: 40)).IsEqualTo(Colors.Red);
        }
    }

    [Test]
    public async Task Island_ApplicationReplacesTheKeys_HasTheColorsOfTheApplication()
    {
        // Arrange
        Application.Current!.Resources["IslandBackground"] = Brushes.Green;
        Application.Current.Resources["IslandBorderBrush"] = Brushes.Blue;
        var border = new Border { Classes = { "island" } };

        // Act
        using var window = ControlWindow.Show(border);

        // Assert
        await Assert.That((border.Background, border.BorderBrush)).IsEqualTo((Brushes.Green, Brushes.Blue));
    }
}
