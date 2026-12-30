using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Collections;

/// <summary>
///     Represents the view model of the key value list page: the city and the product of the examples, their options, and the XAML that the examples produce.
/// </summary>
[UsedImplicitly]
public sealed partial class KeyValueListViewModel : ObservableObject
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="KeyValueListViewModel" /> class.
    /// </summary>
    public KeyValueListViewModel()
    {
        var faker = SampleFaker.Create();
        City = faker.Cities()[0];
        Properties = faker.ProductProperties();
        Description = faker.Lorem.Paragraph(3);
    }

    /// <summary>
    ///     Gets the city that the examples describe.
    /// </summary>
    public City City { get; }

    /// <summary>
    ///     Gets the properties of the bound list.
    /// </summary>
    public IReadOnlyList<ProductProperty> Properties { get; }

    /// <summary>
    ///     Gets the description of the city: a text that is longer than a line.
    /// </summary>
    public string Description { get; }

    /// <summary>
    ///     Gets or sets the width of the list in the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial double Width { get; set; } = 280;

    /// <summary>
    ///     Gets or sets a value indicating whether the population of the city loads.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Population), nameof(LoadingXaml))]
    public partial bool IsLoading { get; set; } = true;

    /// <summary>
    ///     Gets the population of the city.
    /// </summary>
    /// <value><see langword="null" /> while the population loads.</value>
    public string? Population => IsLoading ? null : $"{City.Population:N0}";

    /// <summary>
    ///     Gets or sets the minimum width of the keys in the two lists of the last example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SectionsXaml))]
    public partial double MinKeyWidth { get; set; } = 96;

    /// <summary>
    ///     Gets the XAML of the first example with the current width.
    /// </summary>
    public string Xaml => XamlSnippet.WriteElement("ui:KeyValueList", [("Width", Width.ToString(CultureInfo.InvariantCulture))],
        WriteItem("Name", City.Name),
        WriteItem("Country", City.Country),
        WriteItem("Continent", City.Continent),
        WriteItem("Population", $"{City.Population:N0}"));

    /// <summary>
    ///     Gets the XAML of the list with long texts.
    /// </summary>
    public string LongTextsXaml => XamlSnippet.WriteElement("ui:KeyValueList", [],
        WriteItem("Name", City.Name),
        WriteItem("People who live in the city", $"{City.Population:N0}"),
        WriteItem("Description", Description));

    /// <summary>
    ///     Gets the XAML of the list with a value that loads.
    /// </summary>
    public string LoadingXaml => XamlSnippet.WriteElement("ui:KeyValueList", [],
        WriteItem("Name", City.Name),
        WriteItem("Population", Population, XamlSnippet.Attribute("IsLoading", IsLoading, defaultValue: false)),
        WriteItem("Country", City.Country));

    /// <summary>
    ///     Gets the XAML of the bound list.
    /// </summary>
    public string ItemsXaml { get; } = XamlSnippet.WriteElement("ui:KeyValueList", [("ItemsSource", "{Binding Properties}")],
        XamlSnippet.WriteElement("ui:KeyValueList.ItemContainerTheme", [],
            XamlSnippet.WriteElement("ControlTheme",
                [
                    ("TargetType", "ui:KeyValueItem"),
                    ("BasedOn", "{StaticResource {x:Type ui:KeyValueItem}}"),
                    ("x:DataType", "local:ProductProperty")
                ],
                XamlSnippet.WriteElement("Setter", [("Property", "Key"), ("Value", "{Binding Name}")]),
                XamlSnippet.WriteElement("Setter", [("Property", "Value"), ("Value", "{Binding Value}")]))));

    /// <summary>
    ///     Gets the XAML of the list with a text for the clipboard.
    /// </summary>
    public string ClipboardXaml { get; } = XamlSnippet.WriteElement("ui:KeyValueList", [],
        WriteItem("Length", "24.38 m", ("ClipboardText", "24.3817264")),
        WriteItem("Weight", "7.09 kg", ("ClipboardText", "7.0912458")));

    /// <summary>
    ///     Gets the XAML of the two lists with the current minimum width of the keys.
    /// </summary>
    public string SectionsXaml
    {
        get
        {
            var minKeyWidth = XamlSnippet.Attribute("MinKeyWidth", MinKeyWidth, defaultValue: 0);

            return XamlSnippet.WriteElement("StackPanel", [("Spacing", "12")],
                XamlSnippet.WriteElement("ui:KeyValueList", [minKeyWidth],
                    WriteItem("Name", City.Name),
                    WriteItem("Country", City.Country)),
                XamlSnippet.WriteElement("ui:KeyValueList", [minKeyWidth],
                    WriteItem("Population", $"{City.Population:N0}"),
                    WriteItem("Area", $"{City.Area:N0} km²")));
        }
    }

    private static string WriteItem(string key, string? value, params IEnumerable<(string Name, string? Value)> attributes)
    {
        return XamlSnippet.WriteElement("ui:KeyValueItem", [("Key", key), ("Value", value), .. attributes]);
    }
}
