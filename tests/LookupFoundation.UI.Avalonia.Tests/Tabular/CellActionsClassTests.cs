using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Tests.TreeDataGrid;
using TreeDataGrid.Controls.A.Models.TreeDataGrid;
using TreeDataGrid.Controls.A.Presentation;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Tabular;

using DataGrid = global::Avalonia.Controls.DataGrid;
using TreeDataGrid = global::TreeDataGrid.Controls.A.TreeDataGrid;

/// <summary>
///     Tests the class that shows the buttons of a table row only while a person works with the row.
/// </summary>
[TestExecutor<HeadlessTestExecutor>]
public sealed class CellActionsClassTests
{
    private static readonly Point OutsideTheTable = new(x: 590, y: 390);

    [Test]
    [MatrixDataSource]
    public async Task Actions_RowAtRest_AreHiddenInTheirSpace([Matrix(nameof(TableView), nameof(DataGrid), nameof(TreeDataGrid))] string tableName)
    {
        // Act
        using var window = Show(tableName, out var table, out _);

        // Assert
        var actions = FindActions(table, rowIndex: 1);
        using (Assert.Multiple())
        {
            await Assert.That(IsShown(actions)).IsFalse();
            await Assert.That(actions.Bounds.Width).IsGreaterThan(0);
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task Actions_UnderThePointer_AreVisibleOnlyInTheRow([Matrix(nameof(TableView), nameof(DataGrid), nameof(TreeDataGrid))] string tableName)
    {
        // Arrange
        using var window = Show(tableName, out var table, out _);

        // Act
        window.Window.MouseMove(CenterOf(FindActions(table, rowIndex: 1), window.Window));
        Dispatcher.UIThread.RunJobs();
        var shownRows = ReadShownRows(table);
        window.Window.MouseMove(OutsideTheTable);
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(shownRows).IsEquivalentTo([1]);
            await Assert.That(ReadShownRows(table)).IsEmpty();
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task Actions_Click_IsAClickOnTheButton([Matrix(nameof(TableView), nameof(DataGrid), nameof(TreeDataGrid))] string tableName)
    {
        // Arrange
        using var window = Show(tableName, out var table, out var clicks);

        // Act
        window.Click(FindActions(table, rowIndex: 1));

        // Assert
        await Assert.That(clicks).IsEquivalentTo(["Row 1"]);
    }

    [Test]
    [MatrixDataSource]
    public async Task Actions_TouchOnTheRow_ShowsTheButtonsWithoutAClick([Matrix(nameof(TableView), nameof(DataGrid), nameof(TreeDataGrid))] string tableName)
    {
        // Arrange
        using var window = Show(tableName, out var table, out var clicks);
        var center = CenterOf(FindActions(table, rowIndex: 1), window.Window);

        // Act
        using (var touch = window.Window.TouchBegin(center))
        {
            window.Window.TouchEnd(touch, center);
        }

        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(clicks).IsEmpty();
            await Assert.That(ReadShownRows(table)).IsEquivalentTo([1]);
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task Actions_FocusOnAButton_AreVisible([Matrix(nameof(TableView), nameof(DataGrid), nameof(TreeDataGrid))] string tableName)
    {
        // Arrange
        using var window = Show(tableName, out var table, out _);

        // Act
        var isFocused = FindActions(table, rowIndex: 1).Children[0].Focus(NavigationMethod.Tab);
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isFocused).IsTrue();
            await Assert.That(ReadShownRows(table)).IsEquivalentTo([1]);
        }
    }

    [Test]
    [Arguments(nameof(DataGrid))]
    [Arguments(nameof(TreeDataGrid))]
    public async Task Actions_TabKey_MovesTheFocusToAVisibleButton(string tableName)
    {
        // Arrange
        const int stopsBeforeTheButton = 2;
        using var window = Show(tableName, out var table, out _);
        var button = FindActions(table, rowIndex: 0).Children[0];

        // Act
        for (var index = 0; index <= stopsBeforeTheButton && !button.IsFocused; index++)
        {
            window.Press(Key.Tab);
        }

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(button.IsFocused).IsTrue();
            await Assert.That(ReadShownRows(table)).IsEquivalentTo([0]);
        }
    }

    private static ControlWindow Show(string tableName, out Control table, out List<string> clicks)
    {
        var clickedRows = new List<string>();
        var items = new[] { new TreeItem("Row 0"), new TreeItem("Row 1"), new TreeItem("Row 2") };
        var template = new FuncDataTemplate<TreeItem>((item, _) => CreateActions(item, clickedRows));
        table = tableName switch
        {
            nameof(TableView) => new TableView { ItemsSource = items, Columns = { new TableViewColumn { Header = "Actions", Width = new GridLength(120), CellTemplate = template } } },
            nameof(DataGrid) => new DataGrid { ItemsSource = items, Columns = { new DataGridTemplateColumn { Header = "Actions", Width = new DataGridLength(120), CellTemplate = template } } },
            nameof(TreeDataGrid) => new TreeDataGrid
            {
                PresentationOptions = new TreeDataGridPresentationOptions<TreeItem> { Columns = { ["Actions"] = column => new TemplateColumn<TreeItem>(column.Header, template) } },
                Model = new global::TreeDataGrid.Abstractions.FlatTreeDataGridSource<TreeItem>(items) { Columns = { new global::TreeDataGrid.Abstractions.Models.TemplateColumn<TreeItem>("Actions", "Actions", new global::TreeDataGrid.Abstractions.GridLength(120)) } }
            },
            _ => throw new ArgumentOutOfRangeException(nameof(tableName), tableName, message: null)
        };

        table.Width = 400;
        table.Height = 300;
        foreach (var source in new[] { TabularFixtures.DataGridStylesSource, TreeDataGridWindow.StylesSource })
        {
            table.Styles.Add(new StyleInclude(source) { Source = source });
        }

        clicks = clickedRows;

        return ControlWindow.Show(table, width: 600, height: 400);
    }

    private static StackPanel CreateActions(TreeItem? item, List<string> clicks)
    {
        var button = new Button { Content = "Delete" };
        button.Click += (_, _) => clicks.Add(item!.Name);

        return new StackPanel { Classes = { "cellActions" }, Children = { button } };
    }

    private static StackPanel FindActions(Control table, int rowIndex)
    {
        return FindRows(table)[rowIndex];
    }

    private static List<StackPanel> FindRows(Control table)
    {
        return table.GetVisualDescendants().OfType<StackPanel>()
            .Where(panel => panel.Classes.Contains("cellActions") && panel.IsEffectivelyVisible)
            .OrderBy(panel => panel.TranslatePoint(default, table)!.Value.Y)
            .ToList();
    }

    private static List<int> ReadShownRows(Control table)
    {
        return FindRows(table).Index().Where(row => IsShown(row.Item)).Select(row => row.Index).ToList();
    }

    private static bool IsShown(StackPanel actions)
    {
        return actions.Opacity > 0;
    }

    private static Point CenterOf(Visual visual, Window window)
    {
        return visual.TranslatePoint(new Point(visual.Bounds.Width / 2, visual.Bounds.Height / 2), window)!.Value;
    }
}
