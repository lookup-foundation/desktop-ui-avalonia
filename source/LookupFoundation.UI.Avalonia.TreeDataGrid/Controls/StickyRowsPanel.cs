using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using TreeDataGrid.Controls.A;
using TreeDataGrid.Controls.A.Models.TreeDataGrid;
using TreeDataGrid.Controls.A.Primitives;
using IExpander = TreeDataGrid.Abstractions.Models.IExpander;

namespace LookupFoundation.UI.Avalonia.Controls;

using TreeDataGrid = global::TreeDataGrid.Controls.A.TreeDataGrid;

/// <summary>
///     Represents the scrolled content of a <see cref="TreeDataGrid" />: the rows and, above them, the parents of the first visible row.
/// </summary>
/// <remarks>
///     <para>
///         The scroll viewer arranges its content again after each change of the offset.
///         The panel then selects the sticky rows and puts them at the top of the viewport, in the same layout pass as the rows.
///     </para>
///     <para>
///         The rows below the sticky rows are clipped.
///         An opaque background of the sticky rows would hide a translucent material behind the tree.
///     </para>
/// </remarks>
internal sealed partial class StickyRowsPanel : Decorator
{
    /// <summary>
    ///     The greatest height of the sticky rows, as a part of the height of the viewport.
    /// </summary>
    /// <remarks>
    ///     The trees of Visual Studio Code have the same limit.
    /// </remarks>
    private const double MaximumHeightRatio = 0.4;

    /// <summary>
    ///     The sticky rows from the root down, followed by the hidden rows of the levels that are not in use.
    /// </summary>
    private readonly List<StickyRow> _stickyRows = [];

    /// <summary>
    ///     The number of visible sticky rows.
    /// </summary>
    private int _visibleCount;

    /// <summary>
    ///     The top of the viewport.
    /// </summary>
    private double _top;

    /// <summary>
    ///     The bottom of the visible sticky rows.
    /// </summary>
    private double _bottom;

    private TreeDataGrid? _tree;
    private ScrollContentPresenter? _viewport;

    static StickyRowsPanel()
    {
        AffectsArrange<StickyRowsPanel>(HasStickyRowsProperty, MaxRowsProperty);
        AffectsRender<StickyRowsPanel>(SeparatorBrushProperty);

        // The tree receives the key after the handlers of its class
        KeyDownEvent.AddClassHandler<TreeDataGrid>(OnTreePreviewKeyDown, RoutingStrategies.Tunnel);
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="StickyRowsPanel" /> class.
    /// </summary>
    public StickyRowsPanel()
    {
        AddHandler(RequestBringIntoViewEvent, OnBringIntoViewRequested);
        AddHandler(GettingFocusEvent, OnGettingFocus);
        AddHandler(TappedEvent, OnTapped);
        AddHandler(Button.ClickEvent, OnButtonClick);
    }

    /// <summary>
    ///     Gets or sets a value indicating whether the parents of the first visible row are at the top of the viewport.
    /// </summary>
    [GeneratedStyledProperty]
    public partial bool HasStickyRows { get; set; }

    /// <summary>
    ///     Gets or sets the maximum number of sticky rows, or 0 if only the height of the viewport limits the number.
    /// </summary>
    [GeneratedStyledProperty]
    public partial int MaxRows { get; set; }

    /// <summary>
    ///     Gets or sets the brush of the line at the bottom of the sticky rows.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IBrush? SeparatorBrush { get; set; }

    /// <summary>
    ///     Gets the presenter of the rows in their own places.
    /// </summary>
    private TreeDataGridRowsPresenter? RowsPresenter => Child as TreeDataGridRowsPresenter;

    /// <inheritdoc />
    public override void Render(DrawingContext context)
    {
        if (_visibleCount == 0 || SeparatorBrush is not { } brush)
        {
            return;
        }

        var thickness = LayoutHelper.RoundLayoutValue(value: 1, LayoutHelper.GetLayoutScale(this));
        context.FillRectangle(brush, new Rect(x: 0, _bottom - thickness, Bounds.Width, thickness));
    }

    /// <inheritdoc />
    protected override void ArrangeCore(Rect finalRect)
    {
        // The offset of the scroll viewer can be between two device pixels, but its content is always on one of them
        _top = -finalRect.Top;

        base.ArrangeCore(finalRect);
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var size = base.ArrangeOverride(finalSize);

        ArrangeStickyRows(size);

        return size;
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs eventArgs)
    {
        base.OnAttachedToVisualTree(eventArgs);

        _tree = TemplatedParent as TreeDataGrid;
        _tree?.SelectionChanged += OnSelectionChanged;
        _viewport = this.FindAncestorOfType<ScrollContentPresenter>();
        _viewport?.PropertyChanged += OnViewportPropertyChanged;
        RowsPresenter?.ChildIndexChanged += OnRowsChanged;
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs eventArgs)
    {
        base.OnDetachedFromVisualTree(eventArgs);

        _tree?.SelectionChanged -= OnSelectionChanged;
        _tree = null;
        _viewport?.PropertyChanged -= OnViewportPropertyChanged;
        _viewport = null;
        RowsPresenter?.ChildIndexChanged -= OnRowsChanged;

        HideStickyRows(firstLevel: 0);
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new StickyRowsPanelAutomationPeer(this);
    }

    /// <summary>
    ///     Scrolls the first row below the sticky rows to the top of the viewport before the tree receives Page Up.
    /// </summary>
    /// <remarks>
    ///     The tree selects the first row of the viewport, and in the next step the first row of the previous page.
    ///     A sticky row covers the first row of the viewport.
    ///     Without the method, Page Up moves the selection only by the number of the sticky rows.
    /// </remarks>
    private static void OnTreePreviewKeyDown(TreeDataGrid tree, KeyEventArgs eventArgs)
    {
        if (eventArgs.Key == Key.PageUp && tree is { Scroll: { } scroll, RowsPresenter.Parent: StickyRowsPanel { _visibleCount: > 0 } panel } && panel.FindFirstUncoveredRow() is { } row)
        {
            scroll.Offset = scroll.Offset.WithY(row.Bounds.Top);
            panel.UpdateLayout();
        }
    }

    /// <remarks>
    ///     The presenter of the rows raises the event for a row that scrolls into view and for a row that moves because rows appear or disappear above it.
    /// </remarks>
    private void OnRowsChanged(object? sender, ChildIndexChangedEventArgs eventArgs)
    {
        InvalidateArrange();
    }

    private void OnSelectionChanged(object? sender, TreeDataGridSelectionChangedEventArgs eventArgs)
    {
        InvalidateArrange();
    }

    private void OnViewportPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == ScrollContentPresenter.ViewportProperty)
        {
            InvalidateArrange();
        }
    }

    /// <summary>
    ///     Adds the height of the sticky parents above a row that scrolls into view.
    /// </summary>
    private void OnBringIntoViewRequested(object? sender, RequestBringIntoViewEventArgs eventArgs)
    {
        if (!HasStickyRows || FindRow(eventArgs.TargetObject, RowsPresenter) is not { } row)
        {
            return;
        }

        var target = eventArgs.TargetRect;
        var parentsHeight = MeasureStickyParents(row);

        eventArgs.TargetRect = new Rect(target.X, target.Y - parentsHeight, target.Width, target.Height + parentsHeight);
    }

    /// <summary>
    ///     Cancels a move of the focus to a sticky row: the row in its own place takes the focus.
    /// </summary>
    private void OnGettingFocus(object? sender, FocusChangingEventArgs eventArgs)
    {
        if (FindRow(eventArgs.NewFocusedElement, parent: this) is not null)
        {
            eventArgs.TryCancel();
        }
    }

    /// <summary>
    ///     Scrolls to the row that a person clicked.
    /// </summary>
    private void OnTapped(object? sender, TappedEventArgs eventArgs)
    {
        if (eventArgs.KeyModifiers == KeyModifiers.None && FindRow(eventArgs.Source, parent: this) is { } stickyRow && !IsInButton(eventArgs.Source, stickyRow))
        {
            ScrollToRow(stickyRow, eventArgs.Source);
        }
    }

    /// <summary>
    ///     Scrolls to the row that a person collapsed.
    /// </summary>
    private void OnButtonClick(object? sender, RoutedEventArgs eventArgs)
    {
        if (FindRow(eventArgs.Source, parent: this) is { } stickyRow && stickyRow.Rows?[stickyRow.RowIndex] is IExpander { IsExpanded: false })
        {
            ScrollToRow(stickyRow, eventArgs.Source);
        }
    }

    /// <summary>
    ///     Scrolls to the own place of a sticky row and moves the focus to the same cell there.
    /// </summary>
    private void ScrollToRow(TreeDataGridRow stickyRow, object? source)
    {
        var columnIndex = _tree?.TryGetCell(source as Control, out var stickyCell) == true ? stickyCell.ColumnIndex : 0;
        var rowIndex = stickyRow.RowIndex;

        // The scroll recycles the clicked row, and the other handlers of the click still read it
        Dispatcher.UIThread.Post(() =>
        {
            if (RowsPresenter?.BringIntoView(rowIndex) is TreeDataGridRow row)
            {
                row.TryGetCell(columnIndex)?.Focus(NavigationMethod.Pointer);
            }
        }, DispatcherPriority.Send);
    }

    /// <summary>
    ///     Selects the sticky rows for the current offset and arranges them at the top of the viewport.
    /// </summary>
    /// <param name="size">The size of the scrolled content.</param>
    /// <remarks>
    ///     <para>
    ///         Each step finds the row under the bottom of the previous sticky row, and its parent at the next level.
    ///         The search ends at a row outside the previous sticky row, and at a parent that is completely visible in its own place.
    ///     </para>
    ///     <para>
    ///         The trees of Visual Studio Code select their sticky rows in the same way, in <c>StickyScrollController</c> of <c>abstractTree.ts</c>.
    ///     </para>
    /// </remarks>
    private void ArrangeStickyRows(Size size)
    {
        var level = 0;
        var bottom = 0.0;

        if (HasStickyRows && _viewport is not null && RowsPresenter is { Items: ITreeDataGridRows rows } presenter)
        {
            var top = _top;
            var maximumBottom = top + _viewport.Viewport.Height * MaximumHeightRatio;
            var searchPosition = top;

            var row = FindRowAt(searchPosition);
            while (row is not null && !IsLimit(level) && (level == 0 || rows.IsInBranch(_stickyRows[level - 1].Control.RowIndex, row.RowIndex)))
            {
                var parentIndex = rows.FindBranch(row.RowIndex, level);
                if (parentIndex == row.RowIndex && (row.Bounds.Top >= searchPosition || !rows.IsInBranch(parentIndex, parentIndex + 1)))
                {
                    break;
                }

                // The height of a new sticky row is unknown before it is realized. The rows of a tree usually have the same height.
                if (top + row.Bounds.Height > maximumBottom)
                {
                    break;
                }

                var stickyRow = ShowStickyRow(level, presenter, rows, parentIndex);
                var height = stickyRow.DesiredSize.Height;
                if (top + height > maximumBottom)
                {
                    break;
                }

                var pushedTop = RoundToPixel(Math.Min(top, FindBranchBottom(rows, parentIndex, row, top + height) - height));
                stickyRow.Arrange(new Rect(x: 0, pushedTop, size.Width, height));
                stickyRow.Clip = level > 0 && pushedTop < bottom ? new RectangleGeometry(new Rect(x: 0, bottom - pushedTop, size.Width, height)) : null;

                searchPosition = RoundToPixel(pushedTop + height);
                bottom = Math.Max(bottom, searchPosition);
                top = RoundToPixel(top + height);
                level++;

                row = FindRowAt(searchPosition);
            }
        }

        HideStickyRows(level);
        ClipRows(level, bottom, size);
    }

    /// <summary>
    ///     Shows a row of the tree as the sticky row of the specified level.
    /// </summary>
    /// <returns>The measured row control.</returns>
    private TreeDataGridRow ShowStickyRow(int level, TreeDataGridRowsPresenter presenter, ITreeDataGridRows rows, int rowIndex)
    {
        var factory = presenter.ElementFactory!;

        // A factory of an application can have several types of rows
        if (level < _stickyRows.Count && !factory.CanReuseElement(_stickyRows[level].Control, rows[rowIndex]))
        {
            RemoveStickyRows(level);
        }

        if (level == _stickyRows.Count)
        {
            var newControl = (TreeDataGridRow)factory.GetOrCreateElement(rows[rowIndex], this);
            KeyboardNavigation.SetTabNavigation(newControl, KeyboardNavigationMode.None);
            _stickyRows.Add(new StickyRow(newControl));
        }

        var control = _stickyRows[level].Control;
        _stickyRows[level].Show(presenter, rows, rowIndex, _tree?.Presentation?.SelectionInteraction);

        // A row that joins the tree before it has an index raises the event of the row 0
        if (control.GetVisualParent() is null)
        {
            LogicalChildren.Add(control);
            VisualChildren.Add(control);
        }

        control.Measure(LayoutInformation.GetPreviousMeasureConstraint(presenter) ?? Size.Infinity);
        return control;
    }

    private bool IsLimit(int rowCount)
    {
        return MaxRows > 0 && rowCount == MaxRows;
    }

    private void HideStickyRows(int firstLevel)
    {
        for (var level = firstLevel; level < _stickyRows.Count; level++)
        {
            _stickyRows[level].Hide();
        }
    }

    private void RemoveStickyRows(int firstLevel)
    {
        HideStickyRows(firstLevel);

        for (var level = firstLevel; level < _stickyRows.Count; level++)
        {
            VisualChildren.Remove(_stickyRows[level].Control);
            LogicalChildren.Remove(_stickyRows[level].Control);
        }

        _stickyRows.RemoveRange(firstLevel, _stickyRows.Count - firstLevel);
    }

    /// <summary>
    ///     Clips the rows at the bottom of the sticky rows.
    /// </summary>
    private void ClipRows(int visibleCount, double bottom, Size size)
    {
        if (visibleCount == _visibleCount && bottom.Equals(_bottom) && RowsPresenter?.Clip?.Bounds.Bottom.Equals(size.Height) != false)
        {
            return;
        }

        _visibleCount = visibleCount;
        _bottom = bottom;
        RowsPresenter?.Clip = visibleCount > 0 ? new RectangleGeometry(new Rect(x: 0, bottom, size.Width, Math.Max(size.Height - bottom, val2: 0))) : null;
        InvalidateVisual();
    }

    /// <summary>
    ///     Finds the realized row at a vertical position.
    /// </summary>
    /// <returns>The row, or <see langword="null" /> if the presenter realizes the row in the next step of the layout pass.</returns>
    private TreeDataGridRow? FindRowAt(double position)
    {
        TreeDataGridRow? lastRow = null;

        foreach (var row in RowsPresenter!.GetRealizedElements().OfType<TreeDataGridRow>())
        {
            if (row.Bounds.Top > position)
            {
                return lastRow;
            }

            lastRow = row;
        }

        return lastRow?.Bounds.Bottom > position ? lastRow : null;
    }

    /// <summary>
    ///     Rounds the sum of a position and a height to the device pixel of the rows.
    /// </summary>
    /// <remarks>
    ///     A row is on a device pixel. At a fractional scale of the display, the sum differs from the position of the next row by the error of the addition.
    /// </remarks>
    private double RoundToPixel(double position)
    {
        return UseLayoutRounding ? LayoutHelper.RoundLayoutValue(position, LayoutHelper.GetLayoutScale(this)) : position;
    }

    /// <summary>
    ///     Finds the first row that is completely below the sticky rows.
    /// </summary>
    private TreeDataGridRow? FindFirstUncoveredRow()
    {
        return RowsPresenter?.GetRealizedElements().OfType<TreeDataGridRow>().FirstOrDefault(row => row.Bounds.Top >= _bottom);
    }

    /// <summary>
    ///     Finds the bottom of a branch if it is above the specified position.
    /// </summary>
    /// <param name="rows">The rows of the tree.</param>
    /// <param name="branchIndex">The index of the row at the top of the branch.</param>
    /// <param name="row">A row of the branch.</param>
    /// <param name="maximumBottom">The position at which the search ends.</param>
    /// <returns>The bottom of the last row of the branch, or a position below <paramref name="maximumBottom" /> if the branch continues there.</returns>
    private double FindBranchBottom(ITreeDataGridRows rows, int branchIndex, TreeDataGridRow row, double maximumBottom)
    {
        while (row.Bounds.Bottom < maximumBottom && rows.IsInBranch(branchIndex, row.RowIndex + 1))
        {
            if (RowsPresenter?.TryGetElement(row.RowIndex + 1) is not TreeDataGridRow nextRow)
            {
                return maximumBottom;
            }

            row = nextRow;
        }

        return row.Bounds.Bottom;
    }

    /// <summary>
    ///     Measures the parents that are sticky when the specified row is the first row below them.
    /// </summary>
    private double MeasureStickyParents(TreeDataGridRow row)
    {
        if (_viewport is null || RowsPresenter?.Items is not ITreeDataGridRows rows)
        {
            return 0;
        }

        var height = 0.0;
        var depth = rows.GetDepth(row.RowIndex);

        for (var level = 0; level < depth && !IsLimit(level); level++)
        {
            var parentHeight = FindHeight(rows.FindBranch(row.RowIndex, level)) ?? row.DesiredSize.Height;
            if (height + parentHeight > _viewport.Viewport.Height * MaximumHeightRatio)
            {
                break;
            }

            height += parentHeight;
        }

        return height;
    }

    /// <summary>
    ///     Finds the height of a row that is visible in its own place or as a sticky row.
    /// </summary>
    private double? FindHeight(int rowIndex)
    {
        for (var level = 0; level < _visibleCount; level++)
        {
            if (_stickyRows[level].Control.RowIndex == rowIndex)
            {
                return _stickyRows[level].Control.DesiredSize.Height;
            }
        }

        return RowsPresenter?.TryGetElement(rowIndex)?.DesiredSize.Height;
    }

    /// <summary>
    ///     Finds the row of this tree that contains an element.
    /// </summary>
    /// <param name="element">The element.</param>
    /// <param name="parent">The panel for a sticky row, or the presenter of the rows for a row in its own place.</param>
    /// <returns>The row, or <see langword="null" /> if the parent has no row with the element.</returns>
    private static TreeDataGridRow? FindRow(object? element, Visual? parent)
    {
        return (element as Visual)?.GetSelfAndVisualAncestors().OfType<TreeDataGridRow>().FirstOrDefault(row => ReferenceEquals(row.GetVisualParent(), parent));
    }

    private static bool IsInButton(object? element, TreeDataGridRow row)
    {
        return (element as Visual)?.GetSelfAndVisualAncestors().TakeWhile(ancestor => !ReferenceEquals(ancestor, row)).Any(ancestor => ancestor is Button) == true;
    }

    /// <summary>
    ///     Exposes only the rows in their own places to assistive technology.
    /// </summary>
    private sealed class StickyRowsPanelAutomationPeer(StickyRowsPanel owner) : NoneAutomationPeer(owner)
    {
        /// <inheritdoc />
        protected override IReadOnlyList<AutomationPeer>? GetChildrenCore()
        {
            return ((StickyRowsPanel)Owner).Child is { } child ? [GetOrCreate(child)] : null;
        }
    }
}
