using LookupFoundation.UI.Avalonia.Controls;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace LookupFoundation.UI.Avalonia.Playground.Dialogs;

/// <summary>
///     Provides extension methods for <see cref="IHostApplicationBuilder" /> to add the content dialogs of a window.
/// </summary>
internal static class ContentDialogsRegistration
{
    /// <summary>
    ///     Defines extensions for <typeparamref name="TBuilder" />.
    /// </summary>
    /// <typeparam name="TBuilder">The host application builder type.</typeparam>
    /// <param name="builder">The host application builder.</param>
    extension<TBuilder>(TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        /// <summary>
        ///     Adds the content dialog service to the specified <see cref="IHostApplicationBuilder" />.
        /// </summary>
        /// <returns>The <typeparamref name="TBuilder" /> for chaining.</returns>
        /// <remarks>
        ///     Each window scope owns its dialogs.
        ///     A registration made earlier replaces the default.
        /// </remarks>
        public TBuilder AddContentDialogs()
        {
            builder.Services.TryAddScoped<IContentDialogService, ContentDialogService>();

            return builder;
        }
    }
}
