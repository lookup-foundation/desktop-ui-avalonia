using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Media;
using Avalonia.Styling;

namespace LookupFoundation.UI.Avalonia.Navigation;

/// <summary>
///     Represents a page transition that drills into a page and out of it, as the drill-in of WinUI does.
/// </summary>
/// <remarks>
///     <para>
///         In a forward transition, the page that appears grows from 94% of its size and fades in over 250 ms.
///         The page that disappears grows to 104% and fades out over the first 100 ms.
///     </para>
///     <para>
///         In a backward transition, the page that disappears shrinks to 96% and fades out over the first 100 ms.
///         The page that appears shrinks from 106% to its size and fades in over 250 ms.
///     </para>
///     <para>
///         Both pages decelerate with the cubic Bézier curve (0, 0, 0, 1).
///         When the transition completes, it hides the page that disappears.
///         When the transition completes or is canceled, both pages are at their size and full opacity.
///     </para>
/// </remarks>
[PublicAPI]
public sealed class DrillInTransition : IPageTransition
{
    /// <summary>
    ///     The duration of the entrance of a page.
    /// </summary>
    private static readonly TimeSpan EntranceDuration = TimeSpan.FromMilliseconds(250);

    /// <summary>
    ///     The duration of the exit of a page.
    /// </summary>
    private static readonly TimeSpan ExitDuration = TimeSpan.FromMilliseconds(100);

    /// <summary>
    ///     The decelerate easing of the motion of the design.
    /// </summary>
    private static readonly SplineEasing DecelerateEasing = new(x1: 0, y1: 0, x2: 0, y2: 1);

    /// <inheritdoc />
    public async Task Start(Visual? from, Visual? to, bool forward, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        var animations = new List<Task>(capacity: 2);
        if (from is not null)
        {
            var exitScale = forward ? 1.04 : 0.96;
            animations.Add(RunAnimation(from, ExitDuration, startScale: 1, exitScale, startOpacity: 1, endOpacity: 0, cancellationToken));
        }

        if (to is not null)
        {
            var entranceScale = forward ? 0.94 : 1.06;
            to.IsVisible = true;
            animations.Add(RunAnimation(to, EntranceDuration, entranceScale, endScale: 1, startOpacity: 0, endOpacity: 1, cancellationToken));
        }

        // The host starts its next transition on the same pages right after it cancels this one.
        var cancellationRegistration = cancellationToken.Register(() =>
        {
            ResetPage(from);
            ResetPage(to);
        });

        await Task.WhenAll(animations);

        // The continuation can run inside the cancellation, before the registration resets the pages.
        // The registration isn't removed after a cancellation.
        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        await cancellationRegistration.DisposeAsync();

        if (from is not null)
        {
            from.IsVisible = false;
            ResetPage(from);
        }

        ResetPage(to);
    }

    /// <summary>
    ///     Scales and fades a page from the start values to the end values.
    /// </summary>
    /// <returns>A task that represents the asynchronous animation operation.</returns>
    /// <remarks>
    ///     The page takes the end values before the animation starts and shows them after it.
    ///     A canceled animation returns the page to the end values.
    /// </remarks>
    private static Task RunAnimation(Visual page, TimeSpan duration, double startScale, double endScale, double startOpacity, double endOpacity, CancellationToken cancellationToken)
    {
        // The scale animation runs only on a scale transform.
        // A canceled slide, for example, ends with a translation on the page.
        page.RenderTransform = new ScaleTransform(endScale, endScale);
        page.Opacity = endOpacity;

        var animation = new Animation
        {
            Duration = duration,
            Easing = DecelerateEasing,
            Children =
            {
                CreateKeyFrame(cue: 0, startScale, startOpacity),
                CreateKeyFrame(cue: 1, endScale, endOpacity)
            }
        };

        return animation.RunAsync(page, cancellationToken);
    }

    private static KeyFrame CreateKeyFrame(double cue, double scale, double opacity)
    {
        return new KeyFrame
        {
            Cue = new Cue(cue),
            Setters =
            {
                new Setter(ScaleTransform.ScaleXProperty, scale),
                new Setter(ScaleTransform.ScaleYProperty, scale),
                new Setter(Visual.OpacityProperty, opacity)
            }
        };
    }

    /// <summary>
    ///     Returns a page to its size and full opacity.
    /// </summary>
    private static void ResetPage(Visual? page)
    {
        if (page is null)
        {
            return;
        }

        page.Opacity = 1;
        page.RenderTransform = null;
    }
}
