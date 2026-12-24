using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

/// <summary>
///     Represents the view model of the transitioning content control page: the options of the first example, the XAML of each example, and the content they show.
/// </summary>
[UsedImplicitly]
public sealed partial class TransitioningContentControlViewModel : ObservableObject
{
    /// <summary>
    ///     Gets the XAML of the details pane that fades between the selected files.
    /// </summary>
    public static string DetailsXaml { get; } = XamlSnippet.WriteElement("Grid", [("ColumnDefinitions", "240,*"), ("ColumnSpacing", "16")],
        XamlSnippet.WriteElement("ListBox", [("ItemsSource", "{Binding Files}"), ("SelectedItem", "{Binding SelectedFile}")],
            XamlSnippet.WriteElement("ListBox.ItemTemplate", [],
                XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "models:FileEntry")],
                    XamlSnippet.WriteElement("TextBlock", [("Text", "{Binding Name}")])))),
        XamlSnippet.WriteElement("TransitioningContentControl", [("Grid.Column", "1"), ("Content", "{Binding SelectedFile}")],
            XamlSnippet.WriteElement("TransitioningContentControl.ContentTemplate", [],
                XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "models:FileEntry")],
                    XamlSnippet.WriteElement("StackPanel", [("Spacing", "4")],
                        XamlSnippet.WriteElement("TextBlock", [("Theme", "{StaticResource SubtitleTextBlockStyle}"), ("Text", "{Binding Name}")]),
                        XamlSnippet.WriteElement("TextBlock", [("TextWrapping", "Wrap"), ("Text", "{Binding Details}")]))))));

    /// <summary>
    ///     The XAML of the content template that draws a card with the name of a city.
    /// </summary>
    private static readonly string CityCardTemplate = XamlSnippet.WriteElement("TransitioningContentControl.ContentTemplate", [],
        XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "x:String")],
            XamlSnippet.WriteElement("Border",
                [("CornerRadius", "{DynamicResource OverlayCornerRadius}"), ("Background", "{DynamicResource CardBackgroundFillColorDefaultBrush}")],
                XamlSnippet.WriteElement("TextBlock",
                [
                    ("Theme", "{StaticResource SubtitleTextBlockStyle}"),
                    ("HorizontalAlignment", "Center"),
                    ("VerticalAlignment", "Center"),
                    ("Text", "{Binding}")
                ]))));

    /// <summary>
    ///     Initializes a new instance of the <see cref="TransitioningContentControlViewModel" /> class.
    /// </summary>
    public TransitioningContentControlViewModel()
    {
        var faker = SampleFaker.Create();
        CityNames = faker.CityNames(5);
        Files = faker.Files();
        SelectedFile = Files[0];
    }

    /// <summary>
    ///     Gets the transitions the example with buttons offers.
    /// </summary>
    public IReadOnlyList<PageTransitionKind> Transitions { get; } =
        [PageTransitionKind.None, PageTransitionKind.HorizontalSlide, PageTransitionKind.VerticalSlide, PageTransitionKind.CrossFade];

    /// <summary>
    ///     Gets the cities of the example with buttons.
    /// </summary>
    public IReadOnlyList<string> CityNames { get; }

    /// <summary>
    ///     Gets the files the details example lists.
    /// </summary>
    public IReadOnlyList<FileEntry> Files { get; }

    /// <summary>
    ///     Gets or sets the animation of the example with buttons between two cities.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ButtonsXaml))]
    public partial PageTransitionKind Transition { get; set; } = PageTransitionKind.HorizontalSlide;

    /// <summary>
    ///     Gets or sets the position of the city the example with buttons shows.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CurrentCity))]
    [NotifyCanExecuteChangedFor(nameof(PreviousCommand), nameof(NextCommand))]
    public partial int CityIndex { get; set; }

    /// <summary>
    ///     Gets a value indicating whether the example with buttons plays its transition backward.
    /// </summary>
    /// <remarks>The previous button sets the value.</remarks>
    [ObservableProperty]
    public partial bool IsTransitionReversed { get; private set; }

    /// <summary>
    ///     Gets or sets the file the details example shows.
    /// </summary>
    [ObservableProperty]
    public partial FileEntry? SelectedFile { get; set; }

    /// <summary>
    ///     Gets the city the example with buttons shows.
    /// </summary>
    public string CurrentCity => CityNames[CityIndex];

    /// <summary>
    ///     Gets the XAML of the example with buttons with the current transition.
    /// </summary>
    public string ButtonsXaml
    {
        get
        {
            var control = XamlSnippet.WriteElement("TransitioningContentControl",
                [
                    ("Height", "160"),
                    ("PageTransition", Transition == PageTransitionKind.None ? "{x:Null}" : null),
                    ("Content", "{Binding CurrentCity}"),
                    ("IsTransitionReversed", "{Binding IsTransitionReversed}")
                ],
                Transition.WritePropertyElement("TransitioningContentControl"),
                CityCardTemplate);

            var buttons = XamlSnippet.WriteElement("StackPanel",
                [
                    ("HorizontalAlignment", "Center"),
                    ("Orientation", "Horizontal"),
                    ("Spacing", "8")
                ],
                XamlSnippet.WriteElement("Button", [("Content", "Previous"), ("Command", "{Binding PreviousCommand}")]),
                XamlSnippet.WriteElement("Button", [("Content", "Next"), ("Command", "{Binding NextCommand}")]));

            return XamlSnippet.WriteElement("StackPanel", [("Spacing", "12")], $"{control}\n{buttons}");
        }
    }

    [RelayCommand(CanExecute = nameof(CanGoToPrevious))]
    private void Previous()
    {
        IsTransitionReversed = true;
        CityIndex--;
    }

    private bool CanGoToPrevious()
    {
        return CityIndex > 0;
    }

    [RelayCommand(CanExecute = nameof(CanGoToNext))]
    private void Next()
    {
        IsTransitionReversed = false;
        CityIndex++;
    }

    private bool CanGoToNext()
    {
        return CityIndex < CityNames.Count - 1;
    }
}
