namespace Build.Pipeline.Icons;

/// <summary>
///     Represents one symbol of the icon set with the code points of its glyphs.
/// </summary>
public sealed record SymbolEntry
{
    /// <summary>
    ///     Gets or initializes the Fluent System Icons name of the symbol.
    /// </summary>
    /// <example><c>arrow_left</c>.</example>
    public required string Name { get; init; }

    /// <summary>
    ///     Gets or initializes the name of the enumeration member of the symbol.
    /// </summary>
    /// <example><c>ArrowLeft</c>.</example>
    public required string MemberName { get; init; }

    /// <summary>
    ///     Gets or initializes the value of the enumeration member, the XxHash32 hash of the UTF-8 bytes of <see cref="Name" />.
    /// </summary>
    /// <remarks>The value depends only on the name and stays the same across releases of the icon set.</remarks>
    public required uint Value { get; init; }

    /// <summary>
    ///     Gets or initializes the code points of the regular glyphs, one per design size, with zero for a missing size.
    /// </summary>
    public required IReadOnlyList<int> RegularCodepoints { get; init; }

    /// <summary>
    ///     Gets or initializes the code points of the filled glyphs, one per design size, with zero for a missing size.
    /// </summary>
    public required IReadOnlyList<int> FilledCodepoints { get; init; }
}
