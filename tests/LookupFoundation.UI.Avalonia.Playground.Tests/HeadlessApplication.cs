using Avalonia;
using Avalonia.Headless;
using Avalonia.Markup.Xaml.Styling;

namespace LookupFoundation.UI.Avalonia.Playground.Tests;

/// <summary>
///     Represents the test application that runs the styles of the library, the opt-in themes, and the playground styles on the headless platform with Skia rendering, in the order in which the playground application includes them.
/// </summary>
internal sealed class HeadlessApplication : Application
{
    private static readonly Uri[] StyleSources =
    [
        new("avares://LookupFoundation.UI.Avalonia/Styles/Styles.axaml"),
        new("avares://LookupFoundation.UI.Avalonia.DataGrid/Styles/Styles.axaml"),
        new("avares://LookupFoundation.UI.Avalonia.ColorPicker/Styles/Styles.axaml"),
        new("avares://LookupFoundation.UI.Avalonia.Markdown/Styles/Styles.axaml"),
        new("avares://LookupFoundation.UI.Avalonia.TreeDataGrid/Styles/Styles.axaml"),
        new("avares://LookupFoundation.UI.Avalonia.Playground/Styles/Styles.axaml")
    ];

    public override void Initialize()
    {
        foreach (var source in StyleSources)
        {
            Styles.Add(new StyleInclude(source)
            {
                Source = source
            });
        }
    }

    public static AppBuilder BuildAvaloniaApp()
    {
        return AppBuilder.Configure<HeadlessApplication>()
            .UseSkia()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions
            {
                UseHeadlessDrawing = false
            });
    }
}
