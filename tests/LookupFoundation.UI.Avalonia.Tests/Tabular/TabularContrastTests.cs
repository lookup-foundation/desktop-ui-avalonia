using Avalonia.Styling;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Tabular;

[TestExecutor<HeadlessTestExecutor>]
public sealed class TabularContrastTests
{
    private const double TextContrast = 4.5;
    private const double NonTextContrast = 3;
    private const string SurfaceBrushKey = "TabularSurfaceBackground";

    [Test]
    [Arguments("Light", "TabularSurfaceHeaderBackground", "TabularSurfaceHeaderForeground")]
    [Arguments("Light", "TabularSurfaceHeaderBackgroundPointerOver", "TabularSurfaceHeaderForegroundPointerOver")]
    [Arguments("Light", "TabularSurfaceHeaderBackgroundPressed", "TabularSurfaceHeaderForegroundPressed")]
    [Arguments("Light", "TabularSurfaceRowBackground", "TabularSurfaceRowForeground")]
    [Arguments("Light", "TabularSurfaceRowBackgroundPointerOver", "TabularSurfaceRowForegroundPointerOver")]
    [Arguments("Light", "TabularSurfaceRowBackgroundSelected", "TabularSurfaceRowForegroundSelected")]
    [Arguments("Light", "TabularSurfaceRowBackgroundSelectedPointerOver", "TabularSurfaceRowForegroundSelectedPointerOver")]
    [Arguments("Light", "TabularSurfaceGroupHeaderBackground", "TabularSurfaceGroupHeaderForeground")]
    [Arguments("Dark", "TabularSurfaceHeaderBackground", "TabularSurfaceHeaderForeground")]
    [Arguments("Dark", "TabularSurfaceHeaderBackgroundPointerOver", "TabularSurfaceHeaderForegroundPointerOver")]
    [Arguments("Dark", "TabularSurfaceHeaderBackgroundPressed", "TabularSurfaceHeaderForegroundPressed")]
    [Arguments("Dark", "TabularSurfaceRowBackground", "TabularSurfaceRowForeground")]
    [Arguments("Dark", "TabularSurfaceRowBackgroundPointerOver", "TabularSurfaceRowForegroundPointerOver")]
    [Arguments("Dark", "TabularSurfaceRowBackgroundSelected", "TabularSurfaceRowForegroundSelected")]
    [Arguments("Dark", "TabularSurfaceRowBackgroundSelectedPointerOver", "TabularSurfaceRowForegroundSelectedPointerOver")]
    [Arguments("Dark", "TabularSurfaceGroupHeaderBackground", "TabularSurfaceGroupHeaderForeground")]
    public async Task Text_EachPartAndState_ReachesTheTextContrast(string variantName, string fillKey, string textKey)
    {
        // Arrange
        using var colors = ThemeColors.Open(ParseVariant(variantName));
        var surface = colors.Paint(SurfaceBrushKey, colors.Page);

        // Act
        var fill = colors.Paint(fillKey, surface);
        var text = colors.Paint(textKey, fill);

        // Assert
        await Assert.That(ThemeColors.ContrastRatio(text, fill)).IsGreaterThanOrEqualTo(TextContrast);
    }

    [Test]
    [Arguments("Light", "TabularSurfaceRowBackgroundSelected")]
    [Arguments("Light", "TabularSurfaceRowBackgroundSelectedPointerOver")]
    [Arguments("Dark", "TabularSurfaceRowBackgroundSelected")]
    [Arguments("Dark", "TabularSurfaceRowBackgroundSelectedPointerOver")]
    public async Task SelectionIndicator_OnEachSelectedFill_ReachesTheNonTextContrast(string variantName, string fillKey)
    {
        // Arrange
        using var colors = ThemeColors.Open(ParseVariant(variantName));
        var surface = colors.Paint(SurfaceBrushKey, colors.Page);

        // Act
        var fill = colors.Paint(fillKey, surface);
        var indicator = colors.Paint("TabularSurfaceSelectionIndicatorFill", fill);

        // Assert
        await Assert.That(ThemeColors.ContrastRatio(indicator, fill)).IsGreaterThanOrEqualTo(NonTextContrast)
            .Because("the pill is the only part of a selection that differs from a row under the pointer");
    }

    private static ThemeVariant ParseVariant(string variantName)
    {
        return variantName switch
        {
            "Light" => ThemeVariant.Light,
            "Dark" => ThemeVariant.Dark,
            _ => throw new ArgumentOutOfRangeException(nameof(variantName), variantName, message: null)
        };
    }
}
