using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Styles;

/// <summary>
///     Tests the resource keys that the library adds to the themes of the stock controls.
/// </summary>
[TestExecutor<HeadlessTestExecutor>]
internal sealed class StockControlKeyTests
{
    [Test]
    [MatrixDataSource]
    public async Task ListBox_WithoutAReplacedKey_HasTheFillOfTheTheme([Matrix("Light", "Dark")] string variantName, [Matrix(true, false)] bool isPointerOver)
    {
        // Arrange
        using var colors = ThemeColors.Open(ThemeVariant.Parse(variantName));
        var listBox = new ListBox { ItemsSource = new[] { "First", "Second" }, SelectedIndex = 0 };
        using var window = ControlWindow.Show(listBox);
        window.Window.RequestedThemeVariant = ThemeVariant.Parse(variantName);

        // Act
        window.Window.MouseMove(isPointerOver ? listBox.ContainerFromIndex(0)!.GetBoundsIn(window.Window).Center : new Point(x: 390, y: 290));
        Dispatcher.UIThread.RunJobs();

        // Assert
        var expectedKey = isPointerOver ? "SubtleFillColorTertiaryBrush" : "SubtleFillColorSecondaryBrush";
        await Assert.That(((ISolidColorBrush)ReadFill(listBox, index: 0)!).Color).IsEqualTo(colors.Resolve(expectedKey).Color);
    }

    [Test]
    public async Task ListBox_ReplacedKeys_ChangeOnlyTheSelectedRow()
    {
        // Arrange
        Application.Current!.Resources["ListViewItemBackgroundSelected"] = Brushes.Green;
        Application.Current.Resources["ListViewItemBackgroundSelectedPointerOver"] = Brushes.Blue;
        var listBox = new ListBox { ItemsSource = new[] { "First", "Second" }, SelectedIndex = 0 };
        using var window = ControlWindow.Show(listBox);

        // Act
        var selectedFill = ReadFill(listBox, index: 0);
        window.Window.MouseMove(listBox.ContainerFromIndex(0)!.GetBoundsIn(window.Window).Center);
        Dispatcher.UIThread.RunJobs();
        var selectedPointerOverFill = ReadFill(listBox, index: 0);
        window.Window.MouseMove(listBox.ContainerFromIndex(1)!.GetBoundsIn(window.Window).Center);
        Dispatcher.UIThread.RunJobs();
        var pointerOverFill = ReadFill(listBox, index: 1);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(selectedFill).IsEqualTo(Brushes.Green);
            await Assert.That(selectedPointerOverFill).IsEqualTo(Brushes.Blue);
            await Assert.That(pointerOverFill).IsNotEqualTo(Brushes.Green).And.IsNotEqualTo(Brushes.Blue);
        }
    }

    [Test]
    public async Task GridSplitter_ReplacedKey_IsTheFillUnderThePointer()
    {
        // Arrange
        Application.Current!.Resources["GridSplitterBackgroundPointerOver"] = Brushes.Green;
        var splitter = new GridSplitter { Width = 8, Height = 80 };
        using var window = ControlWindow.Show(splitter);
        var restFill = splitter.Background;

        // Act
        window.Window.MouseMove(splitter.GetBoundsIn(window.Window).Center);
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(restFill).IsEqualTo(Brushes.Transparent);
            await Assert.That(splitter.Background).IsEqualTo(Brushes.Green);
        }
    }

    [Test]
    [Arguments(SplitViewDisplayMode.CompactInline, "PART_CompactPaneToggle")]
    [Arguments(SplitViewDisplayMode.Overlay, "PART_PaneButton")]
    public async Task DrawerPage_OpenedAndClosed_NamesTheButtonByItsEffect(SplitViewDisplayMode displayMode, string buttonName)
    {
        // Arrange
        var page = new DrawerPage { Width = 400, Height = 300, DisplayMode = displayMode };
        using var window = ControlWindow.Show(page);
        var button = page.GetVisualDescendants().OfType<ToggleButton>().Single(part => part.Name == buttonName);

        // Act
        page.IsOpen = false;
        Dispatcher.UIThread.RunJobs();
        var closedTexts = (AutomationProperties.GetName(button), ToolTip.GetTip(button));
        page.IsOpen = true;
        Dispatcher.UIThread.RunJobs();
        var openTexts = (AutomationProperties.GetName(button), ToolTip.GetTip(button));

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(closedTexts).IsEqualTo(("Open Navigation", "Open Navigation"));
            await Assert.That(openTexts).IsEqualTo(("Close Navigation", "Close Navigation"));
        }
    }

    private static IBrush? ReadFill(ListBox listBox, int index)
    {
        return listBox.ContainerFromIndex(index)!.GetVisualDescendants().OfType<ContentPresenter>().Single(part => part.Name == "PART_ContentPresenter").Background;
    }
}
