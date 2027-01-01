using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
using Avalonia.Styling;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Styles;

/// <summary>
///     Tests the style classes that set the color of a text and of an icon.
/// </summary>
[TestExecutor<HeadlessTestExecutor>]
public sealed class StateColorClassTests
{
    private static readonly Dictionary<string, string> ClassBrushes = new()
    {
        ["secondary"] = "TextFillColorSecondaryBrush",
        ["accent"] = "AccentTextFillColorPrimaryBrush",
        ["success"] = "SystemFillColorSuccessBrush",
        ["caution"] = "SystemFillColorCautionBrush",
        ["critical"] = "SystemFillColorCriticalBrush"
    };

    [Test]
    [MatrixDataSource]
    public async Task Control_WithAClass_HasTheColorOfTheClass(
        [Matrix("Light", "Dark")] string variantName,
        [Matrix(nameof(TextBlock), nameof(SelectableTextBlock), nameof(SymbolIcon), nameof(PathIcon))] string controlName,
        [Matrix("secondary", "accent", "success", "caution", "critical")] string className)
    {
        // Arrange
        using var colors = ThemeColors.Open(variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light);
        var control = CreateControl(controlName);
        control.Classes.Add(className);

        // Act
        colors.Show(control);

        // Assert
        await Assert.That(ReadColor(control)).IsEqualTo(colors.Resolve(ClassBrushes[className]).Color);
    }

    [Test]
    [MatrixDataSource]
    public async Task Control_InADisabledPanel_HasTheDisabledColor(
        [Matrix(nameof(TextBlock), nameof(SelectableTextBlock), nameof(SymbolIcon), nameof(PathIcon))] string controlName,
        [Matrix("secondary", "accent", "success", "caution", "critical")] string className)
    {
        // Arrange
        using var colors = ThemeColors.Open(ThemeVariant.Light);
        var control = CreateControl(controlName);
        control.Classes.Add(className);

        // Act
        colors.Show(new Panel { IsEnabled = false, Children = { control } });

        // Assert
        await Assert.That(ReadColor(control)).IsEqualTo(colors.Resolve("TextFillColorDisabledBrush").Color);
    }

    [Test]
    public async Task SecondaryClass_WithATypeRampTheme_ChangesOnlyTheColor()
    {
        // Arrange
        Application.Current!.TryGetResource("CaptionSelectableTextBlockStyle", ThemeVariant.Light, out var theme);
        using var colors = ThemeColors.Open(ThemeVariant.Light);
        var textBlock = new SelectableTextBlock { Classes = { "secondary" }, Text = "Text", Theme = (ControlTheme)theme! };

        // Act
        colors.Show(textBlock);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(ReadColor(textBlock)).IsEqualTo(colors.Resolve("TextFillColorSecondaryBrush").Color);
            await Assert.That(textBlock.FontSize).IsEqualTo(12d);
        }
    }

    private static Control CreateControl(string name)
    {
        return name switch
        {
            nameof(TextBlock) => new TextBlock { Text = "Text" },
            nameof(SelectableTextBlock) => new SelectableTextBlock { Text = "Text" },
            nameof(SymbolIcon) => new SymbolIcon { Symbol = Symbol.Square },
            nameof(PathIcon) => new PathIcon { Data = new RectangleGeometry(new Rect(x: 0, y: 0, width: 16, height: 16)) },
            _ => throw new ArgumentOutOfRangeException(nameof(name), name, message: null)
        };
    }

    private static Color ReadColor(Control control)
    {
        return ((ISolidColorBrush)TextElement.GetForeground(control)!).Color;
    }
}
