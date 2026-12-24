using Avalonia;
using Avalonia.Styling;
using LookupFoundation.UI.Avalonia.Theme;

namespace LookupFoundation.UI.Avalonia.Tests.Theme;

/// <summary>
///     Provides the lookup of the Fluent 2 theme that the styles entry point includes.
/// </summary>
internal static class ThemeLookup
{
    /// <summary>
    ///     Finds the single Fluent 2 theme among the styles of the application.
    /// </summary>
    /// <param name="application">The application whose styles include the styles entry point of the library.</param>
    /// <returns>The theme instance.</returns>
    public static Fluent2Theme FindTheme(Application application)
    {
        return application.Styles
            .SelectMany(EnumerateStyles)
            .OfType<Fluent2Theme>()
            .Single();
    }

    private static IEnumerable<IStyle> EnumerateStyles(IStyle style)
    {
        yield return style;

        foreach (var child in style.Children.SelectMany(EnumerateStyles))
        {
            yield return child;
        }
    }
}
