using Build.Pipeline.Compilation;
using Build.Pipeline.Testing;
using Build.Pipeline.Versioning;
using Microsoft.Extensions.Options;
using ModularPipelines.Context;
using ModularPipelines.DotNet.Options;
using Sourcy.DotNet;

namespace Build.Pipeline.Packaging;

/// <summary>
///     Represents the pipeline step that publishes the standalone gallery to the <c>publish</c> folder of the output directory.
/// </summary>
/// <remarks>
///     The publication compiles the libraries of the gallery with the version of the build.
///     <see cref="PackNuGetPackageModule" /> packs that output.
/// </remarks>
[DependsOn<ResolveVersioningModule>]
[DependsOn<CleanProjectsModule>(Optional = true)]
[DependsOn<CompileProjectsModule>(Optional = true)]
[DependsOn<TestProjectsModule>(Optional = true)]
public sealed class PackProjectModule(IOptions<BuildOptions> buildOptions) : Module
{
    /// <inheritdoc />
    protected override async Task ExecuteAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        var versioningResult = await context.GetModule<ResolveVersioningModule>();
        var versioning = versioningResult.Value;

        var repository = await context.Tools.Git.Information.GetRequiredInfoAsync(cancellationToken);
        var outputFolder = repository.Root.GetFolder(buildOptions.Value.OutputDirectory);

        await context.Tools.DotNet.PublishAsync(new DotNetPublishOptions
        {
            ProjectSolution = Projects.LookupFoundation_UI_Avalonia_Gallery.FullName,
            Configuration = "Release",
            Output = outputFolder.GetFolder("publish").Path,
            Properties = [.. versioning.VersionProperties]
        }, cancellationToken: cancellationToken);
    }
}
