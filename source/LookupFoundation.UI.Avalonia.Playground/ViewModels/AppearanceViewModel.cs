using Avalonia.Controls;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Playground.Appearance;
using LookupFoundation.UI.Avalonia.Theme;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels;

/// <summary>
///     Represents the appearance controls of the title bar: the theme, the density, and the window backdrop.
/// </summary>
/// <remarks>
///     The theme follows the operating system until a person changes it.
///     The controls show the normal density until a person changes it.
///     Every change applies at once.
///     The scope of the window disposes the view model.
///     A disposed view model stops following the theme of the application.
/// </remarks>
[UsedImplicitly]
public sealed partial class AppearanceViewModel : ObservableObject, IDisposable
{
    /// <summary>
    ///     The service that applies the theme variant and the density.
    /// </summary>
    private readonly IAppearanceService _appearanceService;

    /// <summary>
    ///     The service that applies the backdrop to the windows.
    /// </summary>
    private readonly IWindowAppearanceService _windowAppearanceService;

    /// <summary>
    ///     Initializes a new instance of the <see cref="AppearanceViewModel" /> class.
    /// </summary>
    /// <param name="appearanceService">The service that applies the theme variant and the density.</param>
    /// <param name="windowAppearanceService">The service that applies the backdrop to the windows.</param>
    /// <remarks>The backdrop starts at the level of <paramref name="windowAppearanceService" />.</remarks>
    public AppearanceViewModel(IAppearanceService appearanceService, IWindowAppearanceService windowAppearanceService)
    {
        _appearanceService = appearanceService;
        _windowAppearanceService = windowAppearanceService;

        // The platform can report the theme of the operating system after the window opens.
        IsDarkTheme = appearanceService.ActualThemeVariant == ThemeVariant.Dark;
        appearanceService.ActualThemeVariantChanged += OnAppearanceServiceActualThemeVariantChanged;

        Backdrop = windowAppearanceService.CurrentTransparencyLevels.FirstOrDefault(Backdrops.Contains, WindowTransparencyLevel.None);
    }

    /// <summary>
    ///     Gets the transparency levels the backdrop switcher offers.
    /// </summary>
    public IReadOnlyList<WindowTransparencyLevel> Backdrops { get; } =
    [
        WindowTransparencyLevel.None,
        WindowTransparencyLevel.Transparent,
        WindowTransparencyLevel.Blur,
        WindowTransparencyLevel.AcrylicBlur,
        WindowTransparencyLevel.Mica
    ];

    /// <summary>
    ///     Gets a value indicating whether the application shows the dark theme.
    /// </summary>
    /// <remarks>The application follows the theme of the operating system until <see cref="ToggleThemeCommand" /> requests a theme.</remarks>
    [ObservableProperty]
    public partial bool IsDarkTheme { get; private set; }

    /// <summary>
    ///     Gets a value indicating whether the controls show the compact density.
    /// </summary>
    /// <remarks>The controls show the normal density until <see cref="ToggleDensityCommand" /> requests the compact one.</remarks>
    [ObservableProperty]
    public partial bool IsCompact { get; private set; }

    /// <summary>
    ///     Gets or sets the transparency level the windows request.
    /// </summary>
    [ObservableProperty]
    public partial WindowTransparencyLevel Backdrop { get; set; }

    /// <inheritdoc />
    public void Dispose()
    {
        _appearanceService.ActualThemeVariantChanged -= OnAppearanceServiceActualThemeVariantChanged;
    }

    [RelayCommand]
    private void ToggleTheme()
    {
        IsDarkTheme = !IsDarkTheme;
        _appearanceService.SetThemeVariant(IsDarkTheme ? ThemeVariant.Dark : ThemeVariant.Light);
    }

    [RelayCommand]
    private void ToggleDensity()
    {
        IsCompact = !IsCompact;
    }

    private void OnAppearanceServiceActualThemeVariantChanged(object? sender, EventArgs eventArgs)
    {
        IsDarkTheme = _appearanceService.ActualThemeVariant == ThemeVariant.Dark;
    }

    partial void OnIsCompactChanged(bool value)
    {
        _appearanceService.SetDensity(value ? DensityStyle.Compact : DensityStyle.Normal);
    }

    partial void OnBackdropChanged(WindowTransparencyLevel value)
    {
        _windowAppearanceService.ApplyTransparencyLevels([value]);
    }
}
