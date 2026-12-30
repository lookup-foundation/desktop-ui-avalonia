using System.Text;
using System.Text.RegularExpressions;
using ModularPipelines.Context;
using ModularPipelines.DotNet.Options;
using ModularPipelines.FileSystem;
using ModularPipelines.Options;
using Sourcy.DotNet;

namespace Build.Pipeline.Formatting;

/// <summary>
///     Formats the first-party XAML files with XAML Styler and the settings of <c>settings.xamlstyler</c>.
/// </summary>
/// <remarks>
///     The formatter reads the XAML files of product application.
///     It never reads the upstream projects.
/// </remarks>
public static partial class XamlFormatter
{
    private const string SettingsFileName = "settings.xamlstyler";

    /// <summary>
    ///     The character reference that replaces a <c>&gt;</c> of an attribute value while XAML Styler runs.
    /// </summary>
    /// <remarks>
    ///     The XAML Styler console writes a <c>&gt;</c> of an attribute value, such as the child combinator of a selector, as <c>&amp;gt;</c> (Xavalon/XamlStyler#570).
    ///     It writes a character reference unchanged.
    /// </remarks>
    private const string GreaterThanReference = "&#x3E;";

    /// <summary>
    ///     The character reference that replaces the whitespace between a text and the start tag of the next element while XAML Styler runs.
    /// </summary>
    /// <remarks>
    ///     In mixed content, such as a text block with an inline UI container, that whitespace draws a space.
    ///     XAML Styler trims the text and writes the next inline element right after it.
    /// </remarks>
    private const string SpaceReference = "&#x20;";

    /// <summary>
    ///     The character reference that marks a text that follows the end of an element without whitespace.
    /// </summary>
    /// <remarks>
    ///     XAML Styler starts every text on a new line.
    ///     In mixed content, the line break would draw a space that the source doesn't have.
    /// </remarks>
    private const string JoinMarker = "&#xE000;";

    /// <summary>
    ///     Formats every first-party XAML file.
    /// </summary>
    /// <param name="context">The context of the calling module.</param>
    /// <param name="cancellationToken">The token that cancels the run of XAML Styler.</param>
    /// <returns>The files in ordinal order of their paths, each with its content and its formatted content.</returns>
    public static async Task<IReadOnlyList<XamlFile>> FormatAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        var repository = await context.Tools.Git.Information.GetRequiredInfoAsync(cancellationToken);
        var rootFolder = repository.Root;

        await using var temporaryFolder = new TempFolder();
        var copies = new List<(FilePath File, FilePath Copy, string RelativePath, string Content)>();

        foreach (var file in FindFiles())
        {
            var relativePath = Path.GetRelativePath(rootFolder.Path, file.Path);
            var content = await file.ReadAsync(cancellationToken);
            var copy = temporaryFolder.Folder.GetFile(relativePath);

            await copy.Folder!.CreateAsync(cancellationToken);
            await copy.WriteAsync(ProtectMixedContent(ReplaceInAttributeValues(content, ">", GreaterThanReference)), cancellationToken);
            copies.Add((file, copy, relativePath, content));
        }

        await RunXamlStylerAsync(context, rootFolder, temporaryFolder.Folder, cancellationToken);

        var files = new List<XamlFile>(copies.Count);
        foreach (var (file, copy, relativePath, content) in copies)
        {
            // XAML Styler adds a byte order mark to each file it rewrites.
            // The read drops the mark.
            // On Windows, XAML Styler writes CRLF line endings.
            // The repository stores and checks out LF.
            var formattedContent = (await copy.ReadAsync(cancellationToken)).Replace("\r\n", "\n", StringComparison.Ordinal);
            files.Add(new XamlFile
            {
                File = file,
                RelativePath = relativePath,
                Content = content,
                FormattedContent = ReplaceInAttributeValues(RestoreMixedContent(formattedContent), GreaterThanReference, ">")
            });
        }

        return files;
    }

    private static IEnumerable<FilePath> FindFiles()
    {
        FileInfo[] projects =
        [
            Projects.LookupFoundation_UI_Avalonia,
            Projects.LookupFoundation_UI_Avalonia_Charts,
            Projects.LookupFoundation_UI_Avalonia_DataGrid,
            Projects.LookupFoundation_UI_Avalonia_ColorPicker,
            Projects.LookupFoundation_UI_Avalonia_Markdown,
            Projects.LookupFoundation_UI_Avalonia_TreeDataGrid,
            Projects.LookupFoundation_UI_Avalonia_Inspection,
            Projects.LookupFoundation_UI_Avalonia_Playground,
            Projects.LookupFoundation_UI_Avalonia_Gallery,
            Projects.LookupFoundation_UI_Avalonia_NativeAot
        ];

        return projects
            .Select(project => new FolderPath(project.DirectoryName!))
            .SelectMany(folder => folder.GetFiles(file => file.Extension == ".axaml", directory => directory.Name is "bin" or "obj"))
            .OrderBy(file => file.Path, StringComparer.Ordinal);
    }

    /// <summary>
    ///     Runs XAML Styler of the tool manifest over the files of a folder.
    /// </summary>
    private static async Task RunXamlStylerAsync(IModuleContext context, FolderPath rootFolder, FolderPath folder, CancellationToken cancellationToken)
    {
        var executionOptions = new CommandExecutionOptions
        {
            WorkingDirectory = rootFolder.Path
        };

        await context.Tools.DotNet.Tool.RestoreAsync(new DotNetToolRestoreOptions(), executionOptions, cancellationToken);
        await context.Tools.DotNet.Tool.RunAsync(new DotNetToolRunOptions("xstyler")
        {
            ToolArguments = ["--config", rootFolder.GetFile(SettingsFileName).Path, "--directory", folder.Path, "--recursive", "--loglevel", "Minimal"]
        }, executionOptions, cancellationToken);
    }

    /// <summary>
    ///     Replaces a text in the attribute values of the start tags of a XAML document.
    /// </summary>
    private static string ReplaceInAttributeValues(string xaml, string oldValue, string newValue)
    {
        return MarkupPattern().Replace(xaml, markup => markup.Value.StartsWith("<!--", StringComparison.Ordinal)
            ? markup.Value
            : AttributeValuePattern().Replace(markup.Value, value => value.Value.Replace(oldValue, newValue, StringComparison.Ordinal)));
    }

    /// <summary>
    ///     Replaces the whitespace that XAML Styler would remove or add between a text and an element with character references.
    /// </summary>
    /// <remarks>
    ///     The document must have no <c>&gt;</c> in an attribute value.
    /// </remarks>
    private static string ProtectMixedContent(string xaml)
    {
        var tokens = MarkupTokenPattern().Matches(xaml);
        var builder = new StringBuilder(xaml.Length);

        for (var index = 0; index < tokens.Count; index++)
        {
            var text = tokens[index].Value;
            if (text.StartsWith('<') || text.All(IsXmlWhitespace))
            {
                builder.Append(text);
                continue;
            }

            var previous = index > 0 ? tokens[index - 1].Value : string.Empty;
            var next = index + 1 < tokens.Count ? tokens[index + 1].Value : string.Empty;

            if (IsElementEnd(previous) && !IsXmlWhitespace(text[0]))
            {
                text = JoinMarker + text;
            }

            if (IsStartTag(next) && IsXmlWhitespace(text[^1]))
            {
                text = text.TrimEnd(' ', '\t', '\r', '\n') + SpaceReference;
            }

            builder.Append(text);
        }

        return builder.ToString();
    }

    /// <summary>
    ///     Writes back the whitespace that <see cref="ProtectMixedContent" /> replaced.
    /// </summary>
    private static string RestoreMixedContent(string xaml)
    {
        return JoinMarkerPattern().Replace(xaml, string.Empty).Replace(SpaceReference, " ", StringComparison.Ordinal);
    }

    private static bool IsXmlWhitespace(char character)
    {
        return character is ' ' or '\t' or '\r' or '\n';
    }

    private static bool IsStartTag(string token)
    {
        return token.Length > 1 && token[0] == '<' && (char.IsLetter(token[1]) || token[1] == '_');
    }

    private static bool IsElementEnd(string token)
    {
        return token.StartsWith("</", StringComparison.Ordinal) || (IsStartTag(token) && token.EndsWith("/>", StringComparison.Ordinal));
    }

    /// <summary>
    ///     Matches a comment, a tag, or the text between two tags.
    /// </summary>
    [GeneratedRegex("<!--.*?-->|<[^>]*>|[^<]+", RegexOptions.Singleline)]
    private static partial Regex MarkupTokenPattern();

    /// <summary>
    ///     Matches the join marker with the line break and the indentation that XAML Styler writes before it.
    /// </summary>
    [GeneratedRegex("""[ \t\r\n]*&#xE000;""")]
    private static partial Regex JoinMarkerPattern();

    /// <summary>
    ///     Matches a comment, or a start tag with its attributes.
    /// </summary>
    [GeneratedRegex("""<!--.*?-->|<[^\s<>!?/][^\s<>/]*(?:\s+[^\s=<>]+\s*=\s*(?:"[^"]*"|'[^']*'))*\s*/?>""", RegexOptions.Singleline)]
    private static partial Regex MarkupPattern();

    /// <summary>
    ///     Matches a quoted attribute value inside a start tag.
    /// </summary>
    [GeneratedRegex("""(?:"[^"]*"|'[^']*')""")]
    private static partial Regex AttributeValuePattern();
}
