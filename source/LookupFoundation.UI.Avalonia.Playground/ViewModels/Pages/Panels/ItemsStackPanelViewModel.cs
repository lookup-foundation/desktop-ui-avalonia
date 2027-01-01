using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

/// <summary>
///     Represents the view model of the items stack panel page: the rows and the option of the example, and its XAML.
/// </summary>
[UsedImplicitly]
public sealed partial class ItemsStackPanelViewModel : ObservableObject
{
    /// <summary>
    ///     Gets the continents, each of them before its cities.
    /// </summary>
    public IReadOnlyList<object> Rows { get; } =
    [
        .. SampleFaker.Create().Cities().GroupBy(static city => city.Continent).SelectMany(static group => group.Prepend<object>(new Continent
        {
            Name = group.Key,
            Cities = [.. group]
        }))
    ];

    /// <summary>
    ///     Gets or sets a value indicating whether the name of the current continent is at the top of the list.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(GroupsXaml))]
    public partial bool HasStickyHeaders { get; set; } = true;

    /// <summary>
    ///     Gets the XAML of the example with the current option.
    /// </summary>
    public string GroupsXaml => XamlSnippet.WriteElement("ListBox", [("ItemsSource", "{Binding Rows}")],
        XamlSnippet.WriteElement("ListBox.ItemsPanel", [],
            XamlSnippet.WriteElement("ItemsPanelTemplate", [],
                XamlSnippet.WriteElement("ui:ItemsStackPanel", [("GroupHeaderType", "models:Continent"), XamlSnippet.Attribute("AreStickyGroupHeadersEnabled", HasStickyHeaders, defaultValue: true)]))),
        XamlSnippet.WriteElement("ListBox.DataTemplates", [],
            XamlSnippet.WriteElement("DataTemplate", [("DataType", "models:Continent")],
                XamlSnippet.WriteElement("TextBlock", [("Theme", "{StaticResource BodyStrongTextBlockStyle}"), ("Text", "{Binding Name}")])),
            XamlSnippet.WriteElement("DataTemplate", [("DataType", "models:City")],
                XamlSnippet.WriteElement("TextBlock", [("Text", "{Binding Name}")]))));
}
