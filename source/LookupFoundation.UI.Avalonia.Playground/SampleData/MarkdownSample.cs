namespace LookupFoundation.UI.Avalonia.Playground.SampleData;

/// <summary>
///     Represents a Markdown text that shows one element of the syntax.
/// </summary>
/// <param name="Name">The name of the element.</param>
/// <param name="Markdown">The Markdown text.</param>
[PublicAPI]
public sealed record MarkdownSample(string Name, string Markdown);
