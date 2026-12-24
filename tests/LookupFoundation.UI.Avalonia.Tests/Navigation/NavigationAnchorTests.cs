using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Navigation;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Core.Executors;
using TextBlock = Avalonia.Controls.TextBlock;

namespace LookupFoundation.UI.Avalonia.Tests.Navigation;

[TestExecutor<HeadlessTestExecutor>]
public sealed class NavigationAnchorTests
{
    [Test]
    public async Task Command_AnchorClicked_RunsTheCommandWithTheParameter()
    {
        // Arrange
        var parameters = new List<object?>();
        var anchor = new NavigationAnchor
        {
            Label = "Recent files",
            Command = new RelayCommand<object?>(parameters.Add),
            CommandParameter = "Recent"
        };

        using var window = ControlWindow.Show(anchor);

        // Act
        window.Click(anchor);

        // Assert
        await Assert.That(parameters).IsEquivalentTo((object?[])["Recent"]);
    }

    [Test]
    public async Task Command_CannotExecute_DrawsTheDisabledText()
    {
        // Arrange
        var anchor = CreateAnchor();
        anchor.Command = new RelayCommand(() => { }, () => false);

        // Act
        using var window = ControlWindow.Show(anchor);

        // Assert
        var label = FindLabel(anchor);
        var disabledText = (ISolidColorBrush)window.Window.FindResource("TextFillColorDisabledBrush")!;
        await Assert.That(((ISolidColorBrush)label.Foreground!).Color).IsEqualTo(disabledText.Color);
    }

    [Test]
    public async Task IsEnabled_Enabled_DrawsThePrimaryText()
    {
        // Arrange
        var anchor = new NavigationAnchor { Label = "Recent files" };

        // Act
        using var window = ControlWindow.Show(anchor);

        // Assert
        var label = FindLabel(anchor);
        var primaryText = (ISolidColorBrush)window.Window.FindResource("TextFillColorPrimaryBrush")!;
        await Assert.That(((ISolidColorBrush)label.Foreground!).Color).IsEqualTo(primaryText.Color);
    }

    [Test]
    public async Task Label_Shown_StartsInsideTheBorderAndThePaddingOfAButton()
    {
        // Arrange
        var anchor = CreateAnchor();

        // Act
        using var window = ControlWindow.Show(anchor);

        // Assert
        var label = FindLabel(anchor);
        await Assert.That(label.TranslatePoint(new Point(0, 0), anchor)).IsEqualTo(new Point(12, 7)).Because("a preview under an anchor lines up with its label");
    }

    [Test]
    public async Task Chevron_Shown_DrawsTwelvePixelsFourPixelsAfterTheLabel()
    {
        // Arrange
        var anchor = CreateAnchor();

        // Act
        using var window = ControlWindow.Show(anchor);

        // Assert
        var label = FindLabel(anchor);
        var chevron = FindChevron(anchor);
        var labelEnd = label.TranslatePoint(new Point(label.Bounds.Width, 0), anchor)!.Value.X;
        var chevronStart = chevron.TranslatePoint(new Point(0, 0), anchor)!.Value.X;
        using (Assert.Multiple())
        {
            await Assert.That(chevron.Bounds.Size).IsEqualTo(new Size(12, 12));
            await Assert.That(chevronStart - labelEnd).IsEqualTo(4).Because("the chevron has a margin of 4 pixels");
        }
    }

    [Test]
    [Arguments(DensityStyle.Normal)]
    [Arguments(DensityStyle.Compact)]
    public async Task Label_LongerThanTheAnchor_EndsInAnEllipsisBeforeTheChevron(DensityStyle density)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var anchor = CreateAnchor();
        anchor.Label = "Recently opened documents of the team";
        anchor.MaxWidth = 120;

        theme.DensityStyle = density;

        // Act
        using var window = ControlWindow.Show(anchor);

        // Assert
        var label = FindLabel(anchor);
        var chevron = FindChevron(anchor);
        var labelEnd = label.TranslatePoint(new Point(label.Bounds.Width, 0), anchor)!.Value.X;
        var chevronStart = chevron.TranslatePoint(new Point(0, 0), anchor)!.Value.X;
        using (Assert.Multiple())
        {
            await Assert.That(label.TextLayout.TextLines.Count).IsEqualTo(1);
            await Assert.That(label.TextLayout.TextLines[0].HasCollapsed).IsTrue().Because("the label ends in an ellipsis");
            await Assert.That(chevronStart - labelEnd).IsEqualTo(4);
            await Assert.That(chevronStart + chevron.Bounds.Width).IsLessThanOrEqualTo(anchor.Bounds.Width);
        }

        theme.DensityStyle = DensityStyle.Normal;
    }

    [Test]
    public async Task Label_ShorterThanTheAnchor_ShowsTheWholeLabelBeforeTheChevron()
    {
        // Arrange
        var anchor = CreateAnchor();
        anchor.Width = 300;

        // Act
        using var window = ControlWindow.Show(anchor);

        // Assert
        var label = FindLabel(anchor);
        var chevron = FindChevron(anchor);
        var labelEnd = label.TranslatePoint(new Point(label.Bounds.Width, 0), anchor)!.Value.X;
        var chevronStart = chevron.TranslatePoint(new Point(0, 0), anchor)!.Value.X;
        using (Assert.Multiple())
        {
            await Assert.That(label.TextLayout.TextLines[0].HasCollapsed).IsFalse();
            await Assert.That(chevronStart - labelEnd).IsEqualTo(4).Because("the label doesn't stretch to the width of the anchor");
        }
    }

    [Test]
    public async Task Label_Shown_IsTheAutomationNameOfTheAnchor()
    {
        // Arrange
        var anchor = CreateAnchor();

        // Act
        using var window = ControlWindow.Show(anchor);

        // Assert
        await Assert.That(FindAutomationPeer(anchor).GetName()).IsEqualTo("Recent files");
    }

    [Test]
    public async Task Label_Changed_ChangesTheAutomationName()
    {
        // Arrange
        var anchor = CreateAnchor();
        using var window = ControlWindow.Show(anchor);
        var peer = FindAutomationPeer(anchor);

        // Act
        anchor.Label = "Shared with me";
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(peer.GetName()).IsEqualTo("Shared with me");
    }

    private static NavigationAnchor CreateAnchor()
    {
        return new NavigationAnchor { Label = "Recent files" };
    }

    private static TextBlock FindLabel(NavigationAnchor anchor)
    {
        return anchor.GetTemplateDescendants().OfType<TextBlock>().Single(text => text.Name == "LabelTextBlock");
    }

    private static SymbolIcon FindChevron(NavigationAnchor anchor)
    {
        return anchor.GetTemplateDescendants().OfType<SymbolIcon>().Single(icon => icon.Name == "ChevronIcon");
    }

    /// <summary>
    ///     Finds the automation element that a screen reader reads for the specified anchor.
    /// </summary>
    /// <param name="anchor">The shown anchor.</param>
    /// <returns>The peer of the only automation element of the anchor.</returns>
    /// <remarks>
    ///     The anchor isn't an automation element itself: its peer lists the hyperlink button of its template as its only child.
    /// </remarks>
    private static AutomationPeer FindAutomationPeer(NavigationAnchor anchor)
    {
        return ControlAutomationPeer.CreatePeerForElement(anchor).GetChildren().Single();
    }
}
