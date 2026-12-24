using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace LookupFoundation.UI.Avalonia.Playground.Lifetime;

/// <summary>
///     Provides extension methods for <see cref="IHostApplicationBuilder" /> to link the stop of the host to the shutdown of the desktop application.
/// </summary>
internal static class DesktopShutdownRegistration
{
    /// <summary>
    ///     Defines extensions for <typeparamref name="TBuilder" />.
    /// </summary>
    /// <typeparam name="TBuilder">The host application builder type.</typeparam>
    /// <param name="builder">The host application builder.</param>
    extension<TBuilder>(TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        /// <summary>
        ///     Adds the hosted service that shuts the desktop application down when the host stops to the specified <see cref="IHostApplicationBuilder" />.
        /// </summary>
        /// <returns>The <typeparamref name="TBuilder" /> for chaining.</returns>
        /// <remarks>
        ///     The service reads the desktop lifetime that <see cref="PlaygroundApplication" /> registers.
        ///     Without a registered desktop lifetime, the service does nothing.
        /// </remarks>
        public TBuilder AddDesktopShutdown()
        {
            builder.Services.TryAddEnumerable(ServiceDescriptor.Singleton<IHostedService, DesktopShutdownService>());

            return builder;
        }
    }
}
