using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Styles;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class ToggleButtonClassTests
{
    private const double TextContrast = 4.5;

    [Test]
    [MatrixDataSource]
    public async Task SubtleToggleButton_SwitchedOffAtRestOrDisabled_HasNoFillAndNoBorder([Matrix("Light", "Dark")] string variantName, [Matrix("Rest", "Disabled")] string state, [Matrix(false, null)] bool? isChecked)
    {
        // Arrange
        using var colors = ThemeColors.Open(ThemeVariant.Parse(variantName));

        // Act
        var presenter = ShowToggleButton(colors, "subtle", isChecked, state);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(ThemeColors.GetColor(presenter.Background).A).IsEqualTo((byte)0);
            await Assert.That(ThemeColors.GetColor(presenter.BorderBrush).A).IsEqualTo((byte)0);
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task SubtleToggleButton_SwitchedOn_HasTheFillOfASelectedItemWithoutABorder([Matrix("Light", "Dark")] string variantName, [Matrix("Rest", "Disabled")] string state)
    {
        // Arrange
        using var colors = ThemeColors.Open(ThemeVariant.Parse(variantName));

        // Act
        var presenter = ShowToggleButton(colors, "subtle", isChecked: true, state);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(ThemeColors.GetColor(presenter.Background)).IsEqualTo(colors.Resolve("SubtleFillColorSecondaryBrush").Color);
            await Assert.That(presenter.BackgroundSizing).IsEqualTo(BackgroundSizing.OuterBorderEdge).Because("the fill covers the whole button");
            await Assert.That(ThemeColors.GetColor(presenter.BorderBrush).A).IsEqualTo((byte)0);
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task SubtleToggleButton_PointerOverAndPressed_EachChangeTheFill([Matrix("Light", "Dark")] string variantName, [Matrix(true, false)] bool isChecked)
    {
        // Arrange
        using var colors = ThemeColors.Open(ThemeVariant.Parse(variantName));

        // Act
        var rest = ThemeColors.GetColor(ShowToggleButton(colors, "subtle", isChecked, "Rest").Background);
        var pointerOver = ThemeColors.GetColor(ShowToggleButton(colors, "subtle", isChecked, "PointerOver").Background);
        var pressed = ThemeColors.GetColor(ShowToggleButton(colors, "subtle", isChecked, "Pressed").Background);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(pointerOver).IsNotEqualTo(rest);
            await Assert.That(pressed).IsNotEqualTo(pointerOver);
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task SubtleToggleButton_EachInteractiveState_PaintsTextAboveTheTextContrast([Matrix("Light", "Dark")] string variantName, [Matrix("Rest", "PointerOver", "Pressed")] string state, [Matrix(true, false)] bool isChecked)
    {
        // Arrange
        using var colors = ThemeColors.Open(ThemeVariant.Parse(variantName));
        var page = colors.Page;

        // Act
        var presenter = ShowToggleButton(colors, "subtle", isChecked, state);
        var background = ThemeColors.Paint(presenter.Background, page);
        var foreground = ThemeColors.Paint(presenter.Foreground, background);

        // Assert
        await Assert.That(ThemeColors.GetContrastRatio(foreground, background)).IsGreaterThanOrEqualTo(TextContrast);
    }

    [Test]
    [MatrixDataSource]
    public async Task SubtleToggleButton_SwitchedOn_HasTheAccentTextColorOfItsState([Matrix("Light", "Dark")] string variantName, [Matrix("Rest", "PointerOver", "Pressed", "Disabled")] string state)
    {
        // Arrange
        using var colors = ThemeColors.Open(ThemeVariant.Parse(variantName));
        var expectedKey = state switch
        {
            "Pressed" => "AccentTextFillColorTertiaryBrush",
            "Disabled" => "AccentTextFillColorDisabledBrush",
            _ => "AccentTextFillColorPrimaryBrush"
        };

        // Act
        var presenter = ShowToggleButton(colors, "subtle", isChecked: true, state);

        // Assert
        await Assert.That(ThemeColors.GetColor(presenter.Foreground)).IsEqualTo(colors.Resolve(expectedKey).Color);
    }

    [Test]
    [MatrixDataSource]
    public async Task SubtleToggleButton_OffAndOnWithAndWithoutThePointer_DrawFourLooks([Matrix("Light", "Dark")] string variantName, [Matrix(true, false)] bool hasIcon)
    {
        // Act
        string[] looks =
        [
            CaptureToggleButton(variantName, hasIcon, isChecked: false, isPointerOver: false),
            CaptureToggleButton(variantName, hasIcon, isChecked: false, isPointerOver: true),
            CaptureToggleButton(variantName, hasIcon, isChecked: true, isPointerOver: false),
            CaptureToggleButton(variantName, hasIcon, isChecked: true, isPointerOver: true)
        ];

        // Assert
        await Assert.That(looks).HasDistinctItems();
    }

    [Test]
    [MatrixDataSource]
    public async Task TransparentToggleButton_EachState_HasNoFillAndNoBorder([Matrix("Light", "Dark")] string variantName, [Matrix("Rest", "PointerOver", "Pressed", "Disabled")] string state, [Matrix(true, false)] bool isChecked)
    {
        // Arrange
        using var colors = ThemeColors.Open(ThemeVariant.Parse(variantName));

        // Act
        var presenter = ShowToggleButton(colors, "transparent", isChecked, state);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(ThemeColors.GetColor(presenter.Background).A).IsEqualTo((byte)0);
            await Assert.That(ThemeColors.GetColor(presenter.BorderBrush).A).IsEqualTo((byte)0);
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task TransparentToggleButton_EachState_HasTheTextColorOfItsState([Matrix("Light", "Dark")] string variantName, [Matrix("Rest", "PointerOver", "Pressed", "Disabled")] string state, [Matrix(true, false)] bool isChecked)
    {
        // Arrange
        using var colors = ThemeColors.Open(ThemeVariant.Parse(variantName));
        var expectedKey = state switch
        {
            "Rest" when !isChecked => "TextFillColorPrimaryBrush",
            "Pressed" => "AccentTextFillColorTertiaryBrush",
            "Disabled" => isChecked ? "AccentTextFillColorDisabledBrush" : "TextFillColorDisabledBrush",
            _ => "AccentTextFillColorPrimaryBrush"
        };

        // Act
        var presenter = ShowToggleButton(colors, "transparent", isChecked, state);

        // Assert
        await Assert.That(ThemeColors.GetColor(presenter.Foreground)).IsEqualTo(colors.Resolve(expectedKey).Color);
    }

    private static string CaptureToggleButton(string variantName, bool hasIcon, bool isChecked, bool isPointerOver)
    {
        var button = new ToggleButton
        {
            Classes = { "subtle" },
            Content = hasIcon ? new SymbolIcon { Symbol = Symbol.Link } : "Button",
            IsChecked = isChecked
        };

        using var window = ControlWindow.Show(button);
        window.Window.RequestedThemeVariant = ThemeVariant.Parse(variantName);
        window.Window[!TemplatedControl.BackgroundProperty] = new DynamicResourceExtension("SolidBackgroundFillColorBaseBrush");
        FindPresenter(button).Transitions = null;
        window.Window.MouseMove(isPointerOver ? button.Bounds.Center : new Point(300, 200));
        Dispatcher.UIThread.RunJobs();

        // The antialiased edge differs between two buttons that a person can't tell apart
        return string.Concat(window.Capture().GetPixels(PixelRect.FromRect(button.Bounds.Deflate(4), scale: 1)));
    }

    private static ContentPresenter FindPresenter(ToggleButton button)
    {
        return button.GetVisualDescendants().OfType<ContentPresenter>().First(presenter => presenter.Name == "PART_ContentPresenter");
    }

    private static ContentPresenter ShowToggleButton(ThemeColors colors, string buttonClass, bool? isChecked, string state)
    {
        var button = new ToggleButton
        {
            Classes = { buttonClass },
            Content = "Button",
            IsThreeState = isChecked is null,
            IsChecked = isChecked,
            IsEnabled = state != "Disabled"
        };

        colors.Show(button);
        var presenter = FindPresenter(button);

        // No time passes in the test: the fade to the color of a state never ends
        presenter.Transitions = null;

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

        return presenter;
    }
}
