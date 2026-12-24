using System.Collections.ObjectModel;
using Avalonia.Input;
using Bogus;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Scrolling;

/// <summary>
///     Represents the view model of the refresh container page: the options of the example, the XAML they produce, and the files each refresh adds.
/// </summary>
[UsedImplicitly]
public sealed partial class RefreshContainerViewModel : ObservableObject
{
    /// <summary>
    ///     The time that a simulated request to a server takes on each refresh.
    /// </summary>
    public static readonly TimeSpan RefreshDuration = TimeSpan.FromSeconds(1);

    /// <summary>
    ///     The generator that draws the file each refresh adds and continues the sequence of the first files.
    /// </summary>
    private readonly Faker _faker = SampleFaker.Create();

    /// <summary>
    ///     The clock that measures the time a refresh takes.
    /// </summary>
    private readonly TimeProvider _timeProvider;

    /// <summary>
    ///     Initializes a new instance of the <see cref="RefreshContainerViewModel" /> class.
    /// </summary>
    /// <param name="timeProvider">The clock that measures the time a refresh takes.</param>
    public RefreshContainerViewModel(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
        Files = [.. _faker.Files()];
    }

    /// <summary>
    ///     Gets the directions in which a person can pull the list to refresh it.
    /// </summary>
    public IReadOnlyList<PullDirection> PullDirections { get; } = [PullDirection.TopToBottom, PullDirection.BottomToTop, PullDirection.LeftToRight, PullDirection.RightToLeft];

    /// <summary>
    ///     Gets the files the list shows, the newest first.
    /// </summary>
    public ObservableCollection<FileEntry> Files { get; }

    /// <summary>
    ///     Gets or sets the direction in which a person pulls the list to refresh it.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RefreshXaml))]
    public partial PullDirection PullDirection { get; set; } = PullDirection.TopToBottom;

    /// <summary>
    ///     Gets or sets a value indicating whether a person can pull the list with a mouse as well as with touch.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RefreshXaml))]
    public partial bool IsMouseEnabled { get; set; } = true;

    /// <summary>
    ///     Gets the line under the example that names the file of the last refresh.
    /// </summary>
    /// <value>An empty string until the first refresh.</value>
    [ObservableProperty]
    public partial string RefreshOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the XAML of the refresh container with the current options.
    /// </summary>
    public string RefreshXaml => XamlSnippet.WriteElement("RefreshContainer",
        [
            XamlSnippet.Attribute("PullDirection", PullDirection, PullDirection.TopToBottom),
            XamlSnippet.Attribute("IsMouseEnabled", IsMouseEnabled, defaultValue: false),
            ("RefreshRequested", "OnRefreshRequested")
        ],
        XamlSnippet.WriteElement("ListBox", [("ItemsSource", "{Binding Files}")],
            XamlSnippet.WriteElement("ListBox.ItemTemplate", [],
                XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "models:FileEntry")],
                    XamlSnippet.WriteElement("TextBlock", [("Text", "{Binding Name}")])))));

    /// <summary>
    ///     Draws a new file after the time of a refresh and adds it at the top of the list.
    /// </summary>
    /// <param name="cancellationToken">The token that stops the refresh.</param>
    /// <returns>A task that completes when the new file is in the list.</returns>
    public async Task RefreshAsync(CancellationToken cancellationToken)
    {
        await Task.Delay(RefreshDuration, _timeProvider, cancellationToken);

        var file = _faker.File("docx");
        Files.Insert(index: 0, file);
        RefreshOutput = $"Added {file.Name}";
    }
}
