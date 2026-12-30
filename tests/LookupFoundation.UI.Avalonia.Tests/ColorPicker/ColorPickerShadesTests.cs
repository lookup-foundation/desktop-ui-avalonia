using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using TUnit.Assertions.Enums;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.ColorPicker;

using ColorPicker = global::Avalonia.Controls.ColorPicker;

[TestExecutor<HeadlessTestExecutor>]
public sealed class ColorPickerShadesTests
{
    private const string DodgerBlue = "#1E90FF";

    [Test]
    [Arguments(DodgerBlue, DodgerBlue, new[] { "#4BA6FF", "#359BFF", "#1B82E6", "#1873CC" })]
    [Arguments("#808080", "#808080", new[] { "#B3B3B3", "#9A9A9A", "#666666", "#4D4D4D" })]
    [Arguments("#000000", "#000000", new[] { "#333333", "#1A1A1A", "#000000", "#000000" })]
    [Arguments("#FFFFFF", "#FFFFFF", new[] { "#FFFFFF", "#FFFFFF", "#E6E6E6", "#CCCCCC" })]
    [Arguments("#801E90FF", "#801E90FF", new[] { "#804BA6FF", "#80359BFF", "#801B82E6", "#801873CC" })]
    public async Task Shades_Color_AreLighterOnTheLeftAndDarkerOnTheRight(string color, string code, string[] expectedShades)
    {
        // Arrange
        var picker = CreatePicker(color);

        // Act
        using var window = ColorPickerWindow.Show(picker);

        // Assert
        var shades = FindShades(picker);

        using (Assert.Multiple())
        {
            await Assert.That(shades.Select(static shade => (string)ToolTip.GetTip(shade)!)).IsEquivalentTo(expectedShades, CollectionOrdering.Matching);
            await Assert.That(shades.Select(static shade => AutomationProperties.GetName(shade)!)).IsEquivalentTo(expectedShades, CollectionOrdering.Matching);
            await Assert.That(shades.Select(static shade => shade.Bounds.Width)).All(static width => width == 24);
            await Assert.That(FindCode(picker).Text).IsEqualTo(code);
        }
    }

    [Test]
    public async Task Code_TranslucentColor_IsTheColorInXaml()
    {
        // Arrange
        var picker = CreatePicker("#401E90FF");

        // Act
        using var window = ColorPickerWindow.Open(picker);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(Color.Parse(FindCode(picker).Text!)).IsEqualTo(picker.Color);
            await Assert.That(Color.Parse($"#{window.HexTextBox.Text}")).IsEqualTo(picker.Color);
        }
    }

    [Test]
    public async Task HexInputAlphaPosition_Trailing_ChangesEachCode()
    {
        // Arrange
        var picker = CreatePicker("#401E90FF");
        using var window = ColorPickerWindow.Open(picker);

        // Act
        picker.HexInputAlphaPosition = AlphaComponentPosition.Trailing;
        picker.Color = Color.Parse("#801E90FF");

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(FindCode(picker).Text).IsEqualTo("#1E90FF80");
            await Assert.That(ToolTip.GetTip(FindShades(picker)[^1])).IsEqualTo("#1873CC80");
            await Assert.That(window.HexTextBox.Text).IsEqualTo("1E90FF80");
        }
    }

    [Test]
    [Arguments(0)]
    [Arguments(1)]
    [Arguments(2)]
    [Arguments(3)]
    public async Task Shade_Click_SelectsTheVisibleColor(int index)
    {
        // Arrange
        var picker = CreatePicker(DodgerBlue);
        using var window = ColorPickerWindow.Show(picker);
        var shade = FindShades(picker)[index];
        var visibleColor = ((ISolidColorBrush)shade.Background!).Color;

        // Act
        window.Click(shade);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(picker.Color).IsEqualTo(visibleColor);
            await Assert.That(visibleColor).IsNotEqualTo(Color.Parse(DodgerBlue));
            await Assert.That(FindButton(picker).Flyout!.IsOpen).IsFalse();
        }
    }

    [Test]
    public async Task Shade_ClickOnATranslucentColor_PreservesTheOpacity()
    {
        // Arrange
        var picker = CreatePicker("#801E90FF");
        using var window = ColorPickerWindow.Show(picker);

        // Act
        window.Click(FindShades(picker)[^1]);

        // Assert
        await Assert.That(picker.Color).IsEqualTo(Color.Parse("#801873CC"));
    }

    [Test]
    public async Task Color_Click_OpensThePalette()
    {
        // Arrange
        var picker = CreatePicker(DodgerBlue);
        using var window = ColorPickerWindow.Show(picker);

        // Act
        window.Click(FindCode(picker));

        // Assert
        await Assert.That(FindButton(picker).Flyout!.IsOpen).IsTrue();
        await Assert.That(picker.Color).IsEqualTo(Color.Parse(DodgerBlue));
    }

    [Test]
    [Arguments(Key.Escape, DodgerBlue)]
    [Arguments(Key.Enter, "#112233")]
    public async Task Palette_Key_RestoresOrAcceptsTheColor(Key key, string expectedColor)
    {
        // Arrange
        var picker = CreatePicker(DodgerBlue);
        using var window = ColorPickerWindow.Open(picker);

        // Act
        window.TypeCode("112233");
        window.Press(Key.Enter);
        window.HexTextBox.Focus();
        window.Press(key);

        // Assert
        await Assert.That(picker.Color).IsEqualTo(Color.Parse(expectedColor));
    }

    [Test]
    public async Task Palette_EscapeWithoutTheClass_DoesNotRestoreTheColor()
    {
        // Arrange
        var picker = new ColorPicker { Color = Color.Parse(DodgerBlue) };
        using var window = ColorPickerWindow.Open(picker);

        // Act
        window.TypeCode("112233");
        window.Press(Key.Enter);
        window.HexTextBox.Focus();
        window.Press(Key.Escape);

        // Assert
        await Assert.That(picker.Color).IsEqualTo(Color.Parse("#112233"));
        await Assert.That(FindShades(picker)).IsEmpty();
    }

    [Test]
    [Arguments("#FF808080", true)]
    [Arguments("#80808080", false)]
    public async Task IsEnabled_False_ShowsTheCheckerboardOnlyUnderATranslucentColor(string color, bool isEven)
    {
        // Arrange
        var picker = CreatePicker(color);
        picker.IsEnabled = false;
        using var window = ColorPickerWindow.Show(picker);

        // Act
        var (pixels, stride) = window.Capture();

        // Assert
        var row = Enumerable.Range(start: 0, count: 20).Select(column => pixels[10 * stride + (column + 2) * 4]).Distinct();
        await Assert.That(row.Count() == 1).IsEqualTo(isEven);
    }

    [Test]
    [Arguments("#FFFFFF", "#000000")]
    [Arguments("#1E90FF", "#000000")]
    [Arguments("#000000", "#FFFFFF")]
    [Arguments("#8B0000", "#FFFFFF")]
    public async Task Code_OpaqueColor_HasTheHigherContrast(string color, string expectedForeground)
    {
        // Arrange
        var picker = CreatePicker(color);

        // Act
        using var window = ColorPickerWindow.Show(picker);

        // Assert
        await Assert.That(GetColor(FindCode(picker).Foreground)).IsEqualTo(Color.Parse(expectedForeground));
    }

    [Test]
    public async Task Code_AlmostTransparentColor_HasTheTextColorOfTheTheme()
    {
        // Arrange
        var picker = CreatePicker("#101E90FF");

        // Act
        using var window = ColorPickerWindow.Show(picker, ThemeVariant.Dark);

        // Assert
        var textBrush = (IBrush?)picker.FindResource(ThemeVariant.Dark, "TextFillColorPrimaryBrush");
        await Assert.That(GetColor(FindCode(picker).Foreground)).IsEqualTo(GetColor(textBrush));
    }

    private static ColorPicker CreatePicker(string color)
    {
        return new ColorPicker { Classes = { "shades" }, Width = 240, Color = Color.Parse(color) };
    }

    private static DropDownButton FindButton(ColorPicker picker)
    {
        return picker.GetVisualDescendants().OfType<DropDownButton>().Single();
    }

    private static Button[] FindShades(ColorPicker picker)
    {
        return [.. picker.GetVisualDescendants().OfType<Button>().Where(static button => button is not DropDownButton)];
    }

    private static TextBlock FindCode(ColorPicker picker)
    {
        return picker.GetVisualDescendants().OfType<TextBlock>().Single();
    }

    private static Color? GetColor(IBrush? brush)
    {
        return (brush as ISolidColorBrush)?.Color;
    }
}
