using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ModularPipelines.Options;
using Sourcy.DotNet;

namespace Build.Pipeline.Icons;

/// <summary>
///     Represents the pipeline step that replaces the Fluent System Icons fonts of <c>LookupFoundation.UI.Avalonia</c> with the configured release and regenerates the symbol sources.
/// </summary>
/// <remarks>
///     The step writes the regular and the filled font and the license of the icon set to <c>Assets/Fonts</c>.
///     The step writes <c>Symbol.g.cs</c> and <c>SymbolGlyphTable.g.cs</c> to <c>Icons</c>.
///     The output depends only on the release.
///     A second run with the same release changes no file.
/// </remarks>
public sealed partial class UpdateFluentSystemIconsModule(IOptions<FluentSystemIconsOptions> iconOptions) : Module
{
    private const string RepositoryContentUrl = "https://raw.githubusercontent.com/microsoft/fluentui-system-icons";

    /// <inheritdoc />
    protected override async Task ExecuteAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        var version = iconOptions.Value.Version;
        var projectDirectory = Projects.LookupFoundation_UI_Avalonia.DirectoryName!;
        var iconsDirectory = Path.Combine(projectDirectory, "Icons");
        var fontsDirectory = Path.Combine(projectDirectory, "Assets", "Fonts");
        Directory.CreateDirectory(fontsDirectory);

        LogDownloading(context.Logger, version);
        foreach (var fileName in (string[])["FluentSystemIcons-Regular.ttf", "FluentSystemIcons-Filled.ttf"])
        {
            await DownloadFileAsync(context, $"fonts/{fileName}", Path.Combine(fontsDirectory, fileName), cancellationToken);
        }

        var license = await context.Network.Downloader.DownloadStringAsync(new DownloadOptions(CreateContentUri("LICENSE")), cancellationToken);
        await File.WriteAllTextAsync(Path.Combine(fontsDirectory, "FluentSystemIcons-LICENSE.txt"), license, cancellationToken);

        var regularGlyphs = await DownloadGlyphMapAsync(context, "fonts/FluentSystemIcons-Regular.json", cancellationToken);
        var filledGlyphs = await DownloadGlyphMapAsync(context, "fonts/FluentSystemIcons-Filled.json", cancellationToken);
        var catalog = SymbolCatalog.Create(regularGlyphs, filledGlyphs);

        await File.WriteAllTextAsync(Path.Combine(iconsDirectory, "Symbol.g.cs"), SymbolSourceWriter.WriteSymbolEnum(catalog, version), cancellationToken);
        await File.WriteAllTextAsync(Path.Combine(iconsDirectory, "SymbolGlyphTable.g.cs"), SymbolSourceWriter.WriteGlyphTable(catalog, version), cancellationToken);

        LogGenerated(context.Logger, catalog.Symbols.Count, version, catalog.ExcludedGlyphCount);
    }

    private async Task DownloadFileAsync(IModuleContext context, string repositoryPath, string savePath, CancellationToken cancellationToken)
    {
        await context.Network.Downloader.DownloadFileAsync(new DownloadFileOptions(CreateContentUri(repositoryPath))
        {
            SavePath = savePath
        }, cancellationToken);
    }

    private async Task<Dictionary<string, int>> DownloadGlyphMapAsync(IModuleContext context, string repositoryPath, CancellationToken cancellationToken)
    {
        var json = await context.Network.Downloader.DownloadStringAsync(new DownloadOptions(CreateContentUri(repositoryPath)), cancellationToken);
        return JsonSerializer.Deserialize(json, GlyphMapJsonContext.Default.DictionaryStringInt32)
               ?? throw new InvalidOperationException($"The glyph map {repositoryPath} of Fluent System Icons {iconOptions.Value.Version} is empty.");
    }

    private Uri CreateContentUri(string repositoryPath)
    {
        return new Uri($"{RepositoryContentUrl}/{iconOptions.Value.Version}/{repositoryPath}");
    }

    [LoggerMessage(LogLevel.Information, "Downloading Fluent System Icons {Version}")]
    private static partial void LogDownloading(ILogger logger, string version);

    [LoggerMessage(LogLevel.Information, "Generated {SymbolCount} symbols of Fluent System Icons {Version} and excluded {ExcludedGlyphCount} glyphs of localized variants")]
    private static partial void LogGenerated(ILogger logger, int symbolCount, string version, int excludedGlyphCount);
}
