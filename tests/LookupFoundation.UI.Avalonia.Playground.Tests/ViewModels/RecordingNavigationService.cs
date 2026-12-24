using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Navigation;

namespace LookupFoundation.UI.Avalonia.Playground.Tests.ViewModels;

/// <summary>
///     Represents a navigation service that records the menu entries that the view model opens and reports the last one as the current entry and the navigation path.
/// </summary>
internal sealed class RecordingNavigationService : INavigationService
{
    public List<NavigationItem> OpenedItems { get; } = [];

    public bool CanGoBack => false;

    public NavigationItem? CurrentItem => OpenedItems.LastOrDefault();

    public IReadOnlyList<NavigationBreadcrumb> Breadcrumbs => CurrentItem is null ? [] : [new NavigationBreadcrumb(CurrentItem.Header, StackIndex: 0, CurrentItem)];

    public event EventHandler? Navigated;

    public void SetHost(NavigationPage host)
    {
    }

    public Task SetRootAsync(NavigationItem item)
    {
        OpenedItems.Add(item);
        Navigated?.Invoke(this, EventArgs.Empty);

        return Task.CompletedTask;
    }

    public Task SetRootAsync(Type pageType, string header, object? parameter = null)
    {
        throw new NotSupportedException();
    }

    public Task SetRootAsync(Type pageType, string header, object? parameter, SlideNavigationTransitionEffect effect)
    {
        throw new NotSupportedException();
    }

    public Task PushAsync(Type pageType, string header, object? parameter = null)
    {
        throw new NotSupportedException();
    }

    public Task GoBackAsync()
    {
        throw new NotSupportedException();
    }

    public Task GoToAsync(NavigationBreadcrumb breadcrumb)
    {
        throw new NotSupportedException();
    }
}
