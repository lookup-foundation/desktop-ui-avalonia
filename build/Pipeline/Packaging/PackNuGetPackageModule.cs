using Build.Pipeline.Versioning;
using Microsoft.Extensions.Options;
using ModularPipelines.Context;
using ModularPipelines.DotNet.Options;
using ModularPipelines.FileSystem;
using Sourcy.DotNet;

namespace Build.Pipeline.Packaging;

/// <summary>
///     Represents the pipeline step that packs the libraries and the playground into NuGet packages with the version of the build.
/// </summary>
/// <remarks>
///     The step packs the compiled output of <see cref="PackProjectModule" /> without a separate build.
///     The step writes the packages to the <c>packages</c> folder of the output directory and returns that folder.
/// </remarks>
[DependsOn<ResolveVersioningModule>]
[DependsOn<PackProjectModule>]
public sealed class PackNuGetPackageModule(IOptions<BuildOptions> buildOptions) : Module<FolderPath>
{
    /// <inheritdoc />
    protected override async Task<FolderPath> ExecuteAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        var versioningResult = await context.GetModule<ResolveVersioningModule>();
        var versioning = versioningResult.Value;

        var repository = await context.Tools.Git.Information.GetRequiredInfoAsync(cancellationToken);
        var packageFolder = repository.Root.GetFolder(buildOptions.Value.OutputDirectory).GetFolder("packages");

        await context.Tools.DotNet.PackAsync(new DotNetPackOptions
        {
            ProjectSolution = Solutions.LookupFoundation_UI_Avalonia.FullName,
            Configuration = "Release",
            NoBuild = true,
            Output = packageFolder.Path,
            Properties = versioning.VersionProperties
        }, cancellationToken: cancellationToken);

        return packageFolder;
    }
}
