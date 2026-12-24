using Microsoft.Extensions.Logging;

namespace Build.Pipeline.Formatting;

/// <summary>
///     Represents the pipeline step that formats the first-party XAML files according to <c>settings.xamlstyler</c>.
/// </summary>
/// <remarks>
///     The step rewrites each unformatted file in UTF-8 without a byte order mark.
/// </remarks>
public sealed partial class FormatXamlModule : Module
{
    /// <inheritdoc />
    protected override async Task ExecuteAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        var files = await XamlFormatter.FormatAsync(context, cancellationToken);
        var unformattedFiles = files.Where(file => !file.IsFormatted).ToArray();

        foreach (var file in unformattedFiles)
        {
            await file.File.WriteAsync(file.FormattedContent, cancellationToken);
            LogFileFormatted(context.Logger, file.RelativePath);
        }

        LogFilesFormatted(context.Logger, unformattedFiles.Length, files.Count);
    }

    [LoggerMessage(LogLevel.Information, "Formatted {File}")]
    private static partial void LogFileFormatted(ILogger logger, string file);

    [LoggerMessage(LogLevel.Information, "Formatted {FormattedCount} of {Count} XAML files")]
    private static partial void LogFilesFormatted(ILogger logger, int formattedCount, int count);
}
