using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Styles;

[TestExecutor<HeadlessTestExecutor>]
public sealed class ButtonClassTests
{
    private const double TextContrast = 4.5;
    private const string DefaultClass = "";

    [Test]
    [MethodDataSource(nameof(NeutralInteractiveStates))]
    public async Task NeutralButton_EachInteractiveState_PaintsTextAboveTheTextContrast(string variantName, string buttonClass, string state)
    {
        // Arrange
        using var colors = ThemeColors.Open(ParseVariant(variantName));
        var page = colors.Page;

        // Act
        var presenter = ShowButton(colors, buttonClass, state);
        var background = ThemeColors.Paint(SolidBrush(presenter.Background), page);
        var foreground = ThemeColors.Paint(SolidBrush(presenter.Foreground), background);

        // Assert
        await Assert.That(ThemeColors.ContrastRatio(foreground, background)).IsGreaterThanOrEqualTo(TextContrast);
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task DangerButton_AtRest_PaintsTheCriticalFillUnderReadableText(string variantName)
    {
        // Arrange
        using var colors = ThemeColors.Open(ParseVariant(variantName));

        // Act
        var presenter = ShowButton(colors, "danger", "Rest");
        var background = ThemeColors.Paint(SolidBrush(presenter.Background), colors.Page);
        var foreground = ThemeColors.Paint(SolidBrush(presenter.Foreground), background);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(SolidBrush(presenter.Background).Color).IsEqualTo(colors.Resolve("SystemFillColorCriticalBrush").Color);
            await Assert.That(ThemeColors.ContrastRatio(foreground, background)).IsGreaterThanOrEqualTo(TextContrast);
        }
    }

    [Test]
    [MethodDataSource(nameof(VariantsAndClasses))]
    public async Task Button_PointerOverAndPressed_EachChangeTheFill(string variantName, string buttonClass)
    {
        // Arrange
        using var colors = ThemeColors.Open(ParseVariant(variantName));
        var page = colors.Page;

        // Act
        var rest = ThemeColors.Paint(SolidBrush(ShowButton(colors, buttonClass, "Rest").Background), page);
        var pointerOver = ThemeColors.Paint(SolidBrush(ShowButton(colors, buttonClass, "PointerOver").Background), page);
        var pressed = ThemeColors.Paint(SolidBrush(ShowButton(colors, buttonClass, "Pressed").Background), page);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(pointerOver).IsNotEqualTo(rest);
            await Assert.That(pressed).IsNotEqualTo(pointerOver);
        }
    }

    [Test]
    [Arguments("Light", "Rest")]
    [Arguments("Light", "Disabled")]
    [Arguments("Dark", "Rest")]
    [Arguments("Dark", "Disabled")]
    public async Task SubtleButton_AtRestAndDisabled_HasNoFillAndNoBorder(string variantName, string state)
    {
        // Arrange
        using var colors = ThemeColors.Open(ParseVariant(variantName));

        // Act
        var presenter = ShowButton(colors, "subtle", state);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(SolidBrush(presenter.Background).Color.A).IsEqualTo((byte)0);
            await Assert.That(SolidBrush(presenter.BorderBrush).Color.A).IsEqualTo((byte)0);
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task TransparentButton_EachState_HasNoFillAndNoBorder([Matrix("Light", "Dark")] string variantName, [Matrix("Rest", "PointerOver", "Pressed", "Disabled")] string state)
    {
        // Arrange
        using var colors = ThemeColors.Open(ParseVariant(variantName));

        // Act
        var presenter = ShowButton(colors, "transparent", state);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(SolidBrush(presenter.Background).Color.A).IsEqualTo((byte)0);
            await Assert.That(SolidBrush(presenter.BorderBrush).Color.A).IsEqualTo((byte)0);
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task TransparentButton_UnderThePointer_HasTheAccentTextColor([Matrix("Light", "Dark")] string variantName, [Matrix("Rest", "PointerOver", "Pressed", "Disabled")] string state)
    {
        // Arrange
        using var colors = ThemeColors.Open(ParseVariant(variantName));
        var expectedKey = state switch
        {
            "PointerOver" => "AccentTextFillColorPrimaryBrush",
            "Pressed" => "AccentTextFillColorTertiaryBrush",
            "Disabled" => "TextFillColorDisabledBrush",
            _ => "TextFillColorPrimaryBrush"
        };

        // Act
        var presenter = ShowButton(colors, "transparent", state);

        // Assert
        await Assert.That(SolidBrush(presenter.Foreground).Color).IsEqualTo(colors.Resolve(expectedKey).Color);
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task DangerButton_Disabled_LooksLikeTheDisabledAccentButton(string variantName)
    {
        // Arrange
        using var colors = ThemeColors.Open(ParseVariant(variantName));
        var page = colors.Page;

        // Act
        var accent = ShowButton(colors, "accent", "Disabled");
        var accentLook = (Background: ThemeColors.Paint(SolidBrush(accent.Background), page), Foreground: SolidBrush(accent.Foreground).Color, Border: SolidBrush(accent.BorderBrush).Color);
        var danger = ShowButton(colors, "danger", "Disabled");
        var dangerLook = (Background: ThemeColors.Paint(SolidBrush(danger.Background), page), Foreground: SolidBrush(danger.Foreground).Color, Border: SolidBrush(danger.BorderBrush).Color);

        // Assert
        await Assert.That(dangerLook).IsEqualTo(accentLook);
    }

    public static IEnumerable<Func<(string VariantName, string ButtonClass, string State)>> NeutralInteractiveStates()
    {
        foreach (var variantName in new[] { "Light", "Dark" })
        {
            foreach (var buttonClass in new[] { DefaultClass, "subtle", "transparent" })
            {
                foreach (var state in new[] { "Rest", "PointerOver", "Pressed" })
                {
                    yield return () => (variantName, buttonClass, state);
                }
            }
        }
    }

    public static IEnumerable<Func<(string VariantName, string ButtonClass)>> VariantsAndClasses()
    {
        foreach (var variantName in new[] { "Light", "Dark" })
        {
            foreach (var buttonClass in new[] { DefaultClass, "accent", "subtle", "danger" })
            {
                yield return () => (variantName, buttonClass);
            }
        }
    }

    private static ContentPresenter ShowButton(ThemeColors colors, string buttonClass, string state)
    {
        var button = new Button
        {
            Content = "Button",
            IsEnabled = state != "Disabled"
        };

        if (buttonClass != DefaultClass)
        {
            button.Classes.Add(buttonClass);
        }

        colors.Show(button);

        IPseudoClasses pseudoClasses = button.Classes;
        if (state is "PointerOver" or "Pressed")
        {
            pseudoClasses.Add(":pointerover");
        }

        if (state == "Pressed")
        {
            pseudoClasses.Add(":pressed");
        }

        Dispatcher.UIThread.RunJobs();

        return button.GetVisualDescendants().OfType<ContentPresenter>().First(presenter => presenter.Name == "PART_ContentPresenter");
    }

    private static ISolidColorBrush SolidBrush(IBrush? brush)
    {
        return brush as ISolidColorBrush ?? throw new InvalidOperationException($"The button paints {brush?.GetType().Name ?? "no brush"} in place of a solid color brush.");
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
