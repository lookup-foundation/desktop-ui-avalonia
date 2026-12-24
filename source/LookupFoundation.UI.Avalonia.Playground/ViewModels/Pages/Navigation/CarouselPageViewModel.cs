using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

/// <summary>
///     Represents the view model of the carousel page page: the options of the first example and the XAML of each example.
/// </summary>
[UsedImplicitly]
public sealed partial class CarouselPageViewModel : ObservableObject
{
    /// <summary>
    ///     The name of the carousel page in the XAML of the first example: the pips pager binds to it by this name.
    /// </summary>
    private const string TourPagesName = "TourPages";

    /// <summary>
    ///     The name of the carousel page in the XAML of the example over a collection: the pips pager binds to it by this name.
    /// </summary>
    private const string CityPagesName = "CityPages";

    /// <summary>
    ///     The headers of the pages of the first example, in their order.
    /// </summary>
    private static readonly string[] PageHeaders = ["Welcome", "Sync your files", "Get started"];

    /// <summary>
    ///     Gets the XAML of the example that creates a page for each item of a collection.
    /// </summary>
    public static string CollectionXaml { get; } = XamlSnippet.WriteElement("StackPanel", [("Spacing", "12")],
        XamlSnippet.WriteElement("CarouselPage",
            [
                ("x:Name", CityPagesName),
                ("Height", "200"),
                ("ItemsSource", "{Binding CityNames}")
            ],
            XamlSnippet.WriteElement("CarouselPage.PageTemplate", [],
                XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "x:String")], WritePage("{Binding}")))),
        WritePager(CityPagesName, "{Binding CityNames.Count}"));

    /// <summary>
    ///     Gets the transitions between two pages that the first example offers.
    /// </summary>
    public IReadOnlyList<PageTransitionKind> Transitions { get; } =
        [PageTransitionKind.None, PageTransitionKind.HorizontalSlide, PageTransitionKind.VerticalSlide, PageTransitionKind.CrossFade];

    /// <summary>
    ///     Gets the cities the example over a collection shows, one page each.
    /// </summary>
    public IReadOnlyList<string> CityNames { get; } = SampleFaker.Create().CityNames(4);

    /// <summary>
    ///     Gets or sets the animation of the first example between two pages.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TourXaml))]
    public partial PageTransitionKind Transition { get; set; } = PageTransitionKind.HorizontalSlide;

    /// <summary>
    ///     Gets or sets a value indicating whether a swipe moves the first example to another page.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TourXaml))]
    public partial bool IsGestureEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the arrow keys move the focused first example to another page.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TourXaml))]
    public partial bool IsKeyboardNavigationEnabled { get; set; } = true;

    /// <summary>
    ///     Gets the XAML of the first example with the current options.
    /// </summary>
    public string TourXaml
    {
        get
        {
            var pages = PageHeaders.Select(WritePage);
            var carouselPage = XamlSnippet.WriteElement("CarouselPage",
                [
                    ("x:Name", TourPagesName),
                    ("Height", "200"),
                    XamlSnippet.Attribute("IsGestureEnabled", IsGestureEnabled, defaultValue: true),
                    XamlSnippet.Attribute("IsKeyboardNavigationEnabled", IsKeyboardNavigationEnabled, defaultValue: true)
                ],
                [Transition.WritePropertyElement("CarouselPage"), .. pages]);

            return XamlSnippet.WriteElement("StackPanel", [("Spacing", "12")], $"{carouselPage}\n{WritePager(TourPagesName, PageHeaders.Length.ToString(CultureInfo.InvariantCulture))}");
        }
    }

    /// <summary>
    ///     Writes a content page that centers its header in a subtitle.
    /// </summary>
    /// <param name="header">The header of the page, or a binding to it.</param>
    /// <returns>The XAML of the page.</returns>
    private static string WritePage(string header)
    {
        return XamlSnippet.WriteElement("ContentPage",
            [
                ("HorizontalContentAlignment", "Center"),
                ("VerticalContentAlignment", "Center"),
                ("Header", header)
            ],
            XamlSnippet.WriteElement("TextBlock", [("Theme", "{StaticResource SubtitleTextBlockStyle}"), ("Text", header)]));
    }

    /// <summary>
    ///     Writes the pips pager that follows the selected page of the carousel page.
    /// </summary>
    /// <param name="carouselPageName">The name of the carousel page.</param>
    /// <param name="numberOfPages">The number of pages, or a binding to it.</param>
    /// <returns>The XAML of the pips pager.</returns>
    private static string WritePager(string carouselPageName, string numberOfPages)
    {
        return XamlSnippet.WriteElement("PipsPager",
        [
            ("HorizontalAlignment", "Center"),
            ("NumberOfPages", numberOfPages),
            ("SelectedPageIndex", $"{{Binding #{carouselPageName}.SelectedIndex}}")
        ]);
    }
}
