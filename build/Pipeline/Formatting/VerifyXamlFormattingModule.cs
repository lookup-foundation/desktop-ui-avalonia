using Microsoft.Extensions.Logging;

namespace Build.Pipeline.Formatting;

/// <summary>
///     Represents the pipeline step that verifies the formatting of the first-party XAML files.
/// </summary>
/// <remarks>
///     The step compares each file with its content formatted according to <c>settings.xamlstyler</c>.
///     It reports each unformatted file with the first line that differs.
///     An unformatted file fails the step.
/// </remarks>
[DependsOn<FormatXamlModule>(Optional = true)]
public sealed partial class VerifyXamlFormattingModule : Module
{
    /// <inheritdoc />
    protected override async Task ExecuteAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        var files = await XamlFormatter.FormatAsync(context, cancellationToken);
        var unformattedFiles = files.Where(file => !file.IsFormatted).ToArray();

        foreach (var file in unformattedFiles)
        {
            LogFileUnformatted(context.Logger, file.RelativePath, FindFirstDifferentLine(file));
        }

        if (unformattedFiles.Length > 0)
        {
            throw new InvalidOperationException($"{unformattedFiles.Length} of {files.Count} XAML files don't match settings.xamlstyler. Run the build pipeline with the xaml-format argument to format them.");
        }

        LogFilesVerified(context.Logger, files.Count);
    }

    /// <summary>
    ///     Finds the number of the first line where the content of a file differs from its formatted content.
    /// </summary>
    private static int FindFirstDifferentLine(XamlFile file)
    {
        var lines = file.Content.Split('\n');
        var formattedLines = file.FormattedContent.Split('\n');

        return lines.Zip(formattedLines).TakeWhile(pair => pair.First == pair.Second).Count() + 1;
    }

    [LoggerMessage(LogLevel.Error, "{File} is not formatted: the first difference is on line {Line}")]
    private static partial void LogFileUnformatted(ILogger logger, string file, int line);

    [LoggerMessage(LogLevel.Information, "{Count} XAML files match settings.xamlstyler")]
    private static partial void LogFilesVerified(ILogger logger, int count);
}
