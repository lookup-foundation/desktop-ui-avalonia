namespace LookupFoundation.UI.Avalonia.Playground.Markup;

/// <summary>
///     Represents a part of the code that a code block shows in one color.
/// </summary>
/// <param name="Kind">The syntax role of the part.</param>
/// <param name="Text">The characters of the part.</param>
internal readonly record struct CodeToken(CodeTokenKind Kind, string Text);
