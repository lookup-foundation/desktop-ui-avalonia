using Avalonia;
using LookupFoundation.UI.Avalonia.Playground;

namespace LookupFoundation.UI.Avalonia.Gallery;

/// <summary>
///     Provides the process entry point of the gallery.
/// </summary>
public static class Program
{
    /// <summary>
    ///     Starts the Avalonia application with the classic desktop lifetime.
    /// </summary>
    /// <param name="arguments">The command-line arguments of the process.</param>
    [STAThread]
    public static void Main(string[] arguments)
    {
        BuildAvaloniaApp()
            .StartWithClassicDesktopLifetime(arguments);
    }

    /// <summary>
    ///     Configures the Avalonia <see cref="AppBuilder" /> for the playground.
    /// </summary>
    /// <returns>The configured <see cref="AppBuilder" />.</returns>
    /// <remarks>
    ///     <para>
    ///         The playground host forwards the Avalonia log to its logging providers.
    ///         The builder sets no log sink.
    ///     </para>
    ///     <para>
    ///         The gallery shows no native menu.
    ///         On Linux, the builder turns off the export of the window menu over DBus.
    ///     </para>
    /// </remarks>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public static AppBuilder BuildAvaloniaApp()
    {
        var builder = AppBuilder.Configure<PlaygroundApplication>()
            .UsePlatformDetect()
            .With(new X11PlatformOptions { UseDBusMenu = false });

#if DEBUG
        builder = builder.WithDeveloperTools();
#endif

        return builder;
    }
}
