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
public sealed class ToggleButtonClassTests
{
    private const double TextContrast = 4.5;

    [Test]
    [MatrixDataSource]
    public async Task SubtleToggleButton_SwitchedOffAtRestOrDisabled_HasNoFillAndNoBorder([Matrix("Light", "Dark")] string variantName, [Matrix("Rest", "Disabled")] string state, [Matrix(false, null)] bool? isChecked)
    {
        // Arrange
        using var colors = ThemeColors.Open(ParseVariant(variantName));

        // Act
        var presenter = ShowToggleButton(colors, "subtle", isChecked, state);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(SolidBrush(presenter.Background).Color.A).IsEqualTo((byte)0);
            await Assert.That(SolidBrush(presenter.BorderBrush).Color.A).IsEqualTo((byte)0);
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task SubtleToggleButton_SwitchedOn_HasTheFillOfASelectedItemWithoutABorder([Matrix("Light", "Dark")] string variantName, [Matrix("Rest", "Disabled")] string state)
    {
        // Arrange
        using var colors = ThemeColors.Open(ParseVariant(variantName));

        // Act
        var presenter = ShowToggleButton(colors, "subtle", isChecked: true, state);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(SolidBrush(presenter.Background).Color).IsEqualTo(colors.Resolve("SubtleFillColorSecondaryBrush").Color);
            await Assert.That(presenter.BackgroundSizing).IsEqualTo(BackgroundSizing.OuterBorderEdge).Because("the fill covers the whole button");
            await Assert.That(SolidBrush(presenter.BorderBrush).Color.A).IsEqualTo((byte)0);
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task SubtleToggleButton_PointerOverAndPressed_EachChangeTheFill([Matrix("Light", "Dark")] string variantName, [Matrix(true, false)] bool isChecked)
    {
        // Arrange
        using var colors = ThemeColors.Open(ParseVariant(variantName));

        // Act
        var rest = SolidBrush(ShowToggleButton(colors, "subtle", isChecked, "Rest").Background).Color;
        var pointerOver = SolidBrush(ShowToggleButton(colors, "subtle", isChecked, "PointerOver").Background).Color;
        var pressed = SolidBrush(ShowToggleButton(colors, "subtle", isChecked, "Pressed").Background).Color;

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
        using var colors = ThemeColors.Open(ParseVariant(variantName));
        var page = colors.Page;

        // Act
        var presenter = ShowToggleButton(colors, "subtle", isChecked, state);
        var background = ThemeColors.Paint(SolidBrush(presenter.Background), page);
        var foreground = ThemeColors.Paint(SolidBrush(presenter.Foreground), background);

        // Assert
        await Assert.That(ThemeColors.ContrastRatio(foreground, background)).IsGreaterThanOrEqualTo(TextContrast);
    }

    [Test]
    [MatrixDataSource]
    public async Task SubtleToggleButton_SwitchedOn_HasTheAccentTextColorOfItsState([Matrix("Light", "Dark")] string variantName, [Matrix("Rest", "PointerOver", "Pressed", "Disabled")] string state)
    {
        // Arrange
        using var colors = ThemeColors.Open(ParseVariant(variantName));
        var expectedKey = state switch
        {
            "Pressed" => "AccentTextFillColorTertiaryBrush",
            "Disabled" => "AccentTextFillColorDisabledBrush",
            _ => "AccentTextFillColorPrimaryBrush"
        };

        // Act
        var presenter = ShowToggleButton(colors, "subtle", isChecked: true, state);

        // Assert
        await Assert.That(SolidBrush(presenter.Foreground).Color).IsEqualTo(colors.Resolve(expectedKey).Color);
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
        using var colors = ThemeColors.Open(ParseVariant(variantName));

        // Act
        var presenter = ShowToggleButton(colors, "transparent", isChecked, state);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(SolidBrush(presenter.Background).Color.A).IsEqualTo((byte)0);
            await Assert.That(SolidBrush(presenter.BorderBrush).Color.A).IsEqualTo((byte)0);
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task TransparentToggleButton_SwitchedOnOrUnderThePointer_HasTheAccentTextColor([Matrix("Light", "Dark")] string variantName, [Matrix("Rest", "PointerOver", "Pressed", "Disabled")] string state, [Matrix(true, false)] bool isChecked)
    {
        // Arrange
        using var colors = ThemeColors.Open(ParseVariant(variantName));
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
        await Assert.That(SolidBrush(presenter.Foreground).Color).IsEqualTo(colors.Resolve(expectedKey).Color);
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
        window.Window.RequestedThemeVariant = ParseVariant(variantName);
        window.Window[!TemplatedControl.BackgroundProperty] = new DynamicResourceExtension("SolidBackgroundFillColorBaseBrush");
        FindPresenter(button).Transitions = null;
        window.Window.MouseMove(isPointerOver ? button.Bounds.Center : new Point(300, 200));
        Dispatcher.UIThread.RunJobs();

        // The antialiased edge differs between two buttons that a person can't tell apart
        var inside = PixelRect.FromRect(button.Bounds.Deflate(4), scale: 1);
        var (pixels, stride) = window.Capture();
        var rows = Enumerable.Range(inside.Y, inside.Height).Select(row => Convert.ToBase64String(pixels, row * stride + inside.X * 4, inside.Width * 4));

        return string.Concat(rows);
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

    private static ISolidColorBrush SolidBrush(IBrush? brush)
    {
        return brush as ISolidColorBrush ?? throw new InvalidOperationException($"The button paints {brush?.GetType().Name ?? "no brush"} in place of a solid color brush.");
    }

    private static ThemeVariant ParseVariant(string variantName)
    {
        return variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light;
    }
}
