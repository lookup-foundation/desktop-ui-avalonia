using System.Collections.ObjectModel;
using Avalonia.Collections;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Collections;

/// <summary>
///     Represents the view model of the data grid page: the sample cities grouped by continent, the options of each example, the XAML they produce, and the output of the selection.
/// </summary>
[UsedImplicitly]
public sealed partial class DataGridViewModel : ObservableObject
{
    /// <summary>
    ///     The grouping of the sample cities by continent that the grid example adds and removes as <see cref="IsGrouped" /> changes.
    /// </summary>
    private readonly DataGridGeneratedGroupDescription<City, string> _continentGroup = new(nameof(City.Continent), city => city.Continent);

    /// <summary>
    ///     Initializes a new instance of the <see cref="DataGridViewModel" /> class.
    /// </summary>
    public DataGridViewModel()
    {
        Cities = new DataGridCollectionView(SampleFaker.Create().Cities());
        Cities.GroupDescriptions.Add(_continentGroup);
    }

    /// <summary>
    ///     Gets the two cities each data grid of the state matrix shows.
    /// </summary>
    public static IReadOnlyList<City> StateCities { get; } = City.CreateStateCities();

    /// <summary>
    ///     Gets the grid line options the grid example offers.
    /// </summary>
    public IReadOnlyList<DataGridGridLinesVisibility> GridLinesOptions { get; } = Enum.GetValues<DataGridGridLinesVisibility>();

    /// <summary>
    ///     Gets the selection modes the grid example offers.
    /// </summary>
    public IReadOnlyList<DataGridSelectionMode> SelectionModes { get; } = Enum.GetValues<DataGridSelectionMode>();

    /// <summary>
    ///     Gets the header options the grid example offers.
    /// </summary>
    public IReadOnlyList<DataGridHeadersVisibility> HeadersVisibilities { get; } = [DataGridHeadersVisibility.Column, DataGridHeadersVisibility.Row, DataGridHeadersVisibility.All, DataGridHeadersVisibility.None];

    /// <summary>
    ///     Gets the numbers of frozen columns the grid example offers.
    /// </summary>
    public IReadOnlyList<int> FrozenColumnCounts { get; } = [0, 1, 2];

    /// <summary>
    ///     Gets the details visibility modes the row details example offers.
    /// </summary>
    public IReadOnlyList<DataGridRowDetailsVisibilityMode> RowDetailsVisibilityModes { get; } = Enum.GetValues<DataGridRowDetailsVisibilityMode>();

    /// <summary>
    ///     Gets the view of the cities that the grid example shows.
    /// </summary>
    public DataGridCollectionView Cities { get; }

    /// <summary>
    ///     Gets the capitals that the row details example shows.
    /// </summary>
    public IReadOnlyList<City> Capitals { get; } = SampleFaker.Create().Cities().Where(city => city.IsCapital).ToList();

    /// <summary>
    ///     Gets the cities that the header icons example and the pane example list, without grouping.
    /// </summary>
    public IReadOnlyList<City> ListedCities { get; } = SampleFaker.Create().Cities();

    /// <summary>
    ///     Gets the cities of the example with a button in each row.
    /// </summary>
    public ObservableCollection<City> VisitedCities { get; } = [.. SampleFaker.Create().Cities()];

    /// <summary>
    ///     Gets or sets a value indicating whether the grid example groups the cities by continent.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(GridXaml))]
    public partial bool IsGrouped { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether a drag of a column header of the grid example moves the column.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(GridXaml))]
    public partial bool CanUserReorderColumns { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether a drag of the edge of a column header of the grid example changes the width of the column.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(GridXaml))]
    public partial bool CanUserResizeColumns { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether a click on a column header of the grid example sorts the rows.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(GridXaml))]
    public partial bool CanUserSortColumns { get; set; } = true;

    /// <summary>
    ///     Gets or sets the headers the grid example shows.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(GridXaml))]
    public partial DataGridHeadersVisibility HeadersVisibility { get; set; } = DataGridHeadersVisibility.Column;

    /// <summary>
    ///     Gets or sets a value indicating whether the cells of the grid example reject editing.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(GridXaml))]
    public partial bool IsReadOnly { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the grid example is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(GridXaml))]
    public partial bool IsGridEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets the grid lines of the grid example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(GridXaml))]
    public partial DataGridGridLinesVisibility GridLines { get; set; } = DataGridGridLinesVisibility.All;

    /// <summary>
    ///     Gets or sets the selection mode of the grid example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(GridXaml))]
    public partial DataGridSelectionMode SelectionMode { get; set; } = DataGridSelectionMode.Extended;

    /// <summary>
    ///     Gets or sets the number of columns that stay in view while the grid example scrolls horizontally.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(GridXaml))]
    public partial int FrozenColumnCount { get; set; } = 1;

    /// <summary>
    ///     Gets or sets the city the grid example has selected last.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(GridOutput))]
    public partial City? SelectedCity { get; set; }

    /// <summary>
    ///     Gets or sets when the row details example shows the details of a row.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DetailsXaml))]
    public partial DataGridRowDetailsVisibilityMode RowDetailsVisibilityMode { get; set; } = DataGridRowDetailsVisibilityMode.VisibleWhenSelected;

    /// <summary>
    ///     Gets the line under the grid example that reports the selected city.
    /// </summary>
    /// <value>An empty string until the first selection.</value>
    public string GridOutput => SelectedCity is null ? string.Empty : $"Selected: {SelectedCity.Name}";

    /// <summary>
    ///     Gets the XAML of the grid example with the current options.
    /// </summary>
    /// <remarks>
    ///     The XAML omits the values the data grid theme sets: column headers, no reordering, no resizing, all grid lines, and the extended selection.
    ///     A comment names the grouping: the collection view sets it in code.
    /// </remarks>
    public string GridXaml => string.Join(separator: '\n',
    [
        .. IsGrouped ? (string[])["<!-- Cities is a DataGridCollectionView with a group description of Continent -->"] : [],
        XamlSnippet.WriteElement("DataGrid",
            [
                ("ItemsSource", "{Binding Cities}"),
                ("SelectedItem", "{Binding SelectedCity}"),
                XamlSnippet.Attribute("CanUserReorderColumns", CanUserReorderColumns, defaultValue: false),
                XamlSnippet.Attribute("CanUserResizeColumns", CanUserResizeColumns, defaultValue: false),
                XamlSnippet.Attribute("CanUserSortColumns", CanUserSortColumns, defaultValue: true),
                XamlSnippet.Attribute("FrozenColumnCount", FrozenColumnCount, defaultValue: 0),
                XamlSnippet.Attribute("GridLinesVisibility", GridLines, DataGridGridLinesVisibility.All),
                XamlSnippet.Attribute("HeadersVisibility", HeadersVisibility, DataGridHeadersVisibility.Column),
                XamlSnippet.Attribute("SelectionMode", SelectionMode, DataGridSelectionMode.Extended),
                XamlSnippet.Attribute("IsReadOnly", IsReadOnly, defaultValue: false),
                XamlSnippet.Attribute("IsEnabled", IsGridEnabled, defaultValue: true)
            ],
            XamlSnippet.WriteElement("DataGrid.Columns", [],
                XamlSnippet.WriteElement("DataGridTextColumn", [("Width", "140"), ("Header", "City"), ("Binding", "{Binding Name}"), ("SortDirection", "Ascending")]),
                XamlSnippet.WriteElement("DataGridTextColumn", [("Width", "140"), ("Header", "Country"), ("Binding", "{Binding Country}")]),
                XamlSnippet.WriteElement("DataGridTextColumn", [("Width", "140"), ("Header", "Continent"), ("Binding", "{Binding Continent}")]),
                XamlSnippet.WriteElement("DataGridTextColumn", [("Width", "120"), ("Header", "Population"), ("Binding", "{Binding Population, StringFormat=N0}")]),
                XamlSnippet.WriteElement("DataGridTextColumn", [("Width", "120"), ("Header", "Area, km²"), ("Binding", "{Binding Area, StringFormat=N0}")]),
                XamlSnippet.WriteElement("DataGridCheckBoxColumn", [("Width", "100"), ("Header", "Capital"), ("Binding", "{Binding IsCapital}")])))
    ]);

    /// <summary>
    ///     Gets the XAML of the row details example with the current visibility mode.
    /// </summary>
    public string DetailsXaml => XamlSnippet.WriteElement("DataGrid",
        [
            ("ItemsSource", "{Binding Capitals}"),
            ("IsReadOnly", "True"),
            XamlSnippet.Attribute("RowDetailsVisibilityMode", RowDetailsVisibilityMode, DataGridRowDetailsVisibilityMode.VisibleWhenSelected)
        ],
        XamlSnippet.WriteElement("DataGrid.RowDetailsTemplate", [], XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "models:City")],
            XamlSnippet.WriteElement("TextBlock",
            [
                ("Margin", "12,8"),
                ("Foreground", "{DynamicResource TextFillColorSecondaryBrush}"),
                ("Text", "{Binding Density, StringFormat='{}{0:N0} people per km²'}")
            ]))),
        XamlSnippet.WriteElement("DataGrid.Columns", [],
            XamlSnippet.WriteElement("DataGridTextColumn", [("Width", "*"), ("Header", "City"), ("Binding", "{Binding Name}")]),
            XamlSnippet.WriteElement("DataGridTextColumn", [("Width", "*"), ("Header", "Country"), ("Binding", "{Binding Country}")])));

    /// <summary>
    ///     Gets the XAML of the header icons example.
    /// </summary>
    public string HeaderIconsXaml { get; } = XamlSnippet.WriteElement("DataGrid", [("ItemsSource", "{Binding Cities}"), ("IsReadOnly", "True")],
        XamlSnippet.WriteElement("DataGrid.Columns", [],
            WriteIconColumn("City", "{Binding Name}", "City"),
            WriteIconColumn("Flag", "{Binding Country}", "Country"),
            XamlSnippet.WriteElement("DataGridCheckBoxColumn", [("Width", "64"), ("Binding", "{Binding IsCapital}")],
                XamlSnippet.WriteElement("DataGridCheckBoxColumn.Header", [],
                    XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Star"), ("ToolTip.Tip", "Capital"), ("AutomationProperties.Name", "Capital")])))));

    /// <summary>
    ///     Gets the XAML of the example with a button in each row.
    /// </summary>
    public string RowActionsXaml { get; } = XamlSnippet.WriteElement("DataGrid", [("ItemsSource", "{Binding Cities}"), ("IsReadOnly", "True")],
        XamlSnippet.WriteElement("DataGrid.Columns", [],
            XamlSnippet.WriteElement("DataGridTextColumn", [("Width", "*"), ("Header", "City"), ("Binding", "{Binding Name}")]),
            XamlSnippet.WriteElement("DataGridTemplateColumn", [("Width", "56"), ("CanUserSort", "False")],
                XamlSnippet.WriteElement("DataGridTemplateColumn.CellTemplate", [],
                    XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "models:City")],
                        XamlSnippet.WriteElement("StackPanel", [("Classes", "cellActions"), ("HorizontalAlignment", "Center"), ("Orientation", "Horizontal")],
                            XamlSnippet.WriteElement("Button",
                                [
                                    ("Classes", "subtle icon"),
                                    ("ToolTip.Tip", "Remove"),
                                    ("AutomationProperties.Name", "Remove"),
                                    ("Command", "{Binding $parent[DataGrid].((models:CitiesViewModel)DataContext).RemoveCityCommand}"),
                                    ("CommandParameter", "{Binding}")
                                ],
                                XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Delete")]))))))));

    /// <summary>
    ///     Gets the XAML of the pane example.
    /// </summary>
    public string PaneXaml { get; } = XamlSnippet.WriteElement("Border",
        [
            ("Background", "{DynamicResource CardBackgroundFillColorDefaultBrush}"),
            ("BorderBrush", "{DynamicResource CardStrokeColorDefaultBrush}"),
            ("BorderThickness", "1"),
            ("CornerRadius", "{DynamicResource OverlayCornerRadius}"),
            ("ClipToBounds", "True")
        ],
        XamlSnippet.WriteElement("DockPanel", [],
            XamlSnippet.WriteElement("TextBlock",
            [
                ("Theme", "{StaticResource BodyStrongTextBlockStyle}"),
                ("DockPanel.Dock", "Top"),
                ("Margin", "12"),
                ("Text", "Cities")
            ]),
            XamlSnippet.WriteElement("DataGrid", [("Classes", "subtle"), ("ItemsSource", "{Binding Cities}"), ("IsReadOnly", "True")],
                XamlSnippet.WriteElement("DataGrid.Columns", [],
                    XamlSnippet.WriteElement("DataGridTextColumn", [("Width", "*"), ("Header", "City"), ("Binding", "{Binding Name}")]),
                    XamlSnippet.WriteElement("DataGridTextColumn", [("Width", "*"), ("Header", "Country"), ("Binding", "{Binding Country}")])))));

    /// <summary>
    ///     Removes a city from the example with a button in each row.
    /// </summary>
    /// <param name="city">The city of the row.</param>
    [RelayCommand]
    private void RemoveCity(City city)
    {
        VisitedCities.Remove(city);
    }

    partial void OnIsGroupedChanged(bool value)
    {
        if (value)
        {
            Cities.GroupDescriptions.Add(_continentGroup);
        }
        else
        {
            Cities.GroupDescriptions.Remove(_continentGroup);
        }
    }

    /// <summary>
    ///     Writes the XAML of a text column whose header shows an icon next to the column name.
    /// </summary>
    /// <param name="symbol">The symbol of the icon.</param>
    /// <param name="binding">The binding of the cells.</param>
    /// <param name="name">The column name.</param>
    /// <returns>The XAML of the column.</returns>
    private static string WriteIconColumn(string symbol, string binding, string name)
    {
        return XamlSnippet.WriteElement("DataGridTextColumn", [("Width", "*"), ("Binding", binding)],
            XamlSnippet.WriteElement("DataGridTextColumn.Header", [],
                XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "8")],
                    XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", symbol)]),
                    XamlSnippet.WriteElement("TextBlock", [("Text", name)]))));
    }
}
