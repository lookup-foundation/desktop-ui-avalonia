using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

/// <summary>
///     Represents the view model of the adaptive grid page: the options of the columns example and the XAML of each example.
/// </summary>
[UsedImplicitly]
public sealed partial class AdaptiveGridViewModel : ObservableObject
{
    /// <summary>
    ///     The number of comments of the card example.
    /// </summary>
    private const int CommentCount = 6;

    /// <summary>
    ///     Gets or sets the narrowest width of a column of the columns example in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ColumnsXaml))]
    public partial double MinItemWidth { get; set; } = 160;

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
    ///     Gets or sets the number of tiles in the columns example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ColumnsXaml), nameof(Tiles))]
    public partial int TileCount { get; set; } = 8;

    /// <summary>
    ///     Gets the numbers of the tiles of the columns example.
    /// </summary>
    public IReadOnlyList<int> Tiles => Enumerable.Range(start: 1, TileCount).ToList();

    /// <summary>
    ///     Gets the XAML of the columns example with the current options.
    /// </summary>
    public string ColumnsXaml => XamlSnippet.WriteElement("ui:AdaptiveGrid",
        [
            ("MinItemWidth", TileSnippet.FormatNumber(MinItemWidth)),
            ("ColumnSpacing", TileSnippet.FormatNumber(ColumnSpacing)),
            ("RowSpacing", TileSnippet.FormatNumber(RowSpacing))
        ],
        TileSnippet.WriteTiles(TileCount, _ => [("Height", "48")]));

    /// <summary>
    ///     Gets the comments of the card example, drawn from the sample data.
    /// </summary>
    public IReadOnlyList<Comment> Comments { get; } = SampleFaker.Create().Comments(DateTime.Now, CommentCount);

    /// <summary>
    ///     Gets the XAML of the card example.
    /// </summary>
    /// <remarks>
    ///     The comments come from a collection.
    ///     The XAML places the grid in an items control.
    /// </remarks>
    public string CardsXaml { get; } = XamlSnippet.WriteElement("ItemsControl", [("ItemsSource", "{Binding Comments}")],
        XamlSnippet.WriteElement("ItemsControl.ItemsPanel", [],
            XamlSnippet.WriteElement("ItemsPanelTemplate", [],
                XamlSnippet.WriteElement("ui:AdaptiveGrid", [("MinItemWidth", "200")]))),
        XamlSnippet.WriteElement("ItemsControl.ItemTemplate", [],
            XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "models:Comment")],
                XamlSnippet.WriteElement("ui:Card", [("VerticalAlignment", "Stretch"), ("VerticalContentAlignment", "Top")],
                    XamlSnippet.WriteElement("StackPanel", [("Spacing", "4")],
                        XamlSnippet.WriteElement("TextBlock", [("Theme", "{StaticResource BodyStrongTextBlockStyle}"), ("Text", "{Binding Author}")]),
                        XamlSnippet.WriteElement("TextBlock", [("Text", "{Binding Text}"), ("TextWrapping", "Wrap")]))))));
}
