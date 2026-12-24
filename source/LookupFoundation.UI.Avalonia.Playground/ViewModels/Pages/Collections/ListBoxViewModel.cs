using Avalonia.Controls;
using Avalonia.Controls.Selection;
using CommunityToolkit.Mvvm.ComponentModel;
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
    ///     Initializes a new instance of the <see cref="ListBoxViewModel" /> class.
    /// </summary>
    public ListBoxViewModel()
    {
        CitySelection.SelectionChanged += (_, _) => OnPropertyChanged(nameof(SelectionOutput));
    }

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
}
