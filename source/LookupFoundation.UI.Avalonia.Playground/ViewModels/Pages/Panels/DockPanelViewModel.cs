using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

/// <summary>
///     Represents the view model of the dock panel page: the options of the edges example and the XAML of each example.
/// </summary>
[UsedImplicitly]
public sealed partial class DockPanelViewModel : ObservableObject
{
    /// <summary>
    ///     Gets the edges to which the first tile of the edges example can dock.
    /// </summary>
    public IReadOnlyList<Dock> Edges { get; } = [Dock.Top, Dock.Left, Dock.Right, Dock.Bottom];

    /// <summary>
    ///     Gets or sets the edge to which the first tile of the edges example docks.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EdgesXaml))]
    public partial Dock FirstTileDock { get; set; } = Dock.Top;

    /// <summary>
    ///     Gets or sets a value indicating whether the last tile of the edges example fills the space left in the middle.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EdgesXaml))]
    public partial bool ShouldLastChildFill { get; set; } = true;

    /// <summary>
    ///     Gets or sets the horizontal space between the tiles of the edges example, in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EdgesXaml))]
    public partial double HorizontalSpacing { get; set; } = 8;

    /// <summary>
    ///     Gets or sets the vertical space between the tiles of the edges example, in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EdgesXaml))]
    public partial double VerticalSpacing { get; set; } = 8;

    /// <summary>
    ///     Gets the XAML of the edges example with the current options.
    /// </summary>
    public string EdgesXaml => XamlSnippet.WriteElement("DockPanel",
        [
            ("Height", "240"),
            XamlSnippet.Attribute("LastChildFill", ShouldLastChildFill, defaultValue: true),
            ("HorizontalSpacing", TileSnippet.FormatNumber(HorizontalSpacing)),
            ("VerticalSpacing", TileSnippet.FormatNumber(VerticalSpacing))
        ],
        TileSnippet.WriteTile(number: 1, [("DockPanel.Dock", FirstTileDock.ToString())]),
        TileSnippet.WriteTile(number: 2, [("DockPanel.Dock", nameof(Dock.Left))]),
        TileSnippet.WriteTile(number: 3, [("DockPanel.Dock", nameof(Dock.Right))]),
        TileSnippet.WriteTile(number: 4, [("DockPanel.Dock", nameof(Dock.Bottom))]),
        TileSnippet.WriteTile(number: 5, []));

    /// <summary>
    ///     Gets the XAML of the search example.
    /// </summary>
    public string SearchXaml { get; } = XamlSnippet.WriteElement("DockPanel",
        [("HorizontalSpacing", "8")],
        XamlSnippet.WriteElement("Button", [("Classes", "accent"), ("DockPanel.Dock", "Right"), ("Content", "Search")]),
        XamlSnippet.WriteElement("TextBox", [("PlaceholderText", "Search files")]));
}
