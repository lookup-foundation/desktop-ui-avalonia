using Avalonia.Logging;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Logging;
using LookupFoundation.UI.Avalonia.Playground.Appearance;
using LookupFoundation.UI.Avalonia.Playground.Dialogs;
using LookupFoundation.UI.Avalonia.Playground.Lifetime;
using LookupFoundation.UI.Avalonia.Playground.Logging;
using LookupFoundation.UI.Avalonia.Playground.Navigation;
using LookupFoundation.UI.Avalonia.Playground.Notifications;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace LookupFoundation.UI.Avalonia.Playground;

/// <summary>
///     Provides a host for the application's services and manages their lifetimes.
/// </summary>
[PublicAPI]
public static class PlaygroundHost
{
    /// <summary>
    ///     The running host of the application services, or <see langword="null" /> until <see cref="Start" /> builds it.
    /// </summary>
    private static IHost? _host;

    /// <summary>
    ///     Starts the host and configures the application's services.
    /// </summary>
    /// <param name="configure">An optional callback that registers consumer services before the shared defaults.</param>
    /// <remarks>
    ///     <para>
    ///         The callback runs after configuration and logging are available.
    ///         The playground defaults register with <c>TryAdd</c> and don't replace the registrations of the consumer.
    ///     </para>
    ///     <para>
    ///         The method assigns a <see cref="LoggerFactoryLogSink" /> to <see cref="global::Avalonia.Logging.Logger.Sink" />.
    ///         The sink sends the log of Avalonia and of the controls to the logging providers of the host.
    ///     </para>
    ///     <para>
    ///         A second call starts a new host in place of the first one.
    ///         The first host isn't stopped or disposed.
    ///     </para>
    /// </remarks>
    public static void Start(Action<HostApplicationBuilder>? configure = null)
    {
        _host = CreateBuilder(configure).Build();
        _host.Start();

        Logger.Sink = new LoggerFactoryLogSink(_host.Services.GetRequiredService<ILoggerFactory>());
    }

    /// <summary>
    ///     Creates the host builder with the consumer registrations and the shared playground defaults.
    /// </summary>
    /// <param name="configure">The consumer registrations, applied before the shared defaults.</param>
    /// <returns>The configured <see cref="HostApplicationBuilder" />.</returns>
    /// <remarks>The callback runs after configuration and logging are available.</remarks>
    public static HostApplicationBuilder CreateBuilder(Action<HostApplicationBuilder>? configure = null)
    {
        var builder = new HostApplicationBuilder(new HostApplicationBuilderSettings
        {
            ApplicationName = "Playground.Avalonia",
            DisableDefaults = true,
            EnvironmentName = Environments.Development
        });

        builder.Configuration.AddEnvironmentVariables();
        builder.AddPlaygroundLogging();

        configure?.Invoke(builder);

        builder.AddDesktopShutdown();
        builder.AddAppearance();
        builder.AddNavigation();
        builder.AddNotifications();
        builder.AddContentDialogs();
        builder.AddPlayground();

        return builder;
    }

    /// <summary>
    ///     Stops the host and its <see cref="IHostedService" /> services and disposes the host with its services.
    /// </summary>
    /// <exception cref="InvalidOperationException">The host has not been started, it was stopped before, or the call comes from a thread other than the UI thread.</exception>
    /// <remarks>
    ///     <para>Call the method on the UI thread: it runs the dispatcher until the host stops.</para>
    ///     <para>The Avalonia log stops writing to the logging providers before the host disposes them.</para>
    /// </remarks>
    public static void Stop()
    {
        var host = _host ?? throw CreateHostNotRunning();

        var frame = new DispatcherFrame();
        host.StopAsync().ContinueWith(_ => frame.Continue = false, TaskScheduler.Default);
        Dispatcher.UIThread.PushFrame(frame);

        if (Logger.Sink is LoggerFactoryLogSink)
        {
            Logger.Sink = null;
        }

        _host = null;
        host.Dispose();
    }

    /// <summary>
    ///     Gets the registered service of type <typeparamref name="T" />.
    /// </summary>
    /// <typeparam name="T">The type of service to resolve.</typeparam>
    /// <returns>The resolved service instance.</returns>
    /// <exception cref="InvalidOperationException">The host is not running, or no service of type <typeparamref name="T" /> is registered.</exception>
    public static T GetService<T>() where T : class
    {
        var host = _host ?? throw CreateHostNotRunning();

        return host.Services.GetRequiredService<T>();
    }

    /// <summary>
    ///     Creates the exception for a call that needs the host before <see cref="Start" /> or after <see cref="Stop" />.
    /// </summary>
    /// <returns>The exception that states the problem and the call that resolves it.</returns>
    private static InvalidOperationException CreateHostNotRunning()
    {
        return new InvalidOperationException("The playground host is not running. Call PlaygroundHost.Start, and then try again.");
    }
}
