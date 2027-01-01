using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Styling;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class KeyVisualTests
{
    [Test]
    public async Task Content_TextAndSymbols_HaveOneHeight()
    {
        // Arrange
        var text = new KeyVisual { Content = "Ctrl" };
        var symbol = new KeyVisual { Content = "Left", RenderKeyAsGlyph = true };
        var logo = new KeyVisual { Content = "Win", RenderKeyAsGlyph = true };

        // Act
        using var window = ControlWindow.Show(new StackPanel { Orientation = Orientation.Horizontal, Children = { text, symbol, logo } });

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(symbol.Bounds.Height).IsEqualTo(text.Bounds.Height);
            await Assert.That(logo.Bounds.Height).IsEqualTo(text.Bounds.Height);
        }
    }

    [Test]
    [Arguments("K", false, 1d)]
    [Arguments("1", false, 1d)]
    [Arguments("Left", true, 1d)]
    [Arguments("Left", true, 1.25)]
    [Arguments("Left", true, 1.5)]
    [Arguments("Left", true, 1.75)]
    [Arguments("Win", true, 1d)]
    [Arguments("Win", true, 1.5)]
    public async Task Content_OneCharacterOrSymbol_IsASquareOfOneSize(string name, bool renderKeyAsGlyph, double scaling)
    {
        // Arrange
        var letter = new KeyVisual { Content = "A" };
        var key = new KeyVisual { Content = name, RenderKeyAsGlyph = renderKeyAsGlyph };
        using var window = ControlWindow.Show(new StackPanel { Orientation = Orientation.Horizontal, Children = { letter, key } });

        // Act
        window.Window.SetRenderScaling(scaling);
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(key.Bounds.Width).IsEqualTo(key.Bounds.Height);
            await Assert.That(key.Bounds.Size).IsEqualTo(letter.Bounds.Size);
        }
    }

    [Test]
    public async Task RenderKeyAsGlyph_KeyWithoutASymbol_HasTheWidthOfItsName()
    {
        // Arrange
        var name = new KeyVisual { Content = "Ctrl" };
        var key = new KeyVisual { Content = "Ctrl", RenderKeyAsGlyph = true };

        // Act
        using var window = ControlWindow.Show(new StackPanel { Orientation = Orientation.Horizontal, Children = { name, key } });

        // Assert
        await Assert.That(key.Bounds.Width).IsEqualTo(name.Bounds.Width);
    }

    [Test]
    [Arguments("Left", Symbol.ArrowLeft, "Left arrow")]
    [Arguments("Left Arrow", Symbol.ArrowLeft, "Left arrow")]
    [Arguments("Right", Symbol.ArrowRight, "Right arrow")]
    [Arguments("Right Arrow", Symbol.ArrowRight, "Right arrow")]
    [Arguments("Up", Symbol.ArrowUp, "Up arrow")]
    [Arguments("Up Arrow", Symbol.ArrowUp, "Up arrow")]
    [Arguments("Down", Symbol.ArrowDown, "Down arrow")]
    [Arguments("Down Arrow", Symbol.ArrowDown, "Down arrow")]
    [Arguments("Enter", Symbol.ArrowEnterLeft, "Enter")]
    [Arguments("Return", Symbol.ArrowEnterLeft, "Enter")]
    [Arguments("Backspace", Symbol.Backspace, "Backspace")]
    [Arguments("Shift", Symbol.KeyboardShift, "Shift")]
    public async Task RenderKeyAsGlyph_KeyWithASymbol_ShowsTheSymbolWithTheNameInWords(string name, Symbol symbol, string automationName)
    {
        // Arrange
        var key = new KeyVisual { Content = name, RenderKeyAsGlyph = true };

        // Act
        using var window = ControlWindow.Show(key);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(FindChild(key)).IsTypeOf<SymbolIcon>().And.Member(icon => icon.Symbol, shown => shown.IsEqualTo(symbol));
            await Assert.That(ControlAutomationPeer.CreatePeerForElement(key).GetName()).IsEqualTo(automationName);
        }
    }

    [Test]
    public async Task RenderKeyAsGlyph_WindowsKey_ShowsTheLogoWithTheNameInWords()
    {
        // Arrange
        var key = new KeyVisual { Content = "Win", RenderKeyAsGlyph = true };

        // Act
        using var window = ControlWindow.Show(key);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(FindChild(key)).IsTypeOf<PathIcon>();
            await Assert.That(ControlAutomationPeer.CreatePeerForElement(key).GetName()).IsEqualTo("Windows");
        }
    }

    [Test]
    [Arguments("Left", false)]
    [Arguments("F7", true)]
    [Arguments("Ctrl", true)]
    public async Task RenderKeyAsGlyph_FalseOrKeyWithoutASymbol_ShowsTheName(string name, bool renderKeyAsGlyph)
    {
        // Arrange
        var key = new KeyVisual { Content = name, RenderKeyAsGlyph = renderKeyAsGlyph };

        // Act
        using var window = ControlWindow.Show(key);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(FindChild(key)).IsTypeOf<TextBlock>().And.Member(text => text.Text, text => text.IsEqualTo(name));
            await Assert.That(ControlAutomationPeer.CreatePeerForElement(key).GetName()).IsEqualTo(name);
        }
    }

    [Test]
    public async Task RenderKeyAsGlyph_Changed_ReplacesTheNameAndTheSymbol()
    {
        // Arrange
        var key = new KeyVisual { Content = "Left" };
        using var window = ControlWindow.Show(key);

        // Act
        key.RenderKeyAsGlyph = true;
        Dispatcher.UIThread.RunJobs();
        var shownAsSymbol = FindChild(key);

        key.RenderKeyAsGlyph = false;
        Dispatcher.UIThread.RunJobs();
        var shownAsName = FindChild(key);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(shownAsSymbol).IsTypeOf<SymbolIcon>();
            await Assert.That(shownAsName).IsTypeOf<TextBlock>();
        }
    }

    [Test]
    public async Task AutomationPeer_ApplicationReplacesTheResource_NamesTheSymbolWithItsText()
    {
        // Arrange
        Application.Current!.Resources["KeyVisualLeftArrowName"] = "Flèche gauche";
        var key = new KeyVisual { Content = "Left", RenderKeyAsGlyph = true };

        // Act
        using var window = ControlWindow.Show(key);

        // Assert
        await Assert.That(ControlAutomationPeer.CreatePeerForElement(key).GetName()).IsEqualTo("Flèche gauche");
    }

    [Test]
    public async Task AutomationName_Set_ReplacesTheNameOfTheSymbol()
    {
        // Arrange
        var key = new KeyVisual { Content = "Left", RenderKeyAsGlyph = true };
        AutomationProperties.SetName(key, "Flèche gauche");

        // Act
        using var window = ControlWindow.Show(key);

        // Assert
        await Assert.That(ControlAutomationPeer.CreatePeerForElement(key).GetName()).IsEqualTo("Flèche gauche");
    }

    [Test]
    public async Task AutomationPeer_Key_IsOneTextWithoutChildren()
    {
        // Arrange
        var key = new KeyVisual { Content = "Left", RenderKeyAsGlyph = true };

        // Act
        using var window = ControlWindow.Show(key);

        // Assert
        var peer = ControlAutomationPeer.CreatePeerForElement(key);
        using (Assert.Multiple())
        {
            await Assert.That(peer.GetAutomationControlType()).IsEqualTo(AutomationControlType.Text);
            await Assert.That(peer.GetClassName()).IsEqualTo("KeyVisual");
            await Assert.That(peer.IsControlElement()).IsTrue();
            await Assert.That(peer.IsContentElement()).IsTrue();
            await Assert.That(peer.GetChildren()).IsEmpty();
        }
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task IsEnabled_False_DrawsTheColorsOfADisabledControl(string variantName)
    {
        // Arrange
        using var colors = ThemeColors.Open(ThemeVariant.Parse(variantName));
        var key = new KeyVisual { Content = "Left", RenderKeyAsGlyph = true, IsEnabled = false };

        // Act
        colors.Show(key);

        // Assert
        var icon = (SymbolIcon)FindChild(key)!;
        using (Assert.Multiple())
        {
            await Assert.That(ThemeColors.GetColor(key.Background)).IsEqualTo(colors.Resolve("ControlFillColorDisabledBrush").Color);
            await Assert.That(ThemeColors.GetColor(icon.Foreground)).IsEqualTo(colors.Resolve("TextFillColorDisabledBrush").Color);
        }
    }

    [Test]
    public async Task KeyPress_Tab_PassesOverTheKey()
    {
        // Arrange
        var previous = new Button { Content = "Previous" };
        var next = new Button { Content = "Next" };
        using var window = ControlWindow.Show(new StackPanel { Children = { previous, new KeyVisual { Content = "Ctrl" }, next } });
        previous.Focus();

        // Act
        window.Window.KeyPressQwerty(PhysicalKey.Tab, RawInputModifiers.None);
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(next.IsFocused).IsTrue();
    }

    private static Control? FindChild(KeyVisual key)
    {
        return key.GetTemplateDescendants().OfType<ContentPresenter>().Single().Child;
    }
}
