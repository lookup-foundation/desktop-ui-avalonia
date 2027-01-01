using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Styling;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
public sealed class SettingsCardTests
{
    private const double CardWidth = 520;
    private const double WrappedCardWidth = 400;

    [Test]
    [Arguments(true, 1, true)]
    [Arguments(false, 0, false)]
    public async Task Click_IsClickEnabled_RunsTheCommandAndShowsTheChevronOnlyWhenClickable(bool isClickEnabled, int expectedClicks, bool expectedChevron)
    {
        // Arrange
        var commandRuns = 0;
        var clickEvents = 0;
        var card = new SettingsCard
        {
            Width = CardWidth,
            Header = "Default apps",
            IsClickEnabled = isClickEnabled,
            Command = new RelayCommand(() => commandRuns++)
        };

        card.Click += (_, _) => clickEvents++;
        using var window = ControlWindow.Show(card, width: 600);

        // Act
        window.Click(card);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(commandRuns).IsEqualTo(expectedClicks);
            await Assert.That(clickEvents).IsEqualTo(expectedClicks);
            await Assert.That(FindPart<Viewbox>(card, "PART_ActionIconPresenterHolder").IsEffectivelyVisible).IsEqualTo(expectedChevron);
            await Assert.That(FindPart<SymbolIcon>(card, "PART_DefaultActionIcon").Symbol).IsEqualTo(Symbol.ChevronRight);
            await Assert.That(card.Focusable).IsEqualTo(isClickEnabled);
        }
    }

    [Test]
    public async Task Click_ClickableCardWithoutActionIcon_HidesTheChevron()
    {
        // Arrange
        var card = new SettingsCard
        {
            Width = CardWidth,
            Header = "Storage",
            IsClickEnabled = true,
            IsActionIconVisible = false
        };

        // Act
        using var window = ControlWindow.Show(card, width: 600);

        // Assert
        await Assert.That(FindPart<Viewbox>(card, "PART_ActionIconPresenterHolder").IsEffectivelyVisible).IsFalse();
    }

    [Test]
    public async Task KeyDown_EnterOnAClickableCard_RunsTheCommand()
    {
        // Arrange
        var commandRuns = 0;
        var card = new SettingsCard
        {
            Width = CardWidth,
            Header = "Default apps",
            IsClickEnabled = true,
            Command = new RelayCommand(() => commandRuns++)
        };

        using var window = ControlWindow.Show(card, width: 600);
        card.Focus(NavigationMethod.Tab);

        // Act
        window.Press(Key.Enter);

        // Assert
        await Assert.That(commandRuns).IsEqualTo(1);
    }

    [Test]
    [Arguments(true, AutomationControlType.Button, "Default apps")]
    [Arguments(false, AutomationControlType.Group, null)]
    public async Task AutomationPeer_IsClickEnabled_ExposesTheInvokePatternOnlyWhenClickable(bool isClickEnabled, AutomationControlType expectedType, string? expectedName)
    {
        // Arrange
        var commandRuns = 0;
        var card = new SettingsCard
        {
            Width = CardWidth,
            Header = "Default apps",
            IsClickEnabled = isClickEnabled,
            Command = new RelayCommand(() => commandRuns++)
        };

        using var window = ControlWindow.Show(card, width: 600);

        // Act
        var peer = ControlAutomationPeer.CreatePeerForElement(card);
        var invokeProvider = peer.GetProvider<IInvokeProvider>();
        invokeProvider?.Invoke();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(peer.GetAutomationControlType()).IsEqualTo(expectedType);
            await Assert.That(invokeProvider is not null).IsEqualTo(isClickEnabled);
            await Assert.That(commandRuns).IsEqualTo(isClickEnabled ? 1 : 0);
            await Assert.That(peer.GetClassName()).IsEqualTo(nameof(SettingsCard));

            if (expectedName is not null)
            {
                await Assert.That(peer.GetName()).IsEqualTo(expectedName);
            }
        }
    }

    [Test]
    [Arguments(476d, false, true)]
    [Arguments(475d, true, true)]
    [Arguments(286d, true, true)]
    [Arguments(285d, true, false)]
    public async Task Width_AroundTheThresholds_WrapsTheContentAndHidesTheIcon(double width, bool expectedWrapped, bool expectedIcon)
    {
        // Arrange
        var content = new Button
        {
            Content = "Change"
        };

        var card = CreateCardWithIcon(content);
        card.Width = width;

        // Act
        using var window = ControlWindow.Show(card, width: 600);
        Dispatcher.UIThread.RunJobs();

        // Assert
        var contentPresenter = FindPart<ContentPresenter>(card, "PART_ContentPresenter");
        using (Assert.Multiple())
        {
            await Assert.That(Grid.GetRow(contentPresenter)).IsEqualTo(expectedWrapped ? 1 : 0);
            await Assert.That(FindPart<Viewbox>(card, "PART_HeaderIconPresenterHolder").IsVisible).IsEqualTo(expectedIcon);
            await Assert.That(FindPart<Grid>(card, "PART_RootGrid").RowSpacing).IsEqualTo(expectedWrapped ? 8d : 0d);
        }
    }

    [Test]
    [Arguments(286d, 286d, false, true)]
    [Arguments(476d, 420d, true, false)]
    [Arguments(286d, 420d, true, false)]
    public async Task Thresholds_ChangeOnAVisibleCard_MovesTheContentAndTheIconAtOnce(double wrapThreshold, double wrapNoIconThreshold, bool expectedWrapped, bool expectedIcon)
    {
        // Arrange
        var card = CreateCardWithIcon(new Button { Content = "Change" });
        card.Width = WrappedCardWidth;
        using var window = ControlWindow.Show(card, width: 600);

        // Act
        card.WrapThreshold = wrapThreshold;
        card.WrapNoIconThreshold = wrapNoIconThreshold;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(Grid.GetRow(FindPart<ContentPresenter>(card, "PART_ContentPresenter"))).IsEqualTo(expectedWrapped ? 1 : 0);
            await Assert.That(FindPart<Viewbox>(card, "PART_HeaderIconPresenterHolder").IsVisible).IsEqualTo(expectedIcon);
        }
    }

    [Test]
    public async Task WrapThreshold_StyleClassWithASmallerValue_ShowsTheContentBesideTheHeader()
    {
        // Arrange
        var card = CreateCardWithIcon(new Button { Content = "Change" });
        card.Width = WrappedCardWidth;
        card.Styles.Add(new Style(selector => selector.OfType<SettingsCard>().Class("inline"))
        {
            Setters = { new Setter(SettingsCard.WrapThresholdProperty, 286d) }
        });

        using var window = ControlWindow.Show(card, width: 600);

        // Act
        card.Classes.Add("inline");

        // Assert
        await Assert.That(Grid.GetRow(FindPart<ContentPresenter>(card, "PART_ContentPresenter"))).IsEqualTo(0);
    }

    [Test]
    [Arguments(SettingsCardContentAlignment.Vertical, true, true)]
    [Arguments(SettingsCardContentAlignment.Left, false, false)]
    public async Task ContentAlignment_NarrowCard_WinsOverTheWidthThresholds(SettingsCardContentAlignment alignment, bool expectedHeader, bool expectedIcon)
    {
        // Arrange
        var card = CreateCardWithIcon(new CheckBox());
        card.Width = 200;
        card.ContentAlignment = alignment;

        // Act
        using var window = ControlWindow.Show(card, width: 600);
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(Grid.GetRow(FindPart<ContentPresenter>(card, "PART_ContentPresenter"))).IsEqualTo(1);
            await Assert.That(FindPart<ContentPresenter>(card, "PART_HeaderPresenter").IsVisible).IsEqualTo(expectedHeader);
            await Assert.That(FindPart<Viewbox>(card, "PART_HeaderIconPresenterHolder").IsVisible).IsEqualTo(expectedIcon);
        }
    }

    [Test]
    public async Task Measure_CardWithHeader_TakesTheToolkitSizes()
    {
        // Arrange
        var card = CreateCardWithIcon(null);
        card.Description = null;
        card.Width = CardWidth;

        // Act
        using var window = ControlWindow.Show(card, width: 600);

        // Assert
        var iconHolder = FindPart<Viewbox>(card, "PART_HeaderIconPresenterHolder");
        using (Assert.Multiple())
        {
            await Assert.That(card.Bounds.Height).IsEqualTo(68d);
            await Assert.That(card.MinWidth).IsEqualTo(148d);
            await Assert.That(card.Padding).IsEqualTo(new Thickness(16));
            await Assert.That(iconHolder.Bounds.Width).IsLessThanOrEqualTo(20d);
            await Assert.That(iconHolder.Margin).IsEqualTo(new Thickness(left: 2, top: 0, right: 20, bottom: 0));
            await Assert.That(FindPart<Viewbox>(card, "PART_ActionIconPresenterHolder").MaxWidth).IsEqualTo(13d);
        }
    }

    [Test]
    [Arguments(DensityStyle.Normal, 68d)]
    [Arguments(DensityStyle.Compact, 52d)]
    public async Task Height_EachDensity_TakesTheMinimumHeightOfTheDensity(DensityStyle density, double expectedHeight)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var card = new SettingsCard { Header = "Default apps", Width = CardWidth };
        theme.DensityStyle = density;

        // Act
        using var window = ControlWindow.Show(card, width: 600);

        // Assert
        await Assert.That(card.Bounds.Height).IsEqualTo(expectedHeight);
        theme.DensityStyle = DensityStyle.Normal;
    }

    [Test]
    [Arguments(DensityStyle.Normal, 68d)]
    [Arguments(DensityStyle.Compact, 52d)]
    public async Task Height_ToggleSwitchContentInEachDensity_TakesTheMinimumHeightOfTheDensity(DensityStyle density, double expectedHeight)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var card = new SettingsCard { Header = "Backups", Content = new ToggleSwitch(), Width = CardWidth };
        theme.DensityStyle = density;

        // Act
        using var window = ControlWindow.Show(card, width: 600);

        // Assert
        await Assert.That(card.Bounds.Height).IsEqualTo(expectedHeight)
            .Because("the toggle switch of a card is as tall as the switch, without the space that a standalone toggle switch has above and below it");

        theme.DensityStyle = DensityStyle.Normal;
    }

    [Test]
    public async Task Content_HeaderText_NamesTheContentForAssistiveTechnology()
    {
        // Arrange
        var comboBox = new ComboBox();

        // Act
        _ = new SettingsCard
        {
            Header = "App theme",
            Content = comboBox
        };

        // Assert
        await Assert.That(AutomationProperties.GetName(comboBox)).IsEqualTo("App theme");
    }

    [Test]
    public async Task Content_ToggleSwitch_SitsAtTheRightEdgeWithItsTextToTheLeft()
    {
        // Arrange
        var toggle = new ToggleSwitch { IsChecked = true };
        var card = new SettingsCard { Width = CardWidth, Header = "Backups", Content = toggle };

        // Act
        using var window = ControlWindow.Show(card, width: 600);

        // Assert
        var contentRight = CardWidth - card.Padding.Right - card.BorderThickness.Right;
        var switchBounds = BoundsInCard(card, FindPart<Border>(toggle, "OuterBorder"));
        var textBounds = BoundsInCard(card, FindPart<ContentPresenter>(toggle, "PART_OnContentPresenter"));
        using (Assert.Multiple())
        {
            await Assert.That(switchBounds.Right).IsEqualTo(contentRight);
            await Assert.That(textBounds.Right).IsLessThanOrEqualTo(switchBounds.Left);
        }
    }

    [Test]
    [Arguments(null)]
    [Arguments("")]
    public async Task Content_ToggleSwitchWithoutATextInANarrowCard_AlignsTheSwitchWithTheHeader(string? text)
    {
        // Arrange
        var toggle = new ToggleSwitch { OnContent = text, OffContent = text };
        var card = new SettingsCard { Width = WrappedCardWidth, Header = "Backups", Content = toggle };

        // Act
        using var window = ControlWindow.Show(card, width: 600);

        // Assert
        var header = BoundsInCard(card, FindPart<ContentPresenter>(card, "PART_HeaderPresenter"));
        var switchBounds = BoundsInCard(card, FindPart<Border>(toggle, "OuterBorder"));
        using (Assert.Multiple())
        {
            await Assert.That(switchBounds.Top).IsGreaterThanOrEqualTo(header.Bottom);
            await Assert.That(switchBounds.Left).IsEqualTo(header.Left);
        }
    }

    [Test]
    [Arguments("On", "On")]
    [Arguments("On", null)]
    [Arguments(null, "Off")]
    [Arguments(100, null)]
    public async Task Content_ToggleSwitchWithAContentInANarrowCard_AlignsTheContentWithTheHeader(object? onContent, object? offContent)
    {
        // Arrange
        var toggle = new ToggleSwitch { OnContent = onContent, OffContent = offContent, IsChecked = onContent is not null };
        var card = new SettingsCard { Width = WrappedCardWidth, Header = "Backups", Content = toggle };

        // Act
        using var window = ControlWindow.Show(card, width: 600);

        // Assert
        var header = BoundsInCard(card, FindPart<ContentPresenter>(card, "PART_HeaderPresenter"));
        var switchBounds = BoundsInCard(card, FindPart<Border>(toggle, "OuterBorder"));
        var contentPresenter = FindPart<ContentPresenter>(toggle, onContent is null ? "PART_OffContentPresenter" : "PART_OnContentPresenter");
        var contentBounds = BoundsInCard(card, contentPresenter.Child!);
        using (Assert.Multiple())
        {
            await Assert.That(contentPresenter.IsEffectivelyVisible).IsTrue();
            await Assert.That(contentBounds.Left).IsEqualTo(header.Left);
            await Assert.That(switchBounds.Left - contentBounds.Right).IsEqualTo(12d);
        }
    }

    private static SettingsCard CreateCardWithIcon(object? content)
    {
        return new SettingsCard
        {
            Header = "Header",
            Description = "Description",
            HeaderIcon = new SymbolIcon
            {
                Symbol = Symbol.Settings
            },
            Content = content
        };
    }

    private static Rect BoundsInCard(SettingsCard card, Control part)
    {
        return new Rect(part.TranslatePoint(point: default, card)!.Value, part.Bounds.Size);
    }

    private static T FindPart<T>(TemplatedControl control, string name) where T : Control
    {
        return control.GetTemplateDescendants().OfType<T>().First(part => part.Name == name);
    }
}
