using System.Diagnostics.CodeAnalysis;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace LookupFoundation.UI.Avalonia.Playground.Tests.Hosting;

internal sealed class PlaygroundApplicationTests
{
    [Test]
    [SuppressMessage("ReSharper", "AccessToDisposedClosure", Justification = "PlaygroundHost.Start runs the configuration callback before the lifetime is disposed.")]
    public async Task Exit_MainWindowClosed_StopsHostOnceAndRaisesExitOnce()
    {
        // Arrange
        using var desktop = new ClassicDesktopStyleApplicationLifetime();
        var application = new ConsumerApplication { ApplicationLifetime = desktop };
        var hostedService = new RecordingHostedService();
        var exitCount = 0;

        PlaygroundHost.Start(builder =>
        {
            builder.Services.AddSingleton<IClassicDesktopStyleApplicationLifetime>(desktop);
            builder.Services.AddSingleton<IHostedService>(hostedService);
        });

        application.OnFrameworkInitializationCompleted();
        desktop.Exit += (_, _) => exitCount++;
        Dispatcher.UIThread.Post(desktop.MainWindow!.Close);

        // Act
        desktop.Start();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(exitCount).IsEqualTo(1);
            await Assert.That(hostedService.StopCalls).IsEqualTo(1);
        }
    }

    private sealed class ConsumerApplication : PlaygroundApplication;
}
