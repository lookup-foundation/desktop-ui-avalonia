using Markdig;
using Markdig.Extensions.TaskLists;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;
using ProMarkdown.Services;

namespace LookupFoundation.UI.Avalonia.Markdown.Rendering;

/// <summary>
///     Marks the start of each line in a list item with a <see cref="ListLineStart" />.
/// </summary>
/// <remarks>Register the plugin after <see cref="GitHubMarkdownPlugin" />, which adds the line breaks of the HTML tags.</remarks>
internal sealed class ListLinePlugin : IMarkdownPlugin, IMarkdownParserPlugin, IMarkdownInlineRenderingPlugin
{
    /// <inheritdoc />
    public void Register(MarkdownPluginRegistry registry)
    {
        registry.AddParserPlugin(this);
        registry.AddInlineRenderingPlugin(this);
    }

    /// <inheritdoc />
    public void Configure(MarkdownPipelineBuilder builder)
    {
        builder.DocumentProcessed += MarkListLines;
    }

    /// <inheritdoc />
    public bool CanRender(Inline inline)
    {
        return inline is ListLineInline;
    }

    /// <inheritdoc />
    public bool TryRender(MarkdownInlineRenderingPluginContext context)
    {
        context.AddInlineControl(new ListLineStart(((ListLineInline)context.Inline).Depth));

        return true;
    }

    // TODO: Remove the marks when ProMarkdown aligns the lines of a list item with its text. Version 0.3.3 starts the second line below the marker.
    private static void MarkListLines(MarkdownDocument document)
    {
        foreach (var paragraph in document.Descendants<ParagraphBlock>().ToArray())
        {
            if (paragraph is not { Parent: ListItemBlock item, Inline: { FirstChild: { } firstInline } text } || FindDepth(item) is not { } depth)
            {
                continue;
            }

            foreach (var lineBreak in text.OfType<LineBreakInline>().ToArray())
            {
                lineBreak.InsertAfter(new ListLineInline(depth));
            }

            if (firstInline is not TaskList task)
            {
                firstInline.InsertBefore(new ListLineInline(depth));
                continue;
            }

            if (task.NextSibling is LiteralInline literal)
            {
                literal.Content.TrimStart();
            }

            task.InsertAfter(new ListLineInline(depth));
        }
    }

    // A quote and an alert render their content themselves
    private static int? FindDepth(ListItemBlock item)
    {
        var depth = 0;
        for (Block? block = item; block is not MarkdownDocument; block = block.Parent)
        {
            switch (block)
            {
                case ListItemBlock:
                    depth++;
                    break;
                case not ListBlock:
                    return null;
            }
        }

        return depth;
    }

    /// <summary>
    ///     Represents the start of a line in a list item.
    /// </summary>
    /// <param name="depth">The number of the lists that contain the item.</param>
    private sealed class ListLineInline(int depth) : LeafInline
    {
        /// <summary>
        ///     Gets the number of the lists that contain the item.
        /// </summary>
        public int Depth => depth;
    }
}
