using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

/// <summary>
///     Represents the view model of the carousel page: the options of the first example and the XAML of each example.
/// </summary>
[UsedImplicitly]
public sealed partial class CarouselViewModel : ObservableObject
{
    /// <summary>
    ///     The name of the carousel in the XAML of the examples: the buttons and the pips pager bind to it by this name.
    /// </summary>
    private const string CarouselName = "CityCarousel";

    /// <summary>
    ///     The XAML of the item template that draws a card with the name of a city.
    /// </summary>
    private static readonly string CityCardTemplate = XamlSnippet.WriteElement("Carousel.ItemTemplate", [],
        XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "x:String")],
            XamlSnippet.WriteElement("Border",
                [
                    ("Margin", "4,0"),
                    ("CornerRadius", "{DynamicResource OverlayCornerRadius}"),
                    ("Background", "{DynamicResource CardBackgroundFillColorDefaultBrush}")
                ],
                XamlSnippet.WriteElement("TextBlock",
                [
                    ("Theme", "{StaticResource SubtitleTextBlockStyle}"),
                    ("HorizontalAlignment", "Center"),
                    ("VerticalAlignment", "Center"),
                    ("Text", "{Binding}")
                ]))));

    /// <summary>
    ///     Gets the XAML of the example with a pips pager.
    /// </summary>
    public static string PagerXaml { get; } = XamlSnippet.WriteElement("StackPanel", [("Spacing", "12")],
        XamlSnippet.WriteElement("Carousel",
            [
                ("x:Name", CarouselName),
                ("Height", "160"),
                ("IsSwipeEnabled", "True"),
                ("ItemsSource", "{Binding CityNames}")
            ],
            CityCardTemplate),
        XamlSnippet.WriteElement("PipsPager",
        [
            ("HorizontalAlignment", "Center"),
            ("NumberOfPages", "{Binding CityNames.Count}"),
            ("SelectedPageIndex", $"{{Binding #{CarouselName}.SelectedIndex}}")
        ]));

    /// <summary>
    ///     Gets the transitions the first example offers.
    /// </summary>
    public IReadOnlyList<PageTransitionKind> Transitions { get; } =
        [PageTransitionKind.None, PageTransitionKind.HorizontalSlide, PageTransitionKind.VerticalSlide, PageTransitionKind.CrossFade];

    /// <summary>
    ///     Gets the cities the carousels show, one item each.
    /// </summary>
    public IReadOnlyList<string> CityNames { get; } = SampleFaker.Create().CityNames(6);

    /// <summary>
    ///     Gets or sets the animation of the first example between two items.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial PageTransitionKind Transition { get; set; } = PageTransitionKind.HorizontalSlide;

    /// <summary>
    ///     Gets or sets the part of the width that one item of the first example takes.
    /// </summary>
    /// <remarks>
    ///     A value of 1 shows one item.
    ///     A smaller value shows a part of the items on both sides.
    /// </remarks>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial double ViewportFraction { get; set; } = 1;

    /// <summary>
    ///     Gets or sets a value indicating whether a drag or a swipe moves the first example to another item.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial bool IsSwipeEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the first example goes from the last item to the first and back.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial bool WrapSelection { get; set; }

    /// <summary>
    ///     Gets the XAML of the first example with the current options.
    /// </summary>
    public string StandardXaml
    {
        get
        {
            var carousel = XamlSnippet.WriteElement("Carousel",
                [
                    ("x:Name", CarouselName),
                    ("Height", "160"),
                    ("ViewportFraction", ViewportFraction >= 1 ? null : ViewportFraction.ToString("0.0", CultureInfo.InvariantCulture)),
                    XamlSnippet.Attribute("IsSwipeEnabled", IsSwipeEnabled, defaultValue: false),
                    XamlSnippet.Attribute("WrapSelection", WrapSelection, defaultValue: false),
                    ("ItemsSource", "{Binding CityNames}")
                ],
                Transition.WritePropertyElement("Carousel"),
                CityCardTemplate);

            var buttons = XamlSnippet.WriteElement("StackPanel",
                [
                    ("HorizontalAlignment", "Center"),
                    ("Orientation", "Horizontal"),
                    ("Spacing", "8")
                ],
                XamlSnippet.WriteElement("Button", [("Content", "Previous"), ("Command", $"{{Binding #{CarouselName}.Previous}}")]),
                XamlSnippet.WriteElement("Button", [("Content", "Next"), ("Command", $"{{Binding #{CarouselName}.Next}}")]));

            return XamlSnippet.WriteElement("StackPanel", [("Spacing", "12")], $"{carousel}\n{buttons}");
        }
    }
}
