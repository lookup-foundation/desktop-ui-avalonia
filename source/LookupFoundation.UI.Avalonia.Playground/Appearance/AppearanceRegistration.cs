using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace LookupFoundation.UI.Avalonia.Playground.Appearance;

/// <summary>
///     Provides extension methods for <see cref="IHostApplicationBuilder" /> to add the appearance of the playground.
/// </summary>
internal static class AppearanceRegistration
{
    /// <summary>
    ///     Defines extensions for <typeparamref name="TBuilder" />.
    /// </summary>
    /// <typeparam name="TBuilder">The host application builder type.</typeparam>
    /// <param name="builder">The host application builder.</param>
    extension<TBuilder>(TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        /// <summary>
        ///     Adds the services that apply the theme, the density, and the window backdrop to the specified <see cref="IHostApplicationBuilder" />.
        /// </summary>
        /// <returns>The <typeparamref name="TBuilder" /> for chaining.</returns>
        /// <remarks>
        ///     The windows share one appearance.
        ///     A registration made earlier replaces the default.
        /// </remarks>
        public TBuilder AddAppearance()
        {
            builder.Services.TryAddSingleton<IWindowAppearanceService, WindowAppearanceService>();
            builder.Services.TryAddSingleton<IAppearanceService, AppearanceService>();

            return builder;
        }
    }
}
