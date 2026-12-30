using System.Net;
using System.Text.RegularExpressions;
using Markdig;
using Markdig.Extensions.Emoji;
using Markdig.Extensions.EmphasisExtras;
using Markdig.Extensions.SmartyPants;
using Markdig.Extensions.Yaml;
using Markdig.Parsers;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;
using ProMarkdown.Services;

namespace LookupFoundation.UI.Avalonia.Markdown.Rendering;

/// <summary>
///     Parses the syntax, the HTML tags, and the links of a text by the rules of GitHub.
/// </summary>
/// <param name="isDark">A value indicating whether a picture with several sources shows the source of the dark theme.</param>
internal sealed partial class GitHubMarkdownPlugin(bool isDark) : IMarkdownPlugin, IMarkdownParserPlugin
{
    [GeneratedRegex("^<(?<name>/?[a-z]+)", RegexOptions.IgnoreCase)]
    private static partial Regex TagPattern { get; }

    [GeneratedRegex("""\s(?<name>[a-z-]+)\s*=\s*(?:"(?<value>[^"]*)"|'(?<value>[^']*)'|(?<value>[^\s"'>]+))""", RegexOptions.IgnoreCase)]
    private static partial Regex AttributePattern { get; }

    [GeneratedRegex(@"<!--.*?(?:-->|\z)", RegexOptions.Singleline)]
    private static partial Regex CommentPattern { get; }

    [GeneratedRegex(@"^https://github\.com/[^/\s]+/[^/\s]+/(?:(?:issues|pull|discussions)/(?<number>\d+)|compare/(?<range>[^\s?#]+))$")]
    private static partial Regex LinkPattern { get; }

    /// <inheritdoc />
    public void Register(MarkdownPluginRegistry registry)
    {
        registry.AddParserPlugin(this);
    }

    /// <inheritdoc />
    public void Configure(MarkdownPipelineBuilder builder)
    {
        // GitHub renders quotation marks, dots, dashes, ":)", "x^2", and text between two lines without a change
        builder.Extensions.TryRemove<SmartyPantsExtension>();
        builder.Extensions.TryRemove<YamlFrontMatterExtension>();
        builder.Extensions.Replace<EmojiExtension>(new EmojiExtension(new EmojiMapping(enableSmileys: false)));
        builder.Extensions.Replace<EmphasisExtraExtension>(new EmphasisExtraExtension(EmphasisExtraOptions.Strikethrough));

        builder.BlockParsers.Replace<HtmlBlockParser>(new HtmlCommentParser());
        builder.DocumentProcessed += RemoveComments;
        builder.DocumentProcessed += ReplaceInlines;
    }

    private static void RemoveComments(MarkdownDocument document)
    {
        foreach (var comment in document.Descendants<HtmlBlock>().ToArray())
        {
            var container = comment.Parent!;
            var index = container.IndexOf(comment);
            container.RemoveAt(index);

            if (CommentPattern.Replace(comment.Lines.ToString(), string.Empty).Trim() is { Length: > 0 } text)
            {
                container.Insert(index, new ParagraphBlock { Inline = new ContainerInline().AppendChild(new LiteralInline(text)) });
            }
        }
    }

    // TODO: Remove the tags that ProMarkdown renders. Version 0.3.3 shows each tag as text.
    private void ReplaceInlines(MarkdownDocument document)
    {
        foreach (var inline in document.Descendants<Inline>().ToArray())
        {
            switch (inline)
            {
                case HtmlInline tag when tag.Tag.StartsWith("<!--", StringComparison.Ordinal):
                    tag.Remove();
                    break;
                case HtmlInline tag:
                    ReplaceTag(tag);
                    break;
                case LinkInline { IsAutoLink: true, FirstChild: { } address } link when LinkPattern.Match(link.Url!) is { Success: true } match:
                    address.ReplaceBy(match.Groups["number"] is { Success: true } number ? new LiteralInline($"#{number.Value}") : new CodeInline(match.Groups["range"].Value));
                    break;
            }
        }
    }

    private void ReplaceTag(HtmlInline tag)
    {
        switch (ReadName(tag))
        {
            // GitHub accepts the end tag too
            case "br" or "/br":
                tag.ReplaceBy(new LineBreakInline { IsHard = true });
                break;
            case "img" when ReadAttribute(tag, "src") is { } source:
                tag.ReplaceBy(new LinkInline(source, string.Empty) { IsImage = true }.AppendChild(new LiteralInline(ReadAttribute(tag, "alt") ?? string.Empty)));
                break;
            case "/picture" when TakeContent(tag, "picture") is { } content:
                ReplacePicture(tag, content);
                break;
            case "/kbd" when TakeContent(tag, "kbd") is { } content:
                ReplaceKey(tag, content);
                break;
        }
    }

    // The tag of the picture in the content is an image already, because it precedes the end tag
    private void ReplacePicture(HtmlInline endTag, IReadOnlyList<Inline> content)
    {
        if (content.OfType<LinkInline>().FirstOrDefault(static link => link.IsImage) is not { } picture)
        {
            endTag.Remove();

            return;
        }

        var theme = isDark ? "dark" : "light";
        var source = content.OfType<HtmlInline>().FirstOrDefault(tag => ReadName(tag) is "source" && ReadAttribute(tag, "media")?.Contains($"prefers-color-scheme: {theme}", StringComparison.OrdinalIgnoreCase) is true);
        if (source is not null && ReadAttribute(source, "srcset")?.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries) is [var address, ..])
        {
            picture.Url = address;
        }

        endTag.ReplaceBy(picture);
    }

    private static void ReplaceKey(HtmlInline endTag, IReadOnlyList<Inline> content)
    {
        var texts = content.Select(static inline => inline switch
        {
            LiteralInline literal => literal.Content.ToString(),
            HtmlEntityInline entity => entity.Transcoded.ToString(),
            _ => null
        }).ToArray();

        if (texts.Length > 0 && texts.All(static text => text is not null))
        {
            endTag.ReplaceBy(new CodeInline(string.Concat(texts)));

            return;
        }

        // A combination of keys can have a separate tag around it
        foreach (var inline in content)
        {
            endTag.InsertBefore(inline);
        }

        endTag.Remove();
    }

    // Removes the start tag and the content between both tags from the text
    private static List<Inline>? TakeContent(HtmlInline endTag, string name)
    {
        var startTag = endTag.PreviousSibling;
        while (startTag is not null && !(startTag is HtmlInline tag && ReadName(tag) == name))
        {
            startTag = startTag.PreviousSibling;
        }

        if (startTag is null)
        {
            return null;
        }

        var content = new List<Inline>();
        while (startTag.NextSibling is { } inline && inline != endTag)
        {
            inline.Remove();
            content.Add(inline);
        }

        startTag.Remove();

        return content;
    }

    private static string ReadName(HtmlInline tag)
    {
        return TagPattern.Match(tag.Tag).Groups["name"].Value.ToLowerInvariant();
    }

    private static string? ReadAttribute(HtmlInline tag, string name)
    {
        var attribute = AttributePattern.Matches(tag.Tag).FirstOrDefault(match => match.Groups["name"].ValueSpan.Equals(name, StringComparison.OrdinalIgnoreCase));

        return attribute is null ? null : WebUtility.HtmlDecode(attribute.Groups["value"].Value);
    }
}
