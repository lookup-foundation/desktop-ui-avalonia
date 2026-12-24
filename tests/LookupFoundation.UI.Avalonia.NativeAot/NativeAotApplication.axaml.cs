using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.NativeAot.Views;
using LookupFoundation.UI.Avalonia.Navigation;
using LookupFoundation.UI.Avalonia.Notifications;
using Microsoft.Extensions.DependencyInjection;

namespace LookupFoundation.UI.Avalonia.NativeAot;

/// <summary>
///     Represents the application that includes the styles of the libraries and shows their controls in one window.
/// </summary>
public sealed class NativeAotApplication : Application
{
    /// <summary>
    ///     The command-line argument that closes the application after the window opens its popups and draws a frame.
    /// </summary>
    /// <remarks>
    ///     The build pipeline starts the published application with the argument.
    ///     A startup failure returns a non-zero exit code.
    /// </remarks>
    public const string ExitAfterFirstFrameArgument = "--exit-after-first-frame";

    /// <inheritdoc />
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    /// <inheritdoc />
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var services = new ServiceCollection()
                .AddLibraryServices()
                .BuildServiceProvider();

            var window = new ControlsWindow();
            desktop.MainWindow = window;
            desktop.Exit += (_, _) => services.Dispose();

            // An unhandled exception of a control or a service stops the application with a non-zero exit code
            // ReSharper disable once AsyncVoidEventHandlerMethod
            window.Opened += async (_, _) =>
            {
                await window.RunServicesAsync(
                    services.GetRequiredService<INavigationService>(),
                    services.GetRequiredService<INotificationService>(),
                    services.GetRequiredService<IContentDialogService>());

                // The dialog and the popups request the focus after they open.
                // The background priority opens the popups after the pending focus requests.
                await Dispatcher.UIThread.InvokeAsync(window.OpenPopups, DispatcherPriority.Background);

                if (desktop.Args?.Contains(ExitAfterFirstFrameArgument, StringComparer.Ordinal) == true)
                {
                    // The callback of the first animation frame runs before that frame renders: the shutdown waits for the next one
                    window.RequestAnimationFrame(_ => window.RequestAnimationFrame(_ => desktop.Shutdown()));
                }
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
