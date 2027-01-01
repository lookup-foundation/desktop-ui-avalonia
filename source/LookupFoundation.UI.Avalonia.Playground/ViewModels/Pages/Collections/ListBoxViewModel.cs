using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Controls.Selection;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Humanizer;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Collections;

/// <summary>
///     Represents the view model of the list box page: the items and the options of each example, the XAML they produce, and the output of each example.
/// </summary>
[UsedImplicitly]
public sealed partial class ListBoxViewModel : ObservableObject
{
    /// <summary>
    ///     The number of files that one load adds to the incremental loading example.
    /// </summary>
    private const int FilePageSize = 20;

    /// <summary>
    ///     The number of files that the incremental loading example can load.
    /// </summary>
    private const int PagedFileCount = 100;

    /// <summary>
    ///     The names of the files that the incremental loading example loads page by page.
    /// </summary>
    private readonly IReadOnlyList<string> _pagedFileNames = SampleFaker.Create().Files(PagedFileCount).Select(file => file.Name).ToList();

    /// <summary>
    ///     Initializes a new instance of the <see cref="ListBoxViewModel" /> class.
    /// </summary>
    public ListBoxViewModel()
    {
        CitySelection.SelectionChanged += (_, _) => OnPropertyChanged(nameof(SelectionOutput));
        LoadedFiles = [.. _pagedFileNames.Take(FilePageSize)];
    }

    /// <summary>
    ///     Gets the themes the example with pictures lists.
    /// </summary>
    public static IReadOnlyList<ThemeVariant> Themes { get; } = [ThemeVariant.Default, ThemeVariant.Light, ThemeVariant.Dark];

    /// <summary>
    ///     Gets the cities the selection example lists, in alphabetical order.
    /// </summary>
    public IReadOnlyList<string> Cities { get; } = SampleFaker.Create().CityNames(10).Order(StringComparer.CurrentCulture).ToList();

    /// <summary>
    ///     Gets the selection of the selection example.
    /// </summary>
    public SelectionModel<string> CitySelection { get; } = new();

    /// <summary>
    ///     Gets the files the data template example lists.
    /// </summary>
    public IReadOnlyList<FileEntry> Files { get; } = SampleFaker.Create().Files();

    /// <summary>
    ///     Gets the names of the files the incremental loading example has loaded.
    /// </summary>
    public ObservableCollection<string> LoadedFiles { get; }

    /// <summary>
    ///     Gets or sets a value indicating whether the selection example selects several items.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectionMode), nameof(SelectionXaml))]
    public partial bool IsMultiple { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether a click on a selected item of the selection example clears its selection.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectionMode), nameof(SelectionXaml))]
    public partial bool IsToggle { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the selection example has one item selected at any time.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectionMode), nameof(SelectionXaml))]
    public partial bool IsAlwaysSelected { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the selection example is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectionXaml))]
    public partial bool IsSelectionEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets the file the data template example has selected.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FileOutput))]
    public partial FileEntry? SelectedFile { get; set; }

    /// <summary>
    ///     Gets or sets the theme the example with pictures has selected.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TilesOutput))]
    public partial ThemeVariant SelectedTheme { get; set; } = ThemeVariant.Default;

    /// <summary>
    ///     Gets or sets a value indicating whether the example with pictures is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TilesXaml))]
    public partial bool IsTilesEnabled { get; set; } = true;

    /// <summary>
    ///     Gets the line under the incremental loading example that reports the number of loaded files.
    /// </summary>
    /// <value>An empty string until the first load.</value>
    [ObservableProperty]
    public partial string IncrementalLoadingOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the selection mode of the selection example, combined from its options.
    /// </summary>
    public SelectionMode SelectionMode =>
        (IsMultiple ? SelectionMode.Multiple : SelectionMode.Single) |
        (IsToggle ? SelectionMode.Toggle : 0) |
        (IsAlwaysSelected ? SelectionMode.AlwaysSelected : 0);

    /// <summary>
    ///     Gets the line under the selection example that reports the selected cities.
    /// </summary>
    /// <value>An empty string while no city is selected.</value>
    public string SelectionOutput => CitySelection.SelectedItems.Count == 0
        ? string.Empty
        : $"Selected: {string.Join(", ", CitySelection.SelectedItems)}";

    /// <summary>
    ///     Gets the line under the data template example that reports the selected file.
    /// </summary>
    /// <value>An empty string until the first selection.</value>
    public string FileOutput => SelectedFile is null ? string.Empty : $"Selected: {SelectedFile.Name}";

    /// <summary>
    ///     Gets the line under the example with pictures that reports the selected theme.
    /// </summary>
    public string TilesOutput => $"Selected: {SelectedTheme}";

    /// <summary>
    ///     Gets the XAML of the selection example with the current options.
    /// </summary>
    public string SelectionXaml => XamlSnippet.WriteElement("ListBox",
    [
        ("ItemsSource", "{Binding Cities}"),
        ("Selection", "{Binding CitySelection}"),
        ("SelectionMode", SelectionMode == SelectionMode.Single ? null : SelectionMode.ToString().Replace(", ", ",", StringComparison.Ordinal)),
        XamlSnippet.Attribute("IsEnabled", IsSelectionEnabled, defaultValue: true)
    ]);

    /// <summary>
    ///     Gets the XAML of the data template example.
    /// </summary>
    public string FileXaml { get; } = XamlSnippet.WriteElement("ListBox", [("ItemsSource", "{Binding Files}"), ("SelectedItem", "{Binding SelectedFile}")],
        XamlSnippet.WriteElement("ListBox.ItemTemplate", [],
            XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "models:FileEntry")],
                XamlSnippet.WriteElement("Grid",
                    [("Margin", "0,8"), ("ColumnDefinitions", "Auto,*"), ("RowDefinitions", "Auto,Auto"), ("ColumnSpacing", "12")],
                    XamlSnippet.WriteElement("ui:SymbolIcon", [("Grid.RowSpan", "2"), ("Symbol", "Document"), ("FontSize", "20")]),
                    XamlSnippet.WriteElement("TextBlock", [("Grid.Column", "1"), ("Text", "{Binding Name}")]),
                    XamlSnippet.WriteElement("TextBlock",
                    [
                        ("Theme", "{StaticResource CaptionTextBlockStyle}"),
                        ("Grid.Row", "1"),
                        ("Grid.Column", "1"),
                        ("Foreground", "{DynamicResource TextFillColorSecondaryBrush}"),
                        ("Text", "{Binding Details}")
                    ])))));

    /// <summary>
    ///     Gets the XAML of the example with pictures, with the current option.
    /// </summary>
    public string TilesXaml => XamlSnippet.WriteElement("ListBox",
        [
            ("Classes", "tiles"),
            ("ItemsSource", "{Binding Themes}"),
            ("SelectedItem", "{Binding SelectedTheme}"),
            ("SelectionMode", "AlwaysSelected"),
            XamlSnippet.Attribute("IsEnabled", IsTilesEnabled, defaultValue: true)
        ],
        XamlSnippet.WriteElement("ListBox.ItemTemplate", [],
            XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "ThemeVariant")],
                XamlSnippet.WriteElement("StackPanel", [("Spacing", "8")],
                    XamlSnippet.WriteElement("ThemeVariantScope", [("RequestedThemeVariant", "{Binding}")],
                        XamlSnippet.WriteElement("Border",
                            [
                                ("Height", "80"),
                                ("Padding", "40,12,12,12"),
                                ("Background", "{DynamicResource SolidBackgroundFillColorTertiaryBrush}"),
                                ("CornerRadius", "{DynamicResource ControlCornerRadius}")
                            ],
                            XamlSnippet.WriteElement("Border", [("Background", "{DynamicResource AccentFillColorDefaultBrush}")]))),
                    XamlSnippet.WriteElement("TextBlock", [("Margin", "0,0,0,4"), ("HorizontalAlignment", "Center"), ("Text", "{Binding}")])))));

    /// <summary>
    ///     Gets the XAML of the incremental loading example.
    /// </summary>
    public string IncrementalLoadingXaml { get; } = XamlSnippet.WriteElement("ListBox", [("ItemsSource", "{Binding LoadedFiles}"), ("ui:IncrementalLoading.Command", "{Binding LoadMoreFilesCommand}")]);

    /// <summary>
    ///     Adds the next page of files to the incremental loading example.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanLoadMoreFiles))]
    private void LoadMoreFiles()
    {
        foreach (var name in _pagedFileNames.Skip(LoadedFiles.Count).Take(FilePageSize))
        {
            LoadedFiles.Add(name);
        }

        IncrementalLoadingOutput = $"Loaded {"file".ToQuantity(LoadedFiles.Count)}";
    }

    private bool CanLoadMoreFiles()
    {
        return LoadedFiles.Count < _pagedFileNames.Count;
    }
}
