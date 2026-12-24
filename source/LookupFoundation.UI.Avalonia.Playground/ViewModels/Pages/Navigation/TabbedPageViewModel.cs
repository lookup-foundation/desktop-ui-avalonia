using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

/// <summary>
///     Represents the view model of the tabbed page page: the options of the first example and the XAML of each example.
/// </summary>
[UsedImplicitly]
public sealed partial class TabbedPageViewModel : ObservableObject
{
    /// <summary>
    ///     Gets the XAML of the tabbed page that creates a page for each item of a collection.
    /// </summary>
    public static string CollectionXaml { get; } = XamlSnippet.WriteElement("TabbedPage", [("ItemsSource", "{Binding CityNames}")],
        XamlSnippet.WriteElement("TabbedPage.PageTemplate", [],
            XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "x:String")],
                XamlSnippet.WriteElement("ContentPage", [("Header", "{Binding}")],
                    XamlSnippet.WriteElement("TextBlock", [("Margin", "16"), ("Text", "{Binding}")])))));

    /// <summary>
    ///     Gets the headers of the pages of the first example, in the order of the tabs.
    /// </summary>
    public IReadOnlyList<string> PageHeaders { get; } = ["Home", "Photos", "Settings"];

    /// <summary>
    ///     Gets the sides the tabs can take.
    /// </summary>
    public IReadOnlyList<TabPlacement> TabPlacements { get; } = [TabPlacement.Auto, TabPlacement.Top, TabPlacement.Bottom, TabPlacement.Left, TabPlacement.Right];

    /// <summary>
    ///     Gets the transitions between two pages that the first example offers.
    /// </summary>
    public IReadOnlyList<PageTransitionKind> Transitions { get; } =
        [PageTransitionKind.None, PageTransitionKind.HorizontalSlide, PageTransitionKind.VerticalSlide, PageTransitionKind.CrossFade];

    /// <summary>
    ///     Gets the cities the example over a collection shows, one page each.
    /// </summary>
    public IReadOnlyList<string> CityNames { get; } = SampleFaker.Create().CityNames(3);

    /// <summary>
    ///     Gets or sets the side of the tabs of the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TabsXaml))]
    public partial TabPlacement TabPlacement { get; set; } = TabPlacement.Auto;

    /// <summary>
    ///     Gets or sets the animation of the first example between two pages.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TabsXaml))]
    public partial PageTransitionKind Transition { get; set; } = PageTransitionKind.None;

    /// <summary>
    ///     Gets or sets a value indicating whether the second tab of the first example can be selected.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TabsXaml))]
    public partial bool IsPhotosTabEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the arrow keys and Ctrl+Tab move the first example to another page.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TabsXaml))]
    public partial bool IsKeyboardNavigationEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether a swipe moves the first example to another page.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TabsXaml))]
    public partial bool IsGestureEnabled { get; set; }

    /// <summary>
    ///     Gets the XAML of the first example with the current options.
    /// </summary>
    public string TabsXaml
    {
        get
        {
            var pages = PageHeaders.Select((header, index) => XamlSnippet.WriteElement("ContentPage",
                [
                    ("Header", header),
                    ("TabbedPage.IsTabEnabled", index == 1 && !IsPhotosTabEnabled ? "False" : null)
                ],
                XamlSnippet.WriteElement("ContentPage.Icon", [], XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", SymbolOf(header))])),
                XamlSnippet.WriteElement("TextBlock", [("Margin", "16"), ("Text", PageText(header))])));

            return XamlSnippet.WriteElement("TabbedPage",
                [
                    XamlSnippet.Attribute("TabPlacement", TabPlacement, TabPlacement.Auto),
                    XamlSnippet.Attribute("IsKeyboardNavigationEnabled", IsKeyboardNavigationEnabled, defaultValue: true),
                    XamlSnippet.Attribute("IsGestureEnabled", IsGestureEnabled, defaultValue: false)
                ],
                [Transition.WritePropertyElement("TabbedPage"), .. pages]);
        }
    }

    /// <summary>
    ///     Writes the text that a page of the first example shows.
    /// </summary>
    /// <param name="header">The header of the page.</param>
    /// <returns>A sentence that names the page.</returns>
    public static string PageText(string header)
    {
        return $"This is the {header} page.";
    }

    /// <summary>
    ///     Names the icon of a page of the first example.
    /// </summary>
    /// <param name="header">The header of the page.</param>
    /// <returns>The name of the symbol on the tab of the page.</returns>
    private static string SymbolOf(string header)
    {
        return header == "Photos" ? "Image" : header;
    }
}
