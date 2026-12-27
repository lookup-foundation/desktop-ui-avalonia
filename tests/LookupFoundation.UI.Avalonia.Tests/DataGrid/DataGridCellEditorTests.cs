using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.DataGrid;

[TestExecutor<HeadlessTestExecutor>]
public sealed class DataGridCellEditorTests
{
    /// <summary>
    ///     The thickness of the grid line under a row.
    /// </summary>
    private const double GridLine = 1;

    [Test]
    [MatrixDataSource]
    public async Task RowHeight_CellInEdit_GrowsOnlyByTheGridLine(
        [Matrix("Text", "MaskedText", "AutoComplete", "ComboBox", "Hyperlink", "ToggleButton", "Numeric", "DatePicker", "TimePicker")] string columnName,
        [Matrix(DensityStyle.Normal, DensityStyle.Compact)] DensityStyle density)
    {
        // Arrange
        ThemeLookup.FindTheme(Application.Current!).DensityStyle = density;
        var column = CreateColumn(columnName);
        var dataGrid = new global::Avalonia.Controls.DataGrid { ItemsSource = new[] { new Delivery() }, Columns = { column } };
        var window = DataGridFixtures.Show(dataGrid);
        var row = DataGridFixtures.Find<DataGridRow>(dataGrid);
        var restHeight = row.Bounds.Height;

        // Act
        dataGrid.SelectedIndex = 0;
        dataGrid.CurrentColumn = column;
        dataGrid.Focus();
        var isEditing = dataGrid.BeginEdit();
        Dispatcher.UIThread.RunJobs();

        // Assert
        var rowHeight = density == DensityStyle.Compact ? 24d : 32d;
        using (Assert.Multiple())
        {
            await Assert.That(isEditing).IsTrue();
            await Assert.That(restHeight).IsBetween(rowHeight, rowHeight + GridLine);
            await Assert.That(row.Bounds.Height).IsBetween(rowHeight, rowHeight + GridLine);
        }

        window.Close();
    }

    private static DataGridColumn CreateColumn(string columnName)
    {
        return columnName switch
        {
            "Text" => new DataGridTextColumn { Binding = CompiledBinding.Create((Delivery delivery) => delivery.City) },
            "MaskedText" => new DataGridMaskedTextColumn { Binding = CompiledBinding.Create((Delivery delivery) => delivery.City) },
            "AutoComplete" => new DataGridAutoCompleteColumn { Binding = CompiledBinding.Create((Delivery delivery) => delivery.City), ItemsSource = new[] { "Lisbon", "Oslo" } },
            "ComboBox" => new DataGridComboBoxColumn { SelectedItemBinding = CompiledBinding.Create((Delivery delivery) => delivery.City), ItemsSource = new[] { "Lisbon", "Oslo" } },
            "Hyperlink" => new DataGridHyperlinkColumn { Binding = CompiledBinding.Create((Delivery delivery) => delivery.City) },
            "ToggleButton" => new DataGridToggleButtonColumn { Binding = CompiledBinding.Create((Delivery delivery) => delivery.IsExpress) },
            "Numeric" => new DataGridNumericColumn { Binding = CompiledBinding.Create((Delivery delivery) => delivery.Boxes) },
            "DatePicker" => new DataGridDatePickerColumn { Binding = CompiledBinding.Create((Delivery delivery) => delivery.Date) },
            "TimePicker" => new DataGridTimePickerColumn { Binding = CompiledBinding.Create((Delivery delivery) => delivery.Time) },
            _ => throw new ArgumentOutOfRangeException(nameof(columnName), columnName, message: null)
        };
    }

    /// <summary>
    ///     Represents an item with a value for each column type.
    /// </summary>
    private sealed class Delivery
    {
        public string City { get; set; } = "Lisbon";

        public decimal? Boxes { get; set; } = 3;

        public DateTime? Date { get; set; } = new DateTime(2026, 3, 14);

        public TimeSpan? Time { get; set; } = new TimeSpan(9, 30, 0);

        public bool IsExpress { get; set; } = true;
    }
}
