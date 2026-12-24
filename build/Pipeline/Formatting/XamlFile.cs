using ModularPipelines.FileSystem;

namespace Build.Pipeline.Formatting;

/// <summary>
///     Represents a first-party XAML file with its content and the content formatted according to <c>settings.xamlstyler</c>.
/// </summary>
public sealed record XamlFile
{
    /// <summary>
    ///     Gets the file in the repository.
    /// </summary>
    public required FilePath File { get; init; }

    /// <summary>
    ///     Gets the path of the file relative to the repository root.
    /// </summary>
    public required string RelativePath { get; init; }

    /// <summary>
    ///     Gets the content of the file.
    /// </summary>
    public required string Content { get; init; }

    /// <summary>
    ///     Gets the content formatted according to <c>settings.xamlstyler</c>.
    /// </summary>
    public required string FormattedContent { get; init; }

    /// <summary>
    ///     Gets a value indicating whether the file is formatted according to <c>settings.xamlstyler</c>.
    /// </summary>
    public bool IsFormatted => string.Equals(Content, FormattedContent, StringComparison.Ordinal);
}
