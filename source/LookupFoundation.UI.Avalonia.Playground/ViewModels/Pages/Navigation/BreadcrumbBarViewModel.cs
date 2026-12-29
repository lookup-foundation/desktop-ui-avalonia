using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

/// <summary>
///     Represents the view model of the breadcrumb bar page: a navigation path of text entries with its options, and a path of folders that a click opens.
/// </summary>
[UsedImplicitly]
public sealed partial class BreadcrumbBarViewModel : ObservableObject
{
    /// <summary>
    ///     The names of the folders that the folder path shows at start and after a reset, from the root to the open folder.
    /// </summary>
    private static readonly string[] FolderNames = ["Home", "Documents", "Projects", "Kitchen renovation", "Drawings"];

    /// <summary>
    ///     Initializes a new instance of the <see cref="BreadcrumbBarViewModel" /> class.
    /// </summary>
    public BreadcrumbBarViewModel()
    {
        ResetFolders();
    }

    /// <summary>
    ///     Gets the XAML of the folder path: an item template that draws a folder icon before the name of each folder.
    /// </summary>
    public static string FolderXaml { get; } = XamlSnippet.WriteElement("ui:BreadcrumbBar",
        [
            ("ItemsSource", "{Binding Folders}"),
            ("ItemClicked", "OnFolderBarItemClicked")
        ],
        XamlSnippet.WriteElement("ui:BreadcrumbBar.ItemTemplate", [],
            XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "models:BreadcrumbFolder")],
                XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "4")],
                    XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Folder")]),
                    XamlSnippet.WriteElement("TextBlock", [("Text", "{Binding Name}")])))));

    /// <summary>
    ///     Gets the entries of the text path, from the root to the current page.
    /// </summary>
    public IReadOnlyList<string> Breadcrumbs { get; } = ["Settings", "Devices", "Printers", "Office printer", "Paper sizes"];

    /// <summary>
    ///     Gets the open folder and the folders above it, from the root.
    /// </summary>
    public ObservableCollection<BreadcrumbFolder> Folders { get; } = [];

    /// <summary>
    ///     Gets or sets the position of the width slider of the text path.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RoundedTextBarMaxWidth), nameof(TextBarXaml))]
    public partial double TextBarMaxWidth { get; set; } = 380;

    /// <summary>
    ///     Gets the maximum width of the text path, in whole pixels.
    /// </summary>
    public double RoundedTextBarMaxWidth => Math.Round(TextBarMaxWidth);

    /// <summary>
    ///     Gets or sets a value indicating whether the text path is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TextBarXaml))]
    public partial bool IsTextBarEnabled { get; set; } = true;

    /// <summary>
    ///     Gets the line under the text path that names the entry clicked last.
    /// </summary>
    /// <value>An empty string until the first click.</value>
    [ObservableProperty]
    public partial string TextBarOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the line under the folder path that names the folder opened last.
    /// </summary>
    /// <value>An empty string until the first click and after the path is restored.</value>
    [ObservableProperty]
    public partial string FolderOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the XAML of the text path with the current options.
    /// </summary>
    public string TextBarXaml => XamlSnippet.WriteElement("ui:BreadcrumbBar",
    [
        XamlSnippet.Attribute("MaxWidth", RoundedTextBarMaxWidth, double.NaN),
        ("HorizontalAlignment", "Left"),
        ("ItemsSource", "{Binding Breadcrumbs}"),
        XamlSnippet.Attribute("IsEnabled", IsTextBarEnabled, defaultValue: true),
        ("ItemClicked", "OnTextBarItemClicked")
    ]);

    /// <summary>
    ///     Reports a click on an entry of the text path.
    /// </summary>
    /// <param name="index">The position of the entry in the path.</param>
    /// <param name="item">The clicked entry.</param>
    public void ReportBreadcrumbClick(int index, object? item)
    {
        TextBarOutput = $"Clicked {item} at index {index}";
    }

    /// <summary>
    ///     Opens a folder of the folder path and removes the folders under it from the path.
    /// </summary>
    /// <param name="folder">The clicked folder.</param>
    [RelayCommand]
    private void OpenFolder(BreadcrumbFolder folder)
    {
        var index = Folders.IndexOf(folder);
        if (index < 0)
        {
            return;
        }

        while (Folders.Count > index + 1)
        {
            Folders.RemoveAt(Folders.Count - 1);
        }

        FolderOutput = $"Opened {folder.Name}";
    }

    [RelayCommand]
    private void ResetFolders()
    {
        Folders.Clear();

        foreach (var name in FolderNames)
        {
            Folders.Add(new BreadcrumbFolder(name));
        }

        FolderOutput = string.Empty;
    }
}
