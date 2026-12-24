using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using Microsoft.Extensions.Hosting;

namespace LookupFoundation.UI.Avalonia.Playground.Lifetime;

/// <summary>
///     Represents a hosted service that shuts the desktop application down when the host stops before the application exits, such as on <c>SIGTERM</c> or Ctrl+C.
/// </summary>
/// <param name="hostLifetime">The lifetime of the host whose stop shuts the application down.</param>
/// <param name="desktop">The lifetime of the desktop application, or <see langword="null" /> for a host without a desktop application.</param>
/// <remarks>
///     <para>
///         The exit of the application stops the host as well.
///         On the exit, the service stops reacting to the stop of the host.
///         Otherwise, the stop that the exit starts shuts the application down a second time.
///         Avalonia then raises <see cref="IControlledApplicationLifetime.Exit" /> again.
///     </para>
///     <para>
///         The host starts before <see cref="PlaygroundApplication" /> subscribes the handler of <see cref="IControlledApplicationLifetime.Exit" /> that stops the host.
///         The handler of the service runs first.
///     </para>
/// </remarks>
internal sealed class DesktopShutdownService(IHostApplicationLifetime hostLifetime, IClassicDesktopStyleApplicationLifetime? desktop = null) : IHostedService
{
    /// <summary>
    ///     The registration of the callback that shuts the application down when the host stops.
    /// </summary>
    private CancellationTokenRegistration _hostStoppingRegistration;

    /// <inheritdoc />
    public Task StartAsync(CancellationToken cancellationToken)
    {
        if (desktop is not null)
        {
            desktop.Exit += OnDesktopExit;
            _hostStoppingRegistration = hostLifetime.ApplicationStopping.Register(OnHostStopping);
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task StopAsync(CancellationToken cancellationToken)
    {
        desktop?.Exit -= OnDesktopExit;
        _hostStoppingRegistration.Dispose();

        return Task.CompletedTask;
    }

    private void OnDesktopExit(object? sender, ControlledApplicationLifetimeExitEventArgs eventArgs)
    {
        _hostStoppingRegistration.Dispose();
    }

    private void OnHostStopping()
    {
        Dispatcher.UIThread.Post(() => desktop?.Shutdown());
    }
}
