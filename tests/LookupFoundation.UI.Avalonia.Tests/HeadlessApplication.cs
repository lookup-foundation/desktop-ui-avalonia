using Avalonia;
using Avalonia.Headless;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Media;

namespace LookupFoundation.UI.Avalonia.Tests;

/// <summary>
///     Represents the test application that runs the styles of the library on the headless platform with Skia rendering.
/// </summary>
internal sealed class HeadlessApplication : Application
{
    /// <summary>
    ///     The styles entry point an application includes.
    /// </summary>
    public static readonly Uri StylesSource = new("avares://LookupFoundation.UI.Avalonia/Styles/Styles.axaml");

    /// <summary>
    ///     The font of the tests: an open font with the line height of Segoe UI.
    /// </summary>
    /// <remarks>Segoe UI exists only on Windows. The layout of a test is the same on every platform.</remarks>
    public const string TestFontFamilyName = "avares://LookupFoundation.UI.Avalonia.Tests/Assets/Fonts#Test Sans";

    /// <summary>
    ///     The options of the headless platform of the session.
    /// </summary>
    /// <remarks>
    ///     The session calls <see cref="BuildAvaloniaApp" /> once.
    ///     The headless platform of every test reads these options.
    /// </remarks>
    private static readonly AvaloniaHeadlessPlatformOptions PlatformOptions = new()
    {
        UseHeadlessDrawing = false
    };

    public override void Initialize()
    {
        Resources["ContentControlThemeFontFamily"] = FontFamily.Parse(TestFontFamilyName);

        Styles.Add(new StyleInclude(StylesSource)
        {
            Source = StylesSource
        });
    }

    public static AppBuilder BuildAvaloniaApp()
    {
        return AppBuilder.Configure<HeadlessApplication>()
            .UseSkia()
            .UseHeadless(PlatformOptions);
    }

    /// <summary>
    ///     Opens each popup in a popup window, as a desktop platform does, until the returned scope is disposed.
    /// </summary>
    /// <returns>The scope that returns each popup to the overlay layer of its window.</returns>
    /// <remarks>
    ///     By default, the headless platform shows a popup in the overlay layer of its window.
    ///     A popup window of the headless platform activates when it opens and takes the keyboard focus from the window.
    /// </remarks>
    public static IDisposable UsePopupWindows()
    {
        PlatformOptions.OverlayPopups = false;

        return new PopupWindowScope();
    }

    private sealed class PopupWindowScope : IDisposable
    {
        public void Dispose()
        {
            PlatformOptions.OverlayPopups = true;
        }
    }
}
