using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

/// <summary>
///     Represents the view model of the uniform grid page: the options of each example and the XAML they produce.
/// </summary>
[UsedImplicitly]
public sealed partial class UniformGridViewModel : ObservableObject
{
    /// <summary>
    ///     The number of days of the month of the calendar example.
    /// </summary>
    public const int DayCount = 30;

    /// <summary>
    ///     The number of days in a week, the columns of the calendar example.
    /// </summary>
    public const int WeekLength = 7;

    /// <summary>
    ///     Gets the short names of the weekdays above the columns of the calendar example, from Monday.
    /// </summary>
    public IReadOnlyList<string> Weekdays { get; } = ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"];

    /// <summary>
    ///     Gets the days of the month of the calendar example.
    /// </summary>
    public IReadOnlyList<int> Days { get; } = Enumerable.Range(start: 1, DayCount).ToList();

    /// <summary>
    ///     Gets or sets the number of rows of the cells example.
    /// </summary>
    /// <value>0 lets the grid pick the number of rows that fits every tile.</value>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CellsXaml))]
    public partial int Rows { get; set; }

    /// <summary>
    ///     Gets or sets the number of columns of the cells example.
    /// </summary>
    /// <value>0 lets the grid pick the number of columns that fits every tile.</value>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CellsXaml))]
    public partial int Columns { get; set; } = 4;

    /// <summary>
    ///     Gets or sets the space between the columns of the cells example in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CellsXaml))]
    public partial double ColumnSpacing { get; set; } = 8;

    /// <summary>
    ///     Gets or sets the space between the rows of the cells example in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CellsXaml))]
    public partial double RowSpacing { get; set; } = 8;

    /// <summary>
    ///     Gets or sets the number of tiles in the cells example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CellsXaml), nameof(Tiles))]
    public partial int TileCount { get; set; } = 6;

    /// <summary>
    ///     Gets or sets the column of the first day of the calendar example, counted from 0 for Monday.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CalendarXaml))]
    public partial int FirstColumn { get; set; } = 2;

    /// <summary>
    ///     Gets the numbers of the tiles of the cells example.
    /// </summary>
    public IReadOnlyList<int> Tiles => Enumerable.Range(start: 1, TileCount).ToList();

    /// <summary>
    ///     Gets the XAML of the cells example with the current options.
    /// </summary>
    public string CellsXaml => XamlSnippet.WriteElement("UniformGrid",
        [
            XamlSnippet.Attribute("Rows", Rows, defaultValue: 0),
            XamlSnippet.Attribute("Columns", Columns, defaultValue: 0),
            ("ColumnSpacing", TileSnippet.FormatNumber(ColumnSpacing)),
            ("RowSpacing", TileSnippet.FormatNumber(RowSpacing))
        ],
        TileSnippet.WriteTiles(TileCount, _ => [("Height", "48")]));

    /// <summary>
    ///     Gets the XAML of the calendar example with the current first column.
    /// </summary>
    /// <remarks>
    ///     The days come from a collection.
    ///     The XAML places the grid in an items control.
    /// </remarks>
    public string CalendarXaml => XamlSnippet.WriteElement("ItemsControl", [("ItemsSource", "{Binding Days}")],
        XamlSnippet.WriteElement("ItemsControl.ItemsPanel", [],
            XamlSnippet.WriteElement("ItemsPanelTemplate", [],
                XamlSnippet.WriteElement("UniformGrid",
                [
                    ("Columns", TileSnippet.FormatNumber(WeekLength)),
                    XamlSnippet.Attribute("FirstColumn", FirstColumn, defaultValue: 0),
                    ("ColumnSpacing", "4"),
                    ("RowSpacing", "4")
                ]))));
}
