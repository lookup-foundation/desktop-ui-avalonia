using System.Buffers;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.DesignGuidance;

/// <summary>
///     Represents the view model of the icons page: every <see cref="Symbol" />, a search by name, the preview size and variant, and the XAML of the selected symbol.
/// </summary>
[UsedImplicitly]
public sealed partial class IconsViewModel : ObservableObject
{
    /// <summary>
    ///     The characters that the search ignores in the text: the space, the underscore, and the hyphen.
    /// </summary>
    private static readonly SearchValues<char> NameSeparators = SearchValues.Create(" _-");

    /// <summary>
    ///     The pause in typing after which the typed text becomes the search: a fast typist filters the icon set once.
    /// </summary>
    private static readonly TimeSpan SearchDelay = TimeSpan.FromMilliseconds(250);

    /// <summary>
    ///     The symbols that the search filters: every symbol of the icon set with its name, in ordinal order of the names.
    /// </summary>
    private readonly SymbolName[] _symbols;

    /// <summary>
    ///     The clock that measures the pause in typing before the search.
    /// </summary>
    private readonly TimeProvider _timeProvider;

    /// <summary>
    ///     Initializes a new instance of the <see cref="IconsViewModel" /> class.
    /// </summary>
    /// <param name="timeProvider">The clock that measures the pause in typing before the search.</param>
    public IconsViewModel(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
        _symbols = Enum.GetValues<Symbol>()
            .Select(symbol => new SymbolName(symbol, symbol.ToString()))
            .OrderBy(symbolName => symbolName.Name, StringComparer.Ordinal)
            .ToArray();

        FilteredSymbols = _symbols.Select(symbolName => symbolName.Symbol).ToArray();
        SelectedSymbol = FilteredSymbols[0];
    }

    /// <summary>
    ///     Gets the number of symbols of the icon set.
    /// </summary>
    public int SymbolCount => _symbols.Length;

    /// <summary>
    ///     Gets the font sizes that the preview size picker offers: the design sizes of most symbols.
    /// </summary>
    public IReadOnlyList<double> PreviewSizes { get; } = [12, 16, 20, 24, 28, 32, 48];

    /// <summary>
    ///     Gets or sets the symbols whose names contain <see cref="SearchText" />, in ordinal order of their names.
    /// </summary>
    [ObservableProperty]
    public partial IReadOnlyList<Symbol> FilteredSymbols { get; set; }

    /// <summary>
    ///     Gets or sets the text typed into the search.
    /// </summary>
    /// <remarks><see cref="SearchText" /> takes the typed text after a pause in typing of 250 milliseconds.</remarks>
    [ObservableProperty]
    public partial string SearchInput { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the text that filters the symbol names.
    /// </summary>
    /// <remarks>The filter ignores spaces, underscores, and hyphens in the text: <c>arrow left</c> matches <see cref="Symbol.ArrowLeft" />.</remarks>
    [ObservableProperty]
    public partial string SearchText { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the symbol shown in the detail panel.
    /// </summary>
    /// <value><see langword="null" /> when the search matches no symbol.</value>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RegularMarkup), nameof(FilledMarkup))]
    public partial Symbol? SelectedSymbol { get; set; }

    /// <summary>
    ///     Gets or sets the font size of the symbols in the list.
    /// </summary>
    /// <value>Defaults to 48: the largest size shows the details of a symbol.</value>
    [ObservableProperty]
    public partial double PreviewSize { get; set; } = 48;

    /// <summary>
    ///     Gets or sets a value indicating whether the list draws the symbols in the filled variant.
    /// </summary>
    /// <value>Defaults to <see langword="false" /> (the regular variant).</value>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PreviewVariant))]
    public partial bool IsFilledPreview { get; set; }

    /// <summary>
    ///     Gets the symbol variant of the list that <see cref="IsFilledPreview" /> selects.
    /// </summary>
    public SymbolVariant PreviewVariant => IsFilledPreview ? SymbolVariant.Filled : SymbolVariant.Regular;

    /// <summary>
    ///     Gets the XAML that declares <see cref="SelectedSymbol" /> in the regular variant.
    /// </summary>
    public string? RegularMarkup => SelectedSymbol is { } symbol ? XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", symbol.ToString())]) : null;

    /// <summary>
    ///     Gets the XAML that declares <see cref="SelectedSymbol" /> in the filled variant.
    /// </summary>
    public string? FilledMarkup => SelectedSymbol is { } symbol ? XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", symbol.ToString()), ("Variant", "Filled")]) : null;

    partial void OnSearchInputChanged(string value)
    {
        ApplySearchInputCommand.Execute(value);
    }

    /// <summary>
    ///     Waits for a pause in typing and then searches for the typed text.
    /// </summary>
    /// <param name="searchInput">The typed text.</param>
    /// <param name="cancellationToken">The token a newer keystroke cancels.</param>
    /// <remarks>A newer keystroke cancels the wait.</remarks>
    [RelayCommand(AllowConcurrentExecutions = true)]
    private async Task ApplySearchInputAsync(string searchInput, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(SearchDelay, _timeProvider, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        SearchText = searchInput;
    }

    partial void OnSearchTextChanged(string value)
    {
        var searchTerm = string.Concat(value.Where(character => !NameSeparators.Contains(character)));

        FilteredSymbols = _symbols
            .Where(symbolName => symbolName.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
            .Select(symbolName => symbolName.Symbol)
            .ToArray();

        SelectedSymbol = FilteredSymbols.Count > 0 ? FilteredSymbols[0] : null;
    }

    /// <summary>
    ///     Represents a symbol paired with the name that the search matches.
    /// </summary>
    private readonly record struct SymbolName(Symbol Symbol, string Name);
}
