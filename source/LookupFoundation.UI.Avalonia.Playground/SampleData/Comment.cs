namespace LookupFoundation.UI.Avalonia.Playground.SampleData;

/// <summary>
///     Represents a comment that the comment examples show.
/// </summary>
[PublicAPI]
public sealed record Comment
{
    /// <summary>
    ///     Gets or initializes the name of the author.
    /// </summary>
    public required string Author { get; init; }

    /// <summary>
    ///     Gets or initializes the text of the comment.
    /// </summary>
    public required string Text { get; init; }

    /// <summary>
    ///     Gets or initializes the local time the comment was written.
    /// </summary>
    public required DateTime CreatedTime { get; init; }
}
