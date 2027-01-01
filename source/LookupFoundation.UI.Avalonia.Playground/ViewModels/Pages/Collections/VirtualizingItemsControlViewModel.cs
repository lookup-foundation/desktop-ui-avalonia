using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Humanizer;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Collections;

/// <summary>
///     Represents the view model of the virtualizing items control page: the items and the options of each example, the XAML they produce, and the output of the checked cities.
/// </summary>
[UsedImplicitly]
public sealed partial class VirtualizingItemsControlViewModel : ObservableObject
{
    /// <summary>
    ///     The number of files in the grid and the list examples.
    /// </summary>
    public const int FileCount = 1_000;

    /// <summary>
    ///     The number of cities in the flyout example.
    /// </summary>
    public const int CityCount = 200;

    /// <summary>
    ///     Initializes a new instance of the <see cref="VirtualizingItemsControlViewModel" /> class.
    /// </summary>
    public VirtualizingItemsControlViewModel()
    {
        var faker = SampleFaker.Create();
        Files = faker.Files(FileCount);
        Cities = [.. faker.CityNames(CityCount).Order(StringComparer.CurrentCulture).Select(name => new FilterOption { Name = name })];

        foreach (var city in Cities)
        {
            city.PropertyChanged += OnCityPropertyChanged;
        }
    }

    /// <summary>
    ///     Gets the files the grid and the list examples show.
    /// </summary>
    public IReadOnlyList<FileEntry> Files { get; }

    /// <summary>
    ///     Gets the cities the flyout example lists, in alphabetical order.
    /// </summary>
    public IReadOnlyList<FilterOption> Cities { get; }

    /// <summary>
    ///     Gets or sets a value indicating whether the cards of the grid example stretch over the free space of each row.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(GridXaml))]
    public partial bool IsItemStretchingEnabled { get; set; }

    /// <summary>
    ///     Gets the line under the flyout example that reports the number of checked cities.
    /// </summary>
    /// <value>An empty string until the first check.</value>
    [ObservableProperty]
    public partial string CityOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the XAML of the list example.
    /// </summary>
    public string ListXaml { get; } = WriteFileList(
        WritePanel(XamlSnippet.WriteElement("VirtualizingStackPanel", [])),
        XamlSnippet.WriteElement("Grid",
            [("Margin", "12,8"), ("ColumnDefinitions", "Auto,*"), ("RowDefinitions", "Auto,Auto"), ("ColumnSpacing", "12")],
            XamlSnippet.WriteElement("ui:SymbolIcon", [("Grid.RowSpan", "2"), ("Symbol", "Document"), ("FontSize", "20")]),
            XamlSnippet.WriteElement("TextBlock", [("Grid.Row", "0"), ("Grid.Column", "1"), ("Text", "{Binding Name}")]),
            XamlSnippet.WriteElement("TextBlock",
            [
                ("Theme", "{StaticResource CaptionTextBlockStyle}"),
                ("Grid.Row", "1"),
                ("Grid.Column", "1"),
                ("Foreground", "{DynamicResource TextFillColorSecondaryBrush}"),
                ("Text", "{Binding Details}")
            ])));

    /// <summary>
    ///     Gets the XAML of the grid example with the current options.
    /// </summary>
    /// <remarks>The XAML sets no panel while the cards don't stretch: the default panel places them in rows that wrap.</remarks>
    public string GridXaml => WriteFileList(
        IsItemStretchingEnabled ? WritePanel(XamlSnippet.WriteElement("ui:VirtualizingWrapPanel", [("IsItemStretchingEnabled", "True")])) : null,
        XamlSnippet.WriteElement("Border",
            [
                ("Margin", "4"),
                ("Padding", "12"),
                ("Background", "{DynamicResource CardBackgroundFillColorDefaultBrush}"),
                ("BorderBrush", "{DynamicResource CardStrokeColorDefaultBrush}"),
                ("BorderThickness", "1"),
                ("CornerRadius", "{DynamicResource OverlayCornerRadius}")
            ],
            XamlSnippet.WriteElement("StackPanel", [("Width", "120"), ("Spacing", "8")],
                XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Document"), ("FontSize", "32")]),
                XamlSnippet.WriteElement("TextBlock", [("HorizontalAlignment", "Center"), ("TextTrimming", "CharacterEllipsis"), ("Text", "{Binding Name}")]))));

    /// <summary>
    ///     Gets the XAML of the flyout example.
    /// </summary>
    public string FlyoutXaml { get; } = XamlSnippet.WriteElement("DropDownButton", [("Content", "Cities")],
        XamlSnippet.WriteElement("DropDownButton.Flyout", [],
            XamlSnippet.WriteElement("Flyout", [],
                XamlSnippet.WriteElement("ui:VirtualizingItemsControl", [("Width", "240"), ("MaxHeight", "320"), ("ItemsSource", "{Binding Cities}")],
                    WritePanel(XamlSnippet.WriteElement("VirtualizingStackPanel", [])),
                    XamlSnippet.WriteElement("ui:VirtualizingItemsControl.ItemTemplate", [],
                        XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "models:FilterOption")],
                            XamlSnippet.WriteElement("CheckBox", [("Content", "{Binding Name}"), ("IsChecked", "{Binding IsChecked}")])))))));

    private static string WriteFileList(string? panel, string itemTemplate)
    {
        var template = XamlSnippet.WriteElement("ui:VirtualizingItemsControl.ItemTemplate", [],
            XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "models:FileEntry")], itemTemplate));

        return XamlSnippet.WriteElement("ui:VirtualizingItemsControl", [("Height", "240"), ("ItemsSource", "{Binding Files}")],
            panel is null ? template : $"{panel}\n{template}");
    }

    private static string WritePanel(string panel)
    {
        return XamlSnippet.WriteElement("ui:VirtualizingItemsControl.ItemsPanel", [],
            XamlSnippet.WriteElement("ItemsPanelTemplate", [], panel));
    }

    private void OnCityPropertyChanged(object? sender, PropertyChangedEventArgs eventArgs)
    {
        if (eventArgs.PropertyName == nameof(FilterOption.IsChecked))
        {
            CityOutput = $"Selected: {"city".ToQuantity(Cities.Count(city => city.IsChecked))}";
        }
    }
}
