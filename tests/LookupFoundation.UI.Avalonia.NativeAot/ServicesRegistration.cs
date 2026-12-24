using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.NativeAot.Views;
using LookupFoundation.UI.Avalonia.Navigation;
using LookupFoundation.UI.Avalonia.Notifications;
using Microsoft.Extensions.DependencyInjection;

namespace LookupFoundation.UI.Avalonia.NativeAot;

internal static class ServicesRegistration
{
    /// <summary>
    ///     Defines extensions for <see cref="IServiceCollection" />.
    /// </summary>
    /// <param name="services">The service collection.</param>
    extension(IServiceCollection services)
    {
        /// <summary>
        ///     Adds the services of the library and the page that the navigation service opens.
        /// </summary>
        /// <returns>The same service collection.</returns>
        public IServiceCollection AddLibraryServices()
        {
            services.AddSingleton(TimeProvider.System);
            services.AddSingleton<INavigationPageFactory, NavigationPageFactory>();
            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<INotificationService, NotificationService>();
            services.AddSingleton<IContentDialogService, ContentDialogService>();
            services.AddTransient<DocumentsPage>();

            return services;
        }
    }
}
