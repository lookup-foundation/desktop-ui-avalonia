using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
public sealed class BadgeTests
{
    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task Content_Text_DrawsTheSecondaryTextOnTheSubtleFill(string variantName)
    {
        // Arrange
        using var colors = ThemeColors.Open(variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light);
        var badge = new Badge { Content = "Oak Veneer" };

        // Act
        colors.Show(badge);

        // Assert
        var border = FindBorder(badge);
        using (Assert.Multiple())
        {
            await Assert.That(SolidBrush(border.Background).Color).IsEqualTo(colors.Resolve("ControlAltFillColorTertiaryBrush").Color);
            await Assert.That(SolidBrush(badge.Foreground).Color).IsEqualTo(colors.Resolve("TextFillColorSecondaryBrush").Color);
            await Assert.That(border.CornerRadius).IsEqualTo(new CornerRadius(4));
            await Assert.That(badge.FontSize).IsEqualTo(12d);
            await Assert.That(badge.FontWeight).IsEqualTo(FontWeight.Normal);
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task StateClass_EachVariant_HasTheFillOfTheStateUnderAReadableText([Matrix("Light", "Dark")] string variantName, [Matrix("caution", "critical")] string className)
    {
        // Arrange
        const double textContrast = 4.5;
        using var colors = ThemeColors.Open(variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light);
        var badge = new Badge { Classes = { className }, Content = "Draft" };

        // Act
        colors.Show(badge);

        // Assert
        var fill = SolidBrush(FindBorder(badge).Background).Color;
        using (Assert.Multiple())
        {
            await Assert.That(fill).IsEqualTo(colors.Resolve(className == "caution" ? "SystemFillColorCautionBackgroundBrush" : "SystemFillColorCriticalBackgroundBrush").Color);
            await Assert.That(ThemeColors.ContrastRatio(ThemeColors.Paint(SolidBrush(badge.Foreground), fill), fill)).IsGreaterThanOrEqualTo(textContrast);
        }
    }

    [Test]
    public async Task Content_OneLineOfText_IsTwentyFourPixelsHigh()
    {
        // Arrange
        var badge = new Badge { Content = "Oak Veneer" };

        // Act
        using var window = ControlWindow.Show(badge);

        // Assert
        await Assert.That(badge.Bounds.Height).IsEqualTo(24d);
    }

    [Test]
    public async Task Icon_Set_DrawsTheIconTwelvePixelsHighFourPixelsBeforeTheContent()
    {
        // Arrange
        var badge = new Badge
        {
            Content = "Yes",
            Icon = new SymbolIcon { Symbol = Symbol.Checkmark }
        };

        // Act
        using var window = ControlWindow.Show(badge);

        // Assert
        var icon = badge.Icon!;
        var content = FindPresenter(badge, "PART_ContentPresenter");
        var iconRight = icon.TranslatePoint(new Point(icon.Bounds.Width, 0), badge)!.Value.X;
        var contentLeft = content.TranslatePoint(new Point(0, 0), badge)!.Value.X;
        using (Assert.Multiple())
        {
            await Assert.That(badge.Classes).Contains(":icon");
            await Assert.That(FindPresenter(badge, "IconPresenter").IsVisible).IsTrue();
            await Assert.That(icon.Bounds.Height).IsEqualTo(12d);
            await Assert.That(contentLeft - iconRight).IsEqualTo(4d);
            await Assert.That(badge.Bounds.Height).IsEqualTo(24d);
        }
    }

    [Test]
    public async Task Icon_Cleared_HidesTheIconPresenter()
    {
        // Arrange
        var badge = new Badge
        {
            Content = "No",
            Icon = new SymbolIcon { Symbol = Symbol.SubtractCircle }
        };

        using var window = ControlWindow.Show(badge);

        // Act
        badge.Icon = null;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(badge.Classes).DoesNotContain(":icon");
            await Assert.That(FindPresenter(badge, "IconPresenter").IsVisible).IsFalse();
        }
    }

    [Test]
    public async Task IsPointerOver_True_DrawsTheColorsAtRest()
    {
        // Arrange
        var badge = new Badge { Content = "Oak Veneer" };
        using var window = ControlWindow.Show(badge);

        var border = FindBorder(badge);
        var restColors = (SolidBrush(border.Background).Color, SolidBrush(badge.Foreground).Color);
        var center = badge.TranslatePoint(new Point(badge.Bounds.Width / 2, badge.Bounds.Height / 2), window.Window)!.Value;

        // Act
        window.Window.MouseMove(center);
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(badge.IsPointerOver).IsTrue();
            await Assert.That((SolidBrush(border.Background).Color, SolidBrush(badge.Foreground).Color)).IsEqualTo(restColors);
        }
    }

    [Test]
    public async Task Focus_Requested_ReturnsFalse()
    {
        // Arrange
        var badge = new Badge { Content = "Oak Veneer" };
        using var window = ControlWindow.Show(badge);

        // Act
        var isFocused = badge.Focus();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isFocused).IsFalse();
            await Assert.That(badge.IsFocused).IsFalse();
            await Assert.That(badge.IsTabStop).IsFalse();
        }
    }

    private static Border FindBorder(Badge badge)
    {
        return badge.GetTemplateDescendants().OfType<Border>().First();
    }

    private static ContentPresenter FindPresenter(Badge badge, string name)
    {
        return badge.GetTemplateDescendants().OfType<ContentPresenter>().Single(presenter => presenter.Name == name);
    }

    private static ISolidColorBrush SolidBrush(IBrush? brush)
    {
        return brush as ISolidColorBrush ?? throw new InvalidOperationException($"The badge paints {brush?.GetType().Name ?? "no brush"} in place of a solid color brush.");
    }
}
