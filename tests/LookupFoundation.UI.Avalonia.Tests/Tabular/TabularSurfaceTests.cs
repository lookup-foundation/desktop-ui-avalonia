using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Tabular;

[TestExecutor<HeadlessTestExecutor>]
public sealed class TabularSurfaceTests
{
    [Test]
    [Arguments(DensityStyle.Normal, 32d)]
    [Arguments(DensityStyle.Compact, 24d)]
    public async Task RowHeight_EachDensity_IsTheSameInTheTableViewAndTheDataGrid(DensityStyle density, double expectedHeight)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var items = TabularFixtures.CreateItems();
        var tableView = TabularFixtures.CreateTableView(items);
        var dataGrid = TabularFixtures.CreateDataGrid(items);

        theme.DensityStyle = density;

        // Act
        var window = TabularFixtures.Show(new StackPanel { Children = { tableView, dataGrid } });

        // Assert
        try
        {
            using (Assert.Multiple())
            {
                await Assert.That(tableView.ContainerFromIndex(0)!.Bounds.Height).IsEqualTo(expectedHeight);
                await Assert.That(TabularFixtures.Find<DataGridRow>(dataGrid).Bounds.Height).IsEqualTo(expectedHeight);
                await Assert.That(TabularFixtures.FindPart<Panel>(tableView, "PART_HeaderRow").Bounds.Height).IsEqualTo(expectedHeight)
                    .Because("the header row has the row height with its grid line inside it");

                await Assert.That(TabularFixtures.FindPart<DataGridColumnHeadersPresenter>(dataGrid, "PART_ColumnHeadersPresenter").Bounds.Height).IsEqualTo(expectedHeight);
            }
        }
        finally
        {
            window.Close();
            theme.DensityStyle = DensityStyle.Normal;
        }
    }

    [Test]
    public async Task RowHeight_DensityChangesWhileShown_FollowsTheDensityInBothControls()
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var items = TabularFixtures.CreateItems();
        var tableView = TabularFixtures.CreateTableView(items);
        var dataGrid = TabularFixtures.CreateDataGrid(items);
        var window = TabularFixtures.Show(new StackPanel { Children = { tableView, dataGrid } });

        // Act
        theme.DensityStyle = DensityStyle.Compact;
        Dispatcher.UIThread.RunJobs();

        // Assert
        try
        {
            using (Assert.Multiple())
            {
                await Assert.That(tableView.ContainerFromIndex(0)!.Bounds.Height).IsEqualTo(24d);
                await Assert.That(TabularFixtures.Find<DataGridRow>(dataGrid).Bounds.Height).IsEqualTo(24d);
            }
        }
        finally
        {
            window.Close();
            theme.DensityStyle = DensityStyle.Normal;
        }
    }

    [Test]
    public async Task ColumnHeader_BothControls_ShowsSemiboldBodyTextInTheSecondaryTextColor()
    {
        // Arrange
        var items = TabularFixtures.CreateItems();
        var tableView = TabularFixtures.CreateTableView(items);
        var dataGrid = TabularFixtures.CreateDataGrid(items);

        // Act
        var window = TabularFixtures.Show(new StackPanel { Children = { tableView, dataGrid } });
        var secondaryText = ((ISolidColorBrush)window.FindResource("TextFillColorSecondaryBrush")!).Color;
        var tableHeader = TabularFixtures.Find<TableViewColumnHeader>(tableView);
        var gridHeader = TabularFixtures.FindPart<DataGridColumnHeadersPresenter>(dataGrid, "PART_ColumnHeadersPresenter").Children.OfType<DataGridColumnHeader>().First();

        // Assert
        using (Assert.Multiple())
        {
            foreach (var header in new TemplatedControl[] { tableHeader, gridHeader })
            {
                await Assert.That(header.FontWeight).IsEqualTo(FontWeight.SemiBold);
                await Assert.That(header.FontSize).IsEqualTo(13d);
                await Assert.That(((ISolidColorBrush)header.Foreground!).Color).IsEqualTo(secondaryText);
            }
        }

        window.Close();
    }

    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task SelectedRow_BothVariants_PaintsTheNeutralFillAndThePillInBothControls(string variantName)
    {
        // Arrange
        var items = TabularFixtures.CreateItems();
        var tableView = TabularFixtures.CreateTableView(items);
        var dataGrid = TabularFixtures.CreateDataGrid(items);
        var window = TabularFixtures.Show(new StackPanel { Children = { tableView, dataGrid } }, variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light);

        // Act
        tableView.SelectedIndex = 0;
        dataGrid.SelectedIndex = 0;
        Dispatcher.UIThread.RunJobs();

        var selectedFill = ((ISolidColorBrush)window.FindResource(window.ActualThemeVariant, "SubtleFillColorSecondaryBrush")!).Color;
        var pill = ((ISolidColorBrush)window.FindResource(window.ActualThemeVariant, "TabularSurfaceSelectionIndicatorFill")!).Color;
        var tableRow = tableView.ContainerFromIndex(0)!;
        var gridRow = TabularFixtures.Find<DataGridRow>(dataGrid);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(((ISolidColorBrush)TabularFixtures.FindPart<Border>(tableRow, "RootBorder").Background!).Color).IsEqualTo(selectedFill);
            await Assert.That(((ISolidColorBrush)TabularFixtures.FindPart<Rectangle>(gridRow, "BackgroundRectangle").Fill!).Color).IsEqualTo(selectedFill);
            await Assert.That(((ISolidColorBrush)TabularFixtures.FindPart<Rectangle>(tableRow, "PART_SelectionIndicator").Fill!).Color).IsEqualTo(pill);
            await Assert.That(((ISolidColorBrush)TabularFixtures.FindPart<Rectangle>(gridRow, "SelectionIndicator").Fill!).Color).IsEqualTo(pill);
        }

        window.Close();
    }
}
