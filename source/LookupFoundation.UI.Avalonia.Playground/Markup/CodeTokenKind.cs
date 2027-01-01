namespace LookupFoundation.UI.Avalonia.Playground.Markup;

/// <summary>
///     Determines the syntax role of a <see cref="CodeToken" />.
/// </summary>
internal enum CodeTokenKind
{
    /// <summary>
    ///     Text outside the markup, for example the white space between attributes or the content of an element.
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
