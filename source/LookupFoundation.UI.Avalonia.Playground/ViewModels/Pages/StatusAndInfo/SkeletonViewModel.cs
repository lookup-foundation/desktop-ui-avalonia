using Bogus;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.StatusAndInfo;

/// <summary>
///     Represents the view model of the skeleton page: the options of the first example, the comment that loads, and the XAML that the examples produce.
/// </summary>
[UsedImplicitly]
public sealed partial class SkeletonViewModel : ObservableObject
{
    /// <summary>
    ///     The default height of a skeleton.
    /// </summary>
    /// <remarks>
    ///     The example starts with this height.
    ///     The XAML omits it.
    /// </remarks>
    private const int DefaultHeight = 12;

    /// <summary>
    ///     The time of a load that shows the bars.
    /// </summary>
    private static readonly TimeSpan SlowLoadDuration = TimeSpan.FromSeconds(2);

    /// <summary>
    ///     The time of a load that ends before the bars appear.
    /// </summary>
    private static readonly TimeSpan FastLoadDuration = TimeSpan.FromMilliseconds(200);

    private readonly Faker _faker = SampleFaker.Create();

    /// <summary>
    ///     The clock that dates the comments and measures the time of a load.
    /// </summary>
    private readonly TimeProvider _timeProvider;

    /// <summary>
    ///     Initializes a new instance of the <see cref="SkeletonViewModel" /> class.
    /// </summary>
    /// <param name="timeProvider">The clock that dates the comments and measures the time of a load.</param>
    public SkeletonViewModel(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
        Comment = CreateComment();
    }

    /// <summary>
    ///     Gets the widths that the first example offers.
    /// </summary>
    public IReadOnlyList<int> Widths { get; } = [80, 160, 240];

    /// <summary>
    ///     Gets the heights that the first example offers.
    /// </summary>
    public IReadOnlyList<int> Heights { get; } = [DefaultHeight, 16, 20];

    /// <summary>
    ///     Gets or sets the width of the skeleton.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial int Width { get; set; } = 160;

    /// <summary>
    ///     Gets or sets the height of the skeleton.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial int Height { get; set; } = DefaultHeight;

    /// <summary>
    ///     Gets the comment of the loading example.
    /// </summary>
    [ObservableProperty]
    public partial Comment Comment { get; private set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the comment loads before the skeletons appear.
    /// </summary>
    [ObservableProperty]
    public partial bool IsFastLoad { get; set; }

    /// <summary>
    ///     Gets the XAML of the skeleton with the current options.
    /// </summary>
    public string Xaml => XamlSnippet.WriteElement("ui:Skeleton",
    [
        ("Width", $"{Width}"),
        XamlSnippet.Attribute("Height", Height, DefaultHeight)
    ]);

    /// <summary>
    ///     Gets the XAML of the round skeleton.
    /// </summary>
    public string RoundXaml { get; } = XamlSnippet.WriteElement("ui:Skeleton",
    [
        ("Width", "32"),
        ("Height", "32"),
        ("CornerRadius", "16")
    ]);

    /// <summary>
    ///     Gets the XAML of the comment that loads.
    /// </summary>
    public string LoadingXaml { get; } = XamlSnippet.WriteElement("Panel", [],
        XamlSnippet.WriteElement("StackPanel", [("Spacing", "4"), ("IsVisible", "{Binding LoadCommand.IsRunning}")],
            XamlSnippet.WriteElement("ui:Skeleton", [("Width", "120"), ("Margin", "0,4")]),
            XamlSnippet.WriteElement("ui:Skeleton", [("Margin", "0,4")])),
        XamlSnippet.WriteElement("StackPanel", [("Spacing", "4"), ("IsVisible", "{Binding !LoadCommand.IsRunning}")],
            XamlSnippet.WriteElement("TextBlock", [("Theme", "{StaticResource BodyStrongTextBlockStyle}"), ("Text", "{Binding Comment.Author}")]),
            XamlSnippet.WriteElement("TextBlock", [("Text", "{Binding Comment.Text}"), ("TextTrimming", "CharacterEllipsis")])));

    [RelayCommand]
    private async Task LoadAsync()
    {
        await Task.Delay(IsFastLoad ? FastLoadDuration : SlowLoadDuration, _timeProvider);
        Comment = CreateComment();
    }

    private Comment CreateComment()
    {
        return _faker.Comments(_timeProvider.GetLocalNow().DateTime, count: 1)[0];
    }
}
