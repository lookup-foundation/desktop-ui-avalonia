using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a toolbar with a search that becomes a button when the toolbar is too narrow for the text box.
/// </summary>
/// <remarks>
///     <para>
///         The toolbar shows the header, the content, the search, and <see cref="EndTools" /> in this order.
///         The content is the tools before the search, for example a panel with buttons.
///     </para>
///     <para>
///         The button opens the search over the complete width of the toolbar.
///         The open search closes after Escape and when it loses the focus.
///         The icon of the button has the accent color while the closed search has a text.
///     </para>
///     <para>
///         In a narrower toolbar, the text box becomes narrower first, then the search becomes a button, and then the header disappears.
///         The header is complete or absent.
///     </para>
///     <para>
///         The resources <c>SearchToolbarSearchBoxMinWidth</c> and <c>SearchToolbarSearchBoxMaxWidth</c> are the smallest and the largest width of the text box beside the tools.
///     </para>
/// </remarks>
/// <example>
///     The following toolbar has a title, a button before the search, and a button after it:
///     <code lang="xml">
///         &lt;ui:SearchToolbar Header="Documents" SearchToolTip="Search (Ctrl+F)"&gt;
///             &lt;ui:SearchToolbar.SearchBox&gt;
///                 &lt;TextBox PlaceholderText="Search documents" Text="{Binding SearchText}" /&gt;
///             &lt;/ui:SearchToolbar.SearchBox&gt;
///             &lt;ui:SearchToolbar.EndTools&gt;
///                 &lt;Button Content="Sort" /&gt;
///             &lt;/ui:SearchToolbar.EndTools&gt;
///             &lt;Button Content="New" /&gt;
///         &lt;/ui:SearchToolbar&gt;
///     </code>
/// </example>
[PublicAPI]
[TemplatePart(PanelPartName, typeof(Panel))]
[TemplatePart(SearchButtonPartName, typeof(Button))]
[PseudoClasses(SearchCollapsedPseudoClass, SearchOpenPseudoClass, HasSearchTextPseudoClass)]
public partial class SearchToolbar : HeaderedContentControl
{
    private const string PanelPartName = "PART_Panel";
    private const string SearchButtonPartName = "PART_SearchButton";
    private const string SearchCollapsedPseudoClass = ":search-collapsed";
    private const string SearchOpenPseudoClass = ":search-open";
    private const string HasSearchTextPseudoClass = ":has-search-text";

    private Panel? _panel;
    private Button? _searchButton;

    /// <summary>
    ///     Gets or sets the tools at the end of the toolbar, after the search.
    /// </summary>
    [GeneratedStyledProperty]
    public partial object? EndTools { get; set; }

    /// <summary>
    ///     Gets or sets the data template that renders <see cref="EndTools" />.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IDataTemplate? EndToolsTemplate { get; set; }

    /// <summary>
    ///     Gets or sets the text box of the search.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the toolbar has no search.</value>
    [GeneratedStyledProperty]
    public partial TextBox? SearchBox { get; set; }

    /// <summary>
    ///     Gets or sets the tooltip of the button that opens the search.
    /// </summary>
    /// <value>Defaults to <c>Search</c>.</value>
    /// <remarks>The tooltip also shows the text of the closed search.</remarks>
    [GeneratedStyledProperty]
    public partial string? SearchToolTip { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the search box has the complete width of the toolbar and hides the header and the tools.
    /// </summary>
    [GeneratedStyledProperty(DefaultBindingMode = BindingMode.TwoWay)]
    public partial bool IsSearchOpen { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the closed search is a button at every width.
    /// </summary>
    [GeneratedStyledProperty]
    public partial bool IsSearchAlwaysCollapsed { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the open search remains open without the focus while it has a text.
    /// </summary>
    [GeneratedStyledProperty]
    public partial bool IsSearchSticky { get; set; }

    /// <summary>
    ///     Gets a value indicating whether the closed search is a button.
    /// </summary>
    internal bool IsSearchCollapsed { get; private set; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(SearchToolbar);

    /// <summary>
    ///     Moves the focus to the text box and opens the search if it is a button.
    /// </summary>
    public void OpenSearch()
    {
        if (IsSearchCollapsed)
        {
            SetCurrentValue(IsSearchOpenProperty, value: true);
        }

        SearchBox?.Focus(NavigationMethod.Directional);
    }

    /// <summary>
    ///     Changes the search to a button or to a text box.
    /// </summary>
    /// <param name="isCollapsed"><see langword="true" /> to show the button; otherwise, <see langword="false" />.</param>
    /// <remarks>If the text box has the focus, the search opens and the text box remains visible.</remarks>
    internal void SetIsSearchCollapsed(bool isCollapsed)
    {
        if (isCollapsed == IsSearchCollapsed)
        {
            return;
        }

        // A hidden text box loses the focus, therefore the search opens before the change of the state
        if (isCollapsed && SearchBox is { IsKeyboardFocusWithin: true })
        {
            SetCurrentValue(IsSearchOpenProperty, value: true);
        }

        IsSearchCollapsed = isCollapsed;
        PseudoClasses.Set(SearchCollapsedPseudoClass, isCollapsed);

        if (!isCollapsed)
        {
            SetCurrentValue(IsSearchOpenProperty, value: false);
        }
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs eventArgs)
    {
        base.OnApplyTemplate(eventArgs);

        _searchButton?.Click -= OnSearchButtonClick;

        _panel = eventArgs.NameScope.Find<Panel>(PanelPartName);
        _searchButton = eventArgs.NameScope.Find<Button>(SearchButtonPartName);

        _searchButton?.Click += OnSearchButtonClick;
        UpdateSearchText();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == SearchBoxProperty)
        {
            var (oldSearchBox, newSearchBox) = change.GetOldAndNewValue<TextBox?>();

            oldSearchBox?.LostFocus -= OnSearchBoxLostFocus;
            oldSearchBox?.PropertyChanged -= OnSearchBoxPropertyChanged;
            newSearchBox?.LostFocus += OnSearchBoxLostFocus;
            newSearchBox?.PropertyChanged += OnSearchBoxPropertyChanged;
            UpdateSearchText();
            _panel?.InvalidateMeasure();
        }
        else if (change.Property == IsSearchOpenProperty)
        {
            UpdateIsSearchOpen(change.GetNewValue<bool>());
        }
        else if (change.Property == IsSearchAlwaysCollapsedProperty)
        {
            _panel?.InvalidateMeasure();
        }
        else if (change.Property == SearchToolTipProperty)
        {
            UpdateSearchText();
        }
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs eventArgs)
    {
        base.OnKeyDown(eventArgs);

        if (eventArgs is { Handled: false, Key: Key.Escape } && IsSearchOpen)
        {
            SetCurrentValue(IsSearchOpenProperty, value: false);
            _searchButton?.Focus(NavigationMethod.Directional);
            eventArgs.Handled = true;
        }
    }

    private void UpdateIsSearchOpen(bool isOpen)
    {
        PseudoClasses.Set(SearchOpenPseudoClass, isOpen);
        _panel?.InvalidateMeasure();

        if (isOpen && SearchBox is { IsKeyboardFocusWithin: false } searchBox)
        {
            searchBox.Focus();
            searchBox.CaretIndex = searchBox.Text?.Length ?? 0;
        }
    }

    private void UpdateSearchText()
    {
        var text = SearchBox?.Text;
        var hasText = !string.IsNullOrEmpty(text);

        PseudoClasses.Set(HasSearchTextPseudoClass, hasText);
        if (_searchButton is not null)
        {
            ToolTip.SetTip(_searchButton, hasText ? $"{SearchToolTip}: {text}" : SearchToolTip);
        }
    }

    private void OnSearchButtonClick(object? sender, RoutedEventArgs eventArgs)
    {
        OpenSearch();
    }

    private void OnSearchBoxPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == TextBox.TextProperty)
        {
            UpdateSearchText();
        }
    }

    // The context menu of the text box also takes the focus, and it pastes into the open search
    private void OnSearchBoxLostFocus(object? sender, FocusChangedEventArgs eventArgs)
    {
        var searchBox = SearchBox!;

        if (searchBox.ContextFlyout is { IsOpen: true } || eventArgs.NewFocusedElement is Visual visual && searchBox.IsVisualAncestorOf(visual))
        {
            return;
        }

        if (!IsSearchSticky || string.IsNullOrEmpty(searchBox.Text))
        {
            SetCurrentValue(IsSearchOpenProperty, value: false);
        }
    }
}
