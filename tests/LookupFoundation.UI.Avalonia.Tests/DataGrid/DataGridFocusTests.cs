using System.Collections;
using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Tests.TreeDataGrid;
using TreeDataGrid.Controls.A.Primitives;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.DataGrid;

using DataGrid = global::Avalonia.Controls.DataGrid;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class DataGridFocusTests
{
    [Test]
    public async Task KeyboardFocus_GridWithoutItems_DrawsTheFrameOfAButtonAroundTheGrid()
    {
        // Arrange
        var button = new Button { Content = "Text", Margin = new Thickness(4) };
        var dataGrid = CreateDataGrid(Array.Empty<DataGridItem>());
        using var buttonWindow = ControlWindow.Show(button);
        using var window = ControlWindow.Show(dataGrid);

        // Act
        var buttonFrame = buttonWindow.ReadFocusFrame(button, button);
        var frame = window.ReadFocusFrame(dataGrid, dataGrid);

        // Assert
        await Assert.That(frame).IsEqualTo(buttonFrame);
    }

    [Test]
    public async Task KeyboardFocus_CurrentCell_DrawsTheFrameOfATreeDataGridCell()
    {
        // Arrange
        var dataGrid = CreateDataGrid(DataGridFixtures.CreateItems());
        using var window = ControlWindow.Show(dataGrid);
        using var treeWindow = TreeDataGridWindow.Show([new TreeItem("Ada")]);
        var treeCell = treeWindow.FindRow(0).GetVisualDescendants().OfType<TreeDataGridCheckBoxCell>().Single();

        // Act
        var frame = window.ReadFocusFrame(dataGrid, FindCurrentCell(dataGrid));
        var treeFrame = treeWindow.Window.ReadFocusFrame(treeCell, treeCell);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(frame).IsEqualTo(treeFrame);
            await Assert.That(IsGridFrameVisible(dataGrid)).IsFalse();
        }
    }

    [Test]
    public async Task KeyboardFocus_CurrentGroupHeader_DrawsTheFrameOfATreeDataGridCell()
    {
        // Arrange
        var dataGrid = CreateDataGrid(DataGridFixtures.GroupByGroup(DataGridFixtures.CreateItems()));
        using var window = ControlWindow.Show(dataGrid);
        using var treeWindow = TreeDataGridWindow.Show([new TreeItem("Ada")]);
        var treeCell = treeWindow.FindRow(0).GetVisualDescendants().OfType<TreeDataGridCheckBoxCell>().Single();
        dataGrid.Focus(NavigationMethod.Pointer);
        window.Press(Key.Up);
        var groupHeader = dataGrid.GetVisualDescendants().OfType<DataGridRowGroupHeader>().Single(header => header.Classes.Contains(":current"));

        // Act
        var frame = window.ReadFocusFrame(dataGrid, groupHeader);
        var treeFrame = treeWindow.Window.ReadFocusFrame(treeCell, treeCell);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(frame).IsEqualTo(treeFrame);
            await Assert.That(IsGridFrameVisible(dataGrid)).IsFalse();
        }
    }

    [Test]
    public async Task KeyboardFocus_ItemsChange_MovesTheFrameBetweenTheGridAndTheCell()
    {
        // Arrange
        var items = new ObservableCollection<DataGridItem>([DataGridFixtures.CreateItems()[0]]);
        var dataGrid = CreateDataGrid(items);
        using var window = ControlWindow.Show(dataGrid);
        dataGrid.Focus(NavigationMethod.Tab);
        var isVisibleWithACell = IsGridFrameVisible(dataGrid);

        // Act
        items.Clear();
        Dispatcher.UIThread.RunJobs();
        var isVisibleWithoutItems = IsGridFrameVisible(dataGrid);

        items.Add(DataGridFixtures.CreateItems()[0]);
        Dispatcher.UIThread.RunJobs();
        window.Press(Key.Down);
        var isVisibleWithACellAgain = IsGridFrameVisible(dataGrid);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isVisibleWithACell).IsFalse();
            await Assert.That(isVisibleWithoutItems).IsTrue();
            await Assert.That(isVisibleWithACellAgain).IsFalse();
        }
    }

    private static DataGrid CreateDataGrid(IEnumerable items)
    {
        var dataGrid = DataGridFixtures.CreateDataGrid(items);
        dataGrid.Width = 300;
        dataGrid.Height = 160;
        dataGrid.Margin = new Thickness(4);
        dataGrid.Styles.Add(new StyleInclude(DataGridFixtures.DataGridStylesSource) { Source = DataGridFixtures.DataGridStylesSource });

        return dataGrid;
    }

    private static DataGridCell FindCurrentCell(DataGrid dataGrid)
    {
        return dataGrid.GetVisualDescendants().OfType<DataGridCell>().Single(cell => cell.Classes.Contains(":current"));
    }

    private static bool IsGridFrameVisible(DataGrid dataGrid)
    {
        return AdornerLayer.GetAdornerLayer(dataGrid)!.Children.Any(adorner => adorner.IsVisible);
    }
}
