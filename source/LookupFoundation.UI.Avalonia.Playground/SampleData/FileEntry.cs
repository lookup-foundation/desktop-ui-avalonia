namespace LookupFoundation.UI.Avalonia.Playground.SampleData;

/// <summary>
///     Represents a file or a folder that the list and tree examples show.
/// </summary>
[PublicAPI]
public sealed record FileEntry
{
    /// <summary>
    ///     Gets or initializes the name of the file or the folder.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    ///     Gets or initializes the kind and the size of a file.
    /// </summary>
    /// <value>An empty string for a folder.</value>
    public string Details { get; init; } = string.Empty;

    /// <summary>
    ///     Gets or initializes the entries of a folder.
    /// </summary>
    /// <value><see langword="null" /> for a file, and an empty list for an empty folder.</value>
    public IReadOnlyList<FileEntry>? Children { get; init; }

    /// <summary>
    ///     Gets a value indicating whether the entry is a folder.
    /// </summary>
    public bool IsFolder => Children is not null;
}
