using System.Globalization;
using Avalonia.Media.Imaging;
using ProMarkdown.Services;

namespace LookupFoundation.UI.Avalonia.Markdown.Rendering;

/// <summary>
///     Loads the pictures of a text and describes a failure for a person.
/// </summary>
/// <remarks>The view shows the message of the exception if the picture fails to load.</remarks>
internal sealed class PictureLoader : IMarkdownImageLoader
{
    private PictureLoader()
    {
    }

    /// <summary>
    ///     Gets the loader of every view.
    /// </summary>
    public static PictureLoader Instance { get; } = new();

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">The picture isn't available.</exception>
    public async Task<Bitmap> LoadAsync(MarkdownImageLoadRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return await DefaultMarkdownImageLoader.Instance.LoadAsync(request, cancellationToken).ConfigureAwait(false);
        }
        catch (HttpRequestException exception) when (exception.StatusCode is { } statusCode)
        {
            throw new InvalidOperationException(string.Create(CultureInfo.InvariantCulture, $"the server returned error {(int)statusCode}"), exception);
        }
        catch (Exception exception) when (exception is HttpRequestException or IOException or TimeoutException || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
        {
            throw new InvalidOperationException("the connection failed", exception);
        }
    }
}
