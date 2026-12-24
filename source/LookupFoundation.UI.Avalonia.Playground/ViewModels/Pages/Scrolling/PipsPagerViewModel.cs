using System.Globalization;
using Avalonia.Layout;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Scrolling;

/// <summary>
///     Represents the view model of the pips pager page: the options of each example, the XAML they produce, and the page the first example reports.
/// </summary>
[UsedImplicitly]
public sealed partial class PipsPagerViewModel : ObservableObject
{
    /// <summary>
    ///     Gets the XAML of the carousel with a pips pager below it.
    /// </summary>
    public const string CarouselXaml = """
                                       <StackPanel Spacing="12">
                                           <Carousel
                                               Height="160"
                                               ItemsSource="{Binding CityNames}"
                                               SelectedIndex="{Binding SelectedCityIndex}">
                                               <Carousel.ItemTemplate>
                                                   <DataTemplate x:DataType="x:String">
                                                       <Border CornerRadius="{DynamicResource OverlayCornerRadius}" Background="{DynamicResource CardBackgroundFillColorDefaultBrush}">
                                                           <TextBlock
                                                               Theme="{StaticResource SubtitleTextBlockStyle}"
                                                               HorizontalAlignment="Center"
                                                               VerticalAlignment="Center"
                                                               Text="{Binding}" />
                                                       </Border>
                                                   </DataTemplate>
                                               </Carousel.ItemTemplate>
                                           </Carousel>
                                           <PipsPager
                                               HorizontalAlignment="Center"
                                               NumberOfPages="{Binding CityNames.Count}"
                                               SelectedPageIndex="{Binding SelectedCityIndex}" />
                                       </StackPanel>
                                       """;

    /// <summary>
    ///     The default number of pips that the pager shows at once.
    /// </summary>
    /// <remarks>The XAML omits the default.</remarks>
    private const int DefaultMaxVisiblePips = 5;

    /// <summary>
    ///     Gets the orientations the pips pager offers.
    /// </summary>
    public IReadOnlyList<Orientation> Orientations { get; } = [Orientation.Horizontal, Orientation.Vertical];

    /// <summary>
    ///     Gets the cities the carousel example shows, one page each.
    /// </summary>
    public IReadOnlyList<string> CityNames { get; } = SampleFaker.Create().CityNames(5);

    /// <summary>
    ///     Gets or sets the number of pages of the pips pager.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PagerXaml), nameof(PagerOutput))]
    public partial int NumberOfPages { get; set; } = 8;

    /// <summary>
    ///     Gets or sets the number of pips that the pager shows at once.
    /// </summary>
    /// <remarks>The pips scroll to show the selected page.</remarks>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PagerXaml))]
    public partial int MaxVisiblePips { get; set; } = DefaultMaxVisiblePips;

    /// <summary>
    ///     Gets or sets the direction in which the pager arranges its pips.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PagerXaml))]
    public partial Orientation Orientation { get; set; } = Orientation.Horizontal;

    /// <summary>
    ///     Gets or sets a value indicating whether the pager shows the button that goes to the previous page.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PagerXaml))]
    public partial bool IsPreviousButtonVisible { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the pager shows the button that goes to the next page.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PagerXaml))]
    public partial bool IsNextButtonVisible { get; set; } = true;

    /// <summary>
    ///     Gets or sets the position of the selected page of the pips pager.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PagerOutput))]
    public partial int SelectedPageIndex { get; set; }

    /// <summary>
    ///     Gets or sets the position of the city that the carousel and its pips pager show.
    /// </summary>
    [ObservableProperty]
    public partial int SelectedCityIndex { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the person changed the page of the first example.
    /// </summary>
    /// <remarks>The output line is empty until the first change.</remarks>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PagerOutput))]
    private partial bool HasPaged { get; set; }

    /// <summary>
    ///     Gets the line under the pips pager that names the selected page.
    /// </summary>
    /// <value>An empty string until the first change of the page.</value>
    public string PagerOutput => HasPaged ? $"Page: {SelectedPageIndex + 1} of {NumberOfPages}" : string.Empty;

    /// <summary>
    ///     Gets the XAML of the pips pager with the current options.
    /// </summary>
    public string PagerXaml => XamlSnippet.WriteElement("PipsPager",
    [
        ("NumberOfPages", NumberOfPages.ToString(CultureInfo.InvariantCulture)),
        XamlSnippet.Attribute("MaxVisiblePips", MaxVisiblePips, DefaultMaxVisiblePips),
        XamlSnippet.Attribute("Orientation", Orientation, Orientation.Horizontal),
        XamlSnippet.Attribute("IsPreviousButtonVisible", IsPreviousButtonVisible, defaultValue: true),
        XamlSnippet.Attribute("IsNextButtonVisible", IsNextButtonVisible, defaultValue: true),
        ("SelectedPageIndex", "{Binding SelectedPageIndex}")
    ]);

    partial void OnSelectedPageIndexChanged(int value)
    {
        HasPaged = true;
    }
}
