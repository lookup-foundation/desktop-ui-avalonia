using System.Collections.ObjectModel;

namespace LookupFoundation.UI.Avalonia.Tests.TreeDataGrid;

/// <summary>
///     Represents a row of a tree data grid under test.
/// </summary>
/// <param name="name">The text of the first column.</param>
/// <param name="children">The rows inside the row.</param>
internal sealed class TreeItem(string name, params IEnumerable<TreeItem> children)
{
    /// <summary>
    ///     Gets or sets the text of the first column.
    /// </summary>
    public string Name { get; set; } = name;

    /// <summary>
    ///     Gets or sets a value indicating whether the check box of the row is checked.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    ///     Gets the rows inside the row.
    /// </summary>
    public ObservableCollection<TreeItem> Children { get; } = [.. children];
}
