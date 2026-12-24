using Avalonia;

namespace LookupFoundation.UI.Avalonia.NativeAot;

/// <summary>
///     Provides the process entry point for the application that verifies the Native AOT publication of the libraries.
/// </summary>
public static class Program
{
    /// <summary>
    ///     Starts the Avalonia application with the classic desktop lifetime.
    /// </summary>
    /// <param name="arguments">The command-line arguments of the process.</param>
    /// <returns>The exit code of the application.</returns>
    [STAThread]
    public static int Main(string[] arguments)
    {
        return BuildAvaloniaApp()
            .StartWithClassicDesktopLifetime(arguments);
    }

    /// <summary>
    ///     Configures the Avalonia <see cref="AppBuilder" /> for the application.
    /// </summary>
    /// <returns>The configured <see cref="AppBuilder" />.</returns>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public static AppBuilder BuildAvaloniaApp()
    {
        return AppBuilder.Configure<NativeAotApplication>()
            .UsePlatformDetect()
            .LogToTrace();
    }
}
