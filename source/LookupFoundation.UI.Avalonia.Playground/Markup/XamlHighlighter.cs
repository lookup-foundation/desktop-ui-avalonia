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
    public static List<XamlToken> Tokenize(string code)
    {
        return CodeTokenizer.Tokenize(code, XamlTokenPattern(), GetMatchTokens);
    }

    private static IEnumerable<XamlToken> GetMatchTokens(Match match)
    {
        if (match.Groups["comment"].Success)
        {
            return [new XamlToken(XamlTokenKind.Comment, match.Value)];
        }

        if (match.Groups["element"].Success)
        {
            return
            [
                new XamlToken(XamlTokenKind.Delimiter, match.Groups["open"].Value),
                new XamlToken(XamlTokenKind.Element, match.Groups["element"].Value)
            ];
        }

        if (match.Groups["attribute"].Success)
        {
            return
            [
                new XamlToken(XamlTokenKind.Attribute, match.Groups["attribute"].Value),
                new XamlToken(XamlTokenKind.Delimiter, "="),
                new XamlToken(XamlTokenKind.Value, match.Groups["value"].Value)
            ];
        }

        return [new XamlToken(XamlTokenKind.Delimiter, match.Value)];
    }

    [GeneratedRegex(pattern: """(?<comment><!--.*?-->)|(?<open></?)(?<element>[\w:.]+)|(?<attribute>[\w:.]+)=(?<value>"[^"]*")|/?>""", RegexOptions.Singleline)]
    private static partial Regex XamlTokenPattern();
}

/// <summary>
///     Represents a run of XAML that one color highlights.
/// </summary>
/// <param name="Kind">The syntax role of the run.</param>
/// <param name="Text">The characters of the run.</param>
internal readonly record struct XamlToken(XamlTokenKind Kind, string Text);

/// <summary>
///     Determines the syntax role of a <see cref="XamlToken" />.
/// </summary>
internal enum XamlTokenKind
{
    /// <summary>
    ///     Text outside the markup, such as the white space between attributes or the content of an element.
    /// </summary>
    Text,

    /// <summary>
    ///     The brackets of a tag and the equals sign of an attribute.
    /// </summary>
    Delimiter,

    /// <summary>
    ///     The name of an element or a property element.
    /// </summary>
    Element,

    /// <summary>
    ///     The name of an attribute.
    /// </summary>
    Attribute,

    /// <summary>
    ///     The quoted value of an attribute.
    /// </summary>
    Value,

    /// <summary>
    ///     A comment.
    /// </summary>
    Comment
}
