using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

/// <summary>
///     Represents the view model of the tab strip page: the options of the first example, the XAML of each example, and the selected tab.
/// </summary>
[UsedImplicitly]
public sealed partial class TabStripViewModel : ObservableObject
{
    /// <summary>
    ///     Gets the XAML of the tab strip with an icon in each tab.
    /// </summary>
    public static string IconsXaml { get; } = XamlSnippet.WriteElement("TabStrip", [],
        WriteIconItem("Photos", "Image"),
        WriteIconItem("Folders", "Folder"),
        WriteIconItem("People", "People"));

    /// <summary>
    ///     Gets the headers of the tabs of the first example.
    /// </summary>
    public IReadOnlyList<string> TabHeaders { get; } = ["Overview", "Activity", "Settings"];

    /// <summary>
    ///     Gets or sets the position of the selected tab of the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedHeader))]
    public partial int SelectedIndex { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the last tab of the first example is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectionXaml))]
    public partial bool IsSettingsEnabled { get; set; } = true;

    /// <summary>
    ///     Gets the header of the selected tab: the text that the content below the tab strip shows.
    /// </summary>
    public string SelectedHeader => SelectedIndex >= 0 ? TabHeaders[SelectedIndex] : string.Empty;

    /// <summary>
    ///     Gets the XAML of the first example with the current options.
    /// </summary>
    public string SelectionXaml
    {
        get
        {
            var tabStrip = XamlSnippet.WriteElement("TabStrip",
                [("SelectedIndex", "{Binding SelectedIndex}")],
                TabHeaders.Select((header, index) => XamlSnippet.WriteElement("TabStripItem",
                [
                    ("Content", header),
                    ("IsEnabled", index == TabHeaders.Count - 1 && !IsSettingsEnabled ? "False" : null)
                ])));

            return XamlSnippet.WriteElement("StackPanel", [("Spacing", "12")],
                $"{tabStrip}\n{XamlSnippet.WriteElement("TextBlock", [("Text", "{Binding SelectedHeader}")])}");
        }
    }

    /// <summary>
    ///     Writes a tab with an icon before its text.
    /// </summary>
    /// <param name="text">The text of the tab.</param>
    /// <param name="symbol">The name of the icon.</param>
    /// <returns>The XAML of the tab.</returns>
    private static string WriteIconItem(string text, string symbol)
    {
        return XamlSnippet.WriteElement("TabStripItem", [("Content", text)],
            XamlSnippet.WriteElement("TabStripItem.Icon", [], XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", symbol)])));
    }
}
