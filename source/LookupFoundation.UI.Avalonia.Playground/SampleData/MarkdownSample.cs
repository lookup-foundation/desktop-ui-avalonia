namespace LookupFoundation.UI.Avalonia.Playground.SampleData;

/// <summary>
///     Represents a Markdown text that shows one element of the syntax.
/// </summary>
[PublicAPI]
public sealed record MarkdownSample
{
    /// <summary>
    ///     Gets or initializes the name of the element.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    ///     Gets or initializes the Markdown text.
    /// </summary>
    public required string Markdown { get; init; }
}
