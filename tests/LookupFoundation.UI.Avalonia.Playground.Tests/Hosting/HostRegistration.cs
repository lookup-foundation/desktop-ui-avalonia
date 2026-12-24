using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace LookupFoundation.UI.Avalonia.Playground.Tests.Hosting;

internal static class HostRegistration
{
    /// <summary>
    ///     Defines extensions for <see cref="HostApplicationBuilder" />.
    /// </summary>
    /// <param name="builder">The host application builder.</param>
    extension(HostApplicationBuilder builder)
    {
        internal HostApplicationBuilder ConfigureValidation()
        {
            var options = new ServiceProviderOptions
            {
                ValidateOnBuild = true,
                ValidateScopes = true
            };

            builder.ConfigureContainer(new DefaultServiceProviderFactory(options));

            return builder;
        }
    }
}
