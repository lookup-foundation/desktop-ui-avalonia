using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace LookupFoundation.UI.Avalonia.Playground.Appearance;

/// <summary>
///     Represents the window backdrop settings applied to every open playground window.
/// </summary>
/// <remarks>
///     The service stores the backdrop settings in memory until the playground exits.
/// </remarks>
[UsedImplicitly]
internal sealed class WindowAppearanceService : IWindowAppearanceService
{
    /// <summary>
    ///     The open windows whose backdrop the service applies.
    /// </summary>
    private readonly List<Window> _watchedWindows = [];

    /// <inheritdoc />
    public IReadOnlyList<WindowTransparencyLevel> CurrentTransparencyLevels { get; private set; } = [WindowTransparencyLevel.Mica];

    /// <inheritdoc />
    /// <remarks>
    ///     The playground has no stored theme.
    ///     The theme follows the operating system until the title bar changes it.
    /// </remarks>
    public void Initialize()
    {
    }

    /// <inheritdoc />
    public void ApplyTransparencyLevels(IReadOnlyList<WindowTransparencyLevel> transparencyLevels)
    {
        CurrentTransparencyLevels = transparencyLevels;

        foreach (var window in _watchedWindows)
        {
            Apply(window);
        }
    }

    /// <inheritdoc />
    public void Watch(Window window)
    {
        ArgumentNullException.ThrowIfNull(window);

        _watchedWindows.Add(window);
        window.Closed += OnWindowClosed;
        Apply(window);
    }

    /// <inheritdoc />
    public void Unwatch()
    {
        foreach (var window in _watchedWindows)
        {
            window.Closed -= OnWindowClosed;
        }

        _watchedWindows.Clear();
    }

    private void OnWindowClosed(object? sender, EventArgs eventArgs)
    {
        var window = (Window)sender!;

        window.Closed -= OnWindowClosed;
        _watchedWindows.Remove(window);
    }

    private void Apply(Window window)
    {
        window.TransparencyLevelHint = CurrentTransparencyLevels;

        // The theme shows Mica, acrylic, and blur. The level Transparent requires a transparent background of the window.
        if (CurrentTransparencyLevels.Contains(WindowTransparencyLevel.Transparent))
        {
            window.Background = Brushes.Transparent;
        }
        else
        {
            window.ClearValue(TemplatedControl.BackgroundProperty);
        }
    }
}
