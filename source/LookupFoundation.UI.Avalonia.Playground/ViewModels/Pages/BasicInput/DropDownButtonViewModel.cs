using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

/// <summary>
///     Represents the view model of the drop-down button page: the options of each example, the XAML they produce, and the commands of their flyouts.
/// </summary>
[UsedImplicitly]
public sealed partial class DropDownButtonViewModel : ObservableObject
{
    /// <summary>
    ///     The XAML of the flyout content of the flyout example, with a check box for each optional column.
    /// </summary>
    private const string ColumnsPanel = """
                                        <StackPanel Spacing="4">
                                            <TextBlock Theme="{StaticResource BodyStrongTextBlockStyle}" Text="Columns" />
                                            <CheckBox Content="Date modified" IsChecked="{Binding IsDateColumnVisible}" />
                                            <CheckBox Content="Size" IsChecked="{Binding IsSizeColumnVisible}" />
                                            <CheckBox Content="Type" IsChecked="{Binding IsTypeColumnVisible}" />
                                        </StackPanel>
                                        """;

    /// <summary>
    ///     The sort orders the menu of the standard drop-down button offers.
    /// </summary>
    private static readonly string[] SortOrders = ["Name", "Date modified", "Size"];

    /// <summary>
    ///     The XAML of the menu flyout of the standard drop-down button, with an item for each sort order.
    /// </summary>
    private static readonly string SortMenu = WriteFlyoutProperty(XamlSnippet.WriteElement("MenuFlyout", [],
        SortOrders.Select(order => WriteMenuItem(order, "SortCommand"))));

    /// <summary>
    ///     The XAML of the menu flyout of the icon drop-down button, with the commands that create a document or a folder.
    /// </summary>
    private static readonly string NewMenu = WriteFlyoutProperty(XamlSnippet.WriteElement("MenuFlyout", [],
        $"{WriteMenuItem("Document", "CreateCommand", "Document")}\n{WriteMenuItem("Folder", "CreateCommand", "Folder")}"));

    /// <summary>
    ///     Gets the placements the flyout example offers.
    /// </summary>
    public IReadOnlyList<PlacementMode> Placements { get; } =
    [
        PlacementMode.Bottom,
        PlacementMode.BottomEdgeAlignedLeft,
        PlacementMode.BottomEdgeAlignedRight,
        PlacementMode.TopEdgeAlignedLeft,
        PlacementMode.Right
    ];

    /// <summary>
    ///     Gets or sets the content of the standard drop-down button.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial string StandardContent { get; set; } = "Sort by";

    /// <summary>
    ///     Gets or sets a value indicating whether the standard drop-down button has the subtle class of a toolbar.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial bool IsStandardSubtle { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the standard drop-down button is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial bool IsStandardEnabled { get; set; } = true;

    /// <summary>
    ///     Gets the sort order that the menu of the standard drop-down button picked last.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardOutput))]
    public partial string? SortOrder { get; private set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the icon drop-down button shows only its icon.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IconXaml), nameof(IconToolTip))]
    public partial bool IsIconOnly { get; set; }

    /// <summary>
    ///     Gets the kind of item that the menu of the icon drop-down button created last.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IconOutput))]
    public partial string? CreatedItem { get; private set; }

    /// <summary>
    ///     Gets or sets the side of the button at which the flyout of the flyout example opens.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FlyoutXaml))]
    public partial PlacementMode FlyoutPlacement { get; set; } = PlacementMode.Bottom;

    /// <summary>
    ///     Gets or sets a value indicating whether the date column of the flyout example is shown.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FlyoutOutput))]
    public partial bool IsDateColumnVisible { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the size column of the flyout example is shown.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FlyoutOutput))]
    public partial bool IsSizeColumnVisible { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the type column of the flyout example is shown.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FlyoutOutput))]
    public partial bool IsTypeColumnVisible { get; set; }

    /// <summary>
    ///     Gets the line under the standard drop-down button that names the sort order picked last.
    /// </summary>
    /// <value>An empty string until the first sort.</value>
    public string StandardOutput => SortOrder is null ? string.Empty : $"Sorted by {SortOrder.ToLowerInvariant()}";

    /// <summary>
    ///     Gets the XAML of the standard drop-down button with the current options.
    /// </summary>
    public string StandardXaml => XamlSnippet.WriteElement("DropDownButton",
        [
            ("Classes", IsStandardSubtle ? "subtle" : null),
            ("Content", StandardContent),
            XamlSnippet.Attribute("IsEnabled", IsStandardEnabled, defaultValue: true)
        ],
        SortMenu);

    /// <summary>
    ///     Gets the tooltip that names the icon drop-down button without text.
    /// </summary>
    /// <value><see langword="null" /> while the button shows its text.</value>
    public string? IconToolTip => IsIconOnly ? "New" : null;

    /// <summary>
    ///     Gets the line under the icon drop-down button that names the item created last.
    /// </summary>
    /// <value>An empty string until the first item.</value>
    public string IconOutput => CreatedItem is null ? string.Empty : $"Created a {CreatedItem.ToLowerInvariant()}";

    /// <summary>
    ///     Gets the XAML of the icon drop-down button with the current options.
    /// </summary>
    public string IconXaml
    {
        get
        {
            var icon = XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Add")]);
            if (IsIconOnly)
            {
                return XamlSnippet.WriteElement("DropDownButton",
                    [
                        ("ToolTip.Tip", "New"),
                        ("AutomationProperties.Name", "New")
                    ],
                    $"{icon}\n{NewMenu}");
            }

            var panel = XamlSnippet.WriteElement("StackPanel",
                [("Orientation", "Horizontal"), ("Spacing", "8")],
                $"{icon}\n{XamlSnippet.WriteElement("TextBlock", [("Text", "New")])}");

            return XamlSnippet.WriteElement("DropDownButton", [], $"{panel}\n{NewMenu}");
        }
    }

    /// <summary>
    ///     Gets the line under the flyout example that lists the shown columns.
    /// </summary>
    /// <value>An empty string until the first change of a column.</value>
    public string FlyoutOutput
    {
        get
        {
            if (!IsColumnChanged)
            {
                return string.Empty;
            }

            List<string> columns = ["Name"];
            if (IsDateColumnVisible)
            {
                columns.Add("Date modified");
            }

            if (IsSizeColumnVisible)
            {
                columns.Add("Size");
            }

            if (IsTypeColumnVisible)
            {
                columns.Add("Type");
            }

            return $"Columns: {string.Join(", ", columns)}";
        }
    }

    /// <summary>
    ///     Gets the XAML of the flyout example with the current options.
    /// </summary>
    /// <remarks>The XAML omits the default placement of a flyout, <see cref="PlacementMode.Bottom" />.</remarks>
    public string FlyoutXaml
    {
        get
        {
            var flyout = XamlSnippet.WriteElement("Flyout",
                [XamlSnippet.Attribute("Placement", FlyoutPlacement, PlacementMode.Bottom)],
                ColumnsPanel);

            return XamlSnippet.WriteElement("DropDownButton",
                [("Content", "Columns")],
                XamlSnippet.WriteElement("DropDownButton.Flyout", [], flyout));
        }
    }

    /// <summary>
    ///     Gets or sets a value indicating whether a column of the flyout example changed since the page opened.
    /// </summary>
    private bool IsColumnChanged { get; set; }

    private static string WriteFlyoutProperty(string flyout)
    {
        return XamlSnippet.WriteElement("DropDownButton.Flyout", [], flyout);
    }

    private static string WriteMenuItem(string header, string command, string? symbol = null)
    {
        var icon = symbol is null
            ? null
            : XamlSnippet.WriteElement("MenuItem.Icon", [], XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", symbol)]));

        return XamlSnippet.WriteElement("MenuItem",
            [
                ("Header", header),
                ("Command", $"{{Binding {command}}}"),
                ("CommandParameter", header)
            ],
            icon);
    }

    partial void OnIsDateColumnVisibleChanged(bool value)
    {
        IsColumnChanged = true;
    }

    partial void OnIsSizeColumnVisibleChanged(bool value)
    {
        IsColumnChanged = true;
    }

    partial void OnIsTypeColumnVisibleChanged(bool value)
    {
        IsColumnChanged = true;
    }

    [RelayCommand]
    private void Sort(string sortOrder)
    {
        SortOrder = sortOrder;
    }

    [RelayCommand]
    private void Create(string itemKind)
    {
        CreatedItem = itemKind;
    }
}
