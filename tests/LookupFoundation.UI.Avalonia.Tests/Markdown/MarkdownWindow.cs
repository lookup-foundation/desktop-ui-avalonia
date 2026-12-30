using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Input.Platform;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Markdown;
using ProMarkdown.Controls;
using ProMarkdown.Services;

namespace LookupFoundation.UI.Avalonia.Tests.Markdown;

/// <summary>
///     Represents a window that includes the styles of the package and shows a Markdown text.
/// </summary>
/// <remarks>The window loads no picture from the network without <c>loadsPictures</c>.</remarks>
internal sealed class MarkdownWindow : IDisposable
{
    /// <summary>
    ///     The styles entry point of the package.
    /// </summary>
    public static readonly Uri StylesSource = new("avares://LookupFoundation.UI.Avalonia.Markdown/Styles/Styles.axaml");

    /// <summary>
    ///     Shows a text in a new window.
    /// </summary>
    /// <param name="markdown">The Markdown text.</param>
    /// <param name="loadsPictures">A value indicating whether the text loads the pictures from the network.</param>
    /// <param name="theme">The theme variant of the window, or <see langword="null" /> for the light theme.</param>
    public MarkdownWindow(string? markdown, bool loadsPictures = false, ThemeVariant? theme = null)
    {
        View = new MarkdownView { Markdown = markdown };
        Window = new Window
        {
            Width = 800,
            Height = 600,
            RequestedThemeVariant = theme ?? ThemeVariant.Light
        };
        Window.Styles.Add(new StyleInclude(StylesSource) { Source = StylesSource });
        if (!loadsPictures)
        {
            Window.Styles.Add(new Style(static selector => selector.OfType<MarkdownTextBlock>())
            {
                Setters = { new Setter(MarkdownTextBlock.ImageOptionsProperty, MarkdownImageOptions.BlockRemote) }
            });
        }

        // The view has its theme after it is attached to the window
        Window.Content = new ScrollViewer { Content = View };
        Window.Show();
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>
    ///     Gets the view of the text.
    /// </summary>
    public MarkdownView View { get; }

    /// <summary>
    ///     Gets the text block of the template.
    /// </summary>
    public MarkdownTextBlock Text => View.GetVisualDescendants().OfType<MarkdownTextBlock>().First();

    /// <summary>
    ///     Gets the window.
    /// </summary>
    public Window Window { get; }

    /// <summary>
    ///     Creates the content of an empty picture.
    /// </summary>
    /// <param name="width">The width in pixels.</param>
    /// <param name="height">The height in pixels.</param>
    /// <returns>The content of a PNG file.</returns>
    public static byte[] CreatePicture(int width, int height)
    {
        using var bitmap = new RenderTargetBitmap(new PixelSize(width, height));
        using var stream = new MemoryStream();
        bitmap.Save(stream, new PngBitmapEncoderOptions());

        return stream.ToArray();
    }

    /// <summary>
    ///     Creates an address that contains an empty picture.
    /// </summary>
    /// <param name="width">The width in pixels.</param>
    /// <param name="height">The height in pixels.</param>
    /// <returns>The address with the scheme <c>data</c>.</returns>
    public static string CreatePictureAddress(int width, int height)
    {
        return $"data:image/png;base64,{Convert.ToBase64String(CreatePicture(width, height))}";
    }

    /// <summary>
    ///     Reads the text of a text block with inlines.
    /// </summary>
    /// <param name="block">The text block.</param>
    /// <returns>The joined text of its runs.</returns>
    public static string ReadText(TextBlock block)
    {
        return block.Inlines is { Count: > 0 } inlines ? string.Concat(inlines.Select(ReadInline)) : $"{block.Text}";
    }

    /// <summary>
    ///     Finds the controls that the text contains.
    /// </summary>
    /// <typeparam name="TControl">The type of the controls.</typeparam>
    /// <returns>The controls in their order in the text.</returns>
    public IEnumerable<TControl> Find<TControl>() where TControl : Control
    {
        return Text.GetVisualDescendants().OfType<TControl>();
    }

    /// <summary>
    ///     Finds the runs with one text.
    /// </summary>
    /// <param name="text">The complete text of a run.</param>
    /// <returns>The runs.</returns>
    public IReadOnlyList<Run> FindRuns(string text)
    {
        return [.. Find<TextBlock>().SelectMany(static block => ReadRuns(block.Inlines)).Where(run => run.Text == text)];
    }

    /// <summary>
    ///     Reads the texts that the view shows.
    /// </summary>
    /// <returns>The text of each text block that isn't empty.</returns>
    public IReadOnlyList<string> ReadTexts()
    {
        return [.. Find<TextBlock>().Select(ReadText).Where(static text => text.Length > 0)];
    }

    /// <summary>
    ///     Gets the bounds of a visual in the window.
    /// </summary>
    /// <param name="visual">A visual of the window.</param>
    /// <returns>The rectangle in the coordinates of the window.</returns>
    public Rect GetBounds(Visual visual)
    {
        return new Rect(visual.Bounds.Size).TransformToAABB(visual.TransformToVisual(Window)!.Value);
    }

    /// <summary>
    ///     Selects the complete text and copies it.
    /// </summary>
    /// <returns>The text of the clipboard.</returns>
    public async Task<string?> CopyAsync()
    {
        Text.SelectAllCommand.Execute(parameter: null);
        Text.CopySelectionCommand.Execute(parameter: null);
        await Task.Yield();
        Dispatcher.UIThread.RunJobs();

        return await Window.Clipboard!.TryGetTextAsync();
    }

    /// <summary>
    ///     Starts to count the renders of the text.
    /// </summary>
    /// <returns>The counter, which starts at zero.</returns>
    public RenderCounter CountRenders()
    {
        var counter = new RenderCounter(Text.RenderController);
        Text.RenderController = counter;
        Dispatcher.UIThread.RunJobs();
        counter.Count = 0;

        return counter;
    }

    /// <summary>
    ///     Waits until a condition is true.
    /// </summary>
    /// <param name="condition">The condition.</param>
    /// <param name="cancellationToken">The token that cancels the test.</param>
    /// <returns>A task that completes when the condition is true.</returns>
    public static async Task WaitAsync(Func<bool> condition, CancellationToken cancellationToken)
    {
        while (!condition())
        {
            await Task.Delay(TimeSpan.FromMilliseconds(5), cancellationToken);
            Dispatcher.UIThread.RunJobs();
        }

        Dispatcher.UIThread.RunJobs();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Window.Close();
    }

    private static IEnumerable<Run> ReadRuns(IEnumerable<Inline>? inlines)
    {
        return inlines?.SelectMany(static inline => inline switch
        {
            Run run => [run],
            Span span => ReadRuns(span.Inlines),
            _ => []
        }) ?? [];
    }

    private static string ReadInline(Inline inline)
    {
        return inline switch
        {
            Run run => $"{run.Text}",
            Span span => string.Concat(span.Inlines.Select(ReadInline)),
            _ => string.Empty
        };
    }

    /// <summary>
    ///     Represents a controller that counts the renders of a text.
    /// </summary>
    /// <param name="controller">The controller that renders the text.</param>
    internal sealed class RenderCounter(IMarkdownRenderController controller) : IMarkdownRenderController
    {
        /// <summary>
        ///     Gets or sets the number of renders.
        /// </summary>
        public int Count { get; set; }

        /// <inheritdoc />
        public MarkdownRenderResult Render(MarkdownRenderRequest request)
        {
            Count++;

            return controller.Render(request);
        }
    }
}
