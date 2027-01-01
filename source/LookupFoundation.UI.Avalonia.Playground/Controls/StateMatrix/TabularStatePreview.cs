using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Navigation;
using TreeDataGrid.Abstractions.Selection;
using TreeDataGrid.Controls.A.Primitives;
using IndexPath = TreeDataGrid.Abstractions.IndexPath;

namespace LookupFoundation.UI.Avalonia.Playground.Controls;

using TreeDataGrid = global::TreeDataGrid.Controls.A.TreeDataGrid;

/// <summary>
///     Declares the attached properties that show the interaction states of the rows and the column headers of a <see cref="DataGrid" />, a <see cref="TableView" />, or a <see cref="TreeDataGrid" />, and of the items of a <see cref="TreeView" /> or a <see cref="NavigationMenu" />, in a <see cref="StateMatrix" />.
/// </summary>
/// <remarks>
///     <para>
///         A state matrix forces each state on the control of a cell.
///         A data grid, a table view, a tree data grid, a tree view, or a navigation menu draws the states on its rows and cells, not on the control.
///         After the control lays out its rows, the preview passes the pseudo-classes of the forced state to the part that <see cref="GetPart" /> names.
///     </para>
///     <para>
///         A data grid draws the focus visual on its current cell.
///         The focused state of a row shows that visual on the first cell of the row.
///     </para>
///     <para>
///         The adorner layer of the window draws the focus visual of a cell or a header of a tree data grid.
///         The preview adds that visual to the first cell of the row or to the header, in place of the visual that the matrix draws around the control.
///     </para>
///     <para>
///         A tree view item draws its pointer-over and pressed states only while the border of its header is under the pointer.
///         The preview passes the pointer-over state to that border too.
///     </para>
///     <para>
///         The editors of an edited row don't take the focus.
///         A focused editor would end the edit of the grid that had the focus before it.
///         Only one cell of the row would show the edit.
///     </para>
///     <para>
///         A selected or an edited row asks its ancestors to scroll it into view.
///         The preview stops that request at the control.
///         The matrix doesn't scroll.
///     </para>
/// </remarks>
[PublicAPI]
public static partial class TabularStatePreview
{
    /// <summary>
    ///     The name of the border of a tree view item header that draws its pointer-over and pressed states.
    /// </summary>
    private const string TreeViewItemHeaderPartName = "PART_LayoutRoot";

    /// <summary>
    ///     The pseudo-classes of a forced state that the preview passes from the control to its part.
    /// </summary>
    private static readonly string[] PassedPseudoClasses = [":pointerover", ":pressed", ":focus-visible"];

    static TabularStatePreview()
    {
        PartProperty.Changed.AddClassHandler<Control>(OnPreviewPropertyChanged);
        IsEditingProperty.Changed.AddClassHandler<Control>(OnPreviewPropertyChanged);
    }

    /// <summary>
    ///     Gets the part that shows the forced state of the control.
    /// </summary>
    /// <param name="control">A <see cref="DataGrid" />, a <see cref="TableView" />, a <see cref="TreeDataGrid" />, or a <see cref="TreeView" />.</param>
    /// <returns>The part (<see cref="TabularStatePart.None" /> by default).</returns>
    [GeneratedAttachedProperty]
    public static partial TabularStatePart GetPart(Control control);

    /// <summary>
    ///     Gets a value indicating whether a data grid edits the first cell of its first row.
    /// </summary>
    /// <param name="control">A <see cref="DataGrid" /> whose <see cref="GetPart" /> is <see cref="TabularStatePart.SelectedRow" />.</param>
    /// <returns><see langword="true" /> when the grid starts to edit the cell after it lays out its rows.</returns>
    [GeneratedAttachedProperty]
    public static partial bool GetIsEditing(Control control);

    private static void OnPreviewPropertyChanged(Control control, AvaloniaPropertyChangedEventArgs eventArgs)
    {
        control.Loaded -= OnControlLoaded;
        control.Loaded += OnControlLoaded;
        control.RemoveHandler(Control.RequestBringIntoViewEvent, OnControlRequestBringIntoView);
        control.AddHandler(Control.RequestBringIntoViewEvent, OnControlRequestBringIntoView);

        if (control is TreeDataGrid)
        {
            control.FocusAdorner = null;
        }
    }

    private static void OnControlLoaded(object? sender, RoutedEventArgs eventArgs)
    {
        var control = (Control)sender!;
        control.Loaded -= OnControlLoaded;

        // The rows and the headers appear after the first layout pass
        Dispatcher.UIThread.Post(() => Apply(control), DispatcherPriority.Background);
    }

    private static void OnControlRequestBringIntoView(object? sender, RequestBringIntoViewEventArgs eventArgs)
    {
        eventArgs.Handled = true;
    }

    private static void Apply(Control control)
    {
        var part = GetPart(control);
        if (part == TabularStatePart.SelectedRow)
        {
            SelectFirstItem(control);
        }

        if (GetIsEditing(control) && control is DataGrid { Columns: [var firstColumn, ..] } grid)
        {
            grid.Styles.Add(new Style(selector => selector.OfType<TextBox>())
            {
                Setters = { new Setter(InputElement.FocusableProperty, false) }
            });

            grid.CurrentColumn = firstColumn;
            grid.BeginEdit();
        }

        if (FindPart(control, part) is not { } target)
        {
            return;
        }

        IPseudoClasses targetPseudoClasses = target.Classes;
        foreach (var pseudoClass in PassedPseudoClasses.Where(control.Classes.Contains))
        {
            targetPseudoClasses.Add(pseudoClass);
        }

        if (IsUnderThePointer(control) && FindTreeViewItemHeader(target) is { } header)
        {
            IPseudoClasses headerPseudoClasses = header.Classes;
            headerPseudoClasses.Add(":pointerover");
        }

        if (control.Classes.Contains(":focus-visible") && FindFirstCell(target) is { } firstCell)
        {
            IPseudoClasses cellPseudoClasses = firstCell.Classes;
            cellPseudoClasses.Add(":focus");
        }

        if (control.Classes.Contains(":focus-visible") && FindTreeDataGridFocusTarget(target) is { } focusTarget)
        {
            AdornerLayer.SetAdorner(focusTarget, focusTarget.FocusAdorner?.Build());
        }
    }

    private static bool IsUnderThePointer(Control control)
    {
        return control.Classes.Contains(":pointerover") || control.Classes.Contains(":pressed");
    }

    private static Border? FindTreeViewItemHeader(Control target)
    {
        return target is TreeViewItem item ? item.GetVisualDescendants().OfType<Border>().FirstOrDefault(border => border.Name == TreeViewItemHeaderPartName) : null;
    }

    private static DataGridCell? FindFirstCell(Control target)
    {
        return target is DataGridRow row ? row.FindDescendantOfType<DataGridCell>() : null;
    }

    private static Control? FindTreeDataGridFocusTarget(Control target)
    {
        return target is TreeDataGridRow row ? row.TryGetCell(columnIndex: 0) : target as TreeDataGridColumnHeader;
    }

    /// <remarks>
    ///     A data grid ignores a selected index that markup assigns before the grid connects to its items.
    /// </remarks>
    private static void SelectFirstItem(Control control)
    {
        switch (control)
        {
            case DataGrid grid:
                grid.SelectedIndex = 0;
                break;
            case TableView table:
                table.SelectedIndex = 0;
                break;
            case TreeDataGrid { Model.Selection: ITreeDataGridRowSelectionModel selection }:
                selection.Select(new IndexPath(0));
                break;
            case TreeView { Items: [var firstItem, ..] } tree:
                tree.SelectedItem = firstItem;
                break;
            case NavigationMenu menu:
                menu.SelectedItem = menu.ItemsSource?.FirstOrDefault();
                break;
        }
    }

    private static Control? FindPart(Control control, TabularStatePart part)
    {
        return (control, part) switch
        {
            (DataGrid grid, TabularStatePart.Row or TabularStatePart.SelectedRow) => grid.GetVisualDescendants().OfType<DataGridRow>().FirstOrDefault(row => row.Index == 0),
            (DataGrid grid, TabularStatePart.ColumnHeader) => grid.GetVisualDescendants().OfType<DataGridColumnHeader>().FirstOrDefault(header => header.OwningColumn?.DisplayIndex == 0),
            (TableView table, TabularStatePart.Row or TabularStatePart.SelectedRow) => table.ContainerFromIndex(0),
            (TableView table, TabularStatePart.ColumnHeader) => table.GetVisualDescendants().OfType<TableViewColumnHeader>().FirstOrDefault(),
            (TreeDataGrid grid, TabularStatePart.Row or TabularStatePart.SelectedRow) => grid.TryGetRow(rowIndex: 0),
            (TreeDataGrid grid, TabularStatePart.ColumnHeader) => grid.GetVisualDescendants().OfType<TreeDataGridColumnHeader>().FirstOrDefault(),
            (TreeView tree, TabularStatePart.Row or TabularStatePart.SelectedRow) => tree.ContainerFromIndex(0),
            (NavigationMenu menu, TabularStatePart.Row or TabularStatePart.SelectedRow) => menu.FindDescendantOfType<ListBoxItem>(),
            _ => null
        };
    }
}
