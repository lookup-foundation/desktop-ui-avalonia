using System.Diagnostics;
using Build.Pipeline.Packaging;
using Build.Pipeline.Versioning;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ModularPipelines.Context;
using ModularPipelines.DotNet.Options;
using Sourcy.DotNet;

namespace Build.Pipeline.Testing;

/// <summary>
///     Represents the pipeline step that verifies the Native AOT publication of the libraries for the current platform.
/// </summary>
/// <remarks>
///     The step publishes the Native AOT test application to the <c>aot</c> folder of the output directory.
///     The application includes the styles of the libraries and creates their controls.
///     A trimming or AOT warning fails the step, unless <c>WarningsNotAsErrors</c> of the application lists it.
///     The step then starts the published application <see cref="StartCount" /> times.
///     The application closes after its window renders the first frame.
///     A non-zero exit code or a run longer than <see cref="SmokeRunTimeout" /> fails the step.
///     The step logs the median and the longest time from a start to the exit.
///     The run requires a desktop session.
/// </remarks>
[DependsOn<ResolveVersioningModule>]
[DependsOn<PackProjectModule>]
[DependsOn<PackNuGetPackageModule>]
public sealed partial class VerifyNativeAotModule(IOptions<BuildOptions> buildOptions) : Module
{
    /// <summary>
    ///     The longest time that the published application may run before the step fails.
    /// </summary>
    private static readonly TimeSpan SmokeRunTimeout = TimeSpan.FromMinutes(1);

    /// <summary>
    ///     The number of starts that the step measures.
    /// </summary>
    private const int StartCount = 5;

    /// <summary>
    ///     The argument of the test application that closes it after the first frame.
    /// </summary>
    private const string ExitAfterFirstFrameArgument = "--exit-after-first-frame";

    /// <inheritdoc />
    protected override async Task ExecuteAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        var versioningResult = await context.GetModule<ResolveVersioningModule>();
        var versioning = versioningResult.Value;

        var repository = await context.Tools.Git.Information.GetRequiredInfoAsync(cancellationToken);
        var publishFolder = repository.Root.GetFolder(buildOptions.Value.OutputDirectory).GetFolder("aot");
        var project = Projects.LookupFoundation_UI_Avalonia_NativeAot;

        await context.Tools.DotNet.PublishAsync(new DotNetPublishOptions
        {
            ProjectSolution = project.FullName,
            Configuration = "Release",
            Output = publishFolder.Path,
            Properties = [.. versioning.VersionProperties]
        }, cancellationToken: cancellationToken);

        var assemblyName = Path.GetFileNameWithoutExtension(project.Name);
        var executable = publishFolder.GetFile(OperatingSystem.IsWindows() ? $"{assemblyName}.exe" : assemblyName);

        LogSmokeRunStarting(context.Logger, executable.Path, StartCount);
        var runTimes = new List<TimeSpan>();
        for (var start = 0; start < StartCount; start++)
        {
            using var smokeRunCancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            smokeRunCancellation.CancelAfter(SmokeRunTimeout);

            var startTimestamp = Stopwatch.GetTimestamp();
            await context.Shell.RunAsync(executable.Path, [ExitAfterFirstFrameArgument], cancellationToken: smokeRunCancellation.Token);
            runTimes.Add(Stopwatch.GetElapsedTime(startTimestamp));
        }

        runTimes.Sort();
        LogSmokeRunTimes(context.Logger, runTimes[StartCount / 2].TotalMilliseconds, runTimes[^1].TotalMilliseconds);
    }

    [LoggerMessage(LogLevel.Information, "Starting {Executable} {StartCount} times to measure the time to the first frame and exit")]
    private static partial void LogSmokeRunStarting(ILogger logger, string executable, int startCount);

    [LoggerMessage(LogLevel.Information, "The application rendered its first frame and exited in {MedianMilliseconds:0} ms (median) and {LongestMilliseconds:0} ms (longest)")]
    private static partial void LogSmokeRunTimes(ILogger logger, double medianMilliseconds, double longestMilliseconds);
}
