using CommunityToolkit.Mvvm.ComponentModel;
using Humanizer;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.MenusAndToolbars;

/// <summary>
///     Represents the view model of the search toolbar page: the options of each example, the XAML they produce, and the items that the searches find.
/// </summary>
[UsedImplicitly]
public sealed partial class SearchToolbarViewModel : ObservableObject
{
    /// <summary>
    ///     The files that the search of the first example finds.
    /// </summary>
    private static readonly IReadOnlyList<FileEntry> Files = SampleFaker.Create().Files(count: 50);

    /// <summary>
    ///     The cities that the search of the list example finds.
    /// </summary>
    private static readonly IReadOnlyList<City> Cities = SampleFaker.Create().Cities();

    /// <summary>
    ///     Gets or sets the width of the toolbar of the first example, in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ToolbarXaml))]
    public partial double ToolbarWidth { get; set; } = 420;

    /// <summary>
    ///     Gets or sets the text of the search of the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FileOutput))]
    public partial string? FileSearchText { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the closed search of the list example is a button at every width.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ListXaml))]
    public partial bool IsSearchAlwaysCollapsed { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the open search of the list example remains open while it has a text.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ListXaml))]
    public partial bool IsSearchOpenWithText { get; set; } = true;

    /// <summary>
    ///     Gets or sets the text of the search of the list example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FoundCities))]
    public partial string? CitySearchText { get; set; }

    /// <summary>
    ///     Gets the line under the first example with the number of found files.
    /// </summary>
    /// <value>An empty string without a text in the search.</value>
    public string FileOutput => string.IsNullOrEmpty(FileSearchText)
        ? string.Empty
        : $"Found: {"file".ToQuantity(Files.Count(file => file.Name.Contains(FileSearchText, StringComparison.OrdinalIgnoreCase)))}";

    /// <summary>
    ///     Gets the cities whose names contain <see cref="CitySearchText" />.
    /// </summary>
    public IReadOnlyList<City> FoundCities => [.. Cities.Where(city => city.Name.Contains(CitySearchText ?? string.Empty, StringComparison.OrdinalIgnoreCase))];

    /// <summary>
    ///     Gets the XAML of the first example with the current options.
    /// </summary>
    public string ToolbarXaml => XamlSnippet.WriteElement("ui:SearchToolbar", [XamlSnippet.Attribute("Width", ToolbarWidth, double.NaN), ("Header", "Files"), ("SearchTip", "Search files")],
        WriteSearchBox("Search files"),
        XamlSnippet.WriteElement("ui:SearchToolbar.EndTools", [], WriteButton("ArrowSort")),
        XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "4")], WriteButton("Add"), WriteButton("Share")));

    /// <summary>
    ///     Gets the XAML of the list example with the current options.
    /// </summary>
    public string ListXaml => XamlSnippet.WriteElement("ui:SearchToolbar",
        [
            ("Header", "Cities"),
            ("HorizontalContentAlignment", "Right"),
            ("SearchTip", "Search cities"),
            XamlSnippet.Attribute("IsSearchAlwaysCollapsed", IsSearchAlwaysCollapsed, defaultValue: false),
            XamlSnippet.Attribute("IsSearchOpenWithText", IsSearchOpenWithText, defaultValue: false)
        ],
        WriteSearchBox("Search cities"),
        WriteButton("Add"));

    private static string WriteSearchBox(string placeholder)
    {
        return XamlSnippet.WriteElement("ui:SearchToolbar.SearchBox", [],
            XamlSnippet.WriteElement("TextBox", [("PlaceholderText", placeholder), ("Text", "{Binding SearchText}")]));
    }

    private static string WriteButton(string symbol)
    {
        return XamlSnippet.WriteElement("Button", [("Classes", "subtle icon")],
            XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", symbol)]));
    }
}
