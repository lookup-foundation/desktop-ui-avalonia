using System.Collections.ObjectModel;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Humanizer;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

/// <summary>
///     Represents the view model of the tab control page: the options of the first example, the XAML of each example, and the open documents of the bound tabs.
/// </summary>
[UsedImplicitly]
public sealed partial class TabControlViewModel : ObservableObject
{
    /// <summary>
    ///     Gets the XAML of the example with bound tabs.
    /// </summary>
    public static string DocumentsXaml { get; } = XamlSnippet.WriteElement("TabControl",
        [("ItemsSource", "{Binding Documents}"), ("SelectedItem", "{Binding SelectedDocument}")],
        XamlSnippet.WriteElement("TabControl.ItemTemplate", [],
            XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "models:TabDocument")],
                XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "4")],
                    XamlSnippet.WriteElement("TextBlock", [("VerticalAlignment", "Center"), ("Text", "{Binding Name}")]),
                    XamlSnippet.WriteElement("Button",
                        [
                            ("Classes", "subtle"),
                            ("Padding", "4"),
                            ("ToolTip.Tip", "Close"),
                            ("AutomationProperties.Name", "Close"),
                            ("Command", "{Binding $parent[TabControl].((viewModels:DocumentsViewModel)DataContext).CloseDocumentCommand}"),
                            ("CommandParameter", "{Binding}")
                        ],
                        XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Dismiss"), ("FontSize", "12")]))))),
        XamlSnippet.WriteElement("TabControl.ContentTemplate", [],
            XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "models:TabDocument")],
                XamlSnippet.WriteElement("TextBlock",
                [
                    ("Margin", "12"),
                    ("TextWrapping", "Wrap"),
                    ("Text", "{Binding Text}")
                ]))));

    /// <summary>
    ///     The number of documents the example has added.
    /// </summary>
    /// <remarks>The count numbers the name of the next document.</remarks>
    private int _untitledCount;

    /// <summary>
    ///     Initializes a new instance of the <see cref="TabControlViewModel" /> class.
    /// </summary>
    public TabControlViewModel()
    {
        var faker = SampleFaker.Create();
        Documents = [.. ((string[])["txt", "txt", "md"]).Select(extension => new TabDocument { Name = faker.DocumentName(extension), Text = faker.Lorem.Lines(3) })];
        PhotosSummary = "photo".ToQuantity(faker.Random.Int(8, 40));
        DocumentsSummary = "document".ToQuantity(faker.Random.Int(2, 12));
        SharedSummary = $"Shared with {"person".ToQuantity(faker.Random.Int(2, 6))}";
        IconsXaml = XamlSnippet.WriteElement("TabControl", [],
            WriteIconTab("Photos", "Image", PhotosSummary),
            WriteIconTab("Documents", "Document", DocumentsSummary),
            WriteIconTab("Shared", "People", SharedSummary));
    }

    /// <summary>
    ///     Gets the headers of the tabs of the first example.
    /// </summary>
    public IReadOnlyList<string> TabHeaders { get; } = ["General", "Sharing", "History"];

    /// <summary>
    ///     Gets the placements the first example offers.
    /// </summary>
    public IReadOnlyList<Dock> Placements { get; } = [Dock.Top, Dock.Bottom, Dock.Left, Dock.Right];

    /// <summary>
    ///     Gets the transitions between two tabs that the first example offers.
    /// </summary>
    public IReadOnlyList<PageTransitionKind> Transitions { get; } =
        [PageTransitionKind.None, PageTransitionKind.HorizontalSlide, PageTransitionKind.VerticalSlide, PageTransitionKind.CrossFade];

    /// <summary>
    ///     Gets the number of photos that the first tab of the example with icons shows.
    /// </summary>
    public string PhotosSummary { get; }

    /// <summary>
    ///     Gets the number of documents that the second tab of the example with icons shows.
    /// </summary>
    public string DocumentsSummary { get; }

    /// <summary>
    ///     Gets the number of people that the third tab of the example with icons shows.
    /// </summary>
    public string SharedSummary { get; }

    /// <summary>
    ///     Gets the XAML of the example with icons.
    /// </summary>
    public string IconsXaml { get; }

    /// <summary>
    ///     Gets the documents the bound example shows, one per tab.
    /// </summary>
    public ObservableCollection<TabDocument> Documents { get; }

    /// <summary>
    ///     Gets or sets the side of the tab strip in the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PlacementXaml))]
    public partial Dock Placement { get; set; } = Dock.Top;

    /// <summary>
    ///     Gets or sets the animation of the first example between two tabs.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PlacementXaml))]
    public partial PageTransitionKind Transition { get; set; } = PageTransitionKind.None;

    /// <summary>
    ///     Gets or sets a value indicating whether the last tab of the first example is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PlacementXaml))]
    public partial bool IsHistoryEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets the selected document of the bound example.
    /// </summary>
    [ObservableProperty]
    public partial TabDocument? SelectedDocument { get; set; }

    /// <summary>
    ///     Gets the line under the bound example that names the last change to the open documents.
    /// </summary>
    /// <value>An empty string until the first change.</value>
    [ObservableProperty]
    public partial string DocumentsOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the XAML of the first example with the current options.
    /// </summary>
    public string PlacementXaml
    {
        get
        {
            var tabs = TabHeaders.Select((header, index) => XamlSnippet.WriteElement("TabItem",
                [
                    ("Header", header),
                    ("IsEnabled", index == TabHeaders.Count - 1 && !IsHistoryEnabled ? "False" : null)
                ],
                XamlSnippet.WriteElement("TextBlock", [("Margin", "12"), ("Text", $"{header} settings")])));

            return XamlSnippet.WriteElement("TabControl",
                [XamlSnippet.Attribute("TabStripPlacement", Placement, Dock.Top)],
                [Transition.WritePropertyElement("TabControl"), .. tabs]);
        }
    }

    [RelayCommand]
    private void AddDocument()
    {
        _untitledCount++;

        var document = new TabDocument { Name = $"Untitled {_untitledCount}.txt", Text = string.Empty };
        Documents.Add(document);
        SelectedDocument = document;

        DocumentsOutput = $"Created {document.Name}";
    }

    [RelayCommand]
    private void CloseDocument(TabDocument document)
    {
        if (!Documents.Remove(document))
        {
            return;
        }

        DocumentsOutput = $"Closed {document.Name}, {"document".ToQuantity(Documents.Count)} open";
    }

    /// <summary>
    ///     Writes a tab with an icon before its header.
    /// </summary>
    /// <param name="header">The header of the tab.</param>
    /// <param name="symbol">The name of the icon.</param>
    /// <param name="text">The text the tab shows.</param>
    /// <returns>The XAML of the tab.</returns>
    private static string WriteIconTab(string header, string symbol, string text)
    {
        return XamlSnippet.WriteElement("TabItem", [("Header", header)],
            XamlSnippet.WriteElement("TabItem.Icon", [], XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", symbol)])),
            XamlSnippet.WriteElement("TextBlock", [("Margin", "12"), ("Text", text)]));
    }
}
