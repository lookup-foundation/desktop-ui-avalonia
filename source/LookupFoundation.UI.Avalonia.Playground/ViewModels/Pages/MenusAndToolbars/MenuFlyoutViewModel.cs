using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.MenusAndToolbars;

/// <summary>
///     Represents the view model of the menu flyout page: the placement of the button flyout, the commands of the items, and the sort order the toggled items pick.
/// </summary>
[UsedImplicitly]
public sealed partial class MenuFlyoutViewModel : ObservableObject
{
    /// <summary>
    ///     Gets the XAML of the context flyout example.
    /// </summary>
    public static string ContextXaml { get; } = XamlSnippet.WriteElement("Border",
        [
            ("Padding", "24,16"),
            ("HorizontalAlignment", "Left"),
            ("CornerRadius", "{DynamicResource OverlayCornerRadius}"),
            ("Background", "{DynamicResource SubtleFillColorSecondaryBrush}"),
            ("BorderBrush", "{DynamicResource CardStrokeColorDefaultBrush}"),
            ("BorderThickness", "1")
        ],
        XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "12")],
            XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Document"), ("FontSize", "24")]),
            XamlSnippet.WriteElement("TextBlock", [("VerticalAlignment", "Center"), ("Text", "Right-click the document")])),
        XamlSnippet.WriteElement("Border.ContextFlyout", [],
            XamlSnippet.WriteElement("MenuFlyout", [],
                WriteItem("Open", "{Binding RunCommand}", "Open", symbol: "Open"),
                WriteItem("Rename", "{Binding RunCommand}", "Rename", "F2", "Rename"),
                XamlSnippet.WriteElement("MenuItem", [("Header", "Share")],
                    WriteIcon("Share"),
                    WriteItem("Email", "{Binding RunCommand}", "Share › Email", symbol: "Mail"),
                    WriteItem("Copy link", "{Binding RunCommand}", "Share › Copy link", symbol: "Copy")),
                XamlSnippet.WriteElement("Separator", []),
                WriteItem("Delete", "{Binding RunCommand}", "Delete", "Delete", "Delete"))));

    /// <summary>
    ///     Gets the placements the button example offers.
    /// </summary>
    public IReadOnlyList<PlacementMode> Placements { get; } =
    [
        PlacementMode.Bottom,
        PlacementMode.BottomEdgeAlignedLeft,
        PlacementMode.BottomEdgeAlignedRight,
        PlacementMode.Top,
        PlacementMode.TopEdgeAlignedLeft,
        PlacementMode.Left,
        PlacementMode.Right
    ];

    /// <summary>
    ///     Gets the show modes the button example offers.
    /// </summary>
    public IReadOnlyList<FlyoutShowMode> ShowModes { get; } = Enum.GetValues<FlyoutShowMode>();

    /// <summary>
    ///     Gets or sets the side of the button on which the menu flyout opens.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ButtonXaml))]
    public partial PlacementMode Placement { get; set; } = PlacementMode.BottomEdgeAlignedLeft;

    /// <summary>
    ///     Gets or sets how the menu flyout opens and closes.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ButtonXaml))]
    public partial FlyoutShowMode ShowMode { get; set; } = FlyoutShowMode.Standard;

    /// <summary>
    ///     Gets the line under the button example that names the item clicked last.
    /// </summary>
    /// <value>An empty string until the first click.</value>
    [ObservableProperty]
    public partial string ButtonOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the line under the context flyout example that names the item clicked last.
    /// </summary>
    /// <value>An empty string until the first click.</value>
    [ObservableProperty]
    public partial string ContextOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets or sets a value indicating whether the sort example sorts by name.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SortField))]
    public partial bool IsSortedByName { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the sort example sorts by the date of the last change.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SortField))]
    public partial bool IsSortedByDate { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the sort example sorts by size.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SortField))]
    public partial bool IsSortedBySize { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the sort example sorts in descending order.
    /// </summary>
    [ObservableProperty]
    public partial bool IsDescending { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the flyout of the sort example stays open after a click on an item.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SortXaml))]
    public partial bool StaysOpenOnClick { get; set; } = true;

    /// <summary>
    ///     Gets the name of the sort field of the sort example.
    /// </summary>
    public string SortField
    {
        get
        {
            if (IsSortedBySize)
            {
                return "Size";
            }

            return IsSortedByDate ? "Date modified" : "Name";
        }
    }

    /// <summary>
    ///     Gets the XAML of the button example with the current options.
    /// </summary>
    public string ButtonXaml => XamlSnippet.WriteElement("Button", [],
        WriteButtonContent(XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Add")]), XamlSnippet.WriteElement("TextBlock", [("Text", "New")])),
        XamlSnippet.WriteElement("Button.Flyout", [],
            XamlSnippet.WriteElement("MenuFlyout",
                [
                    XamlSnippet.Attribute("Placement", Placement, PlacementMode.Bottom),
                    XamlSnippet.Attribute("ShowMode", ShowMode, FlyoutShowMode.Standard)
                ],
                WriteItem("Folder", "{Binding CreateCommand}", "Folder", "Ctrl+Shift+N", "Folder"),
                WriteItem("Text document", "{Binding CreateCommand}", "Text document", symbol: "Document"),
                WriteItem("Spreadsheet", "{Binding CreateCommand}", "Spreadsheet", symbol: "Grid"))));

    /// <summary>
    ///     Gets the XAML of the sort example with the current options.
    /// </summary>
    public string SortXaml => XamlSnippet.WriteElement("Button", [],
        WriteButtonContent(
            XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "ArrowSort")]),
            XamlSnippet.WriteElement("TextBlock", [("Text", "{Binding SortField, StringFormat='Sort by {0}'}")])),
        XamlSnippet.WriteElement("Button.Flyout", [],
            XamlSnippet.WriteElement("MenuFlyout", [("Placement", "BottomEdgeAlignedLeft")],
                WriteToggleItem("Name", "Radio", "SortField", nameof(IsSortedByName)),
                WriteToggleItem("Date modified", "Radio", "SortField", nameof(IsSortedByDate)),
                WriteToggleItem("Size", "Radio", "SortField", nameof(IsSortedBySize)),
                XamlSnippet.WriteElement("Separator", []),
                WriteToggleItem("Descending", "CheckBox", groupName: null, nameof(IsDescending)))));

    [RelayCommand]
    private void Create(string item)
    {
        ButtonOutput = $"Clicked {item}";
    }

    [RelayCommand]
    private void Run(string item)
    {
        ContextOutput = $"Clicked {item}";
    }

    /// <summary>
    ///     Writes the content of a button: an icon before a text.
    /// </summary>
    /// <param name="icon">The XAML of the icon.</param>
    /// <param name="text">The XAML of the text.</param>
    /// <returns>The XAML of the panel that arranges them.</returns>
    private static string WriteButtonContent(string icon, string text)
    {
        return XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "8")], $"{icon}\n{text}");
    }

    /// <summary>
    ///     Writes the icon of a menu item.
    /// </summary>
    /// <param name="symbol">The name of the icon.</param>
    /// <returns>The XAML of the icon property element.</returns>
    private static string WriteIcon(string symbol)
    {
        return XamlSnippet.WriteElement("MenuItem.Icon", [], XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", symbol)]));
    }

    /// <summary>
    ///     Writes a menu item that runs a command.
    /// </summary>
    /// <param name="header">The header of the item.</param>
    /// <param name="command">The binding to the command.</param>
    /// <param name="parameter">The parameter of the command.</param>
    /// <param name="inputGesture">The shortcut the item shows, or <see langword="null" /> for none.</param>
    /// <param name="symbol">The name of the icon.</param>
    /// <returns>The XAML of the menu item.</returns>
    private static string WriteItem(string header, string command, string parameter, string? inputGesture = null, string? symbol = null)
    {
        return XamlSnippet.WriteElement("MenuItem",
            [
                ("Header", header),
                ("InputGesture", inputGesture),
                ("Command", command),
                ("CommandParameter", parameter)
            ],
            symbol is null ? null : WriteIcon(symbol));
    }

    /// <summary>
    ///     Writes a check or radio menu item of the sort example with the current options.
    /// </summary>
    /// <param name="header">The header of the item.</param>
    /// <param name="toggleType">The toggle type of the item.</param>
    /// <param name="groupName">The group of a radio item, or <see langword="null" /> for a check item.</param>
    /// <param name="property">The name of the bound view model property.</param>
    /// <returns>The XAML of the menu item.</returns>
    private string WriteToggleItem(string header, string toggleType, string? groupName, string property)
    {
        return XamlSnippet.WriteElement("MenuItem",
        [
            ("Header", header),
            ("ToggleType", toggleType),
            ("GroupName", groupName),
            XamlSnippet.Attribute("StaysOpenOnClick", StaysOpenOnClick, defaultValue: false),
            ("IsChecked", $"{{Binding {property}}}")
        ]);
    }
}
