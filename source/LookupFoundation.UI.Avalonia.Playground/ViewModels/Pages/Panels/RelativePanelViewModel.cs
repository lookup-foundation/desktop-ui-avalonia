using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

/// <summary>
///     Represents the view model of the relative panel page: the options of the neighbors example and the XAML of each example.
/// </summary>
[UsedImplicitly]
public sealed partial class RelativePanelViewModel : ObservableObject
{
    /// <summary>
    ///     The name that the other tiles of the example use to refer to the first tile.
    /// </summary>
    private const string FirstTileName = "Tile1";

    /// <summary>
    ///     The attached property that places the second tile to the right of the first tile.
    /// </summary>
    private const string RightOf = "RightOf";

    /// <summary>
    ///     The attached property that places the second tile to the left of the first tile.
    /// </summary>
    private const string LeftOf = "LeftOf";

    /// <summary>
    ///     The attached property that places the third tile below the first tile.
    /// </summary>
    private const string Below = "Below";

    /// <summary>
    ///     The attached property that places the third tile above the first tile.
    /// </summary>
    private const string Above = "Above";

    /// <summary>
    ///     Gets the attached properties that the neighbors example offers for the second tile.
    /// </summary>
    public IReadOnlyList<string> SecondTilePlacements { get; } = [RightOf, LeftOf];

    /// <summary>
    ///     Gets the attached properties that the neighbors example offers for the third tile.
    /// </summary>
    public IReadOnlyList<string> ThirdTilePlacements { get; } = [Below, Above];

    /// <summary>
    ///     Gets or sets a value indicating whether the first tile of the neighbors example is in the horizontal center of the panel.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NeighborsXaml))]
    public partial bool IsCenteredHorizontally { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the first tile of the neighbors example is in the vertical center of the panel.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NeighborsXaml))]
    public partial bool IsCenteredVertically { get; set; } = true;

    /// <summary>
    ///     Gets or sets the attached property that places the second tile of the neighbors example next to the first tile.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NeighborsXaml), nameof(IsSecondTileRightOf))]
    public partial string SecondTilePlacement { get; set; } = RightOf;

    /// <summary>
    ///     Gets or sets the attached property that places the third tile of the neighbors example next to the first tile.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NeighborsXaml), nameof(IsThirdTileBelow))]
    public partial string ThirdTilePlacement { get; set; } = Below;

    /// <summary>
    ///     Gets a value indicating whether the second tile of the neighbors example is to the right of the first tile.
    /// </summary>
    public bool IsSecondTileRightOf => SecondTilePlacement == RightOf;

    /// <summary>
    ///     Gets a value indicating whether the third tile of the neighbors example is below the first tile.
    /// </summary>
    public bool IsThirdTileBelow => ThirdTilePlacement == Below;

    /// <summary>
    ///     Gets the XAML of the neighbors example with the current placement of the tiles.
    /// </summary>
    public string NeighborsXaml => XamlSnippet.WriteElement("RelativePanel", [("Height", "200")],
        TileSnippet.WriteTile(number: 1,
        [
            ("x:Name", FirstTileName),
            XamlSnippet.Attribute("RelativePanel.AlignHorizontalCenterWithPanel", IsCenteredHorizontally, defaultValue: false),
            XamlSnippet.Attribute("RelativePanel.AlignVerticalCenterWithPanel", IsCenteredVertically, defaultValue: false)
        ]),
        TileSnippet.WriteTile(number: 2,
        [
            ("Margin", "8,0"),
            ($"RelativePanel.{SecondTilePlacement}", FirstTileName),
            ("RelativePanel.AlignVerticalCenterWith", FirstTileName)
        ]),
        TileSnippet.WriteTile(number: 3,
        [
            ("Margin", "0,8"),
            ($"RelativePanel.{ThirdTilePlacement}", FirstTileName),
            ("RelativePanel.AlignHorizontalCenterWith", FirstTileName)
        ]),
        TileSnippet.WriteTile(number: 4,
        [
            ("RelativePanel.AlignRightWithPanel", "True"),
            ("RelativePanel.AlignBottomWithPanel", "True")
        ]));

    /// <summary>
    ///     Gets the file the file row example shows, drawn from the sample data.
    /// </summary>
    public FileEntry File { get; } = SampleFaker.Create().File("pdf");

    /// <summary>
    ///     Gets the XAML of the file row example.
    /// </summary>
    public string FileRowXaml => XamlSnippet.WriteElement("RelativePanel", [],
        XamlSnippet.WriteElement("ui:SymbolIcon",
        [
            ("x:Name", "FileIcon"),
            ("Margin", "0,0,12,0"),
            ("RelativePanel.AlignVerticalCenterWithPanel", "True"),
            ("FontSize", "32"),
            ("Symbol", "Document")
        ]),
        XamlSnippet.WriteElement("TextBlock",
        [
            ("x:Name", "FileName"),
            ("RelativePanel.RightOf", "FileIcon"),
            ("Text", File.Name)
        ]),
        XamlSnippet.WriteElement("TextBlock",
        [
            ("RelativePanel.Below", "FileName"),
            ("RelativePanel.AlignLeftWith", "FileName"),
            ("Foreground", "{DynamicResource TextFillColorSecondaryBrush}"),
            ("Text", File.Details)
        ]),
        XamlSnippet.WriteElement("Button",
        [
            ("RelativePanel.AlignRightWithPanel", "True"),
            ("RelativePanel.AlignVerticalCenterWithPanel", "True"),
            ("Content", "Open")
        ]));
}
