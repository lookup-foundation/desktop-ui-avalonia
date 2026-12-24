using System.Globalization;
using Avalonia;
using Avalonia.Controls.Primitives;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Scrolling;

/// <summary>
///     Represents the view model of the scroll viewer page: the options of each example, the XAML they produce, and the offset the first example reports.
/// </summary>
[UsedImplicitly]
public sealed partial class ScrollViewerViewModel : ObservableObject
{
    /// <summary>
    ///     The number of tiles in a row of the first example.
    /// </summary>
    private const int TileColumns = 10;

    /// <summary>
    ///     Gets the scroll bar visibilities the first example offers.
    /// </summary>
    public IReadOnlyList<ScrollBarVisibility> ScrollBarVisibilities { get; } =
        [ScrollBarVisibility.Auto, ScrollBarVisibility.Visible, ScrollBarVisibility.Hidden, ScrollBarVisibility.Disabled];

    /// <summary>
    ///     Gets the snap point types the snapping example offers.
    /// </summary>
    public IReadOnlyList<SnapPointsType> SnapPointsTypes { get; } = [SnapPointsType.None, SnapPointsType.Mandatory, SnapPointsType.MandatorySingle];

    /// <summary>
    ///     Gets the snap point alignments the snapping example offers.
    /// </summary>
    public IReadOnlyList<SnapPointsAlignment> SnapPointsAlignments { get; } = [SnapPointsAlignment.Near, SnapPointsAlignment.Center, SnapPointsAlignment.Far];

    /// <summary>
    ///     Gets the numbers of the tiles of the first example.
    /// </summary>
    public IReadOnlyList<int> TileNumbers { get; } = [.. Enumerable.Range(start: 1, 6 * TileColumns)];

    /// <summary>
    ///     Gets the cities the snapping example shows, one card each.
    /// </summary>
    public IReadOnlyList<string> CityNames { get; } = SampleFaker.Create().CityNames(8);

    /// <summary>
    ///     Gets or sets when the horizontal scroll bar of the first example shows.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BothDirectionsXaml))]
    public partial ScrollBarVisibility HorizontalScrollBarVisibility { get; set; } = ScrollBarVisibility.Auto;

    /// <summary>
    ///     Gets or sets when the vertical scroll bar of the first example shows.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BothDirectionsXaml))]
    public partial ScrollBarVisibility VerticalScrollBarVisibility { get; set; } = ScrollBarVisibility.Auto;

    /// <summary>
    ///     Gets or sets a value indicating whether the scroll bars of the first example shrink to thin lines while the pointer is away.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BothDirectionsXaml))]
    public partial bool AllowAutoHide { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether a scroll gesture of the first example scrolls the page when the example reaches its end.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BothDirectionsXaml))]
    public partial bool IsScrollChainingEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the content of the first example glides on after a swipe.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BothDirectionsXaml))]
    public partial bool IsScrollInertiaEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the content of the first example moves only when the person releases the thumb of a scroll bar.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BothDirectionsXaml))]
    public partial bool IsDeferredScrollingEnabled { get; set; }

    /// <summary>
    ///     Gets or sets the position of the visible area in the content of the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BothDirectionsOutput))]
    [NotifyCanExecuteChangedFor(nameof(ScrollToStartCommand))]
    public partial Vector Offset { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the first example scrolled since the page opened.
    /// </summary>
    /// <remarks>The output line is empty until the first scroll.</remarks>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BothDirectionsOutput))]
    private partial bool HasScrolled { get; set; }

    /// <summary>
    ///     Gets or sets how the snapping example stops after a scroll.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SnapXaml))]
    public partial SnapPointsType SnapPointsType { get; set; } = SnapPointsType.MandatorySingle;

    /// <summary>
    ///     Gets or sets the edge of a card that the snapping example lines up with the edge of the viewport.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SnapXaml))]
    public partial SnapPointsAlignment SnapPointsAlignment { get; set; } = SnapPointsAlignment.Near;

    /// <summary>
    ///     Gets the line under the first example that states the offset.
    /// </summary>
    /// <value>An empty string until the first scroll.</value>
    public string BothDirectionsOutput => HasScrolled ? FormattableString.Invariant($"Offset: {Offset.X:0}, {Offset.Y:0}") : string.Empty;

    /// <summary>
    ///     Gets the XAML of the first example with the current options.
    /// </summary>
    public string BothDirectionsXaml => XamlSnippet.WriteElement("ScrollViewer",
        [
            XamlSnippet.Attribute("HorizontalScrollBarVisibility", HorizontalScrollBarVisibility, ScrollBarVisibility.Disabled),
            XamlSnippet.Attribute("VerticalScrollBarVisibility", VerticalScrollBarVisibility, ScrollBarVisibility.Auto),
            XamlSnippet.Attribute("AllowAutoHide", AllowAutoHide, defaultValue: true),
            XamlSnippet.Attribute("IsScrollChainingEnabled", IsScrollChainingEnabled, defaultValue: true),
            XamlSnippet.Attribute("IsScrollInertiaEnabled", IsScrollInertiaEnabled, defaultValue: true),
            XamlSnippet.Attribute("IsDeferredScrollingEnabled", IsDeferredScrollingEnabled, defaultValue: false)
        ],
        XamlSnippet.WriteElement("ItemsControl", [("ItemsSource", "{Binding TileNumbers}")],
            XamlSnippet.WriteElement("ItemsControl.ItemsPanel", [],
                XamlSnippet.WriteElement("ItemsPanelTemplate", [],
                    XamlSnippet.WriteElement("UniformGrid", [("Columns", TileColumns.ToString(CultureInfo.InvariantCulture))]))),
            XamlSnippet.WriteElement("ItemsControl.ItemTemplate", [],
                XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "x:Int32")],
                    XamlSnippet.WriteElement("Border", [("Width", "80"), ("Height", "80"), ("Margin", "4")],
                        XamlSnippet.WriteElement("TextBlock", [("Text", "{Binding}")]))))));

    /// <summary>
    ///     Gets the XAML of the snapping example with the current options.
    /// </summary>
    public string SnapXaml => XamlSnippet.WriteElement("ScrollViewer",
        [
            ("HorizontalScrollBarVisibility", "Auto"),
            ("VerticalScrollBarVisibility", "Disabled"),
            XamlSnippet.Attribute("HorizontalSnapPointsType", SnapPointsType, SnapPointsType.None),
            XamlSnippet.Attribute("HorizontalSnapPointsAlignment", SnapPointsAlignment, SnapPointsAlignment.Near)
        ],
        XamlSnippet.WriteElement("ItemsControl", [("ItemsSource", "{Binding CityNames}")],
            XamlSnippet.WriteElement("ItemsControl.ItemsPanel", [],
                XamlSnippet.WriteElement("ItemsPanelTemplate", [],
                    XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "8")]))),
            XamlSnippet.WriteElement("ItemsControl.ItemTemplate", [],
                XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "x:String")],
                    XamlSnippet.WriteElement("Border",
                        [
                            ("Width", "240"),
                            ("Height", "120"),
                            ("Padding", "16"),
                            ("CornerRadius", "{DynamicResource OverlayCornerRadius}"),
                            ("Background", "{DynamicResource CardBackgroundFillColorDefaultBrush}")
                        ],
                        XamlSnippet.WriteElement("TextBlock", [("Text", "{Binding}")]))))));

    partial void OnOffsetChanged(Vector value)
    {
        HasScrolled = true;
    }

    [RelayCommand(CanExecute = nameof(CanScrollToStart))]
    private void ScrollToStart()
    {
        Offset = default;
    }

    private bool CanScrollToStart()
    {
        return Offset != default;
    }
}
