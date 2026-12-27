using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Theme;

[TestExecutor<HeadlessTestExecutor>]
public sealed class AccentShadeTests
{
    private static readonly string[] ShadeKeys =
    [
        "SystemAccentColorDark3",
        "SystemAccentColorDark2",
        "SystemAccentColorDark1",
        "SystemAccentColor",
        "SystemAccentColorLight1",
        "SystemAccentColorLight2",
        "SystemAccentColorLight3"
    ];

    [Test]
    [MatrixDataSource]
    public async Task HyperlinkButton_LightAccent_ShowsTheHueReadableOnThePage(
        [Matrix("#76B9ED", "#8E8CD8", "#FF4343", "#EF6950", "#E74856", "#FFB900", "#FF8C00")] string accentCode,
        [Matrix("Light", "Dark")] string variantName)
    {
        // Arrange
        var accent = Color.Parse(accentCode);
        var variant = variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light;
        SetAccent(variant, accent);
        using var colors = ThemeColors.Open(variant);
        var link = new HyperlinkButton { Content = "Release notes" };

        // Act
        colors.Show(link);

        // Assert
        var linkColor = ((ISolidColorBrush)link.Foreground!).Color;
        using (Assert.Multiple())
        {
            await Assert.That(ThemeColors.ContrastRatio(linkColor, colors.Page)).IsGreaterThanOrEqualTo(4.5).Because($"{linkColor} is a text on the page");
            await Assert.That(linkColor.ToHsl().H).IsEqualTo(accent.ToHsl().H).Within(2).Because($"{linkColor} has the hue of the accent color");
            await Assert.That(linkColor.ToHsl().S).IsGreaterThan(0.3).Because($"{linkColor} isn't a shade of gray");
        }
    }

    [Test]
    [Arguments("#76B9ED")]
    [Arguments("#8E8CD8")]
    [Arguments("#FFB900")]
    [Arguments("#FFD6A5")]
    [Arguments("#F2F2F2")]
    public async Task Shades_LightAccent_GetLighterFromTheDarkestToTheLightestAndNeverReachWhite(string accentCode)
    {
        // Arrange
        SetAccent(ThemeVariant.Dark, Color.Parse(accentCode));
        using var colors = ThemeColors.Open(ThemeVariant.Dark);

        // Act
        var shades = ResolveShades(colors);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(shades.Select(shade => shade.ToHsl().L)).IsInOrder();
            await Assert.That(shades).HasDistinctItems();
            await Assert.That(shades[^1]).IsNotEqualTo(Colors.White);
        }
    }

    [Test]
    [Arguments("#0078D7", "#002542 #004175 #00589E #0078D7 #269FFF #64BBFF #A6D8FF")]
    [Arguments("#0078D4", "#00243F #004172 #00589B #0078D4 #23A0FF #61BAFF #A3D7FF")]
    [Arguments("#C30052", "#2E0013 #610029 #8A003A #C30052 #FF1276 #FF509A #FF92C0")]
    [Arguments("#107C10", "#000000 #052505 #094A09 #107C10 #19C119 #33E533 #6EEC6E")]
    [Arguments("#4A5459", "#060708 #1E2123 #30373A #4A5459 #6D7C84 #8E9BA1 #B2BBBF")]
    public async Task Shades_AccentNoLighterThanTheDefault_AreTheUpstreamShades(string accentCode, string expectedShades)
    {
        // Arrange
        SetAccent(ThemeVariant.Dark, Color.Parse(accentCode));
        using var colors = ThemeColors.Open(ThemeVariant.Dark);

        // Act
        var shades = ResolveShades(colors);

        // Assert
        await Assert.That(string.Join(" ", shades.Select(shade => $"#{shade.R:X2}{shade.G:X2}{shade.B:X2}"))).IsEqualTo(expectedShades);
    }

    [Test]
    public async Task Shades_DefaultSystemAccent_AreTheUpstreamShades()
    {
        // Arrange
        using var colors = ThemeColors.Open(ThemeVariant.Dark);

        // Act
        var shades = ResolveShades(colors);

        // Assert
        await Assert.That(string.Join(" ", shades.Select(shade => $"#{shade.R:X2}{shade.G:X2}{shade.B:X2}"))).IsEqualTo("#002642 #004275 #005A9E #0078D7 #429CE3 #76B9ED #A6D8FF");
    }

    private static void SetAccent(ThemeVariant variant, Color accent)
    {
        ThemeLookup.FindTheme(Application.Current!).Palettes[variant] = new ColorPaletteResources { Accent = accent };
    }

    private static List<Color> ResolveShades(ThemeColors colors)
    {
        return ShadeKeys
            .Select(key => colors.TryResolveColor(key, out var color) ? color : throw new InvalidOperationException($"The theme defines no color with the key {key}."))
            .ToList();
    }
}
