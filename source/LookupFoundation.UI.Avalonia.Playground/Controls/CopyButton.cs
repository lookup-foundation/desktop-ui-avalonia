using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Logging;
using Avalonia.Styling;
using LookupFoundation.UI.Avalonia.Icons;

namespace LookupFoundation.UI.Avalonia.Playground.Controls;

/// <summary>
///     Represents a button that copies its <see cref="Text" /> to the clipboard of its window and animates the result.
/// </summary>
public sealed partial class CopyButton : Button
{
    /// <summary>
    ///     The animation that hides the copy glyph when the button is clicked.
    /// </summary>
    private static readonly Animation FadeOutAnimation = new()
    {
        Duration = TimeSpan.FromSeconds(0.333),
        FillMode = FillMode.Forward,
        Children =
        {
            new KeyFrame { Cue = new Cue(0.0), Setters = { new Setter(OpacityProperty, value: 1.0) } },
            new KeyFrame { Cue = new Cue(1.0), Setters = { new Setter(OpacityProperty, value: 0.0) } }
        }
    };

    /// <summary>
    ///     The animation that shows the checkmark after the copy glyph fades out.
    /// </summary>
    private static readonly Animation FadeInAnimation = new()
    {
        Duration = TimeSpan.FromSeconds(0.666),
        FillMode = FillMode.Forward,
        Children =
        {
            new KeyFrame { Cue = new Cue(0.0), Setters = { new Setter(OpacityProperty, value: 0.0) } },
            new KeyFrame { Cue = new Cue(1.0), Setters = { new Setter(OpacityProperty, value: 1.0) } }
        }
    };

    /// <summary>
    ///     The glyph that the button shows at rest.
    /// </summary>
    private readonly SymbolIcon _copyGlyph;

    /// <summary>
    ///     The checkmark that the button shows for a moment after a click.
    /// </summary>
    private readonly SymbolIcon _successGlyph;

    /// <summary>
    ///     The source that cancels the running animation when the button is clicked again.
    /// </summary>
    private CancellationTokenSource? _animationCancellation;

    /// <summary>
    ///     Initializes a new instance of the <see cref="CopyButton" /> class.
    /// </summary>
    public CopyButton()
    {
        _copyGlyph = new SymbolIcon { Symbol = Symbol.Copy, FontSize = 16 };
        _successGlyph = new SymbolIcon { Symbol = Symbol.Checkmark, FontSize = 16, Opacity = 0 };

        Content = new Grid
        {
            Children = { _copyGlyph, _successGlyph }
        };

        Click += OnCopyButtonClick;
    }

    /// <summary>
    ///     Gets or sets the text the button copies.
    /// </summary>
    /// <value><see langword="null" /> or an empty string copies nothing.</value>
    [GeneratedStyledProperty]
    public partial string? Text { get; set; }

    private async void OnCopyButtonClick(object? sender, RoutedEventArgs eventArgs)
    {
        try
        {
            _animationCancellation?.Cancel();
            _animationCancellation?.Dispose();
            _animationCancellation = new CancellationTokenSource();
            _ = RunCopyAnimationAsync(_copyGlyph, _successGlyph, _animationCancellation.Token);

            if (string.IsNullOrEmpty(Text) || TopLevel.GetTopLevel(this)?.Clipboard is not { } clipboard)
            {
                return;
            }

            await clipboard.SetTextAsync(Text);
        }
        catch (Exception exception)
        {
            Logger.TryGet(LogEventLevel.Error, LogArea.Control)?.Log(this, "Text could not be copied to the clipboard", exception);
        }
    }

    private static async Task RunCopyAnimationAsync(Control copyGlyph, Control successGlyph, CancellationToken cancellationToken)
    {
        try
        {
            await FadeOutAnimation.RunAsync(copyGlyph, cancellationToken);
            await FadeInAnimation.RunAsync(successGlyph, cancellationToken);
            await Task.Delay(TimeSpan.FromSeconds(1), cancellationToken);

            successGlyph.Opacity = 0;

            await Task.Delay(TimeSpan.FromMilliseconds(100), cancellationToken);

            copyGlyph.Opacity = 1;
        }
        catch (OperationCanceledException)
        {
            successGlyph.Opacity = 0;
            copyGlyph.Opacity = 1;
        }
    }
}
