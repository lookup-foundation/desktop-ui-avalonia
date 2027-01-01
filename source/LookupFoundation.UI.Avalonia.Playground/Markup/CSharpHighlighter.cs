using System.Text.RegularExpressions;

namespace LookupFoundation.UI.Avalonia.Playground.Markup;

/// <summary>
///     Contains the methods that split C# into the tokens that a code block colors by their syntax role.
/// </summary>
/// <remarks>
///     A keyword takes the role of an element name.
///     A name that starts with a capital letter takes the role of an attribute name.
///     A string literal takes the role of a value.
///     The code block then colors the C# with the brushes of the XAML roles.
/// </remarks>
internal static partial class CSharpHighlighter
{
    /// <summary>
    ///     Splits the code into consecutive tokens.
    /// </summary>
    /// <param name="code">The C# to split.</param>
    /// <returns>The tokens in their order in the code.</returns>
    /// <remarks>The joined texts of the tokens reproduce the code.</remarks>
    public static List<CodeToken> Tokenize(string code)
    {
        return CodeTokenizer.Tokenize(code, CSharpTokenPattern(), match => [new CodeToken(GetKind(match), match.Value)]);
    }

    private static CodeTokenKind GetKind(Match match)
    {
        if (match.Groups["comment"].Success)
        {
            return CodeTokenKind.Comment;
        }

        if (match.Groups["string"].Success)
        {
            return CodeTokenKind.Value;
        }

        return match.Groups["keyword"].Success ? CodeTokenKind.Element : CodeTokenKind.Attribute;
    }

    [GeneratedRegex(pattern: """"(?<comment>//[^\n]*)|(?<string>"""[\s\S]*?"""|\$?"(?:[^"\\\n]|\\.)*")|(?<keyword>\b(?:async|await|bool|false|foreach|in|int|new|null|private|public|return|string|this|true|var|void)\b)|(?<type>\b[A-Z]\w*\b)"""")]
    private static partial Regex CSharpTokenPattern();
}
