using CommunityToolkit.Mvvm.Messaging;
using LookupFoundation.UI.Avalonia.Playground.ViewModels;
using LookupFoundation.UI.Avalonia.Playground.Views;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace LookupFoundation.UI.Avalonia.Playground;

/// <summary>
///     Provides extension methods for <see cref="IHostApplicationBuilder" /> to add the playground window and its pages.
/// </summary>
internal static class PlaygroundRegistration
{
    /// <summary>
    ///     Defines extensions for <typeparamref name="TBuilder" />.
    /// </summary>
    /// <typeparam name="TBuilder">The host application builder type.</typeparam>
    /// <param name="builder">The host application builder.</param>
    extension<TBuilder>(TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        /// <summary>
        ///     Adds the playground window, its view models, its pages, the messenger of the window, and the system clock of the pages to the specified <see cref="IHostApplicationBuilder" />.
        /// </summary>
        /// <returns>The <typeparamref name="TBuilder" /> for chaining.</returns>
        /// <remarks>
        ///     A window and its pages share the scope of the window.
        ///     A registration made earlier replaces the default.
        /// </remarks>
        public TBuilder AddPlayground()
        {
            builder.AddPlaygroundViews();
            builder.AddPlaygroundViewModels();

            builder.Services.TryAddSingleton(TimeProvider.System);
            builder.Services.TryAddScoped<IMessenger, WeakReferenceMessenger>();
            builder.Services.TryAddScoped<PlaygroundViewModel>();
            builder.Services.TryAddScoped<AppearanceViewModel>();
            builder.Services.TryAddScoped<PlaygroundWindow>();

            return builder;
        }
    }
}
