using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using LookupFoundation.UI.Avalonia.Playground.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace LookupFoundation.UI.Avalonia.Playground;

/// <summary>
///     Represents the Avalonia application that hosts the playground.
/// </summary>
/// <remarks>
///     Supports consumer views, view models, and replacement defaults through <see cref="ConfigureHost" />.
/// </remarks>
[PublicAPI]
public class PlaygroundApplication : Application
{
    /// <summary>
    ///     Gets the running application instance.
    /// </summary>
    public new static PlaygroundApplication Current => (PlaygroundApplication)Application.Current!;

    /// <inheritdoc />
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    /// <summary>
    ///     Creates the complete host builder for this application without starting the host.
    /// </summary>
    /// <returns>The builder containing this application's registrations and the shared playground defaults.</returns>
    public HostApplicationBuilder CreateHostBuilder()
    {
        return PlaygroundHost.CreateBuilder(ConfigureApplicationHost);
    }

    /// <summary>
    ///     Registers host-specific services, such as views, view models, and mocks.
    /// </summary>
    /// <param name="builder">The <see cref="HostApplicationBuilder" /> to register services on.</param>
    protected virtual void ConfigureHost(HostApplicationBuilder builder)
    {
    }

    /// <inheritdoc />
    /// <remarks>
    ///     The main window and its view models resolve from a separate service scope.
    ///     Closing the window disposes the scope.
    ///     The exit of the application stops and disposes the host.
    ///     A stop of the host before the exit, such as on <c>SIGTERM</c> or Ctrl+C, shuts the application down.
    /// </remarks>
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.Exit += (_, _) => PlaygroundHost.Stop();
            desktop.MainWindow = CreateWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }

    /// <summary>
    ///     Creates the playground window in a new service scope that the window disposes when it closes.
    /// </summary>
    /// <returns>The created window.</returns>
    private static PlaygroundWindow CreateWindow()
    {
        var scope = PlaygroundHost.GetService<IServiceScopeFactory>().CreateScope();

        try
        {
            var window = scope.ServiceProvider.GetRequiredService<PlaygroundWindow>();
            DisposeScopeOnClose(window, scope);

            return window;
        }
        catch
        {
            scope.Dispose();
            throw;
        }

        static void DisposeScopeOnClose(PlaygroundWindow window, IServiceScope windowScope)
        {
            window.Closed += (_, _) => windowScope.Dispose();
        }
    }

    /// <inheritdoc />
    public override void RegisterServices()
    {
        base.RegisterServices();
        PlaygroundHost.Start(ConfigureApplicationHost);
    }

    /// <summary>
    ///     Registers the services of <see cref="ConfigureHost" /> and the desktop lifetime of the application.
    /// </summary>
    /// <param name="builder">The <see cref="HostApplicationBuilder" /> to register services on.</param>
    /// <remarks>A stop of the host shuts down the application of the registered desktop lifetime.</remarks>
    private void ConfigureApplicationHost(HostApplicationBuilder builder)
    {
        ConfigureHost(builder);

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            builder.Services.TryAddSingleton(desktop);
        }
    }
}
