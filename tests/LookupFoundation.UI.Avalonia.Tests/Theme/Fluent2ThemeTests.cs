using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Theme;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class Fluent2ThemeTests
{
    [Test]
    public async Task StylesEntryPoint_StockButton_DerivesTheFluent2ControlTheme()
    {
        // Arrange
        var application = Application.Current!;
        var theme = ThemeLookup.FindTheme(application);

        // Act
        application.TryGetResource(typeof(Button), ThemeVariant.Light, out var applicationTheme);
        theme.TryGetResource("DefaultButtonTheme", ThemeVariant.Light, out var fluent2Theme);

        // Assert
        await Assert.That((applicationTheme as ControlTheme)?.BasedOn).IsNotNull().And.IsSameReferenceAs(fluent2Theme)
            .Because("the button classes of the library extend the Fluent 2 button");
    }

    [Test]
    [Arguments(DensityStyle.Normal, 32d)]
    [Arguments(DensityStyle.Compact, 28d)]
    public async Task DensityStyle_SetAtRuntime_ChangesTheTextControlHeight(DensityStyle density, double expectedHeight)
    {
        // Arrange
        var application = Application.Current!;
        var theme = ThemeLookup.FindTheme(application);

        // Act
        theme.DensityStyle = density;
        application.TryGetResource("TextControlThemeMinHeight", ThemeVariant.Light, out var height);

        // Assert
        await Assert.That(height).IsEqualTo(expectedHeight);
    }

    [Test]
    public async Task RequestedThemeVariant_SwitchedToDark_ChangesTheTextBrush()
    {
        // Arrange
        var application = Application.Current!;
        var window = new Window
        {
            Content = new TextBlock()
        };

        window.Show();
        var lightBrush = FindTextBrush(window);

        // Act
        application.RequestedThemeVariant = ThemeVariant.Dark;
        var darkBrush = FindTextBrush(window);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(window.ActualThemeVariant).IsEqualTo(ThemeVariant.Dark);
            await Assert.That(darkBrush.Color).IsNotEqualTo(lightBrush.Color);
        }

        window.Close();
    }

    private static ISolidColorBrush FindTextBrush(Window window)
    {
        window.TryFindResource("TextFillColorPrimaryBrush", window.ActualThemeVariant, out var brush);

        return (ISolidColorBrush)brush!;
    }
}
