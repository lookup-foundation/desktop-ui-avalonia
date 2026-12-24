using Avalonia.Controls;
using Avalonia.Layout;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

/// <summary>
///     Represents the view model of the wrap panel page: the options of each example and the XAML they produce.
/// </summary>
[UsedImplicitly]
public sealed partial class WrapPanelViewModel : ObservableObject
{
    /// <summary>
    ///     The number of tiles of the cell example.
    /// </summary>
    public const int CellTileCount = 8;

    /// <summary>
    ///     The size of a tile of the wrap example across the lines.
    /// </summary>
    private const double TileThickness = 48;

    /// <summary>
    ///     The height of the panel of the wrap example in the vertical orientation, at which the columns wrap.
    /// </summary>
    private const double VerticalPanelHeight = 200;

    /// <summary>
    ///     The lengths that the tiles of the wrap example take in turn along the lines.
    /// </summary>
    private static readonly double[] TileLengths = [48, 96, 64, 128, 80];

    /// <summary>
    ///     Gets the orientations the wrap example offers.
    /// </summary>
    public IReadOnlyList<Orientation> Orientations { get; } = [Orientation.Horizontal, Orientation.Vertical];

    /// <summary>
    ///     Gets the alignments of the tiles in a line that the wrap example offers.
    /// </summary>
    public IReadOnlyList<WrapPanelItemsAlignment> ItemsAlignments { get; } = Enum.GetValues<WrapPanelItemsAlignment>();

    /// <summary>
    ///     Gets or sets the direction in which the wrap example fills a line.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(WrapXaml), nameof(Tiles), nameof(PanelHeight))]
    public partial Orientation Orientation { get; set; } = Orientation.Horizontal;

    /// <summary>
    ///     Gets or sets the space between the tiles of a line of the wrap example in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(WrapXaml))]
    public partial double ItemSpacing { get; set; } = 8;

    /// <summary>
    ///     Gets or sets the space between the lines of the wrap example in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(WrapXaml))]
    public partial double LineSpacing { get; set; } = 8;

    /// <summary>
    ///     Gets or sets how the wrap example places the tiles in a line.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(WrapXaml))]
    public partial WrapPanelItemsAlignment ItemsAlignment { get; set; } = WrapPanelItemsAlignment.Start;

    /// <summary>
    ///     Gets or sets the number of tiles in the wrap example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(WrapXaml), nameof(Tiles))]
    public partial int TileCount { get; set; } = 12;

    /// <summary>
    ///     Gets or sets the width of every cell of the cell example in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CellXaml))]
    public partial double ItemWidth { get; set; } = 96;

    /// <summary>
    ///     Gets or sets the height of every cell of the cell example in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CellXaml))]
    public partial double ItemHeight { get; set; } = 48;

    /// <summary>
    ///     Gets the tiles of the wrap example, each with its own length along the line.
    /// </summary>
    public IReadOnlyList<SizedTile> Tiles => Enumerable.Range(start: 1, TileCount)
        .Select(CreateTile)
        .ToList();

    /// <summary>
    ///     Gets the numbers of the tiles of the cell example.
    /// </summary>
    public IReadOnlyList<int> CellTiles { get; } = Enumerable.Range(start: 1, CellTileCount).ToList();

    /// <summary>
    ///     Gets the height of the wrap example in pixels.
    /// </summary>
    /// <value>
    ///     A vertical panel has a fixed height to wrap at.
    ///     A horizontal panel takes the height of its lines.
    /// </value>
    public double PanelHeight => Orientation == Orientation.Vertical ? VerticalPanelHeight : double.NaN;

    /// <summary>
    ///     Gets the XAML of the wrap example with the current options.
    /// </summary>
    public string WrapXaml => XamlSnippet.WriteElement("WrapPanel",
        [
            ("Height", Orientation == Orientation.Vertical ? TileSnippet.FormatNumber(VerticalPanelHeight) : null),
            XamlSnippet.Attribute("Orientation", Orientation, Orientation.Horizontal),
            ("ItemSpacing", TileSnippet.FormatNumber(ItemSpacing)),
            ("LineSpacing", TileSnippet.FormatNumber(LineSpacing)),
            XamlSnippet.Attribute("ItemsAlignment", ItemsAlignment, WrapPanelItemsAlignment.Start)
        ],
        Tiles.Select(tile => TileSnippet.WriteTile(tile.Number,
        [
            ("Width", TileSnippet.FormatNumber(tile.Width)),
            ("Height", TileSnippet.FormatNumber(tile.Height))
        ])));

    /// <summary>
    ///     Gets the XAML of the cell example with the current cell size.
    /// </summary>
    public string CellXaml => XamlSnippet.WriteElement("WrapPanel",
        [
            ("ItemWidth", TileSnippet.FormatNumber(ItemWidth)),
            ("ItemHeight", TileSnippet.FormatNumber(ItemHeight)),
            ("ItemSpacing", "8"),
            ("LineSpacing", "8")
        ],
        TileSnippet.WriteTiles(CellTileCount, _ => []));

    private SizedTile CreateTile(int number)
    {
        var length = TileLengths[(number - 1) % TileLengths.Length];

        return new SizedTile
        {
            Number = number,
            Width = Orientation == Orientation.Horizontal ? length : TileThickness,
            Height = Orientation == Orientation.Horizontal ? TileThickness : length
        };
    }
}
