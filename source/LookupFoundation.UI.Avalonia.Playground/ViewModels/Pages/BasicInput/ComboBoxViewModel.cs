using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

/// <summary>
///     Represents the view model of the combo box page: the options of each example, the XAML they produce, and the time zone of the selected city.
/// </summary>
[UsedImplicitly]
public sealed partial class ComboBoxViewModel : ObservableObject
{
    /// <summary>
    ///     The XAML of the item template that shows the name and the time zone of a city.
    /// </summary>
    private const string CityItemTemplate = """
                                            <ComboBox.ItemTemplate>
                                                <DataTemplate x:DataType="models:City">
                                                    <StackPanel>
                                                        <TextBlock Text="{Binding Name}" />
                                                        <TextBlock
                                                            Theme="{StaticResource CaptionTextBlockStyle}"
                                                            Foreground="{DynamicResource TextFillColorSecondaryBrush}"
                                                            Text="{Binding TimeZone}" />
                                                    </StackPanel>
                                                </DataTemplate>
                                            </ComboBox.ItemTemplate>
                                            """;

    /// <summary>
    ///     The XAML of the selection box template that shows only the name of the selected city.
    /// </summary>
    private const string CitySelectionBoxItemTemplate = """
                                                        <ComboBox.SelectionBoxItemTemplate>
                                                            <DataTemplate x:DataType="models:City">
                                                                <TextBlock Text="{Binding Name}" />
                                                            </DataTemplate>
                                                        </ComboBox.SelectionBoxItemTemplate>
                                                        """;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ComboBoxViewModel" /> class.
    /// </summary>
    public ComboBoxViewModel()
    {
        SelectedTimeZone = Cities[3].TimeZone;
    }

    /// <summary>
    ///     Gets the colors the combo box with a header lists.
    /// </summary>
    public IReadOnlyList<string> Colors { get; } = ["Blue", "Green", "Orange", "Purple", "Red", "Yellow"];

    /// <summary>
    ///     Gets the font sizes the editable combo box lists.
    /// </summary>
    public IReadOnlyList<string> FontSizes { get; } = ["8", "9", "10", "11", "12", "14", "16", "18", "20", "24", "28", "36", "48", "72"];

    /// <summary>
    ///     Gets the cities the combo box over a data template lists, from west to east.
    /// </summary>
    public IReadOnlyList<City> Cities { get; } = SampleFaker.Create().CitiesInTimeZones(8);

    /// <summary>
    ///     Gets or sets the text of the label above the combo box with a header.
    /// </summary>
    /// <value>An empty string removes the label.</value>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeaderXaml), nameof(IsHeaderVisible))]
    public partial string Header { get; set; } = "Color";

    /// <summary>
    ///     Gets or sets the text that the combo box with a header shows while nothing is selected.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeaderXaml))]
    public partial string PlaceholderText { get; set; } = "Pick a color";

    /// <summary>
    ///     Gets or sets a value indicating whether the combo box with a header has the subtle class of a toolbar.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeaderXaml))]
    public partial bool IsSubtle { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the arrow keys step from the last color to the first and back.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeaderXaml))]
    public partial bool IsSelectionWrapped { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the combo box with a header is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeaderXaml))]
    public partial bool IsHeaderExampleEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets the color selected in the combo box with a header.
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ClearColorCommand))]
    public partial string? SelectedColor { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether a person can type into the editable combo box.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EditableXaml))]
    public partial bool IsEditable { get; set; } = true;

    /// <summary>
    ///     Gets or sets the text of the editable combo box.
    /// </summary>
    [ObservableProperty]
    public partial string? FontSizeText { get; set; } = "14";

    /// <summary>
    ///     Gets or sets a value indicating whether the selection box shows only the name of the selected city.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemplateXaml))]
    public partial bool IsSelectionBoxTemplateUsed { get; set; } = true;

    /// <summary>
    ///     Gets or sets the time zone of the city selected in the combo box over a data template.
    /// </summary>
    [ObservableProperty]
    public partial string? SelectedTimeZone { get; set; }

    /// <summary>
    ///     Gets the line under the combo box over a data template that names the time zone of the selected city.
    /// </summary>
    /// <value>An empty string until the first change of the selection.</value>
    [ObservableProperty]
    public partial string TemplateOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets a value indicating whether the label above the combo box with a header is shown.
    /// </summary>
    public bool IsHeaderVisible => !string.IsNullOrEmpty(Header);

    /// <summary>
    ///     Gets the XAML of the combo box with a header with the current options.
    /// </summary>
    /// <remarks>The XAML omits the label when <see cref="Header" /> is empty.</remarks>
    public string HeaderXaml
    {
        get
        {
            var comboBox = XamlSnippet.WriteElement("ComboBox",
            [
                ("x:Name", IsHeaderVisible ? "ColorBox" : null),
                ("Classes", IsSubtle ? "subtle" : null),
                ("PlaceholderText", string.IsNullOrEmpty(PlaceholderText) ? null : PlaceholderText),
                XamlSnippet.Attribute("WrapSelection", IsSelectionWrapped, defaultValue: false),
                XamlSnippet.Attribute("IsEnabled", IsHeaderExampleEnabled, defaultValue: true),
                ("ItemsSource", "{Binding Colors}"),
                ("SelectedItem", "{Binding SelectedColor}")
            ]);

            if (!IsHeaderVisible)
            {
                return comboBox;
            }

            var label = XamlSnippet.WriteElement("Label",
            [
                ("Padding", "0"),
                ("Content", Header),
                ("Target", "ColorBox")
            ]);

            return XamlSnippet.WriteElement("StackPanel", [("Spacing", "8")], $"{label}\n{comboBox}");
        }
    }

    /// <summary>
    ///     Gets the XAML of the editable combo box with the current options.
    /// </summary>
    public string EditableXaml => XamlSnippet.WriteElement("ComboBox",
    [
        XamlSnippet.Attribute("IsEditable", IsEditable, defaultValue: false),
        ("ItemsSource", "{Binding FontSizes}"),
        ("Text", "{Binding FontSize}")
    ]);

    /// <summary>
    ///     Gets the XAML of the combo box over a data template with the current options.
    /// </summary>
    /// <remarks>The XAML omits the selection box template when <see cref="IsSelectionBoxTemplateUsed" /> is <see langword="false" />.</remarks>
    public string TemplateXaml => XamlSnippet.WriteElement("ComboBox",
        [
            ("ItemsSource", "{Binding Cities}"),
            ("SelectedValueBinding", "{Binding TimeZone, x:DataType=models:City}"),
            ("SelectedValue", "{Binding SelectedTimeZone}")
        ],
        IsSelectionBoxTemplateUsed ? $"{CityItemTemplate}\n{CitySelectionBoxItemTemplate}" : CityItemTemplate);

    partial void OnSelectedTimeZoneChanged(string? oldValue, string? newValue)
    {
        // The first value comes from the constructor, not from a person.
        if (oldValue is null || newValue is null)
        {
            return;
        }

        TemplateOutput = $"Time zone: {newValue}";
    }

    [RelayCommand(CanExecute = nameof(CanClearColor))]
    private void ClearColor()
    {
        SelectedColor = null;
    }

    private bool CanClearColor()
    {
        return SelectedColor is not null;
    }
}
