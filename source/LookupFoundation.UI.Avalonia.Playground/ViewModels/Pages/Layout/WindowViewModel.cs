using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

/// <summary>
///     Represents the view model of the window page: the requested effect and the XAML of the window.
/// </summary>
[UsedImplicitly]
public sealed partial class WindowViewModel : ObservableObject
{
    /// <summary>
    ///     Gets the transparency levels that the window can request.
    /// </summary>
    /// <remarks>The list omits <see cref="WindowTransparencyLevel.Transparent" />: a window without an effect requires its own transparent background.</remarks>
    public IReadOnlyList<WindowTransparencyLevel> TransparencyLevels { get; } = [WindowTransparencyLevel.None, WindowTransparencyLevel.Blur, WindowTransparencyLevel.AcrylicBlur, WindowTransparencyLevel.Mica];

    /// <summary>
    ///     Gets or sets the transparency level that the window requests.
    /// </summary>
    /// <remarks>An open window applies the change at once.</remarks>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TransparencyLevelHint), nameof(BackdropXaml))]
    public partial WindowTransparencyLevel TransparencyLevel { get; set; } = WindowTransparencyLevel.Mica;

    /// <summary>
    ///     Gets the value of the property <see cref="TopLevel.TransparencyLevelHint" /> of the window.
    /// </summary>
    public IReadOnlyList<WindowTransparencyLevel> TransparencyLevelHint => [TransparencyLevel];

    /// <summary>
    ///     Gets the XAML of the window with the requested level.
    /// </summary>
    public string BackdropXaml => XamlSnippet.WriteElement("Window", [("TransparencyLevelHint", TransparencyLevel.ToString())]);
}
