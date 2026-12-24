using Avalonia;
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
        window.PropertyChanged += OnWindowPropertyChanged;
        Apply(window);
    }

    /// <inheritdoc />
    public void Unwatch()
    {
        foreach (var window in _watchedWindows)
        {
            window.Closed -= OnWindowClosed;
            window.PropertyChanged -= OnWindowPropertyChanged;
        }

        _watchedWindows.Clear();
    }

    private void OnWindowClosed(object? sender, EventArgs eventArgs)
    {
        var window = (Window)sender!;

        window.Closed -= OnWindowClosed;
        window.PropertyChanged -= OnWindowPropertyChanged;
        _watchedWindows.Remove(window);
    }

    /// <remarks>
    ///     The platform applies a supported transparency level asynchronously.
    ///     A change to <see cref="TopLevel.ActualTransparencyLevel" /> updates the window background.
    /// </remarks>
    private void OnWindowPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs eventArgs)
    {
        if (eventArgs.Property == TopLevel.ActualTransparencyLevelProperty && sender is Window window)
        {
            UpdateBackground(window);
        }
    }

    private void Apply(Window window)
    {
        window.TransparencyLevelHint = CurrentTransparencyLevels;
        UpdateBackground(window);
    }

    /// <summary>
    ///     Sets a transparent background while a translucent level is requested and applied.
    /// </summary>
    /// <remarks>
    ///     Otherwise, the method clears the background.
    ///     A window without its own background paints the opaque <c>SolidBackgroundFillColorBase</c> resource.
    ///     A translucent level shows only through a transparent window.
    ///     The applied level can differ from the requested one, such as Transparent in place of Blur on Windows 11.
    ///     The background follows the applied level.
    ///     If a platform applies a translucent level when none is requested, the background stays opaque.
    ///     A plain Transparent level in place of a backdrop shows the windows behind without blur.
    ///     The background turns transparent for that level only when Transparent itself is requested.
    /// </remarks>
    private void UpdateBackground(Window window)
    {
        var actualLevel = window.ActualTransparencyLevel;
        var showsBackdrop = actualLevel == WindowTransparencyLevel.Blur
                            || actualLevel == WindowTransparencyLevel.AcrylicBlur
                            || actualLevel == WindowTransparencyLevel.Mica
                            || (actualLevel == WindowTransparencyLevel.Transparent && CurrentTransparencyLevels.Contains(WindowTransparencyLevel.Transparent));

        var isTranslucentRequested = CurrentTransparencyLevels.Any(level => level != WindowTransparencyLevel.None);

        if (!isTranslucentRequested || !showsBackdrop)
        {
            window.ClearValue(TemplatedControl.BackgroundProperty);
        }
        else
        {
            window.Background = Brushes.Transparent;
        }
    }
}
