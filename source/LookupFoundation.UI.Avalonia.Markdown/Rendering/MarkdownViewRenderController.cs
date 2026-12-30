using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using ProMarkdown.Services;

namespace LookupFoundation.UI.Avalonia.Markdown.Rendering;

/// <summary>
///     Draws a text with the plugins of this package, with the fonts of the view, and with the distances of GitHub.
/// </summary>
/// <param name="view">The view that shows the text.</param>
internal sealed class MarkdownViewRenderController(StyledElement view) : IMarkdownRenderController
{
    /// <summary>
    ///     The key of the font of the code in the resources of the theme.
    /// </summary>
    private const string CodeFontKey = "ContentControlMonoThemeFontFamily";

    /// <summary>
    ///     The size of the code in the size of the text around it.
    /// </summary>
    /// <remarks>
    ///     The small letters of both fonts have the same height.
    ///     The <c>sxHeight</c> of the font is 0.5 in Segoe UI and 0.54 in Commit Mono.
    /// </remarks>
    private const double CodeScale = 0.5 / 0.54;

    /// <summary>
    ///     The difference between the size of a heading in the package and in the view.
    /// </summary>
    /// <remarks>In a text of the size 13, the first level has the size of <c>SubtitleTextBlockStyle</c>, and the third level has the size of <c>BodyLargeTextBlockStyle</c>.</remarks>
    private const double HeadingReduction = 2;

    /// <summary>
    ///     The distance between a list and its text in font sizes.
    /// </summary>
    /// <remarks>GitHub has the same distance: <c>padding-left: 2em</c>.</remarks>
    private const double ListIndent = 2;

    /// <summary>
    ///     The space between two items of a list in font sizes.
    /// </summary>
    /// <remarks>GitHub has the same space: <c>margin-top: .25em</c>.</remarks>
    private const double ItemSpacing = 0.25;

    /// <summary>
    ///     The width of the check box of a task with the space on both sides.
    /// </summary>
    /// <remarks>The box has the width 16 inside a column of 20. The remaining space between the box and the text is 6, as on GitHub.</remarks>
    private const double CheckBoxWidth = 24;

    /// <summary>
    ///     The font that the package gives to the code.
    /// </summary>
    private static readonly FontFamily PackageCodeFont = new("Cascadia Mono, Consolas, Courier New");

    /// <summary>
    ///     The controller of the light theme.
    /// </summary>
    private static readonly IMarkdownRenderController LightController = MarkdownRenderingServices.CreateController(new GitHubMarkdownPlugin(isDark: false), new ListLinePlugin());

    /// <summary>
    ///     The controller of the dark theme.
    /// </summary>
    private static readonly IMarkdownRenderController DarkController = MarkdownRenderingServices.CreateController(new GitHubMarkdownPlugin(isDark: true), new ListLinePlugin());

    /// <inheritdoc />
    public MarkdownRenderResult Render(MarkdownRenderRequest request)
    {
        var controller = request.Context.ThemePalette is { IsDark: true } ? DarkController : LightController;
        var result = controller.Render(request);

        // Only a heading has the font of the system
        foreach (var heading in result.Inlines.OfType<InlineUIContainer>().Select(static container => container.Child).OfType<TextBlock>().Where(static text => text.FontFamily == FontFamily.Default))
        {
            // TODO: Find the headings in another way when ProMarkdown draws them with the font of the control. Version 0.3.3 uses the font of the system.
            heading.FontFamily = request.Context.FontFamily;
            heading.FontSize -= HeadingReduction;
        }

        var metrics = new Typeface(request.Context.FontFamily).GlyphTypeface.Metrics;
        AlignListLines(result.Inlines, request.Context.FontSize, lineHeight: (double)metrics.LineSpacing / metrics.DesignEmHeight * request.Context.FontSize);
        AlignBaselines(result.Inlines, request.Context, metrics);
        ScrollTables(result.Inlines, request.Context.FontFamily);

        if (view.TryFindResource(CodeFontKey, view.ActualThemeVariant, out var resource) && resource is FontFamily codeFont)
        {
            foreach (var child in result.Inlines.OfType<InlineUIContainer>().Select(static container => container.Child!))
            {
                ReplaceCodeFont(child, codeFont, request.Context.FontSize);
            }
        }

        return result;
    }

    // TODO: Remove the replacement when ProMarkdown has a property for the font of the code. Version 0.3.3 uses the first installed font of its list, for example Courier New.
    private static void ReplaceCodeFont(Control root, FontFamily codeFont, double fontSize)
    {
        foreach (var element in root.GetSelfAndLogicalDescendants().OfType<StyledElement>())
        {
            if (element is Border border)
            {
                // The border of a picture receives another content when the picture isn't available
                border.PropertyChanged += (_, eventArgs) =>
                {
                    if (eventArgs.Property == Decorator.ChildProperty && border.Child is { } content)
                    {
                        ReplaceCodeFont(content, codeFont, fontSize);
                    }
                };
            }
            else if (element is TextElement or TextBlock && element.GetValue(TextElement.FontFamilyProperty).Equals(PackageCodeFont))
            {
                var text = element as TextBlock ?? element.FindLogicalAncestorOfType<TextBlock>()!;
                element.SetValue(TextElement.FontFamilyProperty, codeFont);
                element.SetValue(TextElement.FontSizeProperty, CodeScale * (text.IsSet(TextElement.FontSizeProperty) && text != element ? text.FontSize : fontSize));
            }
        }
    }

    // The text has the marker in its padding, therefore each of its lines starts after the marker
    private static void AlignListLines(InlineCollection inlines, double fontSize, double lineHeight)
    {
        for (var index = 1; index < inlines.Count - 1; index++)
        {
            if (inlines[index] is not InlineUIContainer { Child: ListLineStart start }
                || inlines[index - 1] is not InlineUIContainer { Child: { } marker } markerContainer
                || inlines[index + 1] is not InlineUIContainer { Child: { } content } contentContainer)
            {
                continue;
            }

            markerContainer.Child = null!;
            contentContainer.Child = null!;
            inlines.RemoveRange(index, 2);

            var indent = start.Depth * ListIndent * fontSize;
            AlignMarker(marker, indent, lineHeight);
            if (content is SelectableTextBlock text)
            {
                text.Padding = new Thickness(indent, 0, 0, 0);
            }
            else
            {
                // A picture has the place of the text
                content.Margin = new Thickness(indent, content.Margin.Top, content.Margin.Right, content.Margin.Bottom);
            }

            // A second line of an item has only spaces in the place of the marker
            var isNextItem = index > 2 && inlines[index - 3] is InlineUIContainer { Child: Panel } && !(marker is SelectableTextBlock markerText && string.IsNullOrWhiteSpace(markerText.Inlines?.Text));
            inlines[index - 1] = new InlineUIContainer(new Panel { Margin = new Thickness(0, isNextItem ? ItemSpacing * fontSize : 0, 0, 0), Children = { marker, content } });
        }
    }

    // The marker and the text start at the same place, therefore the clipboard receives them as one line
    private static void AlignMarker(Control marker, double indent, double lineHeight)
    {
        marker.HorizontalAlignment = HorizontalAlignment.Left;
        marker.VerticalAlignment = VerticalAlignment.Top;

        switch (marker)
        {
            case SelectableTextBlock text:
                text.Width = indent;
                text.TextAlignment = TextAlignment.Right;
                break;
            case Panel { Children: [SelectableTextBlock hiddenText, CheckBox checkBox] }:
                // The hidden symbol can have a higher font than the text
                marker.Height = lineHeight;
                hiddenText.Width = indent;
                hiddenText.HorizontalAlignment = HorizontalAlignment.Left;
                hiddenText.Padding = new Thickness(indent - CheckBoxWidth, 0, 0, 0);
                checkBox.Margin = hiddenText.Padding;
                checkBox.MinHeight = 0;
                break;
        }
    }

    // TODO: Remove the baselines when ProMarkdown sets them. Version 0.3.3 places the lower edge of each text on the baseline, and the line is higher than its text.
    private static void AlignBaselines(InlineCollection inlines, MarkdownRenderContext context, FontMetrics metrics)
    {
        foreach (var line in inlines.OfType<InlineUIContainer>().Select(static container => container.Child!).Where(static child => child is SelectableTextBlock or Panel { Children: [_, SelectableTextBlock] }))
        {
            var fontSize = line is SelectableTextBlock text ? text.FontSize : context.FontSize;
            TextBlock.SetBaselineOffset(line, line.Margin.Top + (-(double)metrics.Ascent / metrics.DesignEmHeight * fontSize));
        }
    }

    // TODO: Remove the scrolling when ProMarkdown limits the width of a column. Version 0.3.3 divides the words of a narrow column into letters.
    private static void ScrollTables(InlineCollection inlines, FontFamily fontFamily)
    {
        var tables = inlines.OfType<InlineUIContainer>().SelectMany(static container => container.Child!.GetLogicalDescendants()).OfType<Grid>().Where(static grid => grid.ColumnDefinitions is { Count: > 0 } columns && columns.All(static column => column.Width.IsStar));
        foreach (var table in tables.ToArray())
        {
            if (table.Parent is not Decorator decorator)
            {
                continue;
            }

            foreach (var cell in table.Children.OfType<Border>())
            {
                var column = table.ColumnDefinitions[Grid.GetColumn(cell)];
                column.MinWidth = Math.Max(column.MinWidth, MeasureLongestWord(cell, fontFamily) + cell.Padding.Left + cell.Padding.Right + cell.BorderThickness.Right);
            }

            var minimumWidth = table.ColumnDefinitions.Sum(static column => column.MinWidth);
            table.Width = minimumWidth;
            var view = new ScrollViewer { HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Disabled };
            view.SizeChanged += (_, eventArgs) => table.Width = Math.Max(eventArgs.NewSize.Width, minimumWidth);
            decorator.Child = view;
            view.Content = table;
        }
    }

    // Code continues on the next line at each character, as in a block of code
    private static double MeasureLongestWord(Border cell, FontFamily fontFamily)
    {
        var width = 0.0;
        foreach (var run in cell.GetLogicalDescendants().OfType<Run>().Where(run => run.FontFamily.Equals(fontFamily)))
        {
            using var layout = new TextLayout(run.Text, new Typeface(run.FontFamily, run.FontStyle, run.FontWeight), run.FontSize, foreground: null, textWrapping: TextWrapping.WrapWithOverflow, maxWidth: 1);
            width = Math.Max(width, Math.Ceiling(layout.WidthIncludingTrailingWhitespace));
        }

        return width;
    }
}
