using System.Globalization;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using Humanizer;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

/// <summary>
///     Represents the view model of the grid splitter page: the options of each example, the XAML they produce, and the sizes the splitters report.
/// </summary>
[UsedImplicitly]
public sealed partial class GridSplitterViewModel : ObservableObject
{
    /// <summary>
    ///     The width of the left column and the height of the top row before a person drags a splitter, in pixels.
    /// </summary>
    private const double InitialLength = 160;

    /// <summary>
    ///     Gets the drag steps of the splitter between the columns, in pixels.
    /// </summary>
    public IReadOnlyList<double> DragIncrements { get; } = [1, 10, 40];

    /// <summary>
    ///     Gets or sets the width of the left column that the splitter between the columns changes.
    /// </summary>
    [ObservableProperty]
    public partial GridLength LeftColumnWidth { get; set; } = new(InitialLength);

    /// <summary>
    ///     Gets or sets a value indicating whether the splitter between the columns shows a preview line and resizes on release.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ColumnsXaml))]
    public partial bool ShowsPreview { get; set; }

    /// <summary>
    ///     Gets or sets the drag step of the splitter between the columns, in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ColumnsXaml))]
    public partial double DragIncrement { get; set; } = 1;

    /// <summary>
    ///     Gets or sets the height of the top row that the splitter between the rows changes.
    /// </summary>
    [ObservableProperty]
    public partial GridLength TopRowHeight { get; set; } = new(InitialLength / 2);

    /// <summary>
    ///     Gets the line under the columns example that states the width of the left column.
    /// </summary>
    /// <value>An empty string until the first resize.</value>
    [ObservableProperty]
    public partial string ColumnsOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the line under the rows example that states the height of the top row.
    /// </summary>
    /// <value>An empty string until the first resize.</value>
    [ObservableProperty]
    public partial string RowsOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the XAML of the columns example with the current options.
    /// </summary>
    public string ColumnsXaml => XamlSnippet.WriteElement("Grid", [("Height", "160")],
        XamlSnippet.WriteElement("Grid.ColumnDefinitions", [],
            XamlSnippet.WriteElement("ColumnDefinition", [("Width", FormatLength(InitialLength)), ("MinWidth", "80")]),
            XamlSnippet.WriteElement("ColumnDefinition", [("Width", "Auto")]),
            XamlSnippet.WriteElement("ColumnDefinition", [("Width", "*"), ("MinWidth", "80")])),
        XamlSnippet.WriteElement("TextBlock", [("Text", "Folders")]),
        XamlSnippet.WriteElement("GridSplitter",
        [
            ("Grid.Column", "1"),
            XamlSnippet.Attribute("ShowsPreview", ShowsPreview, defaultValue: false),
            ("DragIncrement", DragIncrement > 1 ? FormatLength(DragIncrement) : null)
        ]),
        XamlSnippet.WriteElement("TextBlock", [("Grid.Column", "2"), ("Text", "Files")]));

    /// <summary>
    ///     Gets the XAML of the rows example.
    /// </summary>
    public string RowsXaml { get; } = XamlSnippet.WriteElement("Grid", [("Height", "240")],
        XamlSnippet.WriteElement("Grid.RowDefinitions", [],
            XamlSnippet.WriteElement("RowDefinition", [("Height", FormatLength(InitialLength / 2)), ("MinHeight", "48")]),
            XamlSnippet.WriteElement("RowDefinition", [("Height", "Auto")]),
            XamlSnippet.WriteElement("RowDefinition", [("Height", "*"), ("MinHeight", "48")])),
        XamlSnippet.WriteElement("TextBlock", [("Text", "Messages")]),
        XamlSnippet.WriteElement("GridSplitter", [("Grid.Row", "1"), ("ResizeDirection", "Rows")]),
        XamlSnippet.WriteElement("TextBlock", [("Grid.Row", "2"), ("Text", "Reading pane")]));

    private static string FormatLength(double length)
    {
        return length.ToString(CultureInfo.InvariantCulture);
    }

    partial void OnLeftColumnWidthChanged(GridLength value)
    {
        ColumnsOutput = $"Left column: {"pixel".ToQuantity((int)Math.Round(value.Value))}";
    }

    partial void OnTopRowHeightChanged(GridLength value)
    {
        RowsOutput = $"Top row: {"pixel".ToQuantity((int)Math.Round(value.Value))}";
    }
}
