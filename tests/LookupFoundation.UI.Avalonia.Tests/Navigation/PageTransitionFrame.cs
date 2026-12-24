using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;

namespace LookupFoundation.UI.Avalonia.Tests.Navigation;

/// <summary>
///     Provides the frame of a page transition that a test renders.
/// </summary>
internal static class PageTransitionFrame
{
    /// <summary>
    ///     Renders one frame of the window of a visual.
    /// </summary>
    /// <param name="visual">A visual of the shown window.</param>
    /// <remarks>The first frame of an animation draws its start values, however much time passes before the frame.</remarks>
    public static void Render(Visual visual)
    {
        // The tick finishes the composition of the previous frame: an unfinished composition stops the animation clock.
        // The frame request schedules the render pass that advances the clock without waiting for a dispatcher timer.
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        TopLevel.GetTopLevel(visual)!.RequestAnimationFrame(static _ => { });
        Dispatcher.UIThread.RunJobs();
    }
}
