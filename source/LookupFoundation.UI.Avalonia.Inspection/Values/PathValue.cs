namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents the path of a file or a folder.
/// </summary>
/// <param name="Path">The path with the separators of Windows or Unix.</param>
[PublicAPI]
public sealed record PathValue(string Path) : FormattedValue
{
    /// <summary>
    ///     Gets the part of the path before the name, with the last separator.
    /// </summary>
    public string Folder => Path[..NameStart];

    /// <summary>
    ///     Gets the name of the file or the folder.
    /// </summary>
    public string Name => Path[NameStart..];

    /// <inheritdoc />
    public override string Text => Path;

    private int NameStart => Path.AsSpan().TrimEnd(['\\', '/']).LastIndexOfAny('\\', '/') + 1;
}
