using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace LookupFoundation.UI.Avalonia.Density;

/// <summary>
///     Compares the padding of a button with the padding that the theme gives a button in the current density.
/// </summary>
/// <remarks>A style selector compares a property only with a constant. The padding of the theme is a resource.</remarks>
internal static partial class ThemePadding
{
    static ThemePadding()
    {
        ValueProperty.Changed.AddClassHandler<Button>(OnPaddingChanged);
        TemplatedControl.PaddingProperty.Changed.AddClassHandler<Button>(OnPaddingChanged);
    }

    /// <summary>
    ///     Gets the padding that the theme gives a button.
    /// </summary>
    /// <param name="button">The button that the padding applies to.</param>
    /// <returns>The padding of the theme in the current density.</returns>
    [GeneratedAttachedProperty]
    public static partial Thickness GetValue(Button button);

    /// <summary>
    ///     Gets a value indicating whether the button has the padding of the theme.
    /// </summary>
    /// <param name="button">The button that the padding applies to.</param>
    /// <returns><see langword="true" /> if the padding of the button equals the padding of the theme; otherwise, <see langword="false" />.</returns>
    [GeneratedAttachedProperty]
    public static partial bool GetHasThemePadding(Button button);

    private static void OnPaddingChanged(Button button, AvaloniaPropertyChangedEventArgs eventArgs)
    {
        SetHasThemePadding(button, button.Padding == GetValue(button));
    }
}
