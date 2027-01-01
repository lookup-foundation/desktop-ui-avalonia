using Avalonia;
using Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents the layout of a <see cref="SearchToolbar" />.
/// </summary>
/// <remarks>
///     <para>The children are the header, the tools, the button of the search, the text box of the search, and the tools at the end, in this order.</para>
///     <para>In a narrower panel, the text box becomes narrower first, then the search becomes a button, and then the header disappears.</para>
/// </remarks>
internal sealed partial class SearchToolbarPanel : Panel
{
    private const double Spacing = 8;

    private double _completeHeaderWidth;
    private double _toolsWidth;
    private double _endToolsWidth;
    private double _headerWidth;
    private double _searchWidth;
    private double _closedHeight;

    static SearchToolbarPanel()
    {
        AffectsMeasure<SearchToolbarPanel>(MinSearchWidthProperty, MaxSearchWidthProperty);
    }

    /// <summary>
    ///     Gets or sets the width of the text box below which the search is a button.
    /// </summary>
    [GeneratedStyledProperty]
    public partial double MinSearchWidth { get; set; }

    /// <summary>
    ///     Gets or sets the largest width of the text box beside the tools.
    /// </summary>
    [GeneratedStyledProperty]
    public partial double MaxSearchWidth { get; set; }

    private Control Header => Children[0];

    private Control Tools => Children[1];

    private Control SearchButton => Children[2];

    private Control SearchBox => Children[3];

    private Control EndTools => Children[4];

    private SearchToolbar Toolbar => (SearchToolbar)TemplatedParent!;

    /// <inheritdoc />
    /// <remarks>Only the available width determines whether the search is a button. The layout is therefore equal in a growing and in a shrinking window.</remarks>
    protected override Size MeasureOverride(Size availableSize)
    {
        // The widths of the header and the tools are unknown while an open search hides them
        if (!Toolbar.IsSearchOpen)
        {
            _completeHeaderWidth = MeasureWidth(Header, availableSize);
            _toolsWidth = MeasureWidth(Tools, availableSize);
            _endToolsWidth = MeasureWidth(EndTools, availableSize);
        }

        var searchWidth = GetRemainingWidth(availableSize.Width, AddWithSpacing(_completeHeaderWidth, AddWithSpacing(_toolsWidth, _endToolsWidth)));
        Toolbar.SetIsSearchCollapsed(Toolbar.SearchBox is not null && (Toolbar.IsSearchAlwaysCollapsed || searchWidth < MinSearchWidth));

        if (Toolbar.IsSearchOpen)
        {
            SearchBox.Measure(availableSize);

            return new Size(SearchBox.DesiredSize.Width, Math.Max(SearchBox.DesiredSize.Height, _closedHeight));
        }

        var searchSize = MeasureSearch(availableSize, searchWidth);
        var endWidth = AddWithSpacing(searchSize.Width, _endToolsWidth);

        _searchWidth = searchSize.Width;
        _headerWidth = MathUtilities.LessThanOrClose(AddWithSpacing(_completeHeaderWidth, AddWithSpacing(_toolsWidth, endWidth)), availableSize.Width) ? _completeHeaderWidth : 0;
        Tools.Measure(availableSize.WithWidth(GetRemainingWidth(availableSize.Width, AddWithSpacing(_headerWidth, endWidth))));
        _closedHeight = Math.Max(Math.Max(Header.DesiredSize.Height, searchSize.Height), Math.Max(Tools.DesiredSize.Height, EndTools.DesiredSize.Height));

        return new Size(AddWithSpacing(_headerWidth, AddWithSpacing(Tools.DesiredSize.Width, endWidth)), _closedHeight);
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        if (Toolbar.IsSearchOpen)
        {
            SearchBox.Arrange(new Rect(finalSize));

            return finalSize;
        }

        var endToolsWidth = EndTools.DesiredSize.Width;
        var searchEnd = GetRemainingWidth(finalSize.Width, endToolsWidth);
        var toolsEnd = GetRemainingWidth(finalSize.Width, AddWithSpacing(_searchWidth, endToolsWidth));
        var toolsStart = _headerWidth > 0 ? _headerWidth + Spacing : 0;
        var search = Toolbar.IsSearchCollapsed ? SearchButton : SearchBox;

        Header.Arrange(new Rect(x: 0, y: 0, _headerWidth, finalSize.Height));
        Tools.Arrange(new Rect(toolsStart, y: 0, Math.Max(toolsEnd - toolsStart, val2: 0), finalSize.Height));
        search.Arrange(new Rect(searchEnd - _searchWidth, y: 0, _searchWidth, finalSize.Height));
        EndTools.Arrange(new Rect(finalSize.Width - endToolsWidth, y: 0, endToolsWidth, finalSize.Height));

        return finalSize;
    }

    /// <summary>
    ///     Adds two widths and the space between them.
    /// </summary>
    /// <param name="firstWidth">The first width.</param>
    /// <param name="secondWidth">The second width.</param>
    /// <returns>The width of both parts. An empty part has no space beside it.</returns>
    private static double AddWithSpacing(double firstWidth, double secondWidth)
    {
        return firstWidth > 0 && secondWidth > 0 ? firstWidth + Spacing + secondWidth : firstWidth + secondWidth;
    }

    private static double GetRemainingWidth(double width, double usedWidth)
    {
        return Math.Max(usedWidth > 0 ? width - usedWidth - Spacing : width, val2: 0);
    }

    private static double MeasureWidth(Control child, Size availableSize)
    {
        child.Measure(availableSize.WithWidth(double.PositiveInfinity));

        return child.DesiredSize.Width;
    }

    private Size MeasureSearch(Size availableSize, double searchWidth)
    {
        if (Toolbar.IsSearchCollapsed)
        {
            SearchButton.Measure(availableSize);

            return SearchButton.DesiredSize;
        }

        if (Toolbar.SearchBox is null)
        {
            return default;
        }

        var size = availableSize.WithWidth(Math.Clamp(searchWidth, MinSearchWidth, MaxSearchWidth));
        SearchBox.Measure(size);

        // The entered text doesn't change the width of the text box
        return size.WithHeight(SearchBox.DesiredSize.Height);
    }
}
