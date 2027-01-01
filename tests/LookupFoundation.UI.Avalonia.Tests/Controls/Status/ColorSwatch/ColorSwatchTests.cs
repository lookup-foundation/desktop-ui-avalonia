using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Styling;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class ColorSwatchTests
{
    private const string Translucent = "#801E90FF";

    /// <summary>
    ///     The position of the swatch in the window.
    /// </summary>
    private const double Offset = 8;

    /// <summary>
    ///     The size of a cell of the checkerboard.
    /// </summary>
    private const double CellSize = 6;

    [Test]
    [Arguments("Light", "White", 1d)]
    [Arguments("Light", "White", 1.5)]
    [Arguments("Light", "White", 2d)]
    [Arguments("Dark", "Black", 1d)]
    [Arguments("Dark", "Black", 1.5)]
    [Arguments("Dark", "Black", 2d)]
    public async Task Color_SameAsThePage_HasAVisibleBorderOnEachSide(string variantName, string colorName, double scaling)
    {
        // Arrange
        var color = Color.Parse(colorName);
        var swatch = new ColorSwatch { Color = color, Margin = new Thickness(Offset) };

        // Act
        using var window = Show(swatch, variantName, color, scaling);
        var frame = window.Capture();

        // Assert
        var bounds = swatch.Bounds;
        var pageLuminance = GetLuminance(color);
        Point[] borderPoints =
        [
            new(bounds.Center.X, bounds.Y + 0.4),
            new(bounds.Center.X, bounds.Bottom - 0.4),
            new(bounds.X + 0.4, bounds.Center.Y),
            new(bounds.Right - 0.4, bounds.Center.Y)
        ];

        using (Assert.Multiple())
        {
            await Assert.That(frame.GetPixel(bounds.Center)).IsEqualTo(color);
            await Assert.That(borderPoints.Select(point => Math.Abs(GetLuminance(frame.GetPixel(point)) - pageLuminance))).All().Satisfy(difference => difference.IsGreaterThan(0.25));
        }
    }

    [Test]
    [Arguments("Light", "White")]
    [Arguments("Dark", "Black")]
    public async Task Color_MissingAndTransparent_DifferInTheDiagonal(string variantName, string pageColorName)
    {
        // Arrange
        var missing = new ColorSwatch { Margin = new Thickness(Offset) };
        var transparent = new ColorSwatch { Color = Colors.Transparent, Margin = new Thickness(Offset) };

        // Act
        using var missingWindow = Show(missing, variantName, Color.Parse(pageColorName), scaling: 1);
        using var transparentWindow = Show(transparent, variantName, Color.Parse(pageColorName), scaling: 1);

        // Assert
        var missingCenter = missingWindow.Capture().GetPixel(missing.Bounds.Center);
        var transparentCenter = transparentWindow.Capture().GetPixel(transparent.Bounds.Center);
        await Assert.That(Math.Abs(GetLuminance(missingCenter) - GetLuminance(transparentCenter))).IsGreaterThan(0.1);
    }

    [Test]
    [Arguments("Light", null, true)]
    [Arguments("Light", "Transparent", true)]
    [Arguments("Light", Translucent, true)]
    [Arguments("Light", "DodgerBlue", false)]
    [Arguments("Dark", null, true)]
    [Arguments("Dark", "Transparent", true)]
    [Arguments("Dark", Translucent, true)]
    [Arguments("Dark", "DodgerBlue", false)]
    public async Task Color_MissingOrTranslucent_ShowsACheckerboard(string variantName, string? colorName, bool expectedCheckerboard)
    {
        // Arrange
        var swatch = new ColorSwatch
        {
            Color = colorName is null ? null : Color.Parse(colorName),
            Margin = new Thickness(Offset)
        };

        // Act
        using var window = Show(swatch, variantName, Colors.Gray, scaling: 1);
        var frame = window.Capture();

        // Assert
        var cellCenter = swatch.Bounds.TopLeft + new Point(CellSize * 2.5, CellSize / 2);
        await Assert.That(frame.GetPixel(cellCenter) != frame.GetPixel(cellCenter + new Point(CellSize, y: 0))).IsEqualTo(expectedCheckerboard);
    }

    [Test]
    public async Task Color_ChangesToAnotherColorAndToNull_RedrawsTheSwatch()
    {
        // Arrange
        var swatch = new ColorSwatch { Color = Colors.Red, Margin = new Thickness(Offset) };
        using var window = Show(swatch, "Light", Colors.White, scaling: 1);
        var point = swatch.Bounds.TopLeft + new Point(CellSize * 4.5, CellSize / 2);

        // Act
        swatch.Color = Colors.Lime;
        Dispatcher.UIThread.RunJobs();
        var changedColor = window.Capture().GetPixel(point);
        swatch.Color = null;
        Dispatcher.UIThread.RunJobs();
        var missingColor = window.Capture().GetPixel(point);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(changedColor).IsEqualTo(Colors.Lime);
            await Assert.That(GetLuminance(missingColor)).IsGreaterThan(0.8);
        }
    }

    [Test]
    [Arguments(double.NaN, double.NaN, 32d, 20d)]
    [Arguments(48d, 48d, 48d, 48d)]
    public async Task Size_DefaultAndExplicit_AppliesToTheSwatch(double width, double height, double expectedWidth, double expectedHeight)
    {
        // Arrange
        var swatch = new ColorSwatch { Color = Colors.Red };
        if (!double.IsNaN(width))
        {
            swatch.Width = width;
            swatch.Height = height;
        }

        // Act
        using var window = ControlWindow.Show(swatch);

        // Assert
        await Assert.That(swatch.Bounds.Size).IsEqualTo(new Size(expectedWidth, expectedHeight));
    }

    [Test]
    [Arguments("DodgerBlue", "#1E90FF")]
    [Arguments(Translucent, "#801E90FF")]
    [Arguments("Transparent", "#00FFFFFF")]
    [Arguments(null, "No color")]
    public async Task AutomationPeer_EachKindOfColor_NamesTheSwatchAfterItsColor(string? colorName, string expectedName)
    {
        // Arrange
        var swatch = new ColorSwatch { Color = colorName is null ? null : Color.Parse(colorName) };
        using var window = ControlWindow.Show(swatch);

        // Act
        var peer = ControlAutomationPeer.CreatePeerForElement(swatch);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(peer.GetName()).IsEqualTo(expectedName);
            await Assert.That(peer.GetAutomationControlType()).IsEqualTo(AutomationControlType.Image);
        }
    }

    [Test]
    public async Task AutomationPeer_ApplicationReplacesTheResource_NamesAMissingColorWithItsText()
    {
        // Arrange
        Application.Current!.Resources["ColorSwatchNoColorName"] = "Keine Farbe";
        var swatch = new ColorSwatch();
        using var window = ControlWindow.Show(swatch);

        // Act
        var name = ControlAutomationPeer.CreatePeerForElement(swatch).GetName();

        // Assert
        await Assert.That(name).IsEqualTo("Keine Farbe");
    }

    [Test]
    public async Task AutomationPeer_ColorChanges_ReportsTheOldAndTheNewName()
    {
        // Arrange
        var swatch = new ColorSwatch();
        using var window = ControlWindow.Show(swatch);
        var peer = ControlAutomationPeer.CreatePeerForElement(swatch);
        var changes = new List<string>();
        peer.PropertyChanged += (_, change) => changes.Add($"{change.OldValue} -> {change.NewValue}");

        // Act
        swatch.Color = Colors.DodgerBlue;

        // Assert
        await Assert.That(changes).IsEquivalentTo(["No color -> #1E90FF"]);
    }

    [Test]
    public async Task AutomationPeer_AutomationName_TakesPrecedenceOverTheColor()
    {
        // Arrange
        var swatch = new ColorSwatch { Color = Colors.DodgerBlue };
        AutomationProperties.SetName(swatch, "Highlight color");
        using var window = ControlWindow.Show(swatch);

        // Act
        var name = ControlAutomationPeer.CreatePeerForElement(swatch).GetName();

        // Assert
        await Assert.That(name).IsEqualTo("Highlight color");
    }

    private static ControlWindow Show(ColorSwatch swatch, string variantName, Color pageColor, double scaling)
    {
        var window = ControlWindow.Show(swatch, width: 60, height: 40, scaling);
        window.Window.Background = new ImmutableSolidColorBrush(pageColor);
        window.Window.RequestedThemeVariant = ThemeVariant.Parse(variantName);
        Dispatcher.UIThread.RunJobs();

        return window;
    }

    private static double GetLuminance(Color color)
    {
        return (0.299 * color.R + 0.587 * color.G + 0.114 * color.B) / byte.MaxValue;
    }
}
