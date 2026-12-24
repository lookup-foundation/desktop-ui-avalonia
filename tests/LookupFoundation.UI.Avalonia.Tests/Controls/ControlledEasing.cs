using Avalonia;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

/// <summary>
///     Represents an easing that drives the animations and the transitions that use it to the progress the test chooses.
/// </summary>
/// <remarks>
///     The headless animation clock reads the wall time.
///     Avalonia has no way to replace the clock.
///     The easing ignores the time that the clock reports.
///     Each frame draws the progress of <see cref="RenderFrame" />, however much time passes between frames.
///     The clock still ends an animation or a transition after its duration.
///     A test gives each animation and transition of the easing <see cref="Duration" />.
/// </remarks>
internal sealed class ControlledEasing : Easing
{
    /// <summary>
    ///     The duration of an animation or a transition that the easing drives.
    /// </summary>
    /// <remarks>
    ///     The duration is longer than any run of a test.
    ///     Only the easing moves the animation or the transition.
    /// </remarks>
    public static readonly TimeSpan Duration = TimeSpan.FromHours(1);

    private int _easedFrameCount;
    private double _progress;

    /// <inheritdoc />
    public override double Ease(double progress)
    {
        _easedFrameCount++;

        return _progress;
    }

    /// <summary>
    ///     Renders one frame of the window of a visual, with every animation and transition of the easing at the specified progress.
    /// </summary>
    /// <param name="visual">A visual of the shown window.</param>
    /// <param name="progress">The progress of the frame, from 0 at the start to 1 at the end.</param>
    /// <exception cref="InvalidOperationException">The frame eases no animation or transition.</exception>
    public void RenderFrame(Visual visual, double progress)
    {
        var easedFrameCount = _easedFrameCount;
        _progress = progress;

        // The tick finishes the composition of the previous frame: an unfinished composition stops the animation clock.
        // The frame request schedules the render pass that advances the clock without waiting for a dispatcher timer.
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        TopLevel.GetTopLevel(visual)!.RequestAnimationFrame(static _ => { });
        Dispatcher.UIThread.RunJobs();

        if (_easedFrameCount == easedFrameCount)
        {
            throw new InvalidOperationException("The render pass eased no animation or transition.");
        }
    }
}
