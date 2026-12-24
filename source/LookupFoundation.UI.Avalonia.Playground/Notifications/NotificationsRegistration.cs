using LookupFoundation.UI.Avalonia.Notifications;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace LookupFoundation.UI.Avalonia.Playground.Notifications;

/// <summary>
///     Provides extension methods for <see cref="IHostApplicationBuilder" /> to add the notifications of a window.
/// </summary>
internal static class NotificationsRegistration
{
    /// <summary>
    ///     Defines extensions for <typeparamref name="TBuilder" />.
    /// </summary>
    /// <typeparam name="TBuilder">The host application builder type.</typeparam>
    /// <param name="builder">The host application builder.</param>
    extension<TBuilder>(TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        /// <summary>
        ///     Adds the notification service and the system clock that times the notifications to the specified <see cref="IHostApplicationBuilder" />.
        /// </summary>
        /// <returns>The <typeparamref name="TBuilder" /> for chaining.</returns>
        /// <remarks>
        ///     Each window scope owns its notifications.
        ///     A registration made earlier replaces the default.
        /// </remarks>
        public TBuilder AddNotifications()
        {
            builder.Services.TryAddSingleton(TimeProvider.System);
            builder.Services.TryAddScoped<INotificationService, NotificationService>();

            return builder;
        }
    }
}
