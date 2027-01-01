using System.Text.RegularExpressions;

namespace LookupFoundation.UI.Avalonia.Playground.Markup;

/// <summary>
///     Provides methods that split XAML into the tokens that a code block colors by their syntax role.
/// </summary>
internal static partial class XamlHighlighter
{
    /// <summary>
    ///     Splits the code into consecutive tokens.
    /// </summary>
    /// <param name="code">The XAML to split.</param>
    /// <returns>The tokens in their order in the code.</returns>
    /// <remarks>The joined texts of the tokens reproduce the code.</remarks>
    public static List<CodeToken> Tokenize(string code)
    {
        return CodeTokenizer.Tokenize(code, XamlTokenPattern(), GetMatchTokens);
    }

    private static IEnumerable<CodeToken> GetMatchTokens(Match match)
    {
        if (match.Groups["comment"].Success)
        {
            return [new CodeToken(CodeTokenKind.Comment, match.Value)];
        }

        if (match.Groups["element"].Success)
        {
            return
            [
                new CodeToken(CodeTokenKind.Delimiter, match.Groups["open"].Value),
                new CodeToken(CodeTokenKind.Element, match.Groups["element"].Value)
            ];
        }

        if (match.Groups["attribute"].Success)
        {
            return
            [
                new CodeToken(CodeTokenKind.Attribute, match.Groups["attribute"].Value),
                new CodeToken(CodeTokenKind.Delimiter, "="),
                new CodeToken(CodeTokenKind.Value, match.Groups["value"].Value)
            ];
        }

        return [new CodeToken(CodeTokenKind.Delimiter, match.Value)];
    }

    [GeneratedRegex(pattern: """(?<comment><!--.*?-->)|(?<open></?)(?<element>[\w:.]+)|(?<attribute>[\w:.]+)=(?<value>"[^"]*")|/?>""", RegexOptions.Singleline)]
    private static partial Regex XamlTokenPattern();
}
