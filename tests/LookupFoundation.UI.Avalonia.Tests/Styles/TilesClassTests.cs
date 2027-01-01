using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Styles;

[TestExecutor<HeadlessTestExecutor>]
public sealed class TilesClassTests
{
    [Test]
    public async Task Tiles_ListWithAWidth_HaveEqualWidthsInOneRow()
    {
        // Arrange
        var listBox = CreateTiles();
        listBox.Width = 316;

        // Act
        using var window = ControlWindow.Show(listBox);

        // Assert
        await Assert.That(ReadTiles(listBox).Select(tile => (tile.Bounds.X, tile.Bounds.Y, tile.Bounds.Width))).IsEquivalentTo([(0d, 0d, 100d), (108d, 0d, 100d), (216d, 0d, 100d)]);
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task Tiles_ClickOnAnotherTile_MovesTheAccentFrameAndNoContent(string variantName)
    {
        // Arrange
        var variant = variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light;
        using var colors = ThemeColors.Open(variant);
        var listBox = CreateTiles();
        using var window = ControlWindow.Show(listBox);
        window.Window.RequestedThemeVariant = variant;
        var bounds = ReadContentBounds(listBox);

        // Act
        var point = ReadTiles(listBox)[1].TranslatePoint(new Point(x: 20, y: 20), window.Window)!.Value;
        window.Window.MouseDown(point, MouseButton.Left);
        window.Window.MouseUp(point, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        // Assert
        var frame = colors.Resolve("ControlStrokeColorDefaultBrush").Color;
        var accentFrame = colors.Resolve("AccentFillColorDefaultBrush").Color;
        using (Assert.Multiple())
        {
            await Assert.That(ReadTiles(listBox).Select(tile => ((ISolidColorBrush)tile.BorderBrush!).Color)).IsEquivalentTo([frame, accentFrame, frame]);
            await Assert.That(ReadContentBounds(listBox)).IsEquivalentTo(bounds);
        }
    }

    [Test]
    [Arguments(Key.Right, PhysicalKey.ArrowRight, 1)]
    [Arguments(Key.Down, PhysicalKey.ArrowDown, 1)]
    [Arguments(Key.End, PhysicalKey.End, 2)]
    public async Task Tiles_NavigationKey_SelectsTheTile(Key key, PhysicalKey physicalKey, int expectedIndex)
    {
        // Arrange
        var listBox = CreateTiles();
        using var window = ControlWindow.Show(listBox);
        ReadTiles(listBox)[0].Focus(NavigationMethod.Tab);

        // Act
        window.Window.KeyPress(key, RawInputModifiers.None, physicalKey, keySymbol: null);
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(listBox.SelectedIndex).IsEqualTo(expectedIndex);
            await Assert.That(ReadTiles(listBox)[expectedIndex].IsFocused).IsTrue();
        }
    }

    [Test]
    public async Task Tiles_DisabledList_AreFadedOnce()
    {
        // Arrange
        var listBox = CreateTiles();
        listBox.IsEnabled = false;

        // Act
        using var window = ControlWindow.Show(listBox);

        // Assert
        var tile = ReadTiles(listBox)[1];
        var presenter = tile.GetVisualDescendants().OfType<ContentPresenter>().First();
        using (Assert.Multiple())
        {
            await Assert.That(tile.Opacity).IsLessThan(1);
            await Assert.That(presenter.Foreground).IsEqualTo(tile.Foreground).Because("the disabled color under the opacity makes a text invisible");
        }
    }

    [Test]
    public async Task Tiles_ListWithItsOwnPanel_AreInThisPanel()
    {
        // Arrange
        var listBox = CreateTiles();
        listBox.ItemsPanel = new FuncTemplate<Panel?>(() => new AdaptiveGrid());

        // Act
        using var window = ControlWindow.Show(listBox);

        // Assert
        await Assert.That(listBox.ItemsPanelRoot).IsTypeOf<AdaptiveGrid>();
    }

    [Test]
    public async Task Tiles_ClassIsRemoved_ListHasTheTemplateOfTheTheme()
    {
        // Arrange
        var listBox = CreateTiles();
        using var window = ControlWindow.Show(listBox);

        // Act
        listBox.Classes.Remove("tiles");
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(listBox.ItemsPanelRoot).IsTypeOf<VirtualizingStackPanel>();
            await Assert.That(ReadTiles(listBox)[0].GetTemplateDescendants().OfType<Control>().Select(part => part.Name)).Contains("SelectionIndicator");
        }
    }

    private static ListBox CreateTiles()
    {
        return new ListBox
        {
            Classes = { "tiles" },
            ItemsSource = new Control[]
            {
                new ListBoxItem { Content = new Border { Height = 40 } },
                new ListBoxItem { Content = "Second" },
                new ListBoxItem { Content = "Third" }
            },
            SelectedIndex = 0
        };
    }

    private static List<ListBoxItem> ReadTiles(ListBox listBox)
    {
        return Enumerable.Range(0, listBox.ItemCount).Select(index => (ListBoxItem)listBox.ContainerFromIndex(index)!).ToList();
    }

    private static List<Rect> ReadContentBounds(ListBox listBox)
    {
        return ReadTiles(listBox).Select(tile => tile.Presenter!.Child!.Bounds).ToList();
    }
}
