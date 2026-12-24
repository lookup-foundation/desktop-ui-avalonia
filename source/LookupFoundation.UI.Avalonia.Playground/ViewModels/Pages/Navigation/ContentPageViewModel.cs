using Avalonia.Layout;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Humanizer;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

/// <summary>
///     Represents the view model of the content page page: the options of each example, the XAML they produce, and the commands they report.
/// </summary>
[UsedImplicitly]
public sealed partial class ContentPageViewModel : ObservableObject
{
    /// <summary>
    ///     Gets the horizontal alignments the alignment example offers.
    /// </summary>
    public IReadOnlyList<HorizontalAlignment> HorizontalAlignments { get; } = [HorizontalAlignment.Stretch, HorizontalAlignment.Left, HorizontalAlignment.Center, HorizontalAlignment.Right];

    /// <summary>
    ///     Gets the vertical alignments the alignment example offers.
    /// </summary>
    public IReadOnlyList<VerticalAlignment> VerticalAlignments { get; } = [VerticalAlignment.Stretch, VerticalAlignment.Top, VerticalAlignment.Center, VerticalAlignment.Bottom];

    /// <summary>
    ///     Gets the names of the files the page with command bars lists.
    /// </summary>
    public IReadOnlyList<string> FileNames { get; } = [.. SampleFaker.Create().Files().Select(file => file.Name)];

    /// <summary>
    ///     Gets the text of the bottom command bar: the number of files.
    /// </summary>
    public string FilesSummary => "file".ToQuantity(FileNames.Count);

    /// <summary>
    ///     Gets or sets a value indicating whether the page with command bars shows its top command bar.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CommandBarsXaml))]
    public partial bool IsTopCommandBarVisible { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the page with command bars shows its bottom command bar.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CommandBarsXaml))]
    public partial bool IsBottomCommandBarVisible { get; set; } = true;

    /// <summary>
    ///     Gets the line under the page with command bars that names the command clicked last.
    /// </summary>
    /// <value>An empty string until the first click.</value>
    [ObservableProperty]
    public partial string CommandOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the horizontal alignment of the content of the alignment example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AlignmentXaml))]
    public partial HorizontalAlignment HorizontalContentAlignment { get; set; } = HorizontalAlignment.Center;

    /// <summary>
    ///     Gets or sets the vertical alignment of the content of the alignment example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AlignmentXaml))]
    public partial VerticalAlignment VerticalContentAlignment { get; set; } = VerticalAlignment.Center;

    /// <summary>
    ///     Gets the XAML of the page with command bars with the current options.
    /// </summary>
    public string CommandBarsXaml
    {
        get
        {
            var parts = new List<string>();
            if (IsTopCommandBarVisible)
            {
                parts.Add(XamlSnippet.WriteElement("ContentPage.TopCommandBar", [],
                    XamlSnippet.WriteElement("CommandBar", [],
                        WriteCommandButton("New", "Add"),
                        WriteCommandButton("Share", "Share"),
                        WriteCommandButton("Delete", "Delete"))));
            }

            if (IsBottomCommandBarVisible)
            {
                parts.Add(XamlSnippet.WriteElement("ContentPage.BottomCommandBar", [],
                    XamlSnippet.WriteElement("TextBlock", [("Margin", "12,8"), ("Text", FilesSummary)])));
            }

            parts.Add(XamlSnippet.WriteElement("ListBox", [("ItemsSource", "{Binding FileNames}")]));

            return XamlSnippet.WriteElement("ContentPage", [("Header", "Files")], parts);
        }
    }

    /// <summary>
    ///     Gets the XAML of the alignment example with the current options.
    /// </summary>
    public string AlignmentXaml => XamlSnippet.WriteElement("ContentPage",
        [
            XamlSnippet.Attribute("HorizontalContentAlignment", HorizontalContentAlignment, HorizontalAlignment.Stretch),
            XamlSnippet.Attribute("VerticalContentAlignment", VerticalContentAlignment, VerticalAlignment.Stretch)
        ],
        XamlSnippet.WriteElement("TextBlock", [("Text", "Nothing to show yet")]));

    /// <summary>
    ///     Writes the XAML of a button of the top command bar.
    /// </summary>
    /// <param name="label">The text under the icon.</param>
    /// <param name="symbol">The name of the icon.</param>
    /// <returns>The XAML of the button.</returns>
    private static string WriteCommandButton(string label, string symbol)
    {
        return XamlSnippet.WriteElement("CommandBarButton",
            [
                ("Label", label),
                ("Command", "{Binding RunCommand}"),
                ("CommandParameter", label)
            ],
            XamlSnippet.WriteElement("CommandBarButton.Icon", [], XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", symbol)])));
    }

    [RelayCommand]
    private void Run(string label)
    {
        CommandOutput = $"Clicked {label}";
    }
}
