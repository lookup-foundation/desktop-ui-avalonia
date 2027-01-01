using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.LogicalTree;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class SettingsExpanderTests
{
    private const double ExpanderWidth = 520;

    [Test]
    public async Task HeaderClick_ExpanderWithTwoItems_ShowsBothItemsAsNestedCards()
    {
        // Arrange
        var setting = new SettingsCard { Header = "Show snap layouts", Content = new CheckBox() };
        var clickableSetting = new SettingsCard { Header = "Snap groups", IsClickEnabled = true };
        var expandedEvents = 0;
        var expander = new SettingsExpander
        {
            Width = ExpanderWidth,
            Header = "Window layout",
            Items = { setting, clickableSetting }
        };

        expander.Expanded += (_, _) => expandedEvents++;
        using var window = ControlWindow.Show(expander, width: 600, height: 400);

        // Act
        window.Click(FindPart<ToggleButton>(FindPart<Expander>(expander, "PART_Expander"), "ExpanderHeader"));

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(expander.IsExpanded).IsTrue();
            await Assert.That(expandedEvents).IsEqualTo(1);
            await Assert.That(setting.IsEffectivelyVisible).IsTrue();
            await Assert.That(clickableSetting.IsEffectivelyVisible).IsTrue();
            await Assert.That(setting.Bounds.Height).IsEqualTo(52d);
            await Assert.That(setting.Padding).IsEqualTo(new Thickness(left: 58, top: 8, right: 44, bottom: 8));
            await Assert.That(clickableSetting.Padding).IsEqualTo(new Thickness(left: 58, top: 8, right: 16, bottom: 8));
            await Assert.That(setting.BorderThickness).IsEqualTo(new Thickness(left: 0, top: 1, right: 0, bottom: 0));
            await Assert.That(setting.CornerRadius).IsEqualTo(new CornerRadius(0));
            await Assert.That(setting.Bounds.Width).IsEqualTo(ExpanderWidth - 2);
        }
    }

    [Test]
    public async Task IsExpanded_Default_HidesTheItemsUnderAHeaderOfTheCardHeight()
    {
        // Arrange
        var setting = new SettingsCard { Header = "Show snap layouts" };
        var expander = new SettingsExpander
        {
            Width = ExpanderWidth,
            Header = "Window layout",
            Items = { setting }
        };

        // Act
        using var window = ControlWindow.Show(expander, width: 600, height: 400);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(expander.IsExpanded).IsFalse();
            await Assert.That(FindPart<Border>(FindPart<Expander>(expander, "PART_Expander"), "ExpanderContent").IsVisible).IsFalse();
            await Assert.That(expander.Bounds.Height).IsEqualTo(68d);
        }
    }

    [Test]
    [Arguments(DensityStyle.Normal, 68d, 52d)]
    [Arguments(DensityStyle.Compact, 52d, 40d)]
    public async Task Height_EachDensity_TakesTheHeaderAndItemHeightsOfTheDensity(DensityStyle density, double expectedHeaderHeight, double expectedItemHeight)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var setting = new SettingsCard { Header = "Show snap layouts" };
        var expander = new SettingsExpander
        {
            Width = ExpanderWidth,
            Header = "Window layout",
            IsExpanded = true,
            Items = { setting }
        };

        theme.DensityStyle = density;

        // Act
        using var window = ControlWindow.Show(expander, width: 600, height: 400);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(FindPart<ToggleButton>(FindPart<Expander>(expander, "PART_Expander"), "ExpanderHeader").Bounds.Height).IsEqualTo(expectedHeaderHeight);
            await Assert.That(setting.Bounds.Height).IsEqualTo(expectedItemHeight);
        }

        theme.DensityStyle = DensityStyle.Normal;
    }

    [Test]
    public async Task ItemTemplate_TemplateBuildsASettingsCard_GivesTheCardTheNestedLook()
    {
        // Arrange
        var expander = new SettingsExpander
        {
            Width = ExpanderWidth,
            Header = "Messages",
            IsExpanded = true,
            ItemsSource = new[] { "Notifications", "Sounds" },
            ItemTemplate = new FuncDataTemplate<string>((header, _) => new SettingsCard { Header = header })
        };

        // Act
        using var window = ControlWindow.Show(expander, width: 600, height: 400);

        // Assert
        var cards = expander.GetLogicalDescendants().OfType<SettingsCard>().Where(card => card.Name != "PART_HeaderCard").ToList();
        using (Assert.Multiple())
        {
            await Assert.That(cards.Select(card => card.Header?.ToString() ?? string.Empty)).IsEquivalentTo(new[] { "Notifications", "Sounds" });
            await Assert.That(cards.Select(card => card.Bounds.Height)).IsEquivalentTo(new[] { 52d, 52d });
            await Assert.That(cards.Select(card => card.Padding)).IsEquivalentTo(new[] { new Thickness(left: 58, top: 8, right: 44, bottom: 8), new Thickness(left: 58, top: 8, right: 44, bottom: 8) });
        }
    }

    [Test]
    public async Task AutomationPeer_Expand_ExpandsTheGroupNamedAfterTheHeader()
    {
        // Arrange
        var expander = new SettingsExpander
        {
            Width = ExpanderWidth,
            Header = "Window layout"
        };

        using var window = ControlWindow.Show(expander, width: 600, height: 400);
        var peer = ControlAutomationPeer.CreatePeerForElement(expander);

        // Act
        peer.GetProvider<IExpandCollapseProvider>()!.Expand();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(expander.IsExpanded).IsTrue();
            await Assert.That(peer.GetAutomationControlType()).IsEqualTo(AutomationControlType.Group);
            await Assert.That(peer.GetName()).IsEqualTo("Window layout");
        }
    }

    [Test]
    public async Task Content_ToggleSwitch_LinesUpWithTheControlsOfTheNestedCards()
    {
        // Arrange
        var toggle = new ToggleSwitch { IsChecked = true };
        var setting = new SettingsCard { Header = "Include hidden files", Content = new CheckBox() };
        var expander = new SettingsExpander
        {
            Width = ExpanderWidth,
            Header = "Backups",
            Content = toggle,
            IsExpanded = true,
            Items = { setting }
        };

        // Act
        using var window = ControlWindow.Show(expander, width: 600, height: 400);

        // Assert
        var switchBorder = FindPart<Border>(toggle, "OuterBorder");
        var switchRight = switchBorder.TranslatePoint(point: default, expander)!.Value.X + switchBorder.Bounds.Width;
        var nestedContentRight = setting.TranslatePoint(point: default, expander)!.Value.X + setting.Bounds.Width - setting.Padding.Right;
        await Assert.That(switchRight).IsEqualTo(nestedContentRight);
    }

    private static T FindPart<T>(TemplatedControl control, string name) where T : Control
    {
        return control.GetTemplateDescendants().OfType<T>().First(part => part.Name == name);
    }
}
