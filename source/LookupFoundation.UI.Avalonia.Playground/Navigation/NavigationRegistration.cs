using LookupFoundation.UI.Avalonia.Navigation;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace LookupFoundation.UI.Avalonia.Playground.Navigation;

/// <summary>
///     Provides extension methods for <see cref="IHostApplicationBuilder" /> to add the page navigation of a window.
/// </summary>
internal static class NavigationRegistration
{
    /// <summary>
    ///     Defines extensions for <typeparamref name="TBuilder" />.
    /// </summary>
    /// <typeparam name="TBuilder">The host application builder type.</typeparam>
    /// <param name="builder">The host application builder.</param>
    extension<TBuilder>(TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        /// <summary>
        ///     Adds the navigation service and the page factory to the specified <see cref="IHostApplicationBuilder" />.
        /// </summary>
        /// <returns>The <typeparamref name="TBuilder" /> for chaining.</returns>
        /// <remarks>
        ///     Each window scope owns its navigation.
        ///     A registration made earlier replaces the default.
        /// </remarks>
        public TBuilder AddNavigation()
        {
            builder.Services.TryAddScoped<INavigationService, NavigationService>();
            builder.Services.TryAddScoped<INavigationPageFactory, NavigationPageFactory>();

            return builder;
        }
    }
}
