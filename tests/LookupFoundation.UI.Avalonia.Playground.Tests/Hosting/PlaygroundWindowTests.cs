using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Navigation;
using LookupFoundation.UI.Avalonia.Playground.Appearance;
using LookupFoundation.UI.Avalonia.Playground.ViewModels;
using LookupFoundation.UI.Avalonia.Playground.Views;
using LookupFoundation.UI.Avalonia.Playground.Views.Pages;
using Microsoft.Extensions.DependencyInjection;

namespace LookupFoundation.UI.Avalonia.Playground.Tests.Hosting;

internal sealed class PlaygroundWindowTests
{
    [Test]
    public async Task Title_GalleryOfConsumer_IsInWindowAndOnHomePage()
    {
        // Arrange
        var builder = PlaygroundHost.CreateBuilder(static builder => builder.Services.AddScoped<PlaygroundViewModel, ConsumerViewModel>());
        using var host = builder.Build();
        using var scope = host.Services.CreateScope();
        var window = scope.ServiceProvider.GetRequiredService<PlaygroundWindow>();

        // Act
        window.Show();
        Dispatcher.UIThread.RunJobs();
        var homePage = window.GetVisualDescendants().OfType<DashboardPage>().Single();
        var titles = window.GetVisualDescendants().OfType<TextBlock>().Where(static text => text.Text is "Consumer UI").ToList();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(window.Title).IsEqualTo("Consumer UI");
            await Assert.That(titles.Count(homePage.IsVisualAncestorOf)).IsEqualTo(1).Because("the banner shows the title");
            await Assert.That(titles.Count).IsEqualTo(2).Because("the title bar and the banner show the title");
        }

        window.Close();
    }

    [Test]
    public async Task ApplyTransparencyLevels_TransparentAndThenMica_ReturnsTheBackgroundOfTheTheme()
    {
        // Arrange
        using var host = PlaygroundHost.CreateBuilder().Build();
        using var scope = host.Services.CreateScope();
        var appearanceService = scope.ServiceProvider.GetRequiredService<IWindowAppearanceService>();
        var window = scope.ServiceProvider.GetRequiredService<PlaygroundWindow>();
        window.Show();
        Dispatcher.UIThread.RunJobs();
        var themeBackground = window.Background;

        // Act
        appearanceService.ApplyTransparencyLevels([WindowTransparencyLevel.Transparent]);
        var transparentBackground = window.Background;
        appearanceService.ApplyTransparencyLevels([WindowTransparencyLevel.Mica]);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(transparentBackground).IsEqualTo(Brushes.Transparent);
            await Assert.That(themeBackground).IsNotEqualTo(Brushes.Transparent);
            await Assert.That(window.Background).IsEqualTo(themeBackground);
        }

        window.Close();
    }

    private sealed class ConsumerViewModel(INavigationService navigationService) : PlaygroundViewModel(navigationService)
    {
        public override string Title => "Consumer UI";
    }
}
