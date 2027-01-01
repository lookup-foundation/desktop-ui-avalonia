using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

/// <summary>
///     Represents the view model of the canvas page: the options of each example and the XAML they produce.
/// </summary>
[UsedImplicitly]
public sealed partial class CanvasViewModel : ObservableObject
{
    /// <summary>
    ///     The width and the height of a tile in the XAML of the examples.
    /// </summary>
    private const string TileSize = "64";

    /// <summary>
    ///     The distance in pixels between the positions of two neighboring tiles of the position example in the XAML.
    /// </summary>
    private const double TileStep = 40;

    /// <summary>
    ///     Gets or sets the distance of the first tile of the position example from the left edge of the canvas in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PositionXaml))]
    public partial double TileLeft { get; set; }

    /// <summary>
    ///     Gets or sets the distance of the first tile of the position example from the top edge of the canvas in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PositionXaml))]
    public partial double TileTop { get; set; }

    /// <summary>
    ///     Gets or sets the drawing order of the first tile of the position example.
    /// </summary>
    /// <remarks>The canvas draws a tile with a higher value over a tile with a lower one.</remarks>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PositionXaml))]
    public partial int TileZIndex { get; set; }

    /// <summary>
    ///     Gets or sets the distance of the tiles of the corners example from the edges of the canvas in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CornersXaml))]
    public partial double Inset { get; set; } = 8;

    /// <summary>
    ///     Gets the XAML of the position example with the current position and drawing order of the first tile.
    /// </summary>
    public string PositionXaml => XamlSnippet.WriteElement("Canvas", [("Height", "200")],
        TileSnippet.WriteTile(number: 1,
        [
            ("Canvas.Left", TileSnippet.FormatNumber(TileLeft)),
            ("Canvas.Top", TileSnippet.FormatNumber(TileTop)),
            .. GetSizeAttributes(),
            XamlSnippet.Attribute("ZIndex", TileZIndex, defaultValue: 0)
        ]),
        WriteStackedTile(2),
        WriteStackedTile(3),
        WriteStackedTile(4));

    /// <summary>
    ///     Gets the XAML of the corners example with the current distance from the edges.
    /// </summary>
    public string CornersXaml
    {
        get
        {
            var inset = TileSnippet.FormatNumber(Inset);

            return XamlSnippet.WriteElement("Canvas", [("Height", "160")],
                TileSnippet.WriteTile(number: 1, [("Canvas.Left", inset), ("Canvas.Top", inset), .. GetSizeAttributes()]),
                TileSnippet.WriteTile(number: 2, [("Canvas.Top", inset), ("Canvas.Right", inset), .. GetSizeAttributes()]),
                TileSnippet.WriteTile(number: 3, [("Canvas.Left", inset), ("Canvas.Bottom", inset), .. GetSizeAttributes()]),
                TileSnippet.WriteTile(number: 4, [("Canvas.Right", inset), ("Canvas.Bottom", inset), .. GetSizeAttributes()]));
        }
    }

    private static string WriteStackedTile(int number)
    {
        var offset = TileSnippet.FormatNumber((number - 1) * TileStep);

        return TileSnippet.WriteTile(number, [("Canvas.Left", offset), ("Canvas.Top", offset), .. GetSizeAttributes(), ("ZIndex", TileSnippet.FormatNumber(number - 1))]);
    }

    private static (string Name, string? Value)[] GetSizeAttributes()
    {
        return [("Width", TileSize), ("Height", TileSize)];
    }
}
