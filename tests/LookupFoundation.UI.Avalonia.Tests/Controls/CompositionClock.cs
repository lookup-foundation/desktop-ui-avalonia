using System.Diagnostics;
using System.Reflection;
using Avalonia.Headless;
using Avalonia.Rendering.Composition;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

/// <summary>
///     Represents the clock of the composition animations, stopped at the time that the test chooses.
/// </summary>
/// <remarks>
///     The render thread reads the wall time for an animation of a <see cref="CompositionVisual" />.
///     Avalonia has no public way to replace the clock.
/// </remarks>
internal sealed class CompositionClock
{
    private const BindingFlags InstanceMember = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    private const BindingFlags StaticMember = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    private readonly object _server;
    private readonly Stopwatch _stopwatch;
    private readonly TimeSpan _start;

    private CompositionClock(object server)
    {
        _server = server;
        _stopwatch = (Stopwatch)GetProperty(server, "Clock");
        _stopwatch.Stop();
        _start = _stopwatch.Elapsed;
    }

    /// <summary>
    ///     Gets a value indicating whether the render thread advances an animation in each frame.
    /// </summary>
    public bool HasRunningAnimation => (bool)GetProperty(GetProperty(_server, "Animations"), "NeedNextTick");

    /// <summary>
    ///     Stops the clock of the application under test.
    /// </summary>
    /// <returns>The stopped clock at the time zero.</returns>
    public static CompositionClock Stop()
    {
        var compositor = typeof(AvaloniaHeadlessPlatform).GetProperty("Compositor", StaticMember)!.GetValue(obj: null)!;

        return new CompositionClock(GetProperty(compositor, "Server"));
    }

    /// <summary>
    ///     Moves the clock to the specified time after the stop.
    /// </summary>
    /// <param name="milliseconds">The time after the stop in milliseconds.</param>
    public void MoveTo(double milliseconds)
    {
        var elapsed = _start + TimeSpan.FromMilliseconds(milliseconds);
        typeof(Stopwatch).GetField("_elapsed", InstanceMember)!.SetValue(_stopwatch, (long)(elapsed.TotalSeconds * Stopwatch.Frequency));
    }

    private static object GetProperty(object target, string name)
    {
        return target.GetType().GetProperty(name, InstanceMember)!.GetValue(target)!;
    }
}
