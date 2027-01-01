using System.Collections;
using System.ComponentModel;
using System.Reflection;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.VisualTree;
using TUnit.Assertions.Enums;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.DataGrid;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class DataGridColumnSortTests
{
    [Test]
    [Arguments(0)]
    [Arguments(1)]
    public async Task ColumnsAdd_ColumnWithSortDirection_SortsTheItemsAfterTheColumnTakesItsDisplayIndex(int precedingColumnCount)
    {
        // Arrange
        var view = new DataGridCollectionView(new List<City> { new("Oslo", "Norway"), new("Bergen", "Norway") });
        var dataGrid = new global::Avalonia.Controls.DataGrid { ItemsSource = view };
        for (var index = 0; index < precedingColumnCount; index++)
        {
            dataGrid.Columns.Add(new DataGridTextColumn { Header = "Country", Binding = new Binding(nameof(City.Country)) });
        }

        var columnCountsWhileSorting = new List<(int Columns, int DisplayIndexes)>();
        view.CollectionChanged += (_, _) => columnCountsWhileSorting.Add(ReadColumnCounts(dataGrid));

        // Act
        dataGrid.Columns.Add(new DataGridTextColumn
        {
            Header = "City",
            Binding = new Binding(nameof(City.Name)),
            SortDirection = ListSortDirection.Ascending
        });

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(view.Cast<City>().Select(city => city.Name)).IsEquivalentTo(["Bergen", "Oslo"], CollectionOrdering.Matching);
            await Assert.That(columnCountsWhileSorting).IsNotEmpty();
            await Assert.That(columnCountsWhileSorting.All(counts => counts.Columns == counts.DisplayIndexes)).IsTrue()
                .Because("ProDataGrid pull request 439 applies the declared sort of a column after the column takes its display index: a debug build asserts that the display index map has an entry for every column when the grid reads the columns by display index during a sort");
        }
    }

    [Test]
    [Arguments(ListSortDirection.Ascending, ":sortascending")]
    [Arguments(ListSortDirection.Descending, ":sortdescending")]
    public async Task Show_ColumnDeclaredWithSortDirection_MarksTheHeaderWithTheDirection(ListSortDirection direction, string expectedPseudoClass)
    {
        // Arrange
        var dataGrid = new global::Avalonia.Controls.DataGrid
        {
            ItemsSource = new List<City> { new("Oslo", "Norway"), new("Bergen", "Norway") },
            Columns =
            {
                new DataGridTextColumn
                {
                    Header = "City",
                    Binding = new Binding(nameof(City.Name)),
                    SortDirection = direction
                }
            }
        };

        // Act
        var window = DataGridFixtures.Show(dataGrid);

        // Assert
        var header = dataGrid.GetVisualDescendants().OfType<DataGridColumnHeader>().Single(columnHeader => Equals(columnHeader.Content, "City"));
        var isMarked = header.Classes.Contains(expectedPseudoClass);
        window.Close();
        await Assert.That(isMarked).IsTrue();
    }

    /// <summary>
    ///     Reads the number of columns of the grid and the number of entries of its display index map.
    /// </summary>
    /// <remarks>A debug build of the grid asserts that the display index map has an entry for every column.</remarks>
    private static (int Columns, int DisplayIndexes) ReadColumnCounts(global::Avalonia.Controls.DataGrid dataGrid)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;

        var columns = typeof(global::Avalonia.Controls.DataGrid).GetProperty("ColumnsInternal", flags)!.GetValue(dataGrid)!;
        var items = (ICollection)columns.GetType().GetProperty("ItemsInternal", flags)!.GetValue(columns)!;
        var displayIndexes = (ICollection)columns.GetType().GetProperty("DisplayIndexMap", flags)!.GetValue(columns)!;

        return (items.Count, displayIndexes.Count);
    }

    private sealed record City(
        string Name,
        [property: UsedImplicitly(Reason = "The binding of the country column reads the property")]
        string Country);
}
