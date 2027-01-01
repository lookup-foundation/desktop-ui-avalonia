using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Theme;
using TreeDataGrid.Abstractions;
using TreeDataGrid.Controls.A.Primitives;
using TUnit.Assertions.Enums;
using TUnit.Core.Executors;
using TreeDataGridGridLinesVisibility = TreeDataGrid.Controls.A.TreeDataGridGridLinesVisibility;

namespace LookupFoundation.UI.Avalonia.Tests.TreeDataGrid;

using TreeDataGrid = global::TreeDataGrid.Controls.A.TreeDataGrid;

[TestExecutor<HeadlessTestExecutor>]
public sealed class TreeDataGridThemeTests
{
    [Test]
    public async Task Theme_ControlsOfTheTreeDataGridAssembly_HaveATheme()
    {
        // Arrange
        var application = Application.Current!;
        application.Styles.Add(new StyleInclude(TreeDataGridWindow.StylesSource)
        {
            Source = TreeDataGridWindow.StylesSource
        });

        // Act
        var unthemed = typeof(TreeDataGrid).Assembly.GetExportedTypes()
            .Where(type => type.IsSubclassOf(typeof(TemplatedControl)) && !type.IsAbstract)
            .Where(type => !application.TryGetResource(type, ThemeVariant.Light, out _))
            .Select(type => type.Name)
            .ToList();

        // Assert
        await Assert.That(unthemed).IsEmpty().Because("a templated control without a theme renders nothing");
    }

    [Test]
    [Arguments(DensityStyle.Normal, 32d)]
    [Arguments(DensityStyle.Compact, 24d)]
    public async Task Height_Density_IsTheRowHeightOfTheTables(DensityStyle density, double expectedHeight)
    {
        // Arrange & Act
        using var window = TreeDataGridWindow.Show([new TreeItem("Ada")], density);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(window.FindRow(0).Bounds.Height).IsEqualTo(expectedHeight);
            await Assert.That(window.Header.Bounds.Height).IsEqualTo(expectedHeight);
        }
    }

    [Test]
    public async Task Text_NestedRows_StartsWhereATreeViewItemStartsItsHeader()
    {
        // Arrange
        var treeView = new TreeView
        {
            Items =
            {
                new TreeViewItem
                {
                    Header = "Ada",
                    IsExpanded = true,
                    Items = { new TreeViewItem { Header = "Grace" } }
                }
            }
        };

        using var treeViewWindow = ControlWindow.Show(treeView);
        var expectedPositions = treeView.GetVisualDescendants().OfType<TextBlock>().Select(text => text.TranslatePoint(default, treeViewWindow.Window)!.Value.X).ToList();

        // Act
        using var window = TreeDataGridWindow.Show([new TreeItem("Ada", new TreeItem("Grace"))]);
        window.Source.ExpandAll();
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(expectedPositions).Count().IsEqualTo(2);
            await Assert.That(window.FindLeft(window.FindText(0))).IsEqualTo(expectedPositions[0]);
            await Assert.That(window.FindLeft(window.FindText(1))).IsEqualTo(expectedPositions[1]);
        }
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task Row_PointerOverSelectedAndDisabled_TakesTheBrushesOfATreeViewItem(string variantName)
    {
        // Arrange
        var variant = variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light;
        using var window = TreeDataGridWindow.Show([new TreeItem("Ada"), new TreeItem("Grace")], variant: variant);
        var row = window.FindRow(0);
        var indicator = row.GetVisualDescendants().OfType<Rectangle>().Single(rectangle => rectangle.Name == "SelectionIndicator");

        // Act & Assert
        using (Assert.Multiple())
        {
            window.Hover(row);
            await Assert.That(ReadColor(row.Background)).IsEqualTo(FindColor("TreeViewItemBackgroundPointerOver"));
            await Assert.That(indicator.IsVisible).IsFalse();

            window.Click(row);
            await Assert.That(ReadColor(row.Background)).IsEqualTo(FindColor("TreeViewItemBackgroundSelectedPointerOver"));
            await Assert.That(indicator.IsVisible).IsTrue();

            window.Hover(window.FindRow(1));
            await Assert.That(ReadColor(row.Background)).IsEqualTo(FindColor("TreeViewItemBackgroundSelected"));

            window.Grid.IsEnabled = false;
            Dispatcher.UIThread.RunJobs();
            await Assert.That(ReadColor(row.Background)).IsEqualTo(FindColor("TreeViewItemBackgroundSelectedDisabled"));
            await Assert.That(ReadColor(row.Foreground)).IsEqualTo(FindColor("TreeViewItemForegroundSelectedDisabled"));
            await Assert.That(ReadColor(indicator.Fill)).IsEqualTo(FindColor("TabularSurfaceSelectionIndicatorFillDisabled"));
        }

        return;

        Color FindColor(string key)
        {
            return ReadColor((IBrush)window.Grid.FindResource(variant, key)!);
        }
    }

    [Test]
    [Arguments(DensityStyle.Normal)]
    [Arguments(DensityStyle.Compact)]
    public async Task Chevron_Clicked_ExpandsAndCollapsesTheRow(DensityStyle density)
    {
        // Arrange
        using var window = TreeDataGridWindow.Show([new TreeItem("Ada", new TreeItem("Grace")), new TreeItem("Alan")], density);
        var chevron = window.FindChevron(0);

        // Act
        window.Click(chevron);
        var expandedCount = window.Source.Rows.Count;

        window.Click(chevron);
        var collapsedCount = window.Source.Rows.Count;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(expandedCount).IsEqualTo(3);
            await Assert.That(collapsedCount).IsEqualTo(2);
            await Assert.That(chevron.Bounds.Size).IsEqualTo(new Size(24, window.FindRow(0).Bounds.Height));
            await Assert.That(window.FindChevron(1).IsVisible).IsFalse();
        }
    }

    [Test]
    public async Task Header_Clicked_ShowsTheSortDirectionInTheSameColumnWidth()
    {
        // Arrange
        using var window = TreeDataGridWindow.Show([new TreeItem("Grace"), new TreeItem("Ada")]);
        var header = window.Header;
        var sortIcon = header.GetVisualDescendants().OfType<SymbolIcon>().Single();
        var width = header.Bounds.Width;
        var opacity = sortIcon.Opacity;

        // Act
        window.Click(header);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(opacity).IsEqualTo(0);
            await Assert.That(sortIcon.Opacity).IsEqualTo(1);
            await Assert.That(window.FindText(0).Text).IsEqualTo("Ada");
            await Assert.That(header.Bounds.Width).IsEqualTo(width);
        }
    }

    [Test]
    public async Task Focus_TabKey_OutlinesTheHeaderAndTheCell()
    {
        // Arrange
        using var window = TreeDataGridWindow.Show([new TreeItem("Ada")]);

        // Act
        window.Press(Key.Tab);
        var header = window.FindFocusedControl();
        var headerAdorners = CountFocusAdorners(window);

        window.Press(Key.Tab);
        window.Press(Key.Tab);
        var cell = window.FindFocusedControl();
        var cellAdorners = CountFocusAdorners(window);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(header).IsTypeOf<TreeDataGridColumnHeader>();
            await Assert.That(headerAdorners).IsEqualTo(1);
            await Assert.That(cell).IsTypeOf<TreeDataGridCheckBoxCell>();
            await Assert.That(cellAdorners).IsEqualTo(1);
        }
    }

    [Test]
    [Arguments(DensityStyle.Normal)]
    [Arguments(DensityStyle.Compact)]
    public async Task Text_Edited_HasTheSamePosition(DensityStyle density)
    {
        // Arrange
        using var window = TreeDataGridWindow.Show([new TreeItem("Ada")], density);
        var height = window.FindRow(0).Bounds.Height;
        var left = window.FindLeft(window.FindText(0));

        // Act
        window.DoubleClick(window.FindText(0));

        // Assert
        var presenter = window.FindRow(0).GetVisualDescendants().OfType<TextPresenter>().Single();
        using (Assert.Multiple())
        {
            await Assert.That(window.FindLeft(presenter)).IsEqualTo(left);
            await Assert.That(window.FindRow(0).Bounds.Height).IsEqualTo(height);
        }
    }

    [Test]
    public async Task SelectedRow_BranchCollapsedAndExpanded_ShowsTheSelection()
    {
        // Arrange
        using var window = TreeDataGridWindow.Show([new TreeItem("Ada", new TreeItem("Grace"), new TreeItem("Barbara"))]);
        window.Click(window.FindChevron(0));
        window.Click(window.FindText(2));

        // Act
        window.Click(window.FindChevron(0));
        window.Click(window.FindChevron(0));

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(window.Source.RowSelection!.SelectedItem!.Name).IsEqualTo("Barbara");
            await Assert.That(window.FindRow(2).IsSelected).IsTrue();
        }
    }

    [Test]
    public async Task Children_ReplaceThePlaceholderOfAnExpandedRow_ShowInItsPlace()
    {
        // Arrange
        var branch = new TreeItem("Ada", new TreeItem("Loading"));
        using var window = TreeDataGridWindow.Show([branch, new TreeItem("Alan")]);

        window.Click(window.FindChevron(0));
        window.Click(window.FindText(2));

        // Act
        branch.Children.Add(new TreeItem("Grace"));
        branch.Children.Add(new TreeItem("Barbara"));
        branch.Children.RemoveAt(0);
        Dispatcher.UIThread.RunJobs();

        // Assert
        var shownNames = Enumerable.Range(start: 0, window.Source.Rows.Count).Select(index => window.FindText(index).Text!).ToList();
        using (Assert.Multiple())
        {
            await Assert.That(shownNames).IsEquivalentTo(["Ada", "Grace", "Barbara", "Alan"], CollectionOrdering.Matching);
            await Assert.That(window.Source.RowSelection!.SelectedItem!.Name).IsEqualTo("Alan");
            await Assert.That(window.FindRow(3).IsSelected).IsTrue();
        }
    }

    [Test]
    public async Task GridLinesVisibility_All_SeparatesTheRowsAndTheColumns()
    {
        // Arrange
        using var window = TreeDataGridWindow.Show([new TreeItem("Ada"), new TreeItem("Grace")]);
        var height = window.FindRow(0).Bounds.Height;

        // Act
        window.Grid.GridLinesVisibility = TreeDataGridGridLinesVisibility.All;
        Dispatcher.UIThread.RunJobs();

        // Assert
        var row = window.FindRow(0);
        var line = row.GetVisualDescendants().OfType<Rectangle>().Single(rectangle => rectangle.Name == "HorizontalGridLine");
        using (Assert.Multiple())
        {
            await Assert.That(line.IsVisible).IsTrue();
            await Assert.That(ReadLineWidth(columnIndex: 0)).IsEqualTo(1);
            await Assert.That(ReadLineWidth(columnIndex: 1)).IsEqualTo(0).Because("the last column has no neighbor");
            await Assert.That(row.Bounds.Height).IsEqualTo(height);
        }

        return;

        double ReadLineWidth(int columnIndex)
        {
            return ((TreeDataGridCell)row.TryGetCell(columnIndex)!).BorderThickness.Right;
        }
    }

    [Test]
    public async Task AreAlternatingRowsEnabled_True_FillsEverySecondRow()
    {
        // Arrange
        using var window = TreeDataGridWindow.Show([new TreeItem("Ada"), new TreeItem("Grace"), new TreeItem("Barbara")]);

        // Act
        window.Grid.AreAlternatingRowsEnabled = true;
        Dispatcher.UIThread.RunJobs();

        // Assert
        var filledRows = Enumerable.Range(start: 0, count: 3).Where(index => ReadColor(window.FindRow(index).GetVisualDescendants().OfType<Panel>().First().Background).A > 0);
        await Assert.That(filledRows).IsEquivalentTo([1]);
    }

    [Test]
    public async Task ShowSelectionHighlight_False_DrawsTheSelectedRowAsTheOtherRows()
    {
        // Arrange
        using var window = TreeDataGridWindow.Show([new TreeItem("Ada"), new TreeItem("Grace")]);
        window.Grid.ShowSelectionHighlight = false;

        // Act
        window.Click(window.FindText(0));
        window.Hover(window.Header);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(window.FindRow(0).IsSelected).IsTrue();
            await Assert.That(ReadColor(window.FindRow(0).Background)).IsEqualTo(ReadColor(window.FindRow(1).Background));
        }
    }

    private static int CountFocusAdorners(TreeDataGridWindow window)
    {
        return AdornerLayer.GetAdornerLayer(window.Grid)!.Children.Count(adorner => adorner.IsVisible);
    }

    private static Color ReadColor(IBrush? brush)
    {
        return ((ISolidColorBrush)brush!).Color;
    }
}
