using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

/// <summary>
///     Represents the view model of the sticky decorator page: the sections of the examples, the option of the first example, and the XAML of each example.
/// </summary>
[UsedImplicitly]
public sealed partial class StickyDecoratorViewModel : ObservableObject
{
    /// <summary>
    ///     Gets the continents with their cities, a section for each continent.
    /// </summary>
    public IReadOnlyList<Continent> Continents { get; } =
    [
        .. SampleFaker.Create().Cities().GroupBy(static city => city.Continent).Select(static group => new Continent
        {
            Name = group.Key,
            Cities = [.. group]
        })
    ];

    /// <summary>
    ///     Gets or sets the distance from a heading of the first example to the top of the list, in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BesideXaml), nameof(Padding))]
    public partial double PaddingSize { get; set; } = 6;

    /// <summary>
    ///     Gets the space around a heading of the first example.
    /// </summary>
    public Thickness Padding => new(PaddingSize);

    /// <summary>
    ///     Gets the XAML of the first example with the current options.
    /// </summary>
    public string BesideXaml => WriteSections(XamlSnippet.WriteElement("Grid", [("ColumnDefinitions", "120,*")],
        XamlSnippet.WriteElement("ui:StickyDecorator", [XamlSnippet.Attribute("Padding", PaddingSize, defaultValue: 0)],
            XamlSnippet.WriteElement("TextBlock", [("Text", "{Binding Name}")])),
        XamlSnippet.WriteElement("ItemsControl", [("Grid.Column", "1"), ("ItemsSource", "{Binding Cities}")])));

    /// <summary>
    ///     Gets the XAML of the example whose headings cover the rows.
    /// </summary>
    public string AboveXaml { get; } = WriteSections(XamlSnippet.WriteElement("Panel", [],
        XamlSnippet.WriteElement("ItemsControl", [("Margin", "0,32,0,0"), ("ItemsSource", "{Binding Cities}")]),
        XamlSnippet.WriteElement("ui:StickyDecorator", [],
            XamlSnippet.WriteElement("Border", [("Height", "32"), ("Background", "{DynamicResource SolidBackgroundFillColorBaseBrush}")],
                XamlSnippet.WriteElement("TextBlock", [("Text", "{Binding Name}")])))));

    private static string WriteSections(string section)
    {
        return XamlSnippet.WriteElement("ScrollViewer", [],
            XamlSnippet.WriteElement("ItemsControl", [("ItemsSource", "{Binding Continents}")],
                XamlSnippet.WriteElement("ItemsControl.ItemTemplate", [],
                    XamlSnippet.WriteElement("DataTemplate", [], section))));
    }
}
