using System.Windows.Input;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using TUnit.Core.Executors;
using Button = Avalonia.Controls.Button;
using TextBlock = Avalonia.Controls.TextBlock;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
public sealed class InfoBarTests
{
    private const double BarWidth = 480;

    [Test]
    [Arguments(InfoBarSeverity.Informational, Symbol.Info, "SystemFillColorAttentionBackgroundBrush", "SystemFillColorAttentionBrush")]
    [Arguments(InfoBarSeverity.Success, Symbol.CheckmarkCircle, "SystemFillColorSuccessBackgroundBrush", "SystemFillColorSuccessBrush")]
    [Arguments(InfoBarSeverity.Warning, Symbol.ErrorCircle, "SystemFillColorCautionBackgroundBrush", "SystemFillColorCautionBrush")]
    [Arguments(InfoBarSeverity.Error, Symbol.DismissCircle, "SystemFillColorCriticalBackgroundBrush", "SystemFillColorCriticalBrush")]
    public async Task Severity_OpenInfoBar_ShowsTheIconAndColorsOfTheSeverity(InfoBarSeverity severity, Symbol expectedSymbol, string backgroundKey, string iconKey)
    {
        // Arrange
        var infoBar = CreateOpenInfoBar();
        infoBar.Severity = severity;

        // Act
        using var window = ControlWindow.Show(infoBar);
        var standardIcon = FindPart<SymbolIcon>(infoBar, "StandardIcon");

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(standardIcon.IsEffectivelyVisible).IsTrue();
            await Assert.That(standardIcon.Symbol).IsEqualTo(expectedSymbol);
            await Assert.That(standardIcon.Variant).IsEqualTo(SymbolVariant.Filled);
            await Assert.That(ColorOf(standardIcon.Foreground)).IsEqualTo(FindColor(infoBar, iconKey));
            await Assert.That(ColorOf(FindPart<Border>(infoBar, "ContentRoot").Background)).IsEqualTo(FindColor(infoBar, backgroundKey));
        }
    }

    [Test]
    [Arguments("Light", InfoBarSeverity.Informational)]
    [Arguments("Light", InfoBarSeverity.Success)]
    [Arguments("Light", InfoBarSeverity.Warning)]
    [Arguments("Light", InfoBarSeverity.Error)]
    [Arguments("Dark", InfoBarSeverity.Informational)]
    [Arguments("Dark", InfoBarSeverity.Success)]
    [Arguments("Dark", InfoBarSeverity.Warning)]
    [Arguments("Dark", InfoBarSeverity.Error)]
    public async Task Severity_EachVariant_DrawsTheTitleAndTheMessageAboveTheTextContrast(string variantName, InfoBarSeverity severity)
    {
        // Arrange
        using var colors = ThemeColors.Open(variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light);
        var infoBar = CreateOpenInfoBar();
        infoBar.Severity = severity;

        // Act
        colors.Show(infoBar);

        // Assert
        var fill = ThemeColors.Paint((ISolidColorBrush)FindPart<Border>(infoBar, "ContentRoot").Background!, colors.Page);
        var title = ThemeColors.Paint((ISolidColorBrush)FindPart<TextBlock>(infoBar, "Title").Foreground!, fill);
        var message = ThemeColors.Paint((ISolidColorBrush)FindPart<TextBlock>(infoBar, "Message").Foreground!, fill);
        using (Assert.Multiple())
        {
            await Assert.That(ThemeColors.ContrastRatio(title, fill)).IsGreaterThanOrEqualTo(4.5);
            await Assert.That(ThemeColors.ContrastRatio(message, fill)).IsGreaterThanOrEqualTo(4.5);
        }
    }

    [Test]
    public async Task CloseButton_Click_ClosesTheInfoBar()
    {
        // Arrange
        var infoBar = CreateOpenInfoBar();
        infoBar.Severity = InfoBarSeverity.Error;
        var closeButtonClicks = 0;
        InfoBarCloseReason? closingReason = null;
        InfoBarCloseReason? closedReason = null;
        infoBar.CloseButtonClick += (_, _) => closeButtonClicks++;
        infoBar.Closing += (_, eventArgs) => closingReason = eventArgs.Reason;
        infoBar.Closed += (_, eventArgs) => closedReason = eventArgs.Reason;
        using var window = ControlWindow.Show(infoBar, width: 600);

        // Act
        window.Click(FindPart<Button>(infoBar, "PART_CloseButton"));

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(infoBar.IsOpen).IsFalse();
            await Assert.That(closeButtonClicks).IsEqualTo(1);
            await Assert.That(closingReason).IsEqualTo(InfoBarCloseReason.CloseButton);
            await Assert.That(closedReason).IsEqualTo(InfoBarCloseReason.CloseButton);
            await Assert.That(infoBar.IsVisible).IsFalse();
        }
    }

    [Test]
    public async Task CloseButton_Click_RunsTheCloseButtonCommand()
    {
        // Arrange
        var command = new RecordingCommand();
        var infoBar = CreateOpenInfoBar();
        infoBar.CloseButtonCommand = command;
        infoBar.CloseButtonCommandParameter = "parameter";
        using var window = ControlWindow.Show(infoBar, width: 600);

        // Act
        window.Click(FindPart<Button>(infoBar, "PART_CloseButton"));

        // Assert
        await Assert.That(command.Parameters).IsEquivalentTo(new object?[] { "parameter" });
    }

    [Test]
    public async Task IsOpen_SetToFalse_ReportsAProgrammaticClose()
    {
        // Arrange
        var infoBar = CreateOpenInfoBar();
        InfoBarCloseReason? closedReason = null;
        infoBar.Closed += (_, eventArgs) => closedReason = eventArgs.Reason;
        using var window = ControlWindow.Show(infoBar, width: 600);

        // Act
        infoBar.IsOpen = false;

        // Assert
        await Assert.That(closedReason).IsEqualTo(InfoBarCloseReason.Programmatic);
    }

    [Test]
    public async Task Closing_Canceled_KeepsTheInfoBarOpen()
    {
        // Arrange
        var infoBar = CreateOpenInfoBar();
        var closedEvents = 0;
        infoBar.Closing += (_, eventArgs) => eventArgs.Cancel = true;
        infoBar.Closed += (_, _) => closedEvents++;
        using var window = ControlWindow.Show(infoBar, width: 600);

        // Act
        window.Click(FindPart<Button>(infoBar, "PART_CloseButton"));

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(infoBar.IsOpen).IsTrue();
            await Assert.That(closedEvents).IsEqualTo(0);
            await Assert.That(FindPart<Border>(infoBar, "ContentRoot").IsVisible).IsTrue();
        }
    }

    [Test]
    public async Task IsOpen_SetToTrue_RaisesOpenedOnceTheBarShows()
    {
        // Arrange
        var infoBar = new InfoBar
        {
            Width = BarWidth,
            Title = "Title"
        };

        using var window = ControlWindow.Show(infoBar, width: 600);
        var isVisibleOnOpened = new List<bool>();
        infoBar.Opened += (_, _) => isVisibleOnOpened.Add(infoBar.IsVisible);

        // Act
        infoBar.IsOpen = true;

        // Assert
        await Assert.That(isVisibleOnOpened).IsEquivalentTo([true]);
    }

    [Test]
    public async Task Closing_Canceled_RaisesNoOpenedEvent()
    {
        // Arrange
        var infoBar = CreateOpenInfoBar();
        var openedEvents = 0;
        infoBar.Closing += (_, eventArgs) => eventArgs.Cancel = true;
        infoBar.Opened += (_, _) => openedEvents++;
        using var window = ControlWindow.Show(infoBar, width: 600);

        // Act
        infoBar.IsOpen = false;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(infoBar.IsOpen).IsTrue();
            await Assert.That(openedEvents).IsEqualTo(0).Because("the info bar didn't close");
        }
    }

    [Test]
    public async Task IsOpen_Default_TakesNoSpace()
    {
        // Arrange
        var infoBar = new InfoBar
        {
            Width = BarWidth,
            Title = "Title"
        };

        // Act
        using var window = ControlWindow.Show(infoBar, width: 600);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(infoBar.IsOpen).IsFalse();
            await Assert.That(infoBar.Bounds.Height).IsEqualTo(0d);
        }
    }

    [Test]
    public async Task IsOpen_FalseWithAnOwnValueOfIsVisible_ShowsNoContent()
    {
        // Arrange
        var infoBar = CreateOpenInfoBar();
        infoBar.IsVisible = true;
        using var window = ControlWindow.Show(infoBar, width: 600);

        // Act
        infoBar.IsOpen = false;
        window.Window.UpdateLayout();

        // Assert
        await Assert.That(infoBar.Bounds.Height).IsEqualTo(0d);
    }

    [Test]
    public async Task IsOpen_BarWithAMarginInAPanel_TakesSpaceOnlyWhileItIsOpen()
    {
        // Arrange
        var infoBar = new InfoBar { Title = "Title", Margin = new Thickness(0, 12) };
        var panel = new StackPanel
        {
            Spacing = 8,
            VerticalAlignment = VerticalAlignment.Top,
            Children = { new Border { Height = 20 }, infoBar, new Border { Height = 20 } }
        };
        using var window = ControlWindow.Show(panel, width: 600);
        var heightBefore = panel.Bounds.Height;

        // Act
        infoBar.IsOpen = true;
        window.Window.UpdateLayout();
        var heightWhileOpen = panel.Bounds.Height;
        infoBar.IsOpen = false;
        window.Window.UpdateLayout();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(heightBefore).IsEqualTo(48d).Because("the panel has one gap of 8 pixels between the two borders");
            await Assert.That(heightWhileOpen).IsGreaterThan(heightBefore + 48).Because("an open bar is at least 48 pixels high");
            await Assert.That(panel.Bounds.Height).IsEqualTo(heightBefore);
        }
    }

    [Test]
    public async Task IsOpen_ShortMessage_Is48HighInsideTheBorder()
    {
        // Arrange
        var infoBar = CreateOpenInfoBar();

        // Act
        using var window = ControlWindow.Show(infoBar, width: 600);

        // Assert
        await Assert.That(infoBar.Bounds.Height).IsEqualTo(50d).Because("the content is at least 48 pixels high inside a 1-pixel border");
    }

    [Test]
    public async Task IsClosable_False_HidesTheCloseButton()
    {
        // Arrange
        var infoBar = CreateOpenInfoBar();
        infoBar.IsClosable = false;

        // Act
        using var window = ControlWindow.Show(infoBar, width: 600);

        // Assert
        await Assert.That(FindPart<Button>(infoBar, "PART_CloseButton").IsVisible).IsFalse();
    }

    [Test]
    public async Task Icon_Set_ReplacesTheSeverityIcon()
    {
        // Arrange
        var icon = new SymbolIcon
        {
            Symbol = Symbol.Settings
        };

        var infoBar = CreateOpenInfoBar();
        infoBar.Icon = icon;

        // Act
        using var window = ControlWindow.Show(infoBar, width: 600);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(icon.IsEffectivelyVisible).IsTrue();
            await Assert.That(icon.FontSize).IsEqualTo(16d);
            await Assert.That(FindPart<SymbolIcon>(infoBar, "StandardIcon").IsEffectivelyVisible).IsFalse();
        }
    }

    [Test]
    public async Task IsIconVisible_False_HidesEveryIcon()
    {
        // Arrange
        var infoBar = CreateOpenInfoBar();
        infoBar.IsIconVisible = false;

        // Act
        using var window = ControlWindow.Show(infoBar, width: 600);

        // Assert
        await Assert.That(FindPart<SymbolIcon>(infoBar, "StandardIcon").IsEffectivelyVisible).IsFalse();
    }

    [Test]
    public async Task Message_TooLongForOneRow_StacksUnderTheTitle()
    {
        // Arrange
        var infoBar = CreateOpenInfoBar();
        infoBar.Message = "A message that is long enough to need more width than the row of the info bar offers.";

        // Act
        using var window = ControlWindow.Show(infoBar, width: 600);
        var titleBounds = FindPart<TextBlock>(infoBar, "Title").Bounds;
        var messageBounds = FindPart<TextBlock>(infoBar, "Message").Bounds;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(messageBounds.Left).IsEqualTo(titleBounds.Left);
            await Assert.That(messageBounds.Top).IsGreaterThan(titleBounds.Bottom);
        }
    }

    [Test]
    public async Task ActionButton_HyperlinkButtonUnderALongMessage_LinesUpWithTheMessageAndTheTextOfAButton()
    {
        // Arrange
        const string longMessage = "A message that is long enough to need more width than the row of the info bar offers.";
        var buttonBar = CreateOpenInfoBar();
        buttonBar.Message = longMessage;
        buttonBar.ActionButton = new Button { Content = "Reload" };
        var linkBar = CreateOpenInfoBar();
        linkBar.Message = longMessage;
        linkBar.ActionButton = new HyperlinkButton { Content = "Reload" };

        // Act
        using var window = ControlWindow.Show(new StackPanel { Children = { buttonBar, linkBar } }, width: 600, height: 400);
        var buttonText = TextOrigin(buttonBar, buttonBar.ActionButton);
        var linkText = TextOrigin(linkBar, linkBar.ActionButton);
        var message = FindPart<TextBlock>(linkBar, "Message").TranslatePoint(new Point(0, 0), linkBar)!.Value;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(linkText.X).IsEqualTo(message.X);
            await Assert.That(linkText.Y).IsEqualTo(buttonText.Y);
        }
    }

    [Test]
    public async Task Content_WithoutTitleMessageOrAction_MovesToTheFirstRow()
    {
        // Arrange
        var content = new Border
        {
            Height = 20
        };

        var infoBar = new InfoBar
        {
            IsOpen = true,
            Width = BarWidth,
            Content = content
        };

        // Act
        using var window = ControlWindow.Show(infoBar, width: 600);

        // Assert
        await Assert.That(Grid.GetRow(FindPart<ContentPresenter>(infoBar, "PART_ContentPresenter"))).IsEqualTo(0);
    }

    [Test]
    public async Task AutomationPeer_OpenErrorInfoBar_AnnouncesTheSeverityTitleAndMessage()
    {
        // Arrange
        var infoBar = CreateOpenInfoBar();
        infoBar.Severity = InfoBarSeverity.Error;
        using var window = ControlWindow.Show(infoBar, width: 600);

        // Act
        var peer = ControlAutomationPeer.CreatePeerForElement(infoBar);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(peer.GetAutomationControlType()).IsEqualTo(AutomationControlType.StatusBar);
            await Assert.That(peer.GetName()).IsEqualTo("Error icon Title Essential message.");
            await Assert.That(peer.GetLiveSetting()).IsEqualTo(AutomationLiveSetting.Assertive);
        }
    }

    [Test]
    public async Task AutomationPeer_ClosedInfoBar_AnnouncesThatTheInfoBarClosed()
    {
        // Arrange
        var infoBar = CreateOpenInfoBar();
        using var window = ControlWindow.Show(infoBar, width: 600);
        var peer = ControlAutomationPeer.CreatePeerForElement(infoBar);

        // Act
        infoBar.IsOpen = false;

        // Assert
        await Assert.That(peer.GetName()).IsEqualTo("Info bar closed");
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Content_StretchedProgressBar_EndsAtTheRightEdgeOfTheMessageArea(bool isClosable)
    {
        // Arrange
        var progressBar = new ProgressBar { Value = 38 };
        var infoBar = CreateOpenInfoBar();
        infoBar.IsClosable = isClosable;
        infoBar.Content = progressBar;

        // Act
        using var window = ControlWindow.Show(infoBar, width: 600);

        // Assert
        var messageArea = infoBar.GetTemplateDescendants().OfType<InfoBarPanel>().Single();
        var messageAreaRight = messageArea.TranslatePoint(new Point(messageArea.Bounds.Width, y: 0), infoBar)!.Value.X;
        var progressBarRight = progressBar.TranslatePoint(new Point(progressBar.Bounds.Width, y: 0), infoBar)!.Value.X;
        using (Assert.Multiple())
        {
            await Assert.That(progressBarRight).IsEqualTo(messageAreaRight);
            await Assert.That(progressBarRight).IsLessThan(BarWidth - infoBar.BorderThickness.Right);
        }
    }

    private static InfoBar CreateOpenInfoBar()
    {
        return new InfoBar
        {
            IsOpen = true,
            Width = BarWidth,
            Title = "Title",
            Message = "Essential message."
        };
    }

    private static T FindPart<T>(InfoBar infoBar, string name) where T : Control
    {
        return infoBar.GetTemplateDescendants().OfType<T>().Single(part => part.Name == name);
    }

    private static Point TextOrigin(InfoBar infoBar, Button actionButton)
    {
        return actionButton.GetVisualDescendants().OfType<TextBlock>().Single().TranslatePoint(new Point(0, 0), infoBar)!.Value;
    }

    private static Color? ColorOf(IBrush? brush)
    {
        return (brush as ISolidColorBrush)?.Color;
    }

    private static Color? FindColor(InfoBar infoBar, string resourceKey)
    {
        infoBar.TryFindResource(resourceKey, infoBar.ActualThemeVariant, out var brush);

        return ColorOf(brush as IBrush);
    }

    private sealed class RecordingCommand : ICommand
    {
        public List<object?> Parameters { get; } = [];

        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            Parameters.Add(parameter);
        }
    }
}
