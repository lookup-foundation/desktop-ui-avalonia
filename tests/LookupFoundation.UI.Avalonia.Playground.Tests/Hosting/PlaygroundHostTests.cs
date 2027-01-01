using CommunityToolkit.Mvvm.Messaging;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Navigation;
using LookupFoundation.UI.Avalonia.Notifications;
using LookupFoundation.UI.Avalonia.Playground.Appearance;
using LookupFoundation.UI.Avalonia.Playground.ViewModels;
using LookupFoundation.UI.Avalonia.Playground.Views.Pages;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace LookupFoundation.UI.Avalonia.Playground.Tests.Hosting;

internal sealed class PlaygroundHostTests
{
    [Test]
    public async Task CreateBuilder_DefaultRegistrations_ResolvesSharedServices()
    {
        // Arrange
        var builder = PlaygroundHost.CreateBuilder();
        builder.ConfigureValidation();

        // Act
        using var host = builder.Build();
        using var scope = host.Services.CreateScope();
        var services = scope.ServiceProvider;
        var viewModel = services.GetRequiredService<PlaygroundViewModel>();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(viewModel.HomePage).IsEqualTo(typeof(DashboardPage));
            await Assert.That(services.GetRequiredService<INavigationService>()).IsNotNull();
            await Assert.That(services.GetRequiredService<INavigationPageFactory>()).IsNotNull();
            await Assert.That(services.GetRequiredService<INotificationService>()).IsNotNull();
            await Assert.That(services.GetRequiredService<IContentDialogService>()).IsNotNull();
            await Assert.That(services.GetRequiredService<IWindowAppearanceService>()).IsNotNull();
            await Assert.That(services.GetRequiredService<IMessenger>()).IsNotNull();
        }
    }

    [Test]
    public async Task CreateBuilder_ConsumerFactory_PreservesReplacementAndScope()
    {
        // Arrange
        var factoryCalls = 0;
        var builder = PlaygroundHost.CreateBuilder(builder => builder.Services.AddScoped<PlaygroundViewModel>(services =>
        {
            factoryCalls++;

            return new ConsumerViewModel(services.GetRequiredService<INavigationService>());
        }));

        builder.ConfigureValidation();

        // Act
        using var host = builder.Build();
        using var windowScope = host.Services.CreateScope();
        using var otherWindowScope = host.Services.CreateScope();
        var viewModel = windowScope.ServiceProvider.GetRequiredService<PlaygroundViewModel>();
        var repeatedViewModel = windowScope.ServiceProvider.GetRequiredService<PlaygroundViewModel>();
        var otherViewModel = otherWindowScope.ServiceProvider.GetRequiredService<PlaygroundViewModel>();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(viewModel).IsTypeOf<ConsumerViewModel>();
            await Assert.That(repeatedViewModel).IsSameReferenceAs(viewModel);
            await Assert.That(otherViewModel).IsNotSameReferenceAs(viewModel);
            await Assert.That(factoryCalls).IsEqualTo(2);
        }
    }

    [Test]
    public async Task CreateBuilder_HostedService_StartsOnlyWithHost(CancellationToken cancellationToken)
    {
        var service = new RecordingHostedService();
        var callbackCalls = 0;

        var builder = PlaygroundHost.CreateBuilder(builder =>
        {
            callbackCalls++;
            builder.Services.AddSingleton<IHostedService>(service);
        });

        using var host = builder.Build();
        using (Assert.Multiple())
        {
            await Assert.That(callbackCalls).IsEqualTo(1);
            await Assert.That(service.StartCalls).IsEqualTo(0);
            await Assert.That(service.StopCalls).IsEqualTo(0);
        }

        await host.StartAsync(cancellationToken);
        await Assert.That(service.StartCalls).IsEqualTo(1);

        await host.StopAsync(cancellationToken);
        await Assert.That(service.StopCalls).IsEqualTo(1);
    }

    [Test]
    public async Task CreateHostBuilder_ApplicationRegistrations_ResolvesReplacement()
    {
        // Arrange
        var application = new ConsumerApplication();
        var builder = application.CreateHostBuilder();
        builder.ConfigureValidation();

        // Act
        using var host = builder.Build();
        using var scope = host.Services.CreateScope();
        var messenger = scope.ServiceProvider.GetRequiredService<IMessenger>();
        var viewModel = scope.ServiceProvider.GetRequiredService<PlaygroundViewModel>();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(messenger).IsSameReferenceAs(application.Messenger);
            await Assert.That(viewModel.HomePage).IsEqualTo(typeof(DashboardPage));
        }
    }

    private sealed class ConsumerApplication : PlaygroundApplication
    {
        public IMessenger Messenger { get; } = new WeakReferenceMessenger();

        protected override void ConfigureHost(HostApplicationBuilder builder)
        {
            builder.Services.AddSingleton(Messenger);
        }
    }

    private sealed class ConsumerViewModel(INavigationService navigationService) : PlaygroundViewModel(navigationService);
}
