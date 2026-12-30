using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Text;

/// <summary>
///     Represents the view model of the Markdown view page: the Markdown texts of the examples and the code that shows them.
/// </summary>
[UsedImplicitly]
public sealed partial class MarkdownViewViewModel : ObservableObject
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="MarkdownViewViewModel" /> class.
    /// </summary>
    public MarkdownViewViewModel()
    {
        Sample = Samples[0];
        EditedMarkdown = Samples.First(static sample => sample.Name is "Tasks").Markdown;
    }

    /// <summary>
    ///     Gets the Markdown texts of the first example.
    /// </summary>
    public IReadOnlyList<MarkdownSample> Samples { get; } = SampleFaker.Create().MarkdownSamples();

    /// <summary>
    ///     Gets or sets the Markdown text that the first example shows: one of <see cref="Samples" />.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SampleCode))]
    public partial MarkdownSample Sample { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the view of the first example is enabled.
    /// </summary>
    [ObservableProperty]
    public partial bool IsSampleEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets the Markdown text that a person edits in the second example.
    /// </summary>
    [ObservableProperty]
    public partial string? EditedMarkdown { get; set; }

    /// <summary>
    ///     Gets the XAML of the first example.
    /// </summary>
    public static string SampleXaml { get; } = XamlSnippet.WriteElement("markdown:MarkdownView", [("Markdown", "{Binding Description}")]);

    /// <summary>
    ///     Gets the C# with the Markdown text of the first example.
    /// </summary>
    public string SampleCode => $"public string Description {{ get; }} =\n{Indent($"\"\"\"\n{Sample.Markdown}\n\"\"\";")}";

    /// <summary>
    ///     Gets the XAML of the example with the editor.
    /// </summary>
    public static string EditorXaml { get; } = XamlSnippet.WriteElement("Grid", [("ColumnDefinitions", "*,*"), ("ColumnSpacing", "16")],
        XamlSnippet.WriteElement("TextBox", [("AcceptsReturn", "True"), ("TextWrapping", "Wrap"), ("Text", "{Binding Description}")]),
        XamlSnippet.WriteElement("markdown:MarkdownView", [("Grid.Column", "1"), ("Markdown", "{Binding Description}")]));

    private static string Indent(string text)
    {
        return string.Join('\n', text.ReplaceLineEndings("\n").Split('\n').Select(static line => line.Length > 0 ? $"    {line}" : line));
    }
}
