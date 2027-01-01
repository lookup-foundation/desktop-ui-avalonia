using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using TreeDataGrid.Controls.A.Models.TreeDataGrid;
using TreeDataGrid.Controls.A.Primitives;
using TreeDataGrid.Controls.A.Selection;
using IRow = TreeDataGrid.Abstractions.Models.IRow;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a second row control for a row of a tree, visible at the top of the viewport.
/// </summary>
internal sealed class StickyRow
{
    /// <summary>
    ///     The pseudo-class that a row control takes when it shows a sticky row.
    /// </summary>
    private const string StickyPseudoClass = ":sticky";

    /// <summary>
    ///     The row that the control shows, or <see langword="null" /> if the control is hidden.
    /// </summary>
    private IRow? _row;

    /// <summary>
    ///     Initializes a new instance of the <see cref="StickyRow" /> class.
    /// </summary>
    /// <param name="control">The row control, not realized yet.</param>
    public StickyRow(TreeDataGridRow control)
    {
        Control = control;
        ((IPseudoClasses)control.Classes).Set(StickyPseudoClass, value: true);
    }

    /// <summary>
    ///     Gets the row control.
    /// </summary>
    public TreeDataGridRow Control { get; }

    /// <summary>
    ///     Shows a row of the tree in the control.
    /// </summary>
    /// <param name="presenter">The presenter of the rows of the tree.</param>
    /// <param name="rows">The rows of the tree.</param>
    /// <param name="rowIndex">The index of the row to show.</param>
    /// <param name="selection">The selection of the tree.</param>
    /// <remarks>
    ///     A control that shows the current state of the row doesn't change.
    /// </remarks>
    public void Show(TreeDataGridRowsPresenter presenter, ITreeDataGridRows rows, int rowIndex, ITreeDataGridSelectionInteraction? selection)
    {
        var row = rows[rowIndex];

        if (_row is not null)
        {
            if (ReferenceEquals(_row, row) && Control.RowIndex == rowIndex && ReferenceEquals(Control.Rows, rows) && ReferenceEquals(Control.Columns, presenter.Columns) && HasCurrentSelection(selection))
            {
                return;
            }

            // TreeDataGridRow has no public method that updates only the selection. The next row reuses the cells of the control.
            Control.Unrealize();
        }

        _row = row;
        Control.Realize(presenter.ElementFactory, selection, presenter.Columns, rows, rowIndex);
        Control.IsVisible = true;
    }

    /// <summary>
    ///     Hides the control and releases its cells.
    /// </summary>
    public void Hide()
    {
        if (_row is null)
        {
            return;
        }

        _row = null;
        Control.UnrealizeOnItemRemoved();
        Control.IsVisible = false;
    }

    private bool HasCurrentSelection(ITreeDataGridSelectionInteraction? selection)
    {
        if (Control.IsSelected != (selection?.IsRowSelected(Control.RowIndex) ?? false))
        {
            return false;
        }

        for (var columnIndex = 0; columnIndex < Control.Columns?.Count; columnIndex++)
        {
            if (Control.TryGetCell(columnIndex) is TreeDataGridCell cell && cell.IsSelected != (selection?.IsCellSelected(columnIndex, Control.RowIndex) ?? false))
            {
                return false;
            }
        }

        return true;
    }
}
