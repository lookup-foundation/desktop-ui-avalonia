using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Collections;

/// <summary>
///     Represents the view model of the table view page: the sample cities, the options of the table example, the XAML they produce, and the output of the selection.
/// </summary>
/// <remarks>
///     A table view neither sorts nor groups its items.
///     The view model orders the items the example shows.
/// </remarks>
[UsedImplicitly]
public sealed partial class TableViewViewModel : ObservableObject
{
    /// <summary>
    ///     The sample cities in their original order.
    /// </summary>
    /// <remarks>The view model orders the cities of the table example from this list.</remarks>
    private readonly List<City> _cities = SampleFaker.Create().Cities();

    /// <summary>
    ///     Initializes a new instance of the <see cref="TableViewViewModel" /> class.
    /// </summary>
    public TableViewViewModel()
    {
        Cities = OrderCities(IsSortedByName);
    }

    /// <summary>
    ///     Gets the two cities each table view of the state matrix shows.
    /// </summary>
    public static IReadOnlyList<City> StateCities { get; } = City.CreateStateCities();

    /// <summary>
    ///     Gets the cities of the cell template example and of the comparison example.
    /// </summary>
    public IReadOnlyList<City> ComparedCities => _cities[..5];

    /// <summary>
    ///     Gets the selection modes the table example offers.
    /// </summary>
    public IReadOnlyList<SelectionMode> SelectionModes { get; } = [SelectionMode.Single, SelectionMode.Multiple, SelectionMode.Single | SelectionMode.AlwaysSelected];

    /// <summary>
    ///     Gets the cities the table example shows, in the order the options select.
    /// </summary>
    [ObservableProperty]
    public partial IReadOnlyList<City> Cities { get; private set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the table example lists the cities by name.
    /// </summary>
    [ObservableProperty]
    public partial bool IsSortedByName { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the table example shows the continent column.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TableXaml))]
    public partial bool IsContinentVisible { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the columns of the table example resize from the edge of their header.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TableXaml))]
    public partial bool CanUserResizeColumns { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the table example is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TableXaml))]
    public partial bool IsTableEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets the selection mode of the table example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TableXaml))]
    public partial SelectionMode SelectionMode { get; set; } = SelectionMode.Single;

    /// <summary>
    ///     Gets or sets the city the table example has selected.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TableOutput))]
    public partial City? SelectedCity { get; set; }

    /// <summary>
    ///     Gets the line under the table example that reports the selected city.
    /// </summary>
    /// <value>An empty string until the first selection.</value>
    public string TableOutput => SelectedCity is null ? string.Empty : $"Selected: {SelectedCity.Name}";

    /// <summary>
    ///     Gets the XAML of the table example with the current options.
    /// </summary>
    public string TableXaml => XamlSnippet.WriteElement("TableView",
        [
            ("ItemsSource", "{Binding Cities}"),
            ("SelectedItem", "{Binding SelectedCity}"),
            XamlSnippet.Attribute("SelectionMode", SelectionMode, SelectionMode.Single),
            XamlSnippet.Attribute("CanUserResizeColumns", CanUserResizeColumns, defaultValue: true),
            XamlSnippet.Attribute("IsEnabled", IsTableEnabled, defaultValue: true)
        ],
        XamlSnippet.WriteElement("TableView.Columns", [],
            XamlSnippet.WriteElement("TableViewColumn", [("Width", "*"), ("Header", "City"), ("Binding", "{Binding Name}")]),
            XamlSnippet.WriteElement("TableViewColumn", [("Width", "*"), ("Header", "Country"), ("Binding", "{Binding Country}")]),
            XamlSnippet.WriteElement("TableViewColumn",
                [("Width", "*"), ("Header", "Continent"), ("Binding", "{Binding Continent}"), XamlSnippet.Attribute("IsVisible", IsContinentVisible, defaultValue: true)]),
            XamlSnippet.WriteElement("TableViewColumn",
                [("Width", "120"), ("HorizontalContentAlignment", "Right"), ("Header", "Population"), ("Binding", "{Binding Population, StringFormat=N0}")])));

    /// <summary>
    ///     Gets the XAML of the cell template example.
    /// </summary>
    public string CellTemplateXaml { get; } = XamlSnippet.WriteElement("TableView", [("ItemsSource", "{Binding Cities}")],
        XamlSnippet.WriteElement("TableView.Columns", [],
            XamlSnippet.WriteElement("TableViewColumn", [("Width", "*"), ("Header", "City")],
                XamlSnippet.WriteElement("TableViewColumn.CellTemplate", [],
                    XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "models:City")],
                        XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "8")],
                            XamlSnippet.WriteElement("TextBlock", [("VerticalAlignment", "Center"), ("Text", "{Binding Name}")]),
                            XamlSnippet.WriteElement("ui:SymbolIcon",
                                [("FontSize", "16"), ("Symbol", "Star"), ("IsVisible", "{Binding IsCapital}"), ("ToolTip.Tip", "Capital")]))))),
            XamlSnippet.WriteElement("TableViewColumn", [("Width", "*"), ("Header", "Country"), ("Binding", "{Binding Country}")])));

    /// <summary>
    ///     Gets the XAML of the comparison example.
    /// </summary>
    public string ComparisonXaml { get; } = string.Join(separator: '\n',
        XamlSnippet.WriteElement("TableView", [("ItemsSource", "{Binding Cities}")],
            XamlSnippet.WriteElement("TableView.Columns", [],
                XamlSnippet.WriteElement("TableViewColumn", [("Width", "*"), ("Header", "City"), ("Binding", "{Binding Name}")]),
                XamlSnippet.WriteElement("TableViewColumn", [("Width", "*"), ("Header", "Country"), ("Binding", "{Binding Country}")]))),
        XamlSnippet.WriteElement("DataGrid", [("ItemsSource", "{Binding Cities}"), ("IsReadOnly", "True")],
            XamlSnippet.WriteElement("DataGrid.Columns", [],
                XamlSnippet.WriteElement("DataGridTextColumn", [("Width", "*"), ("Header", "City"), ("Binding", "{Binding Name}")]),
                XamlSnippet.WriteElement("DataGridTextColumn", [("Width", "*"), ("Header", "Country"), ("Binding", "{Binding Country}")]))));

    partial void OnIsSortedByNameChanged(bool value)
    {
        Cities = OrderCities(value);
    }

    private List<City> OrderCities(bool isSortedByName)
    {
        return isSortedByName
            ? _cities.OrderBy(city => city.Name, StringComparer.CurrentCulture).ToList()
            : _cities;
    }
}
