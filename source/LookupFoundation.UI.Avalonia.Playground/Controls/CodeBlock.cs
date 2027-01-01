using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.Controls;

/// <summary>
///     Represents selectable XAML or C# with syntax highlighting.
/// </summary>
/// <remarks>
///     The control theme assigns the brush of each syntax role from the resources of the active theme variant.
///     A change of a brush colors the code again.
/// </remarks>
public sealed partial class CodeBlock : SelectableTextBlock
{
    /// <summary>
    ///     Gets or sets the code the block shows.
    /// </summary>
    [GeneratedStyledProperty]
    public partial string? Code { get; set; }

    /// <summary>
    ///     Gets or sets the language that the block highlights.
    /// </summary>
    /// <value>Defaults to <see cref="CodeLanguage.Xaml" />.</value>
    [GeneratedStyledProperty]
    public partial CodeLanguage Language { get; set; }

    /// <summary>
    ///     Gets or sets the brush of the element names.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IBrush? ElementBrush { get; set; }

    /// <summary>
    ///     Gets or sets the brush of the attribute names.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IBrush? AttributeBrush { get; set; }

    /// <summary>
    ///     Gets or sets the brush of the quoted attribute values.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IBrush? ValueBrush { get; set; }

    /// <summary>
    ///     Gets or sets the brush of the tag brackets and the equals signs.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IBrush? DelimiterBrush { get; set; }

    /// <summary>
    ///     Gets or sets the brush of the comments.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IBrush? CommentBrush { get; set; }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == CodeProperty
            || change.Property == LanguageProperty
            || change.Property == ElementBrushProperty
            || change.Property == AttributeBrushProperty
            || change.Property == ValueBrushProperty
            || change.Property == DelimiterBrushProperty
            || change.Property == CommentBrushProperty)
        {
            Inlines = BuildInlines(Code ?? string.Empty);
        }
    }

    private InlineCollection BuildInlines(string code)
    {
        var inlines = new InlineCollection();

        var tokens = Language == CodeLanguage.CSharp ? CSharpHighlighter.Tokenize(code) : XamlHighlighter.Tokenize(code);
        foreach (var token in tokens)
        {
            var run = new Run(token.Text);
            var brush = GetBrush(token.Kind);
            if (brush is not null)
            {
                run.Foreground = brush;
            }

            inlines.Add(run);
        }

        return inlines;
    }

    private IBrush? GetBrush(CodeTokenKind kind)
    {
        return kind switch
        {
            CodeTokenKind.Element => ElementBrush,
            CodeTokenKind.Attribute => AttributeBrush,
            CodeTokenKind.Value => ValueBrush,
            CodeTokenKind.Delimiter => DelimiterBrush,
            CodeTokenKind.Comment => CommentBrush,
            _ => null
        };
    }
}
