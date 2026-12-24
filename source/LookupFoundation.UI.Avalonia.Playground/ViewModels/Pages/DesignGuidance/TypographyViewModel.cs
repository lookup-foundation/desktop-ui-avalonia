using CommunityToolkit.Mvvm.ComponentModel;
using Humanizer;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.DesignGuidance;

/// <summary>
///     Represents the view model of the typography page: the text of the hierarchy example and the XAML of the examples.
/// </summary>
[UsedImplicitly]
public sealed class TypographyViewModel : ObservableObject
{
    /// <summary>
    ///     The text of a code line that demonstrates the monospace class.
    /// </summary>
    private const string CodeText = "var total = items.Sum(item => item.Price);";

    /// <summary>
    ///     The steps of the type ramp from the smallest to the largest: the theme of each step and the name a text block of the step shows.
    /// </summary>
    private static readonly (string Theme, string Name)[] RampSteps =
    [
        ("CaptionTextBlockStyle", "Caption"),
        ("BodyTextBlockStyle", "Body"),
        ("BodyStrongTextBlockStyle", "Body Strong"),
        ("BodyLargeTextBlockStyle", "Body Large"),
        ("BodyLargeStrongTextBlockStyle", "Body Large Strong"),
        ("SubtitleTextBlockStyle", "Subtitle"),
        ("TitleTextBlockStyle", "Title"),
        ("TitleLargeTextBlockStyle", "Title Large"),
        ("DisplayTextBlockStyle", "Display")
    ];

    /// <summary>
    ///     Initializes a new instance of the <see cref="TypographyViewModel" /> class with the text of the hierarchy example drawn from the sample data.
    /// </summary>
    /// <param name="timeProvider">The clock that dates the comment of the hierarchy example.</param>
    public TypographyViewModel(TimeProvider timeProvider)
    {
        var now = timeProvider.GetLocalNow().DateTime;
        var comment = SampleFaker.Create().Comments(now, count: 1)[0];

        HeadingText = comment.Author;
        ContentText = comment.Text;
        DetailText = comment.CreatedTime.Humanize(utcDate: false, dateToCompareAgainst: now);
        HierarchyXaml = string.Join(separator: '\n',
            XamlSnippet.WriteElement("TextBlock", [("Theme", "{StaticResource SubtitleTextBlockStyle}"), ("Text", HeadingText)]),
            XamlSnippet.WriteElement("TextBlock", [("Theme", "{StaticResource BodyTextBlockStyle}"), ("Text", ContentText)]),
            XamlSnippet.WriteElement("TextBlock",
            [
                ("Theme", "{StaticResource CaptionTextBlockStyle}"),
                ("Foreground", "{DynamicResource TextFillColorSecondaryBrush}"),
                ("Text", DetailText)
            ]));
    }

    /// <summary>
    ///     Gets the subtitle of the hierarchy example: the name of a person who wrote a comment.
    /// </summary>
    public string HeadingText { get; }

    /// <summary>
    ///     Gets the body text of the hierarchy example: the text of the comment.
    /// </summary>
    public string ContentText { get; }

    /// <summary>
    ///     Gets the caption of the hierarchy example: the time since the comment, such as <c>2 hours ago</c>.
    /// </summary>
    public string DetailText { get; }

    /// <summary>
    ///     Gets the code line of the code example.
    /// </summary>
    public string Code => CodeText;

    /// <summary>
    ///     Gets the XAML of the type ramp example: a text block for each step.
    /// </summary>
    public string RampXaml { get; } = string.Join(separator: '\n',
        RampSteps.Select(step => XamlSnippet.WriteElement("TextBlock", [("Theme", $"{{StaticResource {step.Theme}}}"), ("Text", step.Name)])));

    /// <summary>
    ///     Gets the XAML of the hierarchy example.
    /// </summary>
    public string HierarchyXaml { get; }

    /// <summary>
    ///     Gets the XAML of the code example.
    /// </summary>
    public string CodeXaml { get; } = XamlSnippet.WriteElement("TextBlock", [("Classes", "monospace"), ("Text", CodeText)]);
}
