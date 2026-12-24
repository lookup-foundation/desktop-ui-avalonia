using Avalonia.Layout;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

/// <summary>
///     Represents the view model of the stack panel page: the options of each example and the XAML they produce.
/// </summary>
[UsedImplicitly]
public sealed partial class StackPanelViewModel : ObservableObject
{
    /// <summary>
    ///     Gets the orientations the row example offers.
    /// </summary>
    public IReadOnlyList<Orientation> Orientations { get; } = [Orientation.Horizontal, Orientation.Vertical];

    /// <summary>
    ///     Gets the horizontal alignments of the tiles the stretch example offers.
    /// </summary>
    public IReadOnlyList<HorizontalAlignment> Alignments { get; } = [HorizontalAlignment.Stretch, HorizontalAlignment.Left, HorizontalAlignment.Center, HorizontalAlignment.Right];

    /// <summary>
    ///     Gets or sets the direction in which the row example stacks its tiles.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StackXaml))]
    public partial Orientation Orientation { get; set; } = Orientation.Horizontal;

    /// <summary>
    ///     Gets or sets the space between the tiles of the row example in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StackXaml))]
    public partial double Spacing { get; set; } = 8;

    /// <summary>
    ///     Gets or sets the number of tiles in the row example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StackXaml), nameof(Tiles))]
    public partial int TileCount { get; set; } = 4;

    /// <summary>
    ///     Gets or sets the horizontal alignment of the tiles of the stretch example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StretchXaml))]
    public partial HorizontalAlignment TileAlignment { get; set; } = HorizontalAlignment.Stretch;

    /// <summary>
    ///     Gets the numbers of the tiles of the row example.
    /// </summary>
    public IReadOnlyList<int> Tiles => Enumerable.Range(start: 1, TileCount).ToList();

    /// <summary>
    ///     Gets the XAML of the row example with the current options.
    /// </summary>
    public string StackXaml => XamlSnippet.WriteElement("StackPanel",
        [
            XamlSnippet.Attribute("Orientation", Orientation, Orientation.Vertical),
            ("Spacing", TileSnippet.FormatNumber(Spacing))
        ],
        TileSnippet.WriteTiles(TileCount, _ => [("Width", "48"), ("Height", "48")]));

    /// <summary>
    ///     Gets the XAML of the stretch example with the current alignment.
    /// </summary>
    public string StretchXaml => XamlSnippet.WriteElement("StackPanel",
        [("Spacing", "8")],
        TileSnippet.WriteTiles(count: 3, _ => [("Height", "48"), XamlSnippet.Attribute("HorizontalAlignment", TileAlignment, HorizontalAlignment.Stretch)]));
}
