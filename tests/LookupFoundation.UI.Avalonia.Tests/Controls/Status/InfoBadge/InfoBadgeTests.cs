using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Core.Executors;
using TextBlock = Avalonia.Controls.TextBlock;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
public sealed class InfoBadgeTests
{
    /// <summary>
    ///     The scale at which a test renders a badge to find the pixels of its value.
    /// </summary>
    private const int InkScale = 8;

    [Test]
    public async Task Value_NoValueAndNoIcon_ShowsADot()
    {
        // Arrange
        var badge = new InfoBadge();

        // Act
        using var window = ControlWindow.Show(badge);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(badge.Classes).Contains(":dot");
            await Assert.That(FindValueText(badge).IsVisible).IsFalse();
            await Assert.That(FindIconPresenter(badge).IsVisible).IsFalse();
            await Assert.That(badge.Bounds.Size).IsEqualTo(new Size(width: 4, height: 4));
        }
    }

    [Test]
    [Arguments(0, "0")]
    [Arguments(5, "5")]
    [Arguments(1234, "1234")]
    public async Task Value_ZeroOrGreater_ShowsTheNumberWithoutGrouping(int value, string expectedText)
    {
        // Arrange
        var badge = new InfoBadge
        {
            Value = value
        };

        // Act
        using var window = ControlWindow.Show(badge);
        var valueText = FindValueText(badge);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(badge.Classes).Contains(":value");
            await Assert.That(valueText.IsVisible).IsTrue();
            await Assert.That(valueText.Text).IsEqualTo(expectedText);
            await Assert.That(badge.Bounds.Height).IsEqualTo(16d);
        }
    }

    [Test]
    public async Task Value_SingleDigit_IsACircle()
    {
        // Arrange
        var badge = new InfoBadge
        {
            Value = 1
        };

        // Act
        using var window = ControlWindow.Show(badge);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(badge.Bounds.Width).IsEqualTo(badge.Bounds.Height);
            await Assert.That(badge.TemplateSettings.InfoBadgeCornerRadius).IsEqualTo(new CornerRadius(8));
        }
    }

    [Test]
    public async Task Value_ManyDigits_WidensThePill()
    {
        // Arrange
        var badge = new InfoBadge
        {
            Value = 1234
        };

        // Act
        using var window = ControlWindow.Show(badge);

        // Assert
        await Assert.That(badge.Bounds.Width).IsGreaterThan(badge.Bounds.Height);
    }

    [Test]
    public async Task Value_BelowNoValue_IsRejected()
    {
        // Arrange
        var badge = new InfoBadge
        {
            Value = 3
        };

        // Act
        var assignment = () => badge.Value = -2;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(assignment).Throws<ArgumentException>();
            await Assert.That(badge.Value).IsEqualTo(3);
        }
    }

    [Test]
    public async Task Icon_SymbolIcon_InsetsTheIconBy4()
    {
        // Arrange
        var badge = new InfoBadge
        {
            Icon = new SymbolIcon { Symbol = Symbol.Checkmark }
        };

        // Act
        using var window = ControlWindow.Show(badge);
        var iconPresenter = FindIconPresenter(badge);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(badge.Classes).Contains(":icon");
            await Assert.That(iconPresenter.IsVisible).IsTrue();
            await Assert.That(iconPresenter.Margin).IsEqualTo(new Thickness(4));
            await Assert.That(badge.Bounds.Size).IsEqualTo(new Size(width: 16, height: 16));
        }
    }

    [Test]
    public async Task Icon_FontIcon_TakesTheFontIconMargin()
    {
        // Arrange
        var badge = new InfoBadge
        {
            Icon = new FontIcon { Glyph = Symbol.Checkmark.GetGlyph(SymbolVariant.Regular, fontSize: 12) }
        };

        // Act
        using var window = ControlWindow.Show(badge);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(badge.Classes).Contains(":font-icon");
            await Assert.That(FindIconPresenter(badge).Margin).IsEqualTo(new Thickness(left: 4, top: 0, right: 4, bottom: 2));
        }
    }

    [Test]
    public async Task Value_WithIcon_ShowsTheNumber()
    {
        // Arrange
        var badge = new InfoBadge
        {
            Value = 7,
            Icon = new SymbolIcon { Symbol = Symbol.Checkmark }
        };

        // Act
        using var window = ControlWindow.Show(badge);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(FindValueText(badge).IsVisible).IsTrue();
            await Assert.That(FindIconPresenter(badge).IsVisible).IsFalse();
        }
    }

    [Test]
    public async Task CornerRadius_SetOnTheBadge_ReplacesTheHalfHeight()
    {
        // Arrange
        var badge = new InfoBadge
        {
            Value = 12,
            CornerRadius = new CornerRadius(2)
        };

        // Act
        using var window = ControlWindow.Show(badge);

        // Assert
        await Assert.That(badge.TemplateSettings.InfoBadgeCornerRadius).IsEqualTo(new CornerRadius(2));
    }

    [Test]
    [Arguments(0, DensityStyle.Normal)]
    [Arguments(8, DensityStyle.Normal)]
    [Arguments(0, DensityStyle.Compact)]
    [Arguments(8, DensityStyle.Compact)]
    public async Task Value_SingleDigit_CentersTheNumberInTheBadge(int value, DensityStyle density)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var badge = new InfoBadge { Value = value };
        theme.DensityStyle = density;

        // Act
        var (inkColumns, inkRows) = RenderInk(badge);

        // Assert
        var horizontalCenter = (inkColumns.First() + inkColumns.Last()) / 2d / InkScale;
        var verticalCenter = (inkRows.First() + inkRows.Last() + 1) / 2d / InkScale;
        using (Assert.Multiple())
        {
            await Assert.That(horizontalCenter).IsEqualTo(badge.Bounds.Width / 2).Within(0.25)
                .Because("a digit that is symmetric about its vertical axis draws at the horizontal center of the badge");

            await Assert.That(verticalCenter).IsEqualTo(badge.Bounds.Height / 2).Within(0.25)
                .Because("a digit that is symmetric about its horizontal axis draws at the vertical center of the badge");
        }

        theme.DensityStyle = DensityStyle.Normal;
    }

    [Test]
    [Arguments(DensityStyle.Normal)]
    [Arguments(DensityStyle.Compact)]
    public async Task Value_SingleDigitInEachDensity_DrawsTheNumberAt12PixelsSemiBoldInACircleOf16(DensityStyle density)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var badge = new InfoBadge { Value = 5 };
        theme.DensityStyle = density;

        // Act
        using var window = ControlWindow.Show(badge);

        // Assert
        var valueText = FindValueText(badge);
        using (Assert.Multiple())
        {
            await Assert.That(valueText.FontSize).IsEqualTo(12d);
            await Assert.That(valueText.FontWeight).IsEqualTo(FontWeight.SemiBold);
            await Assert.That(badge.Bounds.Size).IsEqualTo(new Size(width: 16, height: 16));
            await Assert.That(badge.TemplateSettings.InfoBadgeCornerRadius).IsEqualTo(new CornerRadius(8));
        }

        theme.DensityStyle = DensityStyle.Normal;
    }

    [Test]
    [Arguments(100)]
    [Arguments(999)]
    [Arguments(1234)]
    public async Task Value_ThreeOrMoreDigits_DrawsTheNumberInsideThePaddingOfThePill(int value)
    {
        // Arrange
        var badge = new InfoBadge { Value = value };

        // Act
        var (inkColumns, inkRows) = RenderInk(badge);

        // Assert
        var badgeWidth = badge.Bounds.Width * InkScale;
        var badgeHeight = badge.Bounds.Height * InkScale;
        using (Assert.Multiple())
        {
            await Assert.That(badge.Bounds.Height).IsEqualTo(16d);
            await Assert.That(badge.Bounds.Width).IsGreaterThan(badge.Bounds.Height);
            await Assert.That(inkColumns.First() / (double)InkScale).IsGreaterThanOrEqualTo(3.5)
                .Because("the side padding of 4 pixels separates the number from the round ends of the pill");

            await Assert.That((badgeWidth - inkColumns.Last() - 1) / InkScale).IsGreaterThanOrEqualTo(3.5);
            await Assert.That(inkRows.First()).IsGreaterThan(0);
            await Assert.That(inkRows.Last()).IsLessThan((int)badgeHeight - 1);
        }
    }

    [Test]
    public async Task ValueResources_ReplacedByAnApplication_SetTheSizeAndTheWeightOfTheNumber()
    {
        // Arrange
        var badge = new InfoBadge { Value = 5 };
        using var window = ControlWindow.Show(badge);

        // Act
        window.Window.Resources["InfoBadgeValueFontSize"] = 10d;
        window.Window.Resources["InfoBadgeValueFontWeight"] = FontWeight.Bold;
        Dispatcher.UIThread.RunJobs();

        // Assert
        var valueText = FindValueText(badge);
        using (Assert.Multiple())
        {
            await Assert.That(valueText.FontSize).IsEqualTo(10d);
            await Assert.That(valueText.FontWeight).IsEqualTo(FontWeight.Bold);
        }
    }

    [Test]
    [Arguments("Light", "CriticalValueInfoBadgeTheme")]
    [Arguments("Light", "CriticalIconInfoBadgeTheme")]
    [Arguments("Light", "CriticalDotInfoBadgeTheme")]
    [Arguments("Dark", "CriticalValueInfoBadgeTheme")]
    [Arguments("Dark", "CriticalIconInfoBadgeTheme")]
    [Arguments("Dark", "CriticalDotInfoBadgeTheme")]
    public async Task Theme_Critical_PaintsTheCriticalFillOfTheTheme(string variantName, string themeKey)
    {
        // Arrange
        var badge = new InfoBadge { Value = themeKey == "CriticalValueInfoBadgeTheme" ? 3 : InfoBadge.NoValue };

        // Act
        using var window = ControlWindow.Show(badge);
        window.Window.RequestedThemeVariant = variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light;
        badge.Theme = (ControlTheme)window.Window.FindResource(themeKey)!;
        Dispatcher.UIThread.RunJobs();

        // Assert
        var criticalFill = (ISolidColorBrush)window.Window.FindResource(window.Window.ActualThemeVariant, "SystemFillColorCriticalBrush")!;
        await Assert.That(((ISolidColorBrush)badge.Background!).Color).IsEqualTo(criticalFill.Color);
    }

    /// <summary>
    ///     Renders a badge 8 times larger on black and finds the columns and the rows that contain its white value.
    /// </summary>
    private static (int[] Columns, int[] Rows) RenderInk(InfoBadge badge)
    {
        var scaled = new LayoutTransformControl { LayoutTransform = new ScaleTransform(InkScale, InkScale), Child = badge };
        using var window = ControlWindow.Show(scaled);
        window.Window.Background = Brushes.Black;
        Dispatcher.UIThread.RunJobs();
        var (pixels, stride) = window.Capture();

        var badgeWidth = (int)(badge.Bounds.Width * InkScale);
        var badgeHeight = (int)(badge.Bounds.Height * InkScale);
        var columns = Enumerable.Range(start: 0, badgeWidth)
            .Where(column => Enumerable.Range(start: 0, badgeHeight).Any(row => IsWhite(pixels, stride, column, row)))
            .ToArray();

        var rows = Enumerable.Range(start: 0, badgeHeight)
            .Where(row => Enumerable.Range(start: 0, badgeWidth).Any(column => IsWhite(pixels, stride, column, row)))
            .ToArray();

        return (columns, rows);
    }

    private static bool IsWhite(byte[] pixels, int stride, int column, int row)
    {
        var offset = row * stride + column * 4;

        return pixels[offset] > 200 && pixels[offset + 1] > 200 && pixels[offset + 2] > 200;
    }

    private static TextBlock FindValueText(InfoBadge badge)
    {
        return badge.GetTemplateDescendants().OfType<TextBlock>().Single(text => text.Name == "ValueTextBlock");
    }

    private static Viewbox FindIconPresenter(InfoBadge badge)
    {
        return badge.GetTemplateDescendants().OfType<Viewbox>().Single(viewbox => viewbox.Name == "IconPresenter");
    }
}
