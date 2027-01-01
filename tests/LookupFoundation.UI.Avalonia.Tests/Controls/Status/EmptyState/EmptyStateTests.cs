using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class EmptyStateTests
{
    private const double PageWidth = 400;
    private const double PageHeight = 300;

    [Test]
    public async Task Template_HeaderOnly_CentersTheHeaderInThePage()
    {
        // Arrange
        var emptyState = CreatePage();
        emptyState.Header = "No open document";

        // Act
        using var window = ControlWindow.Show(emptyState);

        // Assert
        var header = FindPart<TextBlock>(emptyState, "HeaderText");
        var headerCenter = header.GetBoundsIn(emptyState).Center;
        using (Assert.Multiple())
        {
            await Assert.That(headerCenter).IsEqualTo(new Point(PageWidth / 2, PageHeight / 2));
            await Assert.That(header.TextAlignment).IsEqualTo(TextAlignment.Center);
        }
    }

    [Test]
    [Arguments(null)]
    [Arguments("")]
    public async Task Template_HeaderOnly_TakesNoSpaceForTheOtherParts(string? description)
    {
        // Arrange
        var emptyState = new EmptyState
        {
            Header = "No open document",
            Description = description
        };

        // Act
        using var window = ControlWindow.Show(emptyState);

        // Assert
        await Assert.That(emptyState.Bounds.Height).IsEqualTo(FindPart<TextBlock>(emptyState, "HeaderText").Bounds.Height);
    }

    [Test]
    public async Task Template_EveryPart_StacksThePartsInTheCenterOfThePage()
    {
        // Arrange
        var action = new Button { Content = "Open document" };
        var emptyState = CreateDocumentState(action);

        // Act
        using var window = ControlWindow.Show(emptyState);

        // Assert
        var parts = new Control[]
        {
            emptyState.Icon!,
            FindPart<TextBlock>(emptyState, "HeaderText"),
            FindPart<TextBlock>(emptyState, "DescriptionText"),
            action
        };

        var bounds = parts.Select(part => part.GetBoundsIn(emptyState)).ToList();
        using (Assert.Multiple())
        {
            await Assert.That(bounds.Select(part => part.Center.X)).All().Satisfy(center => center.IsEqualTo(PageWidth / 2).Within(1d));
            await Assert.That(bounds.Zip(bounds.Skip(1)).Select(pair => pair.Second.Top - pair.First.Bottom)).All().Satisfy(gap => gap.IsGreaterThan(0d));
            await Assert.That(bounds[0].Top).IsEqualTo(PageHeight - bounds[^1].Bottom).Within(1d);
        }
    }

    [Test]
    public async Task Icon_WithoutASetSize_Is32PixelsHighAndWide()
    {
        // Arrange
        var emptyState = CreateDocumentState();

        // Act
        using var window = ControlWindow.Show(emptyState);

        // Assert
        await Assert.That(emptyState.Icon!.Bounds.Size).IsEqualTo(new Size(width: 32, height: 32));
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task Template_EachVariant_DrawsTheTypeRampInTheTextColorsOfTheTheme(string variantName)
    {
        // Arrange
        using var colors = ThemeColors.Open(ThemeVariant.Parse(variantName));
        var emptyState = CreateDocumentState();

        // Act
        colors.Show(emptyState);

        // Assert
        var header = FindPart<TextBlock>(emptyState, "HeaderText");
        var description = FindPart<TextBlock>(emptyState, "DescriptionText");
        using (Assert.Multiple())
        {
            await Assert.That((header.FontSize, header.FontWeight)).IsEqualTo((20d, FontWeight.SemiBold));
            await Assert.That((description.FontSize, description.FontWeight)).IsEqualTo((13d, FontWeight.Normal));
            await Assert.That(ThemeColors.GetColor(header.Foreground)).IsEqualTo(colors.Resolve("TextFillColorPrimaryBrush").Color);
            await Assert.That(ThemeColors.GetColor(description.Foreground)).IsEqualTo(colors.Resolve("TextFillColorSecondaryBrush").Color);
        }
    }

    [Test]
    public async Task Template_PageOf240Pixels_WrapsTheHeaderAndTheDescription()
    {
        // Arrange
        const double pageWidth = 240;
        const double headerLineHeight = 28;
        const double descriptionLineHeight = 18;
        var emptyState = CreatePage();
        emptyState.Width = pageWidth;
        emptyState.Header = "No results in the selected folder";
        emptyState.Description = "Check the spelling, or clear the filter to search every folder.";

        // Act
        using var window = ControlWindow.Show(emptyState);

        // Assert
        var header = FindPart<TextBlock>(emptyState, "HeaderText");
        var description = FindPart<TextBlock>(emptyState, "DescriptionText");
        using (Assert.Multiple())
        {
            await Assert.That(header.Bounds.Height).IsEqualTo(2 * headerLineHeight);
            await Assert.That(description.Bounds.Height).IsEqualTo(2 * descriptionLineHeight);
            await Assert.That(header.TextLayout.WidthIncludingTrailingWhitespace).IsLessThanOrEqualTo(pageWidth);
            await Assert.That(description.TextLayout.WidthIncludingTrailingWhitespace).IsLessThanOrEqualTo(pageWidth);
        }
    }

    [Test]
    public async Task Press_Tab_FocusesTheAction()
    {
        // Arrange
        var action = new Button { Content = "Open document" };
        using var window = ControlWindow.Show(CreateDocumentState(action));

        // Act
        window.Press(Key.Tab);

        // Assert
        await Assert.That(action.IsFocused).IsTrue();
    }

    [Test]
    [Arguments("No open document", "Open a document to see its elements.", "No open document Open a document to see its elements.")]
    [Arguments("No open document", null, "No open document")]
    [Arguments(null, null, "")]
    public async Task AutomationPeer_EachText_IsAPoliteGroupNamedAfterTheHeaderAndTheDescription(string? header, string? description, string expectedName)
    {
        // Arrange
        var emptyState = new EmptyState
        {
            Header = header,
            Description = description
        };

        using var window = ControlWindow.Show(emptyState);

        // Act
        var peer = ControlAutomationPeer.CreatePeerForElement(emptyState);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(peer.GetName()).IsEqualTo(expectedName);
            await Assert.That(peer.GetAutomationControlType()).IsEqualTo(AutomationControlType.Group);
            await Assert.That(peer.GetLiveSetting()).IsEqualTo(AutomationLiveSetting.Polite);
            await Assert.That(peer.IsControlElement()).IsTrue();
        }
    }

    [Test]
    public async Task AutomationPeer_AutomationNameSet_TakesTheAutomationName()
    {
        // Arrange
        var emptyState = CreateDocumentState();
        AutomationProperties.SetName(emptyState, "Documents");

        // Act
        var peer = ControlAutomationPeer.CreatePeerForElement(emptyState);

        // Assert
        await Assert.That(peer.GetName()).IsEqualTo("Documents");
    }

    [Test]
    public async Task IsVisible_SetToTrue_AnnouncesTheHeaderAndTheDescription()
    {
        // Arrange
        var emptyState = CreateDocumentState();
        emptyState.IsVisible = false;
        using var window = ControlWindow.Show(emptyState);
        var announcements = RecordAnnouncements(emptyState);

        // Act
        emptyState.IsVisible = true;
        Dispatcher.UIThread.RunJobs();
        emptyState.IsVisible = false;
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(announcements).IsEquivalentTo(["No open document Open a document to see its elements."]);
    }

    [Test]
    public async Task HeaderAndDescription_ChangedTogether_AnnounceTheNewTextOnce()
    {
        // Arrange
        var emptyState = CreateDocumentState();
        using var window = ControlWindow.Show(emptyState);
        var announcements = RecordAnnouncements(emptyState);

        // Act
        emptyState.Header = "No elements";
        emptyState.Description = "The document is empty.";
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(announcements).IsEquivalentTo(["No elements The document is empty."]);
    }

    [Test]
    public async Task Header_ChangedWhileTheStateIsHidden_AnnouncesNothing()
    {
        // Arrange
        var emptyState = CreateDocumentState();
        emptyState.IsVisible = false;
        using var window = ControlWindow.Show(emptyState);
        var announcements = RecordAnnouncements(emptyState);

        // Act
        emptyState.Header = "No elements";
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(announcements).IsEmpty();
    }

    [Test]
    public async Task Header_ClearedBeforeTheStateHides_AnnouncesNothing()
    {
        // Arrange
        var emptyState = CreateDocumentState();
        using var window = ControlWindow.Show(emptyState);
        var announcements = RecordAnnouncements(emptyState);

        // Act
        emptyState.Header = null;
        emptyState.IsVisible = false;
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(announcements).IsEmpty().Because("a page clears the text and hides the state in one change");
    }

    [Test]
    public async Task Header_ChangedAfterTheStateIsRemoved_AnnouncesNothing()
    {
        // Arrange
        var emptyState = CreateDocumentState();
        var page = new Border { Child = emptyState };
        using var window = ControlWindow.Show(page);
        var announcements = RecordAnnouncements(emptyState);

        // Act
        page.Child = null;
        emptyState.Header = "No elements";
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(announcements).IsEmpty();
    }

    [Test]
    public async Task Header_ChangedInAHiddenParent_AnnouncesTheTextWhenTheParentShows()
    {
        // Arrange
        var emptyState = CreateDocumentState();
        var page = new Border { Child = new Border { Child = emptyState }, IsVisible = false };
        using var window = ControlWindow.Show(page);
        var announcements = RecordAnnouncements(emptyState);

        // Act
        emptyState.Header = "No elements";
        Dispatcher.UIThread.RunJobs();
        var announcementsWhileHidden = announcements.ToArray();
        page.IsVisible = true;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(announcementsWhileHidden).IsEmpty();
            await Assert.That(announcements).IsEquivalentTo(["No elements Open a document to see its elements."]);
        }
    }

    [Test]
    public async Task IsVisible_ChangedOutsideTheParentsOfTheState_AnnouncesNothing()
    {
        // Arrange
        var emptyState = CreateDocumentState();
        var sibling = new Border();
        using var window = ControlWindow.Show(new StackPanel { Children = { emptyState, sibling } });
        var announcements = RecordAnnouncements(emptyState);

        // Act
        sibling.IsVisible = false;
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(announcements).IsEmpty();
    }

    [Test]
    public async Task VisualTree_PageShownAgain_AnnouncesTheHeaderAndTheDescription()
    {
        // Arrange
        var emptyState = CreateDocumentState();
        var firstHost = new Border { Child = emptyState };
        var secondHost = new Border { IsVisible = false };
        using var window = ControlWindow.Show(new StackPanel { Children = { firstHost, secondHost } });
        var announcements = RecordAnnouncements(emptyState);

        // Act
        firstHost.Child = null;
        secondHost.Child = emptyState;
        Dispatcher.UIThread.RunJobs();
        var announcementsWhileHidden = announcements.ToArray();
        firstHost.IsVisible = false;
        secondHost.IsVisible = true;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(announcementsWhileHidden).IsEmpty();
            await Assert.That(announcements).IsEquivalentTo(["No open document Open a document to see its elements."]);
        }
    }

    /// <summary>
    ///     Creates an empty state that fills a page of <see cref="PageWidth" /> by <see cref="PageHeight" /> pixels.
    /// </summary>
    /// <returns>The empty state without a part.</returns>
    private static EmptyState CreatePage()
    {
        return new EmptyState
        {
            Width = PageWidth,
            Height = PageHeight
        };
    }

    /// <summary>
    ///     Creates an empty state that fills the page and has an icon, a header, a description, and the specified action.
    /// </summary>
    /// <param name="action">The action, or <see langword="null" /> for a state without an action.</param>
    /// <returns>The empty state.</returns>
    private static EmptyState CreateDocumentState(Button? action = null)
    {
        var emptyState = CreatePage();
        emptyState.Icon = new SymbolIcon { Symbol = Symbol.Document };
        emptyState.Header = "No open document";
        emptyState.Description = "Open a document to see its elements.";
        emptyState.Content = action;

        return emptyState;
    }

    /// <summary>
    ///     Records each name that the automation peer of the empty state reports as changed.
    /// </summary>
    /// <param name="emptyState">The empty state that the peer exposes.</param>
    /// <returns>The list that receives the names.</returns>
    /// <remarks>A platform announces a live region when its name changes.</remarks>
    private static List<string> RecordAnnouncements(EmptyState emptyState)
    {
        var announcements = new List<string>();
        ControlAutomationPeer.CreatePeerForElement(emptyState).PropertyChanged += (_, eventArgs) =>
        {
            if (eventArgs.Property == AutomationElementIdentifiers.NameProperty)
            {
                announcements.Add((string)eventArgs.NewValue!);
            }
        };

        return announcements;
    }

    private static T FindPart<T>(EmptyState emptyState, string name) where T : Control
    {
        return emptyState.GetTemplateDescendants().OfType<T>().Single(part => part.Name == name);
    }
}
