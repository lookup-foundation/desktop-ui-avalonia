using System.Text.RegularExpressions;

namespace LookupFoundation.UI.Avalonia.Playground.Markup;

/// <summary>
///     Provides the method that splits the code of any language into tokens by the pattern of the language.
/// </summary>
internal static class CodeTokenizer
{
    /// <summary>
    ///     Splits the code into the tokens of the pattern and the text between them.
    /// </summary>
    /// <param name="code">The code to split.</param>
    /// <param name="pattern">The pattern of the highlighted parts of the language.</param>
    /// <param name="getMatchTokens">Returns the tokens of a match, whose joined texts reproduce the match.</param>
    /// <returns>The tokens in their order in the code.</returns>
    /// <remarks>The joined texts of the tokens reproduce the code.</remarks>
    public static List<CodeToken> Tokenize(string code, Regex pattern, Func<Match, IEnumerable<CodeToken>> getMatchTokens)
    {
        var tokens = new List<CodeToken>();
        var position = 0;

        foreach (Match match in pattern.Matches(code))
        {
            if (match.Index > position)
            {
                tokens.Add(new CodeToken(CodeTokenKind.Text, code[position..match.Index]));
            }

            tokens.AddRange(getMatchTokens.Invoke(match));
            position = match.Index + match.Length;
        }

        if (position < code.Length)
        {
            tokens.Add(new CodeToken(CodeTokenKind.Text, code[position..]));
        }

        return tokens;
    }
}
