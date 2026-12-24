using Build.Pipeline.Packaging;
using Build.Pipeline.Testing;
using Build.Pipeline.Versioning;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ModularPipelines.Context;
using ModularPipelines.DotNet.Options;
using ModularPipelines.FileSystem;
using Shouldly;

namespace Build.Pipeline.Publishing;

/// <summary>
///     Represents the pipeline step that pushes the NuGet packages of the build to the NuGet feed of the organization.
/// </summary>
/// <remarks>
///     <para>
///         The feed accepts each package version once.
///         The step skips a package whose version is already in the feed.
///     </para>
///     <para>
///         The step fails when the version of every package is already in the feed.
///         <see cref="PublishGitHubModule" /> then creates no tag.
///     </para>
/// </remarks>
[DependsOn<ResolveVersioningModule>]
[DependsOn<PackNuGetPackageModule>]
[DependsOn<VerifyNativeAotModule>(Optional = true)]
public sealed partial class PublishNuGetPackageModule(IOptions<NuGetOptions> nugetOptions) : Module
{
    /// <summary>
    ///     The line that <c>dotnet nuget push</c> writes in English after the feed accepts a package.
    /// </summary>
    /// <remarks>The command writes no such line for a package that it skips.</remarks>
    private const string PackagePushedMessage = "Your package was pushed.";

    /// <inheritdoc />
    protected override async Task ExecuteAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        var versioningResult = await context.GetModule<ResolveVersioningModule>();
        var versioning = versioningResult.Value;

        var packResult = await context.GetModule<PackNuGetPackageModule>();
        var packageFolder = packResult.Value;

        var packages = packageFolder
            .GetFiles(file => file.Extension == ".nupkg")
            .ToArray();

        packages.ShouldNotBeEmpty($"Cannot publish the packages. No NuGet package was found in '{packageFolder}'.");

        var pushedCount = 0;
        foreach (var package in packages)
        {
            if (await PushAsync(context, package, cancellationToken))
            {
                pushedCount++;
            }
            else
            {
                LogPackageSkipped(context.Logger, package.Name);
            }
        }

        pushedCount.ShouldBePositive($"Cannot publish version {versioning.Version}. The version of every package is already in the feed. If an earlier release pushed the packages without the tag, tag its commit as the Releases section of CONTRIBUTING.md describes.");
    }

    /// <summary>
    ///     Pushes one package to the feed.
    /// </summary>
    /// <returns><see langword="true" /> if the feed accepts the package; <see langword="false" /> if its version is already in the feed.</returns>
    private async Task<bool> PushAsync(IModuleContext context, FilePath package, CancellationToken cancellationToken)
    {
        var pushResult = await context.Tools.DotNet.NuGet.PushAsync(new DotNetNuGetPushOptions([package.Path])
        {
            Source = nugetOptions.Value.Source,
            ApiKey = nugetOptions.Value.ApiKey,
            SkipDuplicate = true,
            ForceEnglishOutput = true
        }, cancellationToken: cancellationToken);

        return pushResult.StandardOutput.Contains(PackagePushedMessage, StringComparison.Ordinal);
    }

    [LoggerMessage(LogLevel.Warning, "Package {Package} exists in the feed; the push is skipped")]
    private static partial void LogPackageSkipped(ILogger logger, string package);
}
