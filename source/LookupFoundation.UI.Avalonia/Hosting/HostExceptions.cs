namespace LookupFoundation.UI.Avalonia.Hosting;

/// <summary>
///     Provides the exceptions of a service that receives its host through <c>SetHost</c>.
/// </summary>
internal static class HostExceptions
{
    /// <summary>
    ///     Creates the exception for a call that needs the host before <c>SetHost</c> is called.
    /// </summary>
    /// <param name="serviceName">The name of the service in the message, such as <c>navigation service</c>.</param>
    /// <param name="hostName">The name of the host in the message, such as <c>navigation page</c>.</param>
    /// <returns>An <see cref="InvalidOperationException" /> that states the missing host and the call that sets it.</returns>
    public static InvalidOperationException CreateHostNotSet(string serviceName, string hostName)
    {
        return new InvalidOperationException($"The {serviceName} has no host. Pass the {hostName} of the window to SetHost, and then try again.");
    }

    /// <summary>
    ///     Creates the exception for a second call to <c>SetHost</c>.
    /// </summary>
    /// <param name="serviceName">The name of the service in the message, such as <c>navigation service</c>.</param>
    /// <returns>An <see cref="InvalidOperationException" /> that states the existing host and the lifetime of the service.</returns>
    public static InvalidOperationException CreateHostAlreadySet(string serviceName)
    {
        return new InvalidOperationException($"The {serviceName} already has a host. Call SetHost once, and register one {serviceName} for each window.");
    }
}
