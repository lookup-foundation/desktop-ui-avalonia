using Build.Pipeline.Versioning;
using Microsoft.Extensions.Logging;
using ModularPipelines.Context;
using ModularPipelines.Git.Options;
using ModularPipelines.Options;

namespace Build.Pipeline.Publishing;

/// <summary>
///     Represents the pipeline step that tags the released commit with the version and pushes the tag.
/// </summary>
/// <remarks>If the tag of the version exists, the step creates no tag.</remarks>
[DependsOn<ResolveVersioningModule>]
[DependsOn<PublishNuGetPackageModule>]
public sealed partial class PublishGitHubModule : Module
{
    /// <inheritdoc />
    protected override async Task ExecuteAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        var versioningResult = await context.GetModule<ResolveVersioningModule>();
        var versioning = versioningResult.Value;

        var tagResult = await context.Tools.Git.Commands.Branches.TagAsync(
            new GitTagOptions
            {
                Arguments = ["-l", versioning.Version]
            },
            new CommandExecutionOptions
            {
                Logging = CommandLoggingOptions.Silent
            }, cancellationToken);

        if (!string.IsNullOrWhiteSpace(tagResult.StandardOutput))
        {
            LogTagExists(context.Logger, versioning.Version);
            return;
        }

        LogTagCreating(context.Logger, versioning.Version);
        await context.Tools.Git.Commands.Branches.TagAsync(new GitTagOptions
        {
            TagName = versioning.Version
        }, cancellationToken: cancellationToken);

        LogTagPushing(context.Logger, versioning.Version);
        await context.Tools.Git.Commands.Remotes.PushAsync(new GitPushOptions
        {
            Arguments = ["origin", versioning.Version]
        }, cancellationToken: cancellationToken);
    }

    [LoggerMessage(LogLevel.Information, "Tag {Tag} exists; the tag is not created")]
    private static partial void LogTagExists(ILogger logger, string tag);

    [LoggerMessage(LogLevel.Information, "Creating the tag {Tag}")]
    private static partial void LogTagCreating(ILogger logger, string tag);

    [LoggerMessage(LogLevel.Information, "Pushing the tag {Tag} to origin")]
    private static partial void LogTagPushing(ILogger logger, string tag);
}
