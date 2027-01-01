using Avalonia.Controls;
using Microsoft.Extensions.DependencyInjection;

namespace LookupFoundation.UI.Avalonia.Navigation;

/// <summary>
///     Represents a page factory that resolves pages from the dependency injection container.
/// </summary>
/// <param name="serviceProvider">The container that resolves the pages.</param>
/// <remarks>An application registers each page type in the container explicitly, with the lifetime of the window that shows it.</remarks>
[PublicAPI]
public sealed class NavigationPageFactory(IServiceProvider serviceProvider) : INavigationPageFactory
{
    /// <inheritdoc />
    /// <exception cref="InvalidOperationException"><paramref name="pageType" /> isn't registered, or isn't a control.</exception>
    public Control Create(Type pageType)
    {
        return serviceProvider.GetRequiredService(pageType) as Control
               ?? throw new InvalidOperationException($"The page type '{pageType.FullName}' is not a control. Register a page that derives from Control.");
    }
}
