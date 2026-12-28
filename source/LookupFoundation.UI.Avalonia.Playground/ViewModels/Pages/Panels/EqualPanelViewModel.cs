using Avalonia.Layout;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

/// <summary>
///     Represents the view model of the equal panel page: the options of the size example, the XAML of each example, and the button the person clicked.
/// </summary>
[UsedImplicitly]
public sealed partial class EqualPanelViewModel : ObservableObject
{
    /// <summary>
    ///     The smallest width of the second tile of the size example in pixels, wider than the other tiles.
    /// </summary>
    public const double WideTileWidth = 160;

    /// <summary>
    ///     The labels of the buttons of the dialog example, in their order.
    /// </summary>
    private static readonly string[] Choices = ["Save", "Don't save", "Cancel"];

    /// <summary>
    ///     Gets the orientations the size example offers.
    /// </summary>
    public IReadOnlyList<Orientation> Orientations { get; } = [Orientation.Horizontal, Orientation.Vertical];

    /// <summary>
    ///     Gets the horizontal alignments of the panel that the size example offers.
    /// </summary>
    public IReadOnlyList<HorizontalAlignment> Alignments { get; } = [HorizontalAlignment.Left, HorizontalAlignment.Center, HorizontalAlignment.Stretch];

    /// <summary>
    ///     Gets or sets the direction in which the size example arranges its tiles.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SizeXaml))]
    public partial Orientation Orientation { get; set; } = Orientation.Horizontal;

    /// <summary>
    ///     Gets or sets the space between the tiles of the size example in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SizeXaml))]
    public partial double Spacing { get; set; } = 8;

    /// <summary>
    ///     Gets or sets the horizontal alignment of the panel of the size example.
    /// </summary>
    /// <value>
    ///     <see cref="HorizontalAlignment.Stretch" /> makes a horizontal panel as wide as its parent.
    ///     The tiles share the width.
    /// </value>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SizeXaml))]
    public partial HorizontalAlignment PanelAlignment { get; set; } = HorizontalAlignment.Left;

    /// <summary>
    ///     Gets the line under the button example that names the button the person clicked.
    /// </summary>
    /// <value>An empty string until the first click.</value>
    [ObservableProperty]
    public partial string PickOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the XAML of the size example with the current options.
    /// </summary>
    public string SizeXaml => XamlSnippet.WriteElement("ui:EqualPanel",
        [
            XamlSnippet.Attribute("HorizontalAlignment", PanelAlignment, HorizontalAlignment.Stretch),
            XamlSnippet.Attribute("Orientation", Orientation, Orientation.Horizontal),
            ("Spacing", TileSnippet.FormatNumber(Spacing))
        ],
        TileSnippet.WriteTiles(count: 3, number => [("MinWidth", number == 2 ? TileSnippet.FormatNumber(WideTileWidth) : null)]));

    /// <summary>
    ///     Gets the XAML of the button example.
    /// </summary>
    public string ButtonsXaml => XamlSnippet.WriteElement("ui:EqualPanel",
        [("HorizontalAlignment", "Left"), ("Spacing", "8")],
        Choices.Select(choice => XamlSnippet.WriteElement("Button", [("HorizontalAlignment", "Stretch"), ("Content", choice)])));

    [RelayCommand]
    private void Pick(string choice)
    {
        PickOutput = $"Clicked {choice}";
    }
}
