using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

/// <summary>
///     Represents the view model of the virtualizing wrap panel page: the options of each example and the XAML they produce.
/// </summary>
[UsedImplicitly]
public sealed partial class VirtualizingWrapPanelViewModel : ObservableObject
{
    /// <summary>
    ///     The number of tiles in the long list example.
    /// </summary>
    public const int LongListCount = 10_000;

    /// <summary>
    ///     The number of tiles in the sizes example.
    /// </summary>
    public const int SizedListCount = 500;

    /// <summary>
    ///     The item size choice of the long list example under which the panel measures the tiles.
    /// </summary>
    private const string AutoItemSize = "Auto";

    /// <summary>
    ///     The widths that the tiles of the sizes example take in turn.
    /// </summary>
    private static readonly double[] TileWidths = [48, 96, 64, 128, 80];

    /// <summary>
    ///     The heights that the tiles of the sizes example take in turn.
    /// </summary>
    private static readonly double[] TileHeights = [48, 72, 56, 96];

    /// <summary>
    ///     Gets the orientations the long list example offers.
    /// </summary>
    public IReadOnlyList<Orientation> Orientations { get; } = [Orientation.Horizontal, Orientation.Vertical];

    /// <summary>
    ///     Gets the ways to spread the free space of a line that the long list example offers.
    /// </summary>
    public IReadOnlyList<VirtualizingWrapPanelSpacingMode> SpacingModes { get; } = Enum.GetValues<VirtualizingWrapPanelSpacingMode>();

    /// <summary>
    ///     Gets the buffer lengths before and after the viewport, as multiples of the viewport, that the long list example offers.
    /// </summary>
    public IReadOnlyList<double> CacheLengths { get; } = [0, 0.5, 1, 2];

    /// <summary>
    ///     Gets the fixed sizes of every tile that the long list example offers, as width and height, with <c>Auto</c> for the measured size.
    /// </summary>
    public IReadOnlyList<string> ItemSizes { get; } = [AutoItemSize, "96,48", "64,64"];

    /// <summary>
    ///     Gets the alignments of the tiles in a line that the sizes example offers.
    /// </summary>
    public IReadOnlyList<VirtualizingWrapPanelItemAlignment> ItemAlignments { get; } = Enum.GetValues<VirtualizingWrapPanelItemAlignment>();

    /// <summary>
    ///     Gets the numbers of the tiles of the long list example.
    /// </summary>
    public IReadOnlyList<int> Tiles { get; } = Enumerable.Range(start: 1, LongListCount).ToList();

    /// <summary>
    ///     Gets the tiles of the sizes example, each with its own width and height.
    /// </summary>
    public IReadOnlyList<SizedTile> SizedTiles { get; } = Enumerable.Range(start: 1, SizedListCount)
        .Select(number => new SizedTile
        {
            Number = number,
            Width = TileWidths[(number - 1) % TileWidths.Length],
            Height = TileHeights[(number - 1) % TileHeights.Length]
        })
        .ToList();

    /// <summary>
    ///     Gets or sets the direction in which the long list example fills a line.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LongListXaml), nameof(HorizontalScrollBarVisibility), nameof(VerticalScrollBarVisibility))]
    public partial Orientation Orientation { get; set; } = Orientation.Horizontal;

    /// <summary>
    ///     Gets or sets how the long list example spreads the free space of a line.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LongListXaml))]
    public partial VirtualizingWrapPanelSpacingMode SpacingMode { get; set; } = VirtualizingWrapPanelSpacingMode.Uniform;

    /// <summary>
    ///     Gets or sets a value indicating whether the tiles of the long list example stretch to fill a line.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LongListXaml))]
    public partial bool IsItemStretchingEnabled { get; set; }

    /// <summary>
    ///     Gets or sets the buffer that the long list example creates before and after the viewport, as a multiple of the viewport.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LongListXaml))]
    public partial double CacheLength { get; set; } = 1;

    /// <summary>
    ///     Gets or sets the fixed size of every tile of the long list example, as width and height, or <c>Auto</c> for the measured size.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LongListXaml), nameof(ItemSize))]
    public partial string ItemSizeChoice { get; set; } = AutoItemSize;

    /// <summary>
    ///     Gets or sets a value indicating whether the long list example divides each line by the number of tiles that fit in it.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LongListXaml))]
    public partial bool IsGridLayoutEnabled { get; set; } = true;

    /// <summary>
    ///     Gets the fixed size of every tile of the long list example, or an empty size for the measured size.
    /// </summary>
    public Size ItemSize => ItemSizeChoice == AutoItemSize ? default : Size.Parse(ItemSizeChoice);

    /// <summary>
    ///     Gets or sets how the sizes example places the tiles in a line.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SizesXaml))]
    public partial VirtualizingWrapPanelItemAlignment ItemAlignment { get; set; } = VirtualizingWrapPanelItemAlignment.Start;

    /// <summary>
    ///     Gets the visibility of the horizontal scroll bar of the long list example: a vertical panel wraps into columns and scrolls sideways.
    /// </summary>
    public ScrollBarVisibility HorizontalScrollBarVisibility => Orientation == Orientation.Vertical ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled;

    /// <summary>
    ///     Gets the visibility of the vertical scroll bar of the long list example: a horizontal panel wraps into rows and scrolls down.
    /// </summary>
    public ScrollBarVisibility VerticalScrollBarVisibility => Orientation == Orientation.Horizontal ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled;

    /// <summary>
    ///     Gets the XAML of the long list example with the current options.
    /// </summary>
    public string LongListXaml => WriteList(nameof(Tiles),
        [
            ("ScrollViewer.HorizontalScrollBarVisibility", Orientation == Orientation.Vertical ? nameof(ScrollBarVisibility.Auto) : null),
            ("ScrollViewer.VerticalScrollBarVisibility", Orientation == Orientation.Vertical ? nameof(ScrollBarVisibility.Disabled) : null)
        ],
        [
            XamlSnippet.Attribute("Orientation", Orientation, Orientation.Horizontal),
            XamlSnippet.Attribute("ItemSize", ItemSizeChoice, AutoItemSize),
            XamlSnippet.Attribute("SpacingMode", SpacingMode, VirtualizingWrapPanelSpacingMode.Uniform),
            XamlSnippet.Attribute("IsItemStretchingEnabled", IsItemStretchingEnabled, defaultValue: false),
            XamlSnippet.Attribute("IsGridLayoutEnabled", IsGridLayoutEnabled, defaultValue: true),
            ("CacheLength", TileSnippet.FormatNumber(CacheLength))
        ]);

    /// <summary>
    ///     Gets the XAML of the sizes example with the current options.
    /// </summary>
    public string SizesXaml => WriteList(nameof(SizedTiles), [],
    [
        ("IsVariableItemSizeEnabled", "True"),
        XamlSnippet.Attribute("ItemAlignment", ItemAlignment, VirtualizingWrapPanelItemAlignment.Start)
    ]);

    private static string WriteList(string itemsSource, IEnumerable<(string Name, string? Value)> listAttributes, IEnumerable<(string Name, string? Value)> panelAttributes)
    {
        return XamlSnippet.WriteElement("ui:VirtualizingItemsControl", [("Height", "240"), ("ItemsSource", $"{{Binding {itemsSource}}}"), .. listAttributes],
            XamlSnippet.WriteElement("ui:VirtualizingItemsControl.ItemsPanel", [],
                XamlSnippet.WriteElement("ItemsPanelTemplate", [],
                    XamlSnippet.WriteElement("ui:VirtualizingWrapPanel", panelAttributes))));
    }
}
