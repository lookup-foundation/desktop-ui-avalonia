using Markdig.Parsers;

namespace LookupFoundation.UI.Avalonia.Markdown.Rendering;

/// <summary>
///     Parses an HTML comment as a block and every other line with a tag as text.
/// </summary>
/// <remarks>The text of a paragraph can contain the tags of <see cref="GitHubMarkdownPlugin" />.</remarks>
internal sealed class HtmlCommentParser : HtmlBlockParser
{
    /// <inheritdoc />
    public override BlockState TryOpen(BlockProcessor processor)
    {
        return processor.Line.Match("<!--") ? base.TryOpen(processor) : BlockState.None;
    }
}
