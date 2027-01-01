using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using LookupFoundation.UI.Avalonia.Markdown.Rendering;
using ProMarkdown.Controls;

namespace LookupFoundation.UI.Avalonia.Markdown;

/// <summary>
///     Represents a view that renders a Markdown text in the style of GitHub, with the colors and the fonts of the theme.
/// </summary>
/// <remarks>
///     <para>
///         The view renders headings, lists, tasks, quotes, alerts, code, tables, links, and pictures.
///         It parses the HTML tags <c>br</c>, <c>img</c>, <c>picture</c>, and <c>kbd</c>, hides an HTML comment, and shows each other tag as text.
///     </para>
///     <para>
///         The view loads the pictures of the text from the network.
///         If a picture fails to load, the view shows its description, its address, and the error.
///     </para>
///     <para>
///         The height of the view is the height of its text.
///         Put the view into a scroll viewer to scroll a long text.
///     </para>
///     <para>
///         The view renders the complete text on the UI thread.
///         A text of 1 KB takes 10 milliseconds.
///         A text of 100 KB takes 1.1 seconds and allocates 320 MB.
///     </para>
/// </remarks>
[TemplatePart(TextPartName, typeof(MarkdownTextBlock))]
[PublicAPI]
public partial class MarkdownView : TemplatedControl
{
    /// <summary>
    ///     The name of the template part that renders the text.
    /// </summary>
    private const string TextPartName = "PART_Text";

    /// <summary>
    ///     The text of the template.
    /// </summary>
    private MarkdownTextBlock? _text;

    /// <summary>
    ///     Gets or sets the Markdown text that the view shows.
    /// </summary>
    /// <value><see langword="null" /> or an empty string shows an empty view.</value>
    [GeneratedStyledProperty]
    public partial string? Markdown { get; set; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(MarkdownView);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs eventArgs)
    {
        base.OnApplyTemplate(eventArgs);

        _text = eventArgs.NameScope.Find<MarkdownTextBlock>(TextPartName);
        if (_text is null)
        {
            return;
        }

        _text.RenderController = new MarkdownViewRenderController(this);
        _text.ImageLoader = PictureLoader.Instance;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == MarkdownProperty)
        {
            InvalidateMeasure();
        }
        else if (change.Property == FontFamilyProperty || change.Property == FontSizeProperty || change.Property == ForegroundProperty || change.Property == ThemeVariantScope.ActualThemeVariantProperty)
        {
            // TODO: Remove this branch when ProMarkdown renders the text once after several changes. Version 0.3.3 renders the complete text after each change, and all of these properties change when a control is removed from its window.
            _text?.Markdown = null;
            InvalidateMeasure();
        }
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        _text?.Markdown = Markdown;

        return base.MeasureOverride(availableSize);
    }
}
