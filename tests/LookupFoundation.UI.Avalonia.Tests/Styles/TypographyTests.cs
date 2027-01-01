using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using Avalonia.Styling;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Icons;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Styles;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class TypographyTests
{
    private const string MonospaceFamilyName = "CommitMono";
    private const string TestFamilyName = "Test Sans";
    private const double DefaultIconSize = 20;

    [Test]
    [Arguments("CaptionTextBlockStyle", 12d, 400, 16d)]
    [Arguments("BodyTextBlockStyle", 13d, 400, 18d)]
    [Arguments("BodyStrongTextBlockStyle", 13d, 600, 18d)]
    [Arguments("BodyLargeTextBlockStyle", 16d, 400, 22d)]
    [Arguments("BodyLargeStrongTextBlockStyle", 16d, 600, 22d)]
    [Arguments("SubtitleTextBlockStyle", 20d, 600, 28d)]
    [Arguments("TitleTextBlockStyle", 24d, 600, 32d)]
    [Arguments("TitleLargeTextBlockStyle", 40d, 600, 56d)]
    [Arguments("DisplayTextBlockStyle", 68d, 600, 92d)]
    public async Task TextBlockTheme_EachStepOfTheRamp_TakesItsSizeWeightAndLineHeight(string themeKey, double expectedSize, int expectedWeight, double expectedLineHeight)
    {
        // Arrange
        var textBlock = new TextBlock
        {
            Text = "Text",
            Theme = FindTheme(themeKey)
        };

        // Act
        Show(textBlock, out var window);

        // Assert
        await Assert.That((textBlock.FontSize, (int)textBlock.FontWeight, textBlock.LineHeight)).IsEqualTo((expectedSize, expectedWeight, expectedLineHeight));

        window.Close();
    }

    [Test]
    [Arguments("Caption")]
    [Arguments("Body")]
    [Arguments("BodyLargeStrong")]
    [Arguments("Title")]
    public async Task SelectableTextBlockTheme_EachStep_DrawsTheTextOfTheTextBlockTheme(string step)
    {
        // Arrange
        var textBlock = new TextBlock { Text = "Text", Theme = FindTheme($"{step}TextBlockStyle") };
        var selectableTextBlock = new SelectableTextBlock { Text = "Text", Theme = FindTheme($"{step}SelectableTextBlockStyle") };

        // Act
        Show(new StackPanel { Children = { textBlock, selectableTextBlock } }, out var window);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(ReadStep(selectableTextBlock)).IsEqualTo(ReadStep(textBlock));
            await Assert.That(selectableTextBlock.Bounds.Height).IsEqualTo(textBlock.Bounds.Height);
            await Assert.That(selectableTextBlock.ContextFlyout).IsNotNull().Because("a person copies the selected text from the menu");
        }

        window.Close();

        static (double Size, FontWeight Weight, double LineHeight, TextTrimming Trimming, TextWrapping Wrapping) ReadStep(TextBlock textBlock)
        {
            return (textBlock.FontSize, textBlock.FontWeight, textBlock.LineHeight, textBlock.TextTrimming, textBlock.TextWrapping);
        }
    }

    [Test]
    [Arguments(nameof(TextBlock))]
    [Arguments(nameof(SelectableTextBlock))]
    public async Task MonospaceClass_OnATextBlock_RendersInCommitMono(string controlName)
    {
        // Arrange
        var textBlock = controlName == nameof(SelectableTextBlock) ? new SelectableTextBlock() : new TextBlock();
        textBlock.Text = "0123456789";
        textBlock.Classes.Add("monospace");

        // Act
        Show(textBlock, out var window);
        var resolved = FontManager.Current.TryGetGlyphTypeface(new Typeface(textBlock.FontFamily), out var glyphTypeface);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(resolved).IsTrue();
            await Assert.That(glyphTypeface?.FamilyName).IsEqualTo(MonospaceFamilyName);
        }

        window.Close();
    }

    [Test]
    public async Task MonospaceClass_WithATypeRampTheme_KeepsTheSizeOfTheTheme()
    {
        // Arrange
        var textBlock = new TextBlock
        {
            Text = "0123456789",
            Theme = FindTheme("TitleTextBlockStyle"),
            Classes = { "monospace" }
        };

        // Act
        Show(textBlock, out var window);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(textBlock.FontFamily.Name).IsEqualTo(MonospaceFamilyName);
            await Assert.That(textBlock.FontSize).IsEqualTo(24d);
        }

        window.Close();
    }

    [Test]
    public async Task ThemeFont_WithoutAnApplicationFont_IsSegoeUIWithTheSystemFontAsFallback()
    {
        // Arrange
        Application.Current!.Resources.Remove("ContentControlThemeFontFamily");

        // Act
        Application.Current.TryGetResource("ContentControlThemeFontFamily", ThemeVariant.Light, out var resource);
        var familyNames = ((FontFamily)resource!).FamilyNames;

        // Assert
        await Assert.That(familyNames).IsEquivalentTo(["Segoe UI", FontFamily.DefaultFontFamilyName]);
    }

    [Test]
    [Arguments(null, 400)]
    [Arguments("BodyStrongTextBlockStyle", 600)]
    public async Task TextBlock_WithoutTheMonospaceClass_RendersInTheThemeFontOfItsWeight(string? themeKey, int expectedWeight)
    {
        // Arrange
        var textBlock = new TextBlock
        {
            Text = "Text"
        };

        if (themeKey is not null)
        {
            textBlock.Theme = FindTheme(themeKey);
        }

        // Act
        Show(textBlock, out var window);
        var glyphTypeface = textBlock.TextLayout.TextLines[0].TextRuns.OfType<ShapedTextRun>().First().GlyphRun.GlyphTypeface;
        var familyName = glyphTypeface.TypographicFamilyName is { Length: > 0 } typographicFamilyName ? typographicFamilyName : glyphTypeface.FamilyName;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(familyName).IsEqualTo(TestFamilyName);
            await Assert.That((int)glyphTypeface.Weight).IsEqualTo(expectedWeight).Because("each weight of the ramp has its own face");
        }

        window.Close();
    }

    [Test]
    [Arguments(nameof(SymbolIcon))]
    [Arguments(nameof(FontIcon))]
    [Arguments(nameof(ImageIcon))]
    [Arguments(nameof(PathIcon))]
    public async Task Icon_WithoutASize_IsAsHighAndAsWideAsALineOfBodyText(string iconName)
    {
        // Arrange
        var icon = CreateIcon(iconName);

        // Act
        using var window = ControlWindow.Show(icon);

        // Assert
        await Assert.That(icon.Bounds.Size).IsEqualTo(new Size(DefaultIconSize, DefaultIconSize));
    }

    [Test]
    [Arguments(nameof(SymbolIcon))]
    [Arguments(nameof(PathIcon))]
    public async Task Icon_ApplicationSetsTheIconSizeResources_TakesTheSizeOfTheApplication(string iconName)
    {
        // Arrange
        var icon = CreateIcon(iconName);
        Application.Current!.Resources["IconElementThemeHeight"] = 20d;
        Application.Current.Resources["IconElementThemeWidth"] = 20d;

        // Act
        using var window = ControlWindow.Show(icon);

        // Assert
        await Assert.That(icon.Bounds.Size).IsEqualTo(new Size(width: 20, height: 20));
    }

    private static Control CreateIcon(string iconName)
    {
        return iconName switch
        {
            nameof(SymbolIcon) => new SymbolIcon { Symbol = Symbol.Square },
            nameof(FontIcon) => new FontIcon { Glyph = Symbol.Square.GetGlyph(SymbolVariant.Regular, DefaultIconSize) },
            nameof(ImageIcon) => new ImageIcon { Source = new DrawingImage(new GeometryDrawing { Brush = Brushes.Black, Geometry = new RectangleGeometry(new Rect(x: 0, y: 0, width: 64, height: 64)) }) },
            nameof(PathIcon) => new PathIcon { Data = new RectangleGeometry(new Rect(x: 0, y: 0, width: 64, height: 64)) },
            _ => throw new ArgumentOutOfRangeException(nameof(iconName), iconName, message: null)
        };
    }

    private static ControlTheme FindTheme(string themeKey)
    {
        if (!Application.Current!.TryGetResource(themeKey, ThemeVariant.Light, out var resource) || resource is not ControlTheme theme)
        {
            throw new InvalidOperationException($"The styles define no control theme with the key {themeKey}.");
        }

        return theme;
    }

    private static void Show(Control content, out Window window)
    {
        window = new Window
        {
            Content = content
        };

        window.Show();
        Dispatcher.UIThread.RunJobs();
    }
}
