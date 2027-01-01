namespace LookupFoundation.UI.Avalonia.Tests.DataGrid;

/// <summary>
///     Represents a row of a table view or a data grid under test.
/// </summary>
internal sealed record DataGridItem
{
    /// <summary>
    ///     Gets the text of the first column.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    ///     Gets the text of the second column and the group key of the grouped data grid.
    /// </summary>
    public required string Group { get; init; }

    /// <summary>
    ///     Gets or sets a value indicating whether the check box of the row is checked.
    /// </summary>
    [UsedImplicitly]
    public bool IsActive { get; set; }
}
