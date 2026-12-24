namespace LookupFoundation.UI.Avalonia.Tests.Tabular;

/// <summary>
///     Represents a row of a table view or a data grid under test.
/// </summary>
internal sealed record TabularItem
{
    /// <summary>
    ///     Gets the text of the first column.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    ///     Gets the text of the second column and the group key of the grouped data grid.
    /// </summary>
    public required string Group { get; init; }
}
