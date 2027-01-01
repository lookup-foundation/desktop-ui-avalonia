using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Assertions.Enums;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class SettingsGroupTests
{
    private static readonly Thickness NoLine = new(0);
    private static readonly Thickness LineAbove = new(left: 0, top: 1, right: 0, bottom: 0);

    [Test]
    public async Task Rows_ThreeCards_ShareOneFrameWithTwoLines()
    {
        // Arrange
        var group = CreateGroup(rowCount: 3);

        // Act
        using var window = ControlWindow.Show(group, width: 600, height: 400);

        // Assert
        var cards = group.Items.OfType<SettingsCard>().ToList();
        using (Assert.Multiple())
        {
            await Assert.That(ReadLines(group)).IsEquivalentTo([NoLine, LineAbove, LineAbove], CollectionOrdering.Matching);
            await Assert.That(cards.Select(card => card.BorderThickness)).All().Satisfy(thickness => thickness.IsEqualTo(new Thickness(0)));
            await Assert.That(cards.Select(card => card.CornerRadius)).All().Satisfy(radius => radius.IsEqualTo(new CornerRadius(0)));
            await Assert.That(FindPart<Border>(group, "RowsBorder").BorderThickness).IsEqualTo(new Thickness(1));
        }
    }

    [Test]
    [Arguments(0)]
    [Arguments(1)]
    [Arguments(2)]
    public async Task Rows_OneOfThreeCardsIsHidden_HaveOneLineBetweenTheOtherCards(int hiddenIndex)
    {
        // Arrange
        var group = CreateGroup(rowCount: 3);
        ((SettingsCard)group.Items[hiddenIndex]!).IsVisible = false;

        // Act
        using var window = ControlWindow.Show(group, width: 600, height: 400);

        // Assert
        var visibleContainers = group.GetRealizedContainers().Where(container => container.Bounds.Height > 0).ToList();
        using (Assert.Multiple())
        {
            await Assert.That(visibleContainers.Select(container => ((ContentPresenter)container).BorderThickness)).IsEquivalentTo([NoLine, LineAbove], CollectionOrdering.Matching);
            await Assert.That(ReadLines(group).Count(line => line == LineAbove)).IsEqualTo(1);
        }
    }

    [Test]
    public async Task IsVisible_FirstCardAppearsAndDisappears_MovesTheFirstLine()
    {
        // Arrange
        var group = CreateGroup(rowCount: 3);
        var first = (SettingsCard)group.Items[0]!;
        first.IsVisible = false;
        using var window = ControlWindow.Show(group, width: 600, height: 400);

        // Act
        first.IsVisible = true;
        Dispatcher.UIThread.RunJobs();
        var linesWithTheCard = ReadLines(group);
        first.IsVisible = false;
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(linesWithTheCard).IsEquivalentTo([NoLine, LineAbove, LineAbove], CollectionOrdering.Matching);
            await Assert.That(ReadLines(group)).IsEquivalentTo([NoLine, NoLine, LineAbove], CollectionOrdering.Matching);
        }
    }

    [Test]
    public async Task Rows_EveryCardIsHidden_ShowOnlyTheHeader()
    {
        // Arrange
        var group = CreateGroup(rowCount: 2);
        group.Header = "Window";
        foreach (var card in group.Items.OfType<SettingsCard>())
        {
            card.IsVisible = false;
        }

        // Act
        using var window = ControlWindow.Show(group, width: 600, height: 400);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(FindPart<Border>(group, "RowsBorder").Bounds.Height).IsEqualTo(0d);
            await Assert.That(FindPart<ContentPresenter>(group, "PART_HeaderPresenter").Bounds.Height).IsGreaterThan(0d);
        }
    }

    [Test]
    public async Task Items_FirstCardMovesOutOfTheGroup_RestoresTheFrameOfTheCard()
    {
        // Arrange
        var group = CreateGroup(rowCount: 3);
        var first = (SettingsCard)group.Items[0]!;
        var panel = new StackPanel { Width = 520, Children = { group } };
        using var window = ControlWindow.Show(panel, width: 600, height: 400);

        // Act
        group.Items.RemoveAt(0);
        panel.Children.Add(first);
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(first.BorderThickness).IsEqualTo(new Thickness(1));
            await Assert.That(first.CornerRadius).IsNotEqualTo(new CornerRadius(0));
            await Assert.That(ReadLines(group)).IsEquivalentTo([NoLine, LineAbove], CollectionOrdering.Matching);
        }
    }

    [Test]
    public async Task ItemsSource_ItemIsInsertedAtTheTop_DrawsALineUnderTheItem()
    {
        // Arrange
        var headers = new ObservableCollection<string> { "Notifications", "Sounds" };
        var group = new SettingsGroup
        {
            Width = 520,
            ItemsSource = headers,
            ItemTemplate = new FuncDataTemplate<string>((header, _) => new SettingsCard { Header = header })
        };

        using var window = ControlWindow.Show(group, width: 600, height: 400);

        // Act
        headers.Insert(index: 0, "Badges");
        Dispatcher.UIThread.RunJobs();

        // Assert
        var cards = group.GetVisualDescendants().OfType<SettingsCard>().ToList();
        using (Assert.Multiple())
        {
            await Assert.That(cards.Select(card => card.Header?.ToString() ?? string.Empty)).IsEquivalentTo(["Badges", "Notifications", "Sounds"], CollectionOrdering.Matching);
            await Assert.That(cards.Select(card => card.BorderThickness)).All().Satisfy(thickness => thickness.IsEqualTo(new Thickness(0)));
            await Assert.That(ReadLines(group)).IsEquivalentTo([NoLine, LineAbove, LineAbove], CollectionOrdering.Matching);
        }
    }

    [Test]
    [Arguments(true, 0d, 0d)]
    [Arguments(false, 1d, 1d)]
    public async Task SettingsExpander_InsideAndOutsideAGroup_HasItsFrameOnlyOutside(bool isInGroup, double expectedHeaderBorder, double expectedSideBorder)
    {
        // Arrange
        var expander = new SettingsExpander
        {
            Header = "Backups",
            IsExpanded = true,
            Items = { new SettingsCard { Header = "Include hidden files" } }
        };

        Control content = isInGroup ? new SettingsGroup { Width = 520, Items = { expander } } : new StackPanel { Width = 520, Children = { expander } };

        // Act
        using var window = ControlWindow.Show(content, width: 600, height: 400);

        // Assert
        var stockExpander = FindPart<Expander>(expander, "PART_Expander");
        using (Assert.Multiple())
        {
            await Assert.That(FindPart<ToggleButton>(stockExpander, "ExpanderHeader").BorderThickness).IsEqualTo(new Thickness(expectedHeaderBorder));
            await Assert.That(FindPart<Border>(stockExpander, "ExpanderContent").BorderThickness).IsEqualTo(new Thickness(expectedSideBorder, top: 0, expectedSideBorder, expectedSideBorder));
        }
    }

    [Test]
    public async Task Width_PageOf320Pixels_ShowsEveryTextAndControlInsideThePage()
    {
        // Arrange
        const double pageWidth = 320;
        var comboBox = new ComboBox { ItemsSource = new[] { "When a window opens" }, SelectedIndex = 0 };
        var card = new SettingsCard
        {
            Header = "Remember the size and the position",
            Description = "The window opens in the place where you closed it the last time",
            Content = comboBox
        };

        var group = new SettingsGroup
        {
            Header = "Windows and the layout of their panes",
            Description = "Applies to every window of the app, also to the windows on a second screen",
            Items = { card, new SettingsCard { Header = "Always on top", Content = new ToggleSwitch() } }
        };

        // Act
        using var window = ControlWindow.Show(new StackPanel { Width = pageWidth, Children = { group } }, width: 600, height: 600);

        // Assert
        var visibleElements = group.GetVisualDescendants().OfType<Control>().Where(element => element is TextBlock or ComboBox or ToggleSwitch && element.IsEffectivelyVisible).ToList();
        using (Assert.Multiple())
        {
            await Assert.That(visibleElements.Select(element => element.TranslatePoint(new Point(element.Bounds.Width, y: 0), group)!.Value.X)).All().Satisfy(right => right.IsLessThanOrEqualTo(pageWidth));
            await Assert.That(visibleElements.OfType<TextBlock>().Select(text => text.TextLayout.TextLines.Any(line => line.HasOverflowed))).All().Satisfy(isCut => isCut.IsFalse());
            await Assert.That(comboBox.TranslatePoint(point: default, card)!.Value.Y).IsGreaterThan(FindPart<ContentPresenter>(card, "PART_DescriptionPresenter").TranslatePoint(point: default, card)!.Value.Y);
        }
    }

    [Test]
    [Arguments(700d, 700d)]
    [Arguments(1400d, 1000d)]
    public async Task Width_WidePage_StretchesToTheLargestWidth(double pageWidth, double expectedWidth)
    {
        // Arrange
        var group = CreateGroup(rowCount: 1);
        group.Width = double.NaN;

        // Act
        using var window = ControlWindow.Show(new StackPanel { Width = pageWidth, Children = { group } }, width: 1500, height: 400);

        // Assert
        await Assert.That(group.Bounds.Width).IsEqualTo(expectedWidth);
    }

    [Test]
    [Arguments(DensityStyle.Normal, 68d)]
    [Arguments(DensityStyle.Compact, 52d)]
    public async Task Height_EachDensity_TakesTheCardHeightOfTheDensity(DensityStyle density, double expectedCardHeight)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var group = CreateGroup(rowCount: 2);
        theme.DensityStyle = density;

        // Act
        using var window = ControlWindow.Show(group, width: 600, height: 400);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(group.Items.OfType<SettingsCard>().Select(card => card.Bounds.Height)).All().Satisfy(height => height.IsEqualTo(expectedCardHeight));
            await Assert.That(FindPart<Border>(group, "RowsBorder").Bounds.Height).IsEqualTo(expectedCardHeight * 2 + 3).Because("the frame has two borders and one line");
        }

        theme.DensityStyle = DensityStyle.Normal;
    }

    [Test]
    [Arguments(null, null)]
    [Arguments("Window", null)]
    [Arguments(null, "Applies to every window of the app")]
    [Arguments("Window", "Applies to every window of the app")]
    public async Task Header_EachCombination_ShowsOnlyTheTextsOfTheGroup(string? header, string? description)
    {
        // Arrange
        var group = CreateGroup(rowCount: 1);
        group.Header = header;
        group.Description = description;

        // Act
        using var window = ControlWindow.Show(group, width: 600, height: 400);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(FindPart<ContentPresenter>(group, "PART_HeaderPresenter").IsVisible).IsEqualTo(header is not null);
            await Assert.That(FindPart<ContentPresenter>(group, "PART_DescriptionPresenter").IsVisible).IsEqualTo(description is not null);
        }
    }

    [Test]
    [Arguments(null, "Window")]
    [Arguments("Window settings", "Window settings")]
    public async Task AutomationPeer_HeaderAndAutomationName_NameTheGroup(string? automationName, string expectedName)
    {
        // Arrange
        var group = CreateGroup(rowCount: 1);
        group.Header = "Window";
        AutomationProperties.SetName(group, automationName);

        // Act
        var peer = ControlAutomationPeer.CreatePeerForElement(group);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(peer.GetAutomationControlType()).IsEqualTo(AutomationControlType.Group);
            await Assert.That(peer.GetName()).IsEqualTo(expectedName);
        }
    }

    [Test]
    public async Task Background_ApplicationReplacesTheKey_FillsOnlyTheRows()
    {
        // Arrange
        var defaultGroup = CreateGroup(rowCount: 1);
        using var defaultWindow = ControlWindow.Show(defaultGroup, width: 600, height: 400);
        var defaultFill = FindPart<Border>(defaultGroup, "RowsBorder").Background as ISolidColorBrush;
        Application.Current!.Resources["SettingsGroupBackground"] = Brushes.Green;
        var group = CreateGroup(rowCount: 1);

        // Act
        using var window = ControlWindow.Show(group, width: 600, height: 400);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(defaultFill?.Color.A).IsEqualTo(byte.MinValue);
            await Assert.That(FindPart<Border>(group, "RowsBorder").Background).IsEqualTo(Brushes.Green);
        }
    }

    [Test]
    public async Task SubtleClass_InAnApplicationWithAFill_RemovesTheFillAndTheBorder()
    {
        // Arrange
        Application.Current!.Resources["SettingsGroupBackground"] = Brushes.Green;
        var group = CreateGroup(rowCount: 2);
        group.Classes.Add("subtle");

        // Act
        using var window = ControlWindow.Show(group, width: 600, height: 400);

        // Assert
        var border = FindPart<Border>(group, "RowsBorder");
        using (Assert.Multiple())
        {
            await Assert.That(border.Background).IsEqualTo(Brushes.Transparent);
            await Assert.That(border.BorderThickness).IsEqualTo(new Thickness(0));
            await Assert.That(border.ClipToBounds).IsFalse().Because("a focus frame is outside the row");
        }
    }

    private static SettingsGroup CreateGroup(int rowCount)
    {
        var group = new SettingsGroup { Width = 520 };
        for (var index = 0; index < rowCount; index++)
        {
            group.Items.Add(new SettingsCard { Header = $"Setting {index}" });
        }

        return group;
    }

    private static List<Thickness> ReadLines(SettingsGroup group)
    {
        return group.GetRealizedContainers().Select(container => ((ContentPresenter)container).BorderThickness).ToList();
    }

    private static T FindPart<T>(TemplatedControl control, string name) where T : Control
    {
        return control.GetTemplateDescendants().OfType<T>().First(part => part.Name == name);
    }
}
