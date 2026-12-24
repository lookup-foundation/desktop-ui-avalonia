using Microsoft.Extensions.Hosting;

namespace LookupFoundation.UI.Avalonia.Playground.Tests.Hosting;

/// <summary>
///     Represents a hosted service that counts how often the host starts and stops it.
/// </summary>
internal sealed class RecordingHostedService : IHostedService
{
    public int StartCalls { get; private set; }

    public int StopCalls { get; private set; }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        StartCalls++;

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        StopCalls++;

        return Task.CompletedTask;
    }
}
