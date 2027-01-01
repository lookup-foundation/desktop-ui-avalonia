using Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.Playground.Appearance;

/// <summary>
///     Defines a contract that applies the appearance of the application to its windows: the stored theme variant and the backdrop of each registered window.
/// </summary>
/// <remarks>
///     An application implements the contract with a source of the appearance, such as user settings.
///     Call every member on the UI thread.
/// </remarks>
[PublicAPI]
public interface IWindowAppearanceService
{
    /// <summary>
    ///     Gets the transparency levels that the registered windows request, in order of preference.
    /// </summary>
    IReadOnlyList<WindowTransparencyLevel> CurrentTransparencyLevels { get; }

    /// <summary>
    ///     Applies the stored appearance of the application.
    /// </summary>
    /// <remarks>
    ///     The application calls the method once at startup.
    ///     An implementation without a stored appearance does nothing.
    /// </remarks>
    void Initialize();

    /// <summary>
    ///     Applies the specified transparency levels to every registered window.
    /// </summary>
    /// <param name="transparencyLevels">The transparency levels to request, in order of preference.</param>
    void ApplyTransparencyLevels(IReadOnlyList<WindowTransparencyLevel> transparencyLevels);

    /// <summary>
    ///     Applies the backdrop to the specified window and applies each later change of the backdrop until the window closes.
    /// </summary>
    /// <param name="window">The window to register.</param>
    void Register(Window window);

    /// <summary>
    ///     Unregisters every window.
    /// </summary>
    /// <remarks>Each window shows the backdrop that it had at the time of the call.</remarks>
    void Unregister();
}
