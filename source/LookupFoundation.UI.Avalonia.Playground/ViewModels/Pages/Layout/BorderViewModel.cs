using System.Globalization;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

/// <summary>
///     Represents the view model of the border page: the options of each example and the XAML they produce.
/// </summary>
[UsedImplicitly]
public sealed partial class BorderViewModel : ObservableObject
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="BorderViewModel" /> class with the text of the examples drawn from the sample data.
    /// </summary>
    public BorderViewModel()
    {
        var faker = SampleFaker.Create();
        DocumentName = faker.DocumentName("docx");
        PlaceName = faker.Address.City();
        Places = faker.CityNames(3);
    }

    /// <summary>
    ///     Gets the XAML of the example with two panels.
    /// </summary>
    public static string IslandXaml { get; } = XamlSnippet.WriteElement("Grid", [("ColumnDefinitions", "*,2*"), ("ColumnSpacing", "8")],
        XamlSnippet.WriteElement("Border", [("Classes", "island")],
            XamlSnippet.WriteElement("ListBox", [("ItemsSource", "{Binding Places}"), ("SelectedItem", "{Binding Place}")])),
        XamlSnippet.WriteElement("Border", [("Classes", "island"), ("Grid.Column", "1"), ("Padding", "16")],
            XamlSnippet.WriteElement("TextBlock", [("Theme", "{StaticResource SubtitleTextBlockStyle}"), ("Text", "{Binding Place, TargetNullValue=Select a city}")])));

    /// <summary>
    ///     Gets the document name inside the border of the outline example.
    /// </summary>
    public string DocumentName { get; }

    /// <summary>
    ///     Gets the caption under the colored band of the clip example.
    /// </summary>
    public string PlaceName { get; }

    /// <summary>
    ///     Gets the cities that the first panel of the last example lists.
    /// </summary>
    public IReadOnlyList<string> Places { get; }

    /// <summary>
    ///     Gets or sets the width of the outline of the border, in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BorderXaml), nameof(BorderThickness))]
    public partial double OutlineWidth { get; set; } = 1;

    /// <summary>
    ///     Gets or sets the radius of the corners of the border, in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BorderXaml), nameof(CornerRadius))]
    public partial double CornerSize { get; set; } = 8;

    /// <summary>
    ///     Gets or sets the space between the outline and the content of the border, in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BorderXaml), nameof(Padding))]
    public partial double PaddingSize { get; set; } = 16;

    /// <summary>
    ///     Gets or sets a value indicating whether the rounded border clips its content to its corners.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ClipXaml))]
    public partial bool IsClippedToBounds { get; set; } = true;

    /// <summary>
    ///     Gets or sets the selected city, which the second panel of the last example shows.
    /// </summary>
    /// <value><see langword="null" /> until the first selection.</value>
    [ObservableProperty]
    public partial string? Place { get; set; }

    /// <summary>
    ///     Gets the outline of the border, of <see cref="OutlineWidth" /> on every side.
    /// </summary>
    public Thickness BorderThickness => new(OutlineWidth);

    /// <summary>
    ///     Gets the corners of the border, of <see cref="CornerSize" /> each.
    /// </summary>
    public CornerRadius CornerRadius => new(CornerSize);

    /// <summary>
    ///     Gets the space around the child of the border, of <see cref="PaddingSize" /> on every side.
    /// </summary>
    public Thickness Padding => new(PaddingSize);

    /// <summary>
    ///     Gets the XAML of the border with a background and an outline with the current options.
    /// </summary>
    public string BorderXaml => XamlSnippet.WriteElement("Border",
        [
            ("Padding", PaddingSize.ToString(CultureInfo.InvariantCulture)),
            ("Background", "{DynamicResource CardBackgroundFillColorDefaultBrush}"),
            ("BorderBrush", "{DynamicResource CardStrokeColorDefaultBrush}"),
            ("BorderThickness", OutlineWidth.ToString(CultureInfo.InvariantCulture)),
            ("CornerRadius", CornerSize.ToString(CultureInfo.InvariantCulture))
        ],
        XamlSnippet.WriteElement("TextBlock", [("Text", DocumentName), ("TextWrapping", "Wrap")]));

    /// <summary>
    ///     Gets the XAML of the rounded border with a colored header with the current options.
    /// </summary>
    public string ClipXaml => XamlSnippet.WriteElement("Border",
        [
            ("Width", "240"),
            ("BorderBrush", "{DynamicResource CardStrokeColorDefaultBrush}"),
            ("BorderThickness", "1"),
            ("CornerRadius", "16"),
            XamlSnippet.Attribute("ClipToBounds", IsClippedToBounds, defaultValue: false)
        ],
        XamlSnippet.WriteElement("StackPanel", [],
            XamlSnippet.WriteElement("Border", [("Height", "48"), ("Background", "{DynamicResource AccentFillColorDefaultBrush}")]),
            XamlSnippet.WriteElement("TextBlock", [("Margin", "12"), ("Text", PlaceName)])));
}
