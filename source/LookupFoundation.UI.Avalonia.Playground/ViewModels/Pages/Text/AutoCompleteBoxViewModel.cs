using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Text;

/// <summary>
///     Represents the view model of the auto-complete box page: the options of the first example, the XAML the examples produce, and the city the data template example reports.
/// </summary>
[UsedImplicitly]
public sealed partial class AutoCompleteBoxViewModel : ObservableObject
{
    /// <summary>
    ///     Gets the XAML of the search example.
    /// </summary>
    public const string SearchXaml = """
                                     <AutoCompleteBox
                                         Classes="search"
                                         PlaceholderText="Search"
                                         FilterMode="Contains"
                                         ItemsSource="{Binding CityNames}" />
                                     """;

    /// <summary>
    ///     Gets the XAML of the data template example.
    /// </summary>
    public const string TemplateXaml = """
                                       <AutoCompleteBox
                                           PlaceholderText="City"
                                           FilterMode="Contains"
                                           ItemsSource="{Binding Cities}"
                                           SelectedItem="{Binding SelectedCity}"
                                           ValueMemberBinding="{Binding Name, x:DataType=models:City}">
                                           <AutoCompleteBox.ItemTemplate>
                                               <DataTemplate x:DataType="models:City">
                                                   <StackPanel>
                                                       <TextBlock Text="{Binding Name}" />
                                                       <TextBlock
                                                           Theme="{StaticResource CaptionTextBlockStyle}"
                                                           Foreground="{DynamicResource TextFillColorSecondaryBrush}"
                                                           Text="{Binding Country}" />
                                                   </StackPanel>
                                               </DataTemplate>
                                           </AutoCompleteBox.ItemTemplate>
                                       </AutoCompleteBox>
                                       """;

    /// <summary>
    ///     The text that the first example shows at start while it is empty.
    /// </summary>
    private const string DefaultPlaceholderText = "Search for a city";

    /// <summary>
    ///     The number of characters to type before the suggestions of the first example open at start: the default of the control.
    /// </summary>
    private const int DefaultMinimumPrefixLength = 1;

    /// <summary>
    ///     Gets the validation error that the error row of the state matrix shows.
    /// </summary>
    public static IReadOnlyList<object> StateErrors { get; } = ["The city is unknown. Pick a city from the suggestions."];

    /// <summary>
    ///     Gets the city names the first example suggests, in alphabetical order.
    /// </summary>
    public IReadOnlyList<string> CityNames { get; } = [.. SampleFaker.Create().CityNames(20).Order(StringComparer.CurrentCulture)];

    /// <summary>
    ///     Gets the cities with their countries the data template example suggests.
    /// </summary>
    public IReadOnlyList<City> Cities { get; } = SampleFaker.Create().Cities();

    /// <summary>
    ///     Gets the filter modes the first example offers.
    /// </summary>
    public IReadOnlyList<AutoCompleteFilterMode> FilterModes { get; } =
    [
        AutoCompleteFilterMode.StartsWith,
        AutoCompleteFilterMode.Contains,
        AutoCompleteFilterMode.StartsWithCaseSensitive,
        AutoCompleteFilterMode.ContainsCaseSensitive
    ];

    /// <summary>
    ///     Gets the numbers of typed characters that the first example offers before the suggestions open.
    /// </summary>
    public IReadOnlyList<int> PrefixLengths { get; } = [0, 1, 2, 3];

    /// <summary>
    ///     Gets or sets the text that the first example shows while it is empty.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AutoCompleteXaml))]
    public partial string PlaceholderText { get; set; } = DefaultPlaceholderText;

    /// <summary>
    ///     Gets or sets a value indicating whether the first example moves its placeholder above the text when the user types.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AutoCompleteXaml))]
    public partial bool IsPlaceholderFloating { get; set; }

    /// <summary>
    ///     Gets or sets how the first example matches the typed text against the cities.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AutoCompleteXaml))]
    public partial AutoCompleteFilterMode FilterMode { get; set; } = AutoCompleteFilterMode.StartsWith;

    /// <summary>
    ///     Gets or sets the number of characters to type before the suggestions of the first example open.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AutoCompleteXaml))]
    public partial int MinimumPrefixLength { get; set; } = DefaultMinimumPrefixLength;

    /// <summary>
    ///     Gets or sets a value indicating whether the first example completes the typed text with the first match.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AutoCompleteXaml))]
    public partial bool IsTextCompletionEnabled { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the first example shows an icon before the text.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AutoCompleteXaml))]
    public partial bool HasIcon { get; set; }

    /// <summary>
    ///     Gets or sets the city picked in the data template example.
    /// </summary>
    [ObservableProperty]
    public partial City? SelectedCity { get; set; }

    /// <summary>
    ///     Gets the line under the data template example that names the picked city and its country.
    /// </summary>
    /// <value>An empty string until the first pick, and while the text matches no city.</value>
    [ObservableProperty]
    public partial string TemplateOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the XAML of the first example with the current options.
    /// </summary>
    public string AutoCompleteXaml => XamlSnippet.WriteElement("AutoCompleteBox",
        [
            ("PlaceholderText", string.IsNullOrEmpty(PlaceholderText) ? null : PlaceholderText),
            XamlSnippet.Attribute("UseFloatingPlaceholder", IsPlaceholderFloating, defaultValue: false),
            XamlSnippet.Attribute("FilterMode", FilterMode, AutoCompleteFilterMode.StartsWith),
            XamlSnippet.Attribute("MinimumPrefixLength", MinimumPrefixLength, DefaultMinimumPrefixLength),
            XamlSnippet.Attribute("IsTextCompletionEnabled", IsTextCompletionEnabled, defaultValue: false),
            ("ItemsSource", "{Binding CityNames}")
        ],
        HasIcon
            ? XamlSnippet.WriteElement("AutoCompleteBox.InnerLeftContent", [], XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Location")]))
            : null);

    partial void OnSelectedCityChanged(City? value)
    {
        TemplateOutput = value is null ? string.Empty : $"Selected: {value.Name}, {value.Country}";
    }
}
