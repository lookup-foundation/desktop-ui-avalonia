using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Navigation;
using LookupFoundation.UI.Avalonia.Playground.ViewModels;
using LookupFoundation.UI.Avalonia.Playground.Views.Pages;

namespace LookupFoundation.UI.Avalonia.Playground.Tests.ViewModels;

internal sealed class PlaygroundViewModelTests
{
    [Test]
    public async Task ShowHomePage_OpensTheHomePage()
    {
        // Arrange
        var navigationService = new RecordingNavigationService();
        var viewModel = new PlaygroundViewModel(navigationService);

        // Act
        await viewModel.ShowHomePageAsync();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(navigationService.OpenedItems.Single().PageType).IsEqualTo(typeof(DashboardPage));
            await Assert.That(viewModel.IsPageHeaderVisible).IsFalse().Because("the home page shows no navigation path");
        }
    }

    [Test]
    [Arguments("Button")]
    [Arguments("Basic input")]
    public async Task OpenMenuItem_EntryAwayFromHome_ShowsTheNavigationPath(string title)
    {
        // Arrange
        var viewModel = new PlaygroundViewModel(new RecordingNavigationService());
        var item = viewModel.MenuItems.SelectMany(menuItem => menuItem.EnumerateTree()).First(menuItem => menuItem.Header == title);

        await viewModel.ShowHomePageAsync();

        // Act
        await viewModel.OpenMenuItemCommand.ExecuteAsync(item);

        // Assert
        await Assert.That(viewModel.IsPageHeaderVisible).IsTrue();
    }

    [Test]
    public async Task OpenMenuItem_ConsumerMenu_OpensTheConsumerPage()
    {
        // Arrange
        var navigationService = new RecordingNavigationService();
        var viewModel = new ConsumerViewModel(navigationService);

        // Act
        await viewModel.OpenMenuItemCommand.ExecuteAsync(viewModel.MenuItems[^1]);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(viewModel.MenuItems[^1].Header).IsEqualTo("Consumer page");
            await Assert.That(navigationService.OpenedItems.Single().Header).IsEqualTo("Consumer page");
        }
    }

    [Test]
    public async Task MenuItems_Categories_OpenTheCategoryPage()
    {
        // Arrange
        var viewModel = new PlaygroundViewModel(new RecordingNavigationService());

        // Act
        var categories = viewModel.MenuItems.Where(item => item.HasChildren).ToList();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(categories).IsNotEmpty();
            await Assert.That(categories).All(category => category.PageType == typeof(CategoryPage));
        }
    }

    private sealed class ConsumerViewModel(INavigationService navigationService) : PlaygroundViewModel(navigationService)
    {
        protected override List<NavigationItem> BuildMenu()
        {
            var menu = base.BuildMenu();
            menu.Add(new NavigationItem { Header = "Consumer page", PageType = typeof(UserControl) });

            return menu;
        }
    }
}
