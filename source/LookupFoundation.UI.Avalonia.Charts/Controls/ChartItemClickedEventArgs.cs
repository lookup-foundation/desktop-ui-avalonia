using Avalonia.Input;
using Avalonia.Interactivity;
using ProCharts.Skia;

namespace ProCharts.Avalonia;

/// <summary>
///     Contains the data of the <see cref="ProChartView.ItemClicked" /> event.
/// </summary>
/// <param name="hit">The clicked column or bar.</param>
/// <param name="keyModifiers">The modifier keys held down during the click or the key press.</param>
[PublicAPI]
public sealed class ChartItemClickedEventArgs(SkiaChartHitTestResult hit, KeyModifiers keyModifiers) : RoutedEventArgs
{
    /// <summary>
    ///     Gets the clicked column or bar: its position in the data, its name, and its number.
    /// </summary>
    public SkiaChartHitTestResult Hit { get; } = hit;

    /// <summary>
    ///     Gets the modifier keys held down during the click or the key press.
    /// </summary>
    /// <value><see cref="global::Avalonia.Input.KeyModifiers.None" /> when assistive technology invokes the item.</value>
    public KeyModifiers KeyModifiers { get; } = keyModifiers;
}
