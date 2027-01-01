using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Styles;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class ButtonClassTests
{
    private const double TextContrast = 4.5;
    private const string DefaultClass = "";

    [Test]
    [MethodDataSource(nameof(GetNeutralStates))]
    public async Task NeutralButton_EachInteractiveState_PaintsTextAboveTheTextContrast(string variantName, string buttonClass, string state)
    {
        // Arrange
        using var colors = ThemeColors.Open(ThemeVariant.Parse(variantName));
        var page = colors.Page;

        // Act
        var presenter = ShowButton(colors, buttonClass, state);
        var background = ThemeColors.Paint(presenter.Background, page);
        var foreground = ThemeColors.Paint(presenter.Foreground, background);

        // Assert
        await Assert.That(ThemeColors.GetContrastRatio(foreground, background)).IsGreaterThanOrEqualTo(TextContrast);
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task DangerButton_AtRest_PaintsTheCriticalFillUnderReadableText(string variantName)
    {
        // Arrange
        using var colors = ThemeColors.Open(ThemeVariant.Parse(variantName));

        // Act
        var presenter = ShowButton(colors, "danger", "Rest");
        var background = ThemeColors.Paint(presenter.Background, colors.Page);
        var foreground = ThemeColors.Paint(presenter.Foreground, background);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(ThemeColors.GetColor(presenter.Background)).IsEqualTo(colors.Resolve("SystemFillColorCriticalBrush").Color);
            await Assert.That(ThemeColors.GetContrastRatio(foreground, background)).IsGreaterThanOrEqualTo(TextContrast);
        }
    }

    [Test]
    [MethodDataSource(nameof(GetVariantsAndClasses))]
    public async Task Button_PointerOverAndPressed_EachChangeTheFill(string variantName, string buttonClass)
    {
        // Arrange
        using var colors = ThemeColors.Open(ThemeVariant.Parse(variantName));
        var page = colors.Page;

        // Act
        var rest = ThemeColors.Paint(ShowButton(colors, buttonClass, "Rest").Background, page);
        var pointerOver = ThemeColors.Paint(ShowButton(colors, buttonClass, "PointerOver").Background, page);
        var pressed = ThemeColors.Paint(ShowButton(colors, buttonClass, "Pressed").Background, page);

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
        using var colors = ThemeColors.Open(ThemeVariant.Parse(variantName));

        // Act
        var presenter = ShowButton(colors, "subtle", state);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(ThemeColors.GetColor(presenter.Background).A).IsEqualTo((byte)0);
            await Assert.That(ThemeColors.GetColor(presenter.BorderBrush).A).IsEqualTo((byte)0);
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task TransparentButton_EachState_HasNoFillAndNoBorder([Matrix("Light", "Dark")] string variantName, [Matrix("Rest", "PointerOver", "Pressed", "Disabled")] string state)
    {
        // Arrange
        using var colors = ThemeColors.Open(ThemeVariant.Parse(variantName));

        // Act
        var presenter = ShowButton(colors, "transparent", state);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(ThemeColors.GetColor(presenter.Background).A).IsEqualTo((byte)0);
            await Assert.That(ThemeColors.GetColor(presenter.BorderBrush).A).IsEqualTo((byte)0);
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task TransparentButton_EachState_HasTheTextColorOfItsState([Matrix("Light", "Dark")] string variantName, [Matrix("Rest", "PointerOver", "Pressed", "Disabled")] string state)
    {
        // Arrange
        using var colors = ThemeColors.Open(ThemeVariant.Parse(variantName));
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
        await Assert.That(ThemeColors.GetColor(presenter.Foreground)).IsEqualTo(colors.Resolve(expectedKey).Color);
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task DangerButton_Disabled_LooksLikeTheDisabledAccentButton(string variantName)
    {
        // Arrange
        using var colors = ThemeColors.Open(ThemeVariant.Parse(variantName));
        var page = colors.Page;

        // Act
        var accent = ShowButton(colors, "accent", "Disabled");
        var accentBrushes = (Background: ThemeColors.Paint(accent.Background, page), Foreground: ThemeColors.GetColor(accent.Foreground), Border: ThemeColors.GetColor(accent.BorderBrush));
        var danger = ShowButton(colors, "danger", "Disabled");
        var dangerBrushes = (Background: ThemeColors.Paint(danger.Background, page), Foreground: ThemeColors.GetColor(danger.Foreground), Border: ThemeColors.GetColor(danger.BorderBrush));

        // Assert
        await Assert.That(dangerBrushes).IsEqualTo(accentBrushes);
    }

    public static IEnumerable<Func<(string VariantName, string ButtonClass, string State)>> GetNeutralStates()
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

    public static IEnumerable<Func<(string VariantName, string ButtonClass)>> GetVariantsAndClasses()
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
}
