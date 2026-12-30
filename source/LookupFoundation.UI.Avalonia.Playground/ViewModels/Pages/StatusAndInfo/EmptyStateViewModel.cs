using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Humanizer;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.StatusAndInfo;

/// <summary>
///     Represents the view model of the empty state page: the options of the first example, the XAML that the examples produce, and the output of the action.
/// </summary>
[UsedImplicitly]
public sealed partial class EmptyStateViewModel : ObservableObject
{
    /// <summary>
    ///     The number of clicks on the action of the action example.
    /// </summary>
    private int _actionClickCount;

    /// <summary>
    ///     Gets or sets the header of the empty state.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial string Header { get; set; } = "No results found";

    /// <summary>
    ///     Gets or sets the description of the empty state.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial string Description { get; set; } = "Check the spelling or try another search.";

    /// <summary>
    ///     Gets or sets a value indicating whether the empty state shows an icon.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial bool HasIcon { get; set; } = true;

    /// <summary>
    ///     Gets the report of the clicks on the action.
    /// </summary>
    /// <value>An empty string until the first click.</value>
    [ObservableProperty]
    public partial string ActionOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the XAML of the empty state with the current options.
    /// </summary>
    public string Xaml => XamlSnippet.WriteElement("ui:EmptyState",
        [
            ("Header", Header),
            ("Description", string.IsNullOrEmpty(Description) ? null : Description)
        ],
        HasIcon ? WriteIcon("Search") : null);

    /// <summary>
    ///     Gets the XAML of the action example.
    /// </summary>
    public string ActionXaml { get; } = XamlSnippet.WriteElement("ui:EmptyState",
        [
            ("Header", "No open document"),
            ("Description", "Open a document to see its pages.")
        ],
        WriteIcon("Document"),
        XamlSnippet.WriteElement("Button", [("Content", "Open document"), ("Command", "{Binding OpenDocumentCommand}")]));

    /// <summary>
    ///     Gets the XAML of the empty states with short and long texts.
    /// </summary>
    public string VariantsXaml { get; } = string.Join(separator: '\n',
        XamlSnippet.WriteElement("ui:EmptyState", [("Header", "No comments yet")]),
        XamlSnippet.WriteElement("ui:EmptyState", [("Header", "No results in the selected folder"), ("Description", "Check the spelling, or clear the filter to search every folder.")]));

    [RelayCommand]
    private void OpenDocument()
    {
        _actionClickCount++;
        ActionOutput = $"Clicked {"time".ToQuantity(_actionClickCount)}";
    }

    private static string WriteIcon(string symbol)
    {
        return XamlSnippet.WriteElement("ui:EmptyState.Icon", [], XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", symbol)]));
    }
}
