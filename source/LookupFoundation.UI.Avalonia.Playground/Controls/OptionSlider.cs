using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;

namespace LookupFoundation.UI.Avalonia.Playground.Controls;

/// <summary>
///     Represents a numeric option of an example: a label with the name and the value of the option, a slider, and tick marks below the slider.
/// </summary>
/// <remarks>
///     <para>
///         The thumb moves smoothly between the tick marks.
///         <see cref="RangeBase.Value" /> is the multiple of <see cref="RangeBase.SmallChange" /> that is nearest to the thumb.
///         By default, the value is a whole number.
///     </para>
///     <para>
///         The label writes the value in the invariant culture, as the XAML of an example does.
///         An arrow key moves the thumb by <see cref="RangeBase.SmallChange" />.
///         Page Up and Page Down move the thumb by <see cref="TickFrequency" />.
///     </para>
///     <para>
///         In the options pane of a <see cref="ControlExample" />, the thumb moves by at least 185 pixels.
///         If <see cref="RangeBase.SmallChange" /> is smaller than the range divided by 185, a person can't select each value with the pointer, for example 0.
///     </para>
/// </remarks>
/// <example>
///     The following option of a <see cref="ControlExample" /> has the label <c>SurfaceOpacity: 0.8</c> and two decimals:
///     <code language="xaml">
///         &lt;controls:OptionSlider
///             Header="SurfaceOpacity"
///             Minimum="0"
///             Maximum="1"
///             SmallChange="0.01"
///             TickFrequency="0.1"
///             Value="{Binding SurfaceOpacity}" /&gt;
///     </code>
/// </example>
[TemplatePart(SliderPartName, typeof(Slider))]
public sealed partial class OptionSlider : RangeBase
{
    /// <summary>
    ///     The name of the template part with the slider.
    /// </summary>
    private const string SliderPartName = "PART_Slider";

    private Slider? _slider;

    static OptionSlider()
    {
        ValueProperty.OverrideMetadata<OptionSlider>(new StyledPropertyMetadata<double>(coerce: CoerceValue));
    }

    /// <summary>
    ///     Gets or sets the name of the option.
    /// </summary>
    /// <remarks>A screen reader reads the name when the slider receives the focus.</remarks>
    [GeneratedStyledProperty]
    public partial string? Header { get; set; }

    /// <summary>
    ///     Gets or sets the distance between two tick marks.
    /// </summary>
    [GeneratedStyledProperty(AddOwnerFrom = typeof(Slider))]
    public partial double TickFrequency { get; set; }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs eventArgs)
    {
        base.OnApplyTemplate(eventArgs);

        _slider?.ValueChanged -= OnSliderValueChanged;
        _slider = eventArgs.NameScope.Find<Slider>(SliderPartName);
        _slider?.Value = Value;
        _slider?.ValueChanged += OnSliderValueChanged;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == SmallChangeProperty && IsInitialized)
        {
            CoerceValue(ValueProperty);
        }
        else if (change.Property == ValueProperty && _slider is not null && !CoerceValue(this, _slider.Value).Equals(Value))
        {
            _slider.Value = Value;
        }
    }

    private void OnSliderValueChanged(object? sender, RangeBaseValueChangedEventArgs eventArgs)
    {
        // The bubbling event of the slider would raise ValueChanged of this control a second time
        eventArgs.Handled = true;

        SetCurrentValue(ValueProperty, eventArgs.NewValue);
    }

    private static double CoerceValue(AvaloniaObject sender, double value)
    {
        var slider = (OptionSlider)sender;

        return double.IsFinite(value) ? Math.Clamp(RoundToStep(value, slider.SmallChange), slider.Minimum, slider.Maximum) : slider.Value;
    }

    private static double RoundToStep(double value, double step)
    {
        if (step <= 0)
        {
            return value;
        }

        // A half rounds up for each sign: an arrow key changes the value by exactly one step
        var multiple = Math.Floor(value / step + 0.5) * step;

        // The first 15 digits of a double are exact: 3 * 0.1 is 0.30000000000000004 and becomes 0.3
        // The addition of zero turns a negative zero into zero
        return double.Parse(multiple.ToString("G15", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture) + 0;
    }
}
