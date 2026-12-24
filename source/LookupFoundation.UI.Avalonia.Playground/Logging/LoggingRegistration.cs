using LookupFoundation.UI.Avalonia.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace LookupFoundation.UI.Avalonia.Playground.Logging;

/// <summary>
///     Provides extension methods for <see cref="IHostApplicationBuilder" /> to add the logging of the playground.
/// </summary>
internal static class LoggingRegistration
{
    /// <summary>
    ///     Defines extensions for <typeparamref name="TBuilder" />.
    /// </summary>
    /// <typeparam name="TBuilder">The host application builder type.</typeparam>
    /// <param name="builder">The host application builder.</param>
    extension<TBuilder>(TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        /// <summary>
        ///     Adds the console and debugger logging providers and the log of unhandled UI thread exceptions to the specified <see cref="IHostApplicationBuilder" />.
        /// </summary>
        /// <returns>The <typeparamref name="TBuilder" /> for chaining.</returns>
        /// <remarks>
        ///     The playground logs from the <see cref="LogLevel.Debug" /> level.
        ///     Avalonia logs from the <see cref="LogLevel.Warning" /> level.
        ///     The <c>Logging</c> configuration section overrides the levels.
        /// </remarks>
        public TBuilder AddPlaygroundLogging()
        {
            builder.Logging.SetMinimumLevel(LogLevel.Debug);
            builder.Logging.AddFilter(LoggerFactoryLogSink.CategoryName, LogLevel.Warning);
            builder.Logging.AddConfiguration(builder.Configuration.GetSection("Logging"));
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();
            builder.Services.TryAddEnumerable(ServiceDescriptor.Singleton<IHostedService, UnhandledExceptionLogger>());

            return builder;
        }
    }
}
