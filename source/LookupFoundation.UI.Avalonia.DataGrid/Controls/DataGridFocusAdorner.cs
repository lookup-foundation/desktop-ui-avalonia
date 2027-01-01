using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents the default focus frame around a <see cref="DataGrid" /> that is visible while the grid has no current cell and no current group header.
/// </summary>
/// <remarks>A current cell and a current group header have a frame in their templates.</remarks>
internal sealed class DataGridFocusAdorner : Decorator
{
    /// <summary>
    ///     The focused grid, or <see langword="null" /> outside the adorner layer.
    /// </summary>
    private DataGrid? _dataGrid;

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs eventArgs)
    {
        base.OnAttachedToVisualTree(eventArgs);

        if (AdornerLayer.GetAdornedElement(this) is not DataGrid dataGrid)
        {
            return;
        }

        _dataGrid = dataGrid;
        _dataGrid.CurrentCellChanged += OnCurrentCellChanged;
        Child = AdornerLayer.GetAdornerLayer(dataGrid)?.DefaultFocusAdorner?.Build();
        UpdateVisibility(dataGrid);
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs eventArgs)
    {
        base.OnDetachedFromVisualTree(eventArgs);

        _dataGrid?.CurrentCellChanged -= OnCurrentCellChanged;
        _dataGrid = null;
    }

    private void OnCurrentCellChanged(object? sender, DataGridCurrentCellChangedEventArgs eventArgs)
    {
        UpdateVisibility((DataGrid)sender!);
    }

    private void UpdateVisibility(DataGrid dataGrid)
    {
        // DataGrid.CurrentCell is unset while a group header is current
        IsVisible = dataGrid.CurrentSlot == -1;
    }
}
