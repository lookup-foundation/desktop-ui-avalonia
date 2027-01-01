using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

/// <summary>
///     Represents the view model of the grid page: the options of each example and the XAML they produce.
/// </summary>
[UsedImplicitly]
public sealed partial class GridViewModel : ObservableObject
{
    /// <summary>
    ///     The number of rows of the placement example.
    /// </summary>
    public const int PlacementRowCount = 3;

    /// <summary>
    ///     The number of columns of the placement example.
    /// </summary>
    public const int PlacementColumnCount = 4;

    /// <summary>
    ///     Gets the column widths the columns example offers: one that fits the content, one in pixels, and two shares of the free space.
    /// </summary>
    public IReadOnlyList<string> ColumnWidths { get; } = ["Auto", "64", "*", "2*"];

    /// <summary>
    ///     Gets or sets the width of the first column of the columns example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ColumnsXaml), nameof(FirstColumnLength))]
    public partial string FirstColumnWidth { get; set; } = "Auto";

    /// <summary>
    ///     Gets or sets the width of the second column of the columns example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ColumnsXaml), nameof(SecondColumnLength))]
    public partial string SecondColumnWidth { get; set; } = "*";

    /// <summary>
    ///     Gets or sets the width of the third column of the columns example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ColumnsXaml), nameof(ThirdColumnLength))]
    public partial string ThirdColumnWidth { get; set; } = "2*";

    /// <summary>
    ///     Gets or sets the space between the columns of the columns example in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ColumnsXaml))]
    public partial double ColumnSpacing { get; set; } = 8;

    /// <summary>
    ///     Gets or sets the space between the rows of the columns example in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ColumnsXaml))]
    public partial double RowSpacing { get; set; } = 8;

    /// <summary>
    ///     Gets or sets a value indicating whether the columns example draws the lines between its cells.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ColumnsXaml))]
    public partial bool ShouldShowGridLines { get; set; }

    /// <summary>
    ///     Gets or sets the row of the tile of the placement example, counted from 0.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PlacementXaml))]
    public partial int TileRow { get; set; }

    /// <summary>
    ///     Gets or sets the column of the tile of the placement example, counted from 0.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PlacementXaml))]
    public partial int TileColumn { get; set; } = 1;

    /// <summary>
    ///     Gets or sets the number of rows the tile of the placement example covers.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PlacementXaml))]
    public partial int TileRowSpan { get; set; } = 1;

    /// <summary>
    ///     Gets or sets the number of columns the tile of the placement example covers.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PlacementXaml))]
    public partial int TileColumnSpan { get; set; } = 2;

    /// <summary>
    ///     Gets the width of the first column of the columns example.
    /// </summary>
    public GridLength FirstColumnLength => GridLength.Parse(FirstColumnWidth);

    /// <summary>
    ///     Gets the width of the second column of the columns example.
    /// </summary>
    public GridLength SecondColumnLength => GridLength.Parse(SecondColumnWidth);

    /// <summary>
    ///     Gets the width of the third column of the columns example.
    /// </summary>
    public GridLength ThirdColumnLength => GridLength.Parse(ThirdColumnWidth);

    /// <summary>
    ///     Gets the XAML of the columns example with the current options.
    /// </summary>
    public string ColumnsXaml => XamlSnippet.WriteElement("Grid",
        [
            ("ColumnDefinitions", string.Join(separator: ',', FirstColumnWidth, SecondColumnWidth, ThirdColumnWidth)),
            ("RowDefinitions", "Auto,Auto"),
            ("ColumnSpacing", TileSnippet.FormatNumber(ColumnSpacing)),
            ("RowSpacing", TileSnippet.FormatNumber(RowSpacing)),
            XamlSnippet.Attribute("ShowGridLines", ShouldShowGridLines, defaultValue: false)
        ],
        TileSnippet.WriteTiles(count: 6, number => GetCellAttributes((number - 1) / 3, (number - 1) % 3)));

    /// <summary>
    ///     Gets the XAML of the placement example with the current cell and spans of the tile.
    /// </summary>
    public string PlacementXaml => XamlSnippet.WriteElement("Grid",
        [
            ("Height", "184"),
            ("ColumnDefinitions", string.Join(separator: ',', Enumerable.Repeat("*", PlacementColumnCount))),
            ("RowDefinitions", string.Join(separator: ',', Enumerable.Repeat("*", PlacementRowCount))),
            ("ColumnSpacing", "4"),
            ("RowSpacing", "4")
        ],
        TileSnippet.WriteTile(number: 1,
        [
            XamlSnippet.Attribute("Grid.Row", TileRow, defaultValue: 0),
            XamlSnippet.Attribute("Grid.RowSpan", TileRowSpan, defaultValue: 1),
            XamlSnippet.Attribute("Grid.Column", TileColumn, defaultValue: 0),
            XamlSnippet.Attribute("Grid.ColumnSpan", TileColumnSpan, defaultValue: 1)
        ]));

    private static (string Name, string? Value)[] GetCellAttributes(int row, int column)
    {
        return
        [
            XamlSnippet.Attribute("Grid.Row", row, defaultValue: 0),
            XamlSnippet.Attribute("Grid.Column", column, defaultValue: 0)
        ];
    }
}
