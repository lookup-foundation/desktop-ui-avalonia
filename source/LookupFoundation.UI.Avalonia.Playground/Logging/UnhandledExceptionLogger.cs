using Avalonia.Threading;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace LookupFoundation.UI.Avalonia.Playground.Logging;

/// <summary>
///     Represents a hosted service that logs every exception that the UI thread does not handle and marks it handled.
/// </summary>
/// <param name="logger">The logger that records the exceptions.</param>
/// <remarks>
///     A page or an example that throws is a defect of that page.
///     The other pages stay usable.
///     The service watches the UI thread from the start of the host until it stops.
/// </remarks>
internal sealed partial class UnhandledExceptionLogger(ILogger<UnhandledExceptionLogger> logger) : IHostedService
{
    /// <inheritdoc />
    public Task StartAsync(CancellationToken cancellationToken)
    {
        Dispatcher.UIThread.UnhandledException += OnUIThreadUnhandledException;

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task StopAsync(CancellationToken cancellationToken)
    {
        Dispatcher.UIThread.UnhandledException -= OnUIThreadUnhandledException;

        return Task.CompletedTask;
    }

    private void OnUIThreadUnhandledException(object? sender, DispatcherUnhandledExceptionEventArgs eventArgs)
    {
        LogUnhandledException(logger, eventArgs.Exception);
        eventArgs.Handled = true;
    }

    [LoggerMessage(LogLevel.Error, "UI thread operation failed with an unhandled exception")]
    private static partial void LogUnhandledException(ILogger logger, Exception exception);
}
