using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Styles;

[TestExecutor<HeadlessTestExecutor>]
public sealed class IslandClassTests
{
    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task Island_OnTheWindow_IsLighterThanTheWindow(string variantName)
    {
        // Arrange
        using var colors = ThemeColors.Open(variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light);
        var border = new Border { Classes = { "island" } };

        // Act
        colors.Show(border);

        // Assert
        var fill = ((ISolidColorBrush)border.Background!).Color;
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
        var (pixels, stride) = window.Capture();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(ReadColor(x: 1, y: 1)).IsEqualTo(Colors.White).Because("the corner has a radius of 8 pixels");
            await Assert.That(ReadColor(x: 40, y: 40)).IsEqualTo(Colors.Red);
        }

        Color ReadColor(int x, int y)
        {
            var offset = y * stride + x * 4;
            return Color.FromRgb(pixels[offset + 2], pixels[offset + 1], pixels[offset]);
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
