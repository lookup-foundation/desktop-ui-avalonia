using Avalonia.Layout;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

/// <summary>
///     Represents the view model of the segmented control page: the options of the examples and the XAML of each example.
/// </summary>
[UsedImplicitly]
public sealed partial class SegmentedViewModel : ObservableObject
{
    /// <summary>
    ///     The content of a segment that shows its icon and its text.
    /// </summary>
    private const string IconAndText = "Icon and text";

    /// <summary>
    ///     The content of a segment that shows only its icon and has its name in a tooltip.
    /// </summary>
    private const string IconOnly = "Icon only";

    /// <summary>
    ///     The periods that the segments of the standard example and of the equal width example show.
    /// </summary>
    private static readonly string[] Periods = ["Day", "Week", "Month"];

    /// <summary>
    ///     The segments of the icon example: the name of the layout and its symbol.
    /// </summary>
    private static readonly (string Name, string Symbol)[] Layouts = [("List", "TextBulletListLtr"), ("Grid", "Grid"), ("Board", "Board")];

    /// <summary>
    ///     Gets the XAML of the example whose segments share the whole width.
    /// </summary>
    public static string StretchedXaml { get; } = XamlSnippet.WriteElement("ui:Segmented",
        [("HorizontalAlignment", "Stretch")],
        Periods.Select(period => XamlSnippet.WriteElement("ui:SegmentedItem", [("Content", period)])));

    /// <summary>
    ///     Gets the XAML of the example whose segments come from a list.
    /// </summary>
    public static string ItemsXaml { get; } = XamlSnippet.WriteElement("ui:Segmented",
    [
        ("ItemsSource", "{Binding Filters}"),
        ("SelectedItem", "{Binding SelectedFilter}")
    ]);

    /// <summary>
    ///     Gets the XAML of the example with a Boolean property.
    /// </summary>
    public static string BooleanXaml { get; } = XamlSnippet.WriteElement("ui:Segmented",
        [("SelectedIndex", "{Binding IsGrid, Converter={x:Static ui:BooleanConverters.ToIndex}}")],
        XamlSnippet.WriteElement("ui:SegmentedItem", [("Content", "List")]),
        XamlSnippet.WriteElement("ui:SegmentedItem", [("Content", "Grid")]));

    /// <summary>
    ///     Gets the orientations the examples offer.
    /// </summary>
    public IReadOnlyList<Orientation> Orientations { get; } = [Orientation.Horizontal, Orientation.Vertical];

    /// <summary>
    ///     Gets the segment contents the icon example offers.
    /// </summary>
    public IReadOnlyList<string> IconContents { get; } = [IconAndText, IconOnly];

    /// <summary>
    ///     Gets the filters that the bound items example shows as segments.
    /// </summary>
    public IReadOnlyList<string> Filters { get; } = ["All", "Active", "Completed"];

    /// <summary>
    ///     Gets or sets the axis along which the standard example arranges its segments.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial Orientation StandardOrientation { get; set; } = Orientation.Horizontal;

    /// <summary>
    ///     Gets or sets a value indicating whether the arrow keys step from the last segment of the standard example to the first and back.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial bool IsStandardSelectionWrapped { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the standard example is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial bool IsStandardEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets the content of the segments of the icon example, one of <see cref="IconContents" />.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IconXaml), nameof(ListContent), nameof(GridContent), nameof(BoardContent), nameof(ListToolTip), nameof(GridToolTip), nameof(BoardToolTip))]
    public partial string IconContent { get; set; } = IconAndText;

    /// <summary>
    ///     Gets or sets the axis along which the icon example arranges its segments.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IconXaml))]
    public partial Orientation IconOrientation { get; set; } = Orientation.Horizontal;

    /// <summary>
    ///     Gets or sets the selected filter of the bound items example.
    /// </summary>
    [ObservableProperty]
    public partial string? SelectedFilter { get; set; } = "Active";

    /// <summary>
    ///     Gets or sets a value indicating whether the second segment of the example with a Boolean property is selected.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BooleanOutput))]
    public partial bool IsGrid { get; set; }

    /// <summary>
    ///     Gets the line under the example with a Boolean property that reports its value.
    /// </summary>
    public string BooleanOutput => $"IsGrid: {IsGrid}";

    /// <summary>
    ///     Gets the text of the list segment of the icon example.
    /// </summary>
    /// <value><see langword="null" /> when the segments show only their icons.</value>
    public string? ListContent => SegmentText(Layouts[0].Name);

    /// <summary>
    ///     Gets the text of the grid segment of the icon example.
    /// </summary>
    /// <value><see langword="null" /> when the segments show only their icons.</value>
    public string? GridContent => SegmentText(Layouts[1].Name);

    /// <summary>
    ///     Gets the text of the board segment of the icon example.
    /// </summary>
    /// <value><see langword="null" /> when the segments show only their icons.</value>
    public string? BoardContent => SegmentText(Layouts[2].Name);

    /// <summary>
    ///     Gets the tooltip of the list segment of the icon example.
    /// </summary>
    /// <value><see langword="null" /> when the segments show their text.</value>
    public string? ListToolTip => SegmentToolTip(Layouts[0].Name);

    /// <summary>
    ///     Gets the tooltip of the grid segment of the icon example.
    /// </summary>
    /// <value><see langword="null" /> when the segments show their text.</value>
    public string? GridToolTip => SegmentToolTip(Layouts[1].Name);

    /// <summary>
    ///     Gets the tooltip of the board segment of the icon example.
    /// </summary>
    /// <value><see langword="null" /> when the segments show their text.</value>
    public string? BoardToolTip => SegmentToolTip(Layouts[2].Name);

    /// <summary>
    ///     Gets the XAML of the standard example with the current options.
    /// </summary>
    public string StandardXaml => XamlSnippet.WriteElement("ui:Segmented",
        [
            XamlSnippet.Attribute("Orientation", StandardOrientation, Orientation.Horizontal),
            XamlSnippet.Attribute("WrapSelection", IsStandardSelectionWrapped, defaultValue: false),
            XamlSnippet.Attribute("IsEnabled", IsStandardEnabled, defaultValue: true)
        ],
        Periods.Select(period => XamlSnippet.WriteElement("ui:SegmentedItem", [("Content", period)])));

    /// <summary>
    ///     Gets the XAML of the icon example with the current options.
    /// </summary>
    public string IconXaml => XamlSnippet.WriteElement("ui:Segmented",
        [XamlSnippet.Attribute("Orientation", IconOrientation, Orientation.Horizontal)],
        Layouts.Select(layout => XamlSnippet.WriteElement("ui:SegmentedItem",
            [
                ("ToolTip.Tip", SegmentToolTip(layout.Name)),
                ("AutomationProperties.Name", SegmentToolTip(layout.Name)),
                ("Content", SegmentText(layout.Name))
            ],
            XamlSnippet.WriteElement("ui:SegmentedItem.Icon", [], XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", layout.Symbol)])))));

    private string? SegmentText(string name)
    {
        return IconContent == IconOnly ? null : name;
    }

    private string? SegmentToolTip(string name)
    {
        return IconContent == IconOnly ? name : null;
    }
}
