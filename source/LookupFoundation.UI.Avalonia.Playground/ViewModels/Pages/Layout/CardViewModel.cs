using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Humanizer;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

/// <summary>
///     Represents the view model of the card page: the sample data and the options of the examples, the XAML they produce, and the output of the footer actions.
/// </summary>
[UsedImplicitly]
public sealed partial class CardViewModel : ObservableObject
{
    /// <summary>
    ///     The number of cities of the grid example.
    /// </summary>
    private const int CityCount = 3;

    /// <summary>
    ///     The footer of the content example: the time since its content changed, such as <c>Updated 2 days ago</c>.
    /// </summary>
    private readonly string _updatedText;

    /// <summary>
    ///     Initializes a new instance of the <see cref="CardViewModel" /> class with the content of the cards drawn from the sample data.
    /// </summary>
    /// <param name="timeProvider">The clock that dates the update of the content example.</param>
    public CardViewModel(TimeProvider timeProvider)
    {
        var faker = SampleFaker.Create();
        var now = timeProvider.GetLocalNow().DateTime;

        PlaceName = faker.Address.City();
        PlaceAddress = faker.Address.StreetAddress();
        _updatedText = $"Updated {now.AddHours(-faker.Random.Int(min: 2, max: 72)).Humanize(utcDate: false, dateToCompareAgainst: now)}";
        Comment = faker.Comments(now, count: 1)[0];
        Attachment = faker.File("pdf");
        SharedFileName = faker.DocumentName("docx");
        SharedBy = $"Shared by {faker.Name.FullName()}";
        Cities = faker.Cities().Take(CityCount).ToList();
    }

    /// <summary>
    ///     Gets the name of the place the content example shows.
    /// </summary>
    public string PlaceName { get; }

    /// <summary>
    ///     Gets the address of the place the content example shows.
    /// </summary>
    public string PlaceAddress { get; }

    /// <summary>
    ///     Gets the comment the template example shows.
    /// </summary>
    public Comment Comment { get; }

    /// <summary>
    ///     Gets the file attached to the comment of the template example, the footer of its card.
    /// </summary>
    public FileEntry Attachment { get; }

    /// <summary>
    ///     Gets the name of the shared file the actions example shows.
    /// </summary>
    public string SharedFileName { get; }

    /// <summary>
    ///     Gets the line under the name of the shared file of the actions example.
    /// </summary>
    public string SharedBy { get; }

    /// <summary>
    ///     Gets the cities of the grid example.
    /// </summary>
    public IReadOnlyList<City> Cities { get; }

    /// <summary>
    ///     Gets or sets a value indicating whether the content example shows a footer.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ContentXaml), nameof(FooterText))]
    public partial bool HasFooter { get; set; } = true;

    /// <summary>
    ///     Gets the footer of the content example, or <see langword="null" /> when the example shows none.
    /// </summary>
    public string? FooterText => HasFooter ? _updatedText : null;

    /// <summary>
    ///     Gets the report of the latest action in the footer of the actions example.
    /// </summary>
    /// <value>An empty string until the first click.</value>
    [ObservableProperty]
    public partial string ActionsOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the XAML of the content example with the current options.
    /// </summary>
    public string ContentXaml => XamlSnippet.WriteElement("ui:Card", [("Footer", FooterText)],
        WriteTitle(PlaceName, XamlSnippet.WriteElement("TextBlock", [("Text", PlaceAddress), ("TextWrapping", "Wrap")])));

    /// <summary>
    ///     Gets the XAML of the template example.
    /// </summary>
    public string TemplateXaml => XamlSnippet.WriteElement("ui:Card", [("Footer", "{Binding Attachment}")],
        XamlSnippet.WriteElement("ui:Card.FooterTemplate", [],
            XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "models:FileEntry")],
                XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "8")],
                    XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Document")]),
                    XamlSnippet.WriteElement("TextBlock", [("Text", "{Binding Name}")]),
                    XamlSnippet.WriteElement("TextBlock", [("Foreground", "{DynamicResource TextFillColorSecondaryBrush}"), ("Text", "{Binding Details}")])))),
        WriteTitle(Comment.Author, XamlSnippet.WriteElement("TextBlock", [("Text", Comment.Text), ("TextWrapping", "Wrap")])));

    /// <summary>
    ///     Gets the XAML of the actions example.
    /// </summary>
    public string ActionsXaml => XamlSnippet.WriteElement("ui:Card", [],
        WriteTitle(SharedFileName, XamlSnippet.WriteElement("TextBlock", [("Text", SharedBy), ("TextWrapping", "Wrap")])),
        XamlSnippet.WriteElement("ui:Card.Footer", [],
            XamlSnippet.WriteElement("StackPanel", [("HorizontalAlignment", "Right"), ("Orientation", "Horizontal"), ("Spacing", "8")],
                XamlSnippet.WriteElement("Button", [("Command", "{Binding DismissCommand}"), ("Content", "Dismiss")]),
                XamlSnippet.WriteElement("Button", [("Classes", "accent"), ("Command", "{Binding OpenCommand}"), ("Content", "Open")]))));

    /// <summary>
    ///     Gets the XAML of the grid example.
    /// </summary>
    /// <remarks>
    ///     The cities come from a collection.
    ///     The XAML places the cards in an items control.
    /// </remarks>
    public string GridXaml { get; } = XamlSnippet.WriteElement("ItemsControl", [("ItemsSource", "{Binding Cities}")],
        XamlSnippet.WriteElement("ItemsControl.ItemsPanel", [],
            XamlSnippet.WriteElement("ItemsPanelTemplate", [],
                XamlSnippet.WriteElement("ui:AdaptiveGrid", [("MinItemWidth", "200")]))),
        XamlSnippet.WriteElement("ItemsControl.ItemTemplate", [],
            XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "models:City")],
                XamlSnippet.WriteElement("ui:Card", [("VerticalAlignment", "Stretch")],
                    WriteTitle("{Binding Name}", XamlSnippet.WriteElement("TextBlock", [("Foreground", "{DynamicResource TextFillColorSecondaryBrush}"), ("Text", "{Binding Country}")]))))));

    private static string WriteTitle(string title, string body)
    {
        return XamlSnippet.WriteElement("StackPanel", [("Spacing", "4")],
            XamlSnippet.WriteElement("TextBlock", [("Theme", "{StaticResource BodyStrongTextBlockStyle}"), ("Text", title)]),
            body);
    }

    [RelayCommand]
    private void Open()
    {
        ActionsOutput = $"Opened {SharedFileName}";
    }

    [RelayCommand]
    private void Dismiss()
    {
        ActionsOutput = $"Dismissed {SharedFileName}";
    }
}
