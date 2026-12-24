using System.Globalization;
using Avalonia.Controls;
using Avalonia.Layout;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

/// <summary>
///     Represents the view model of the slider page: the options of each example, the XAML they produce, and the values they report.
/// </summary>
[UsedImplicitly]
public sealed partial class SliderViewModel : ObservableObject
{
    /// <summary>
    ///     The height of the vertical slider of the first example, in pixels.
    /// </summary>
    private const double VerticalHeight = 160;

    /// <summary>
    ///     Gets the orientations the first example offers.
    /// </summary>
    public IReadOnlyList<Orientation> Orientations { get; } = [Orientation.Horizontal, Orientation.Vertical];

    /// <summary>
    ///     Gets the tick placements the first example offers.
    /// </summary>
    public IReadOnlyList<TickPlacement> TickPlacements { get; } = [TickPlacement.None, TickPlacement.TopLeft, TickPlacement.BottomRight, TickPlacement.Outside];

    /// <summary>
    ///     Gets or sets the text of the label above the slider with a header.
    /// </summary>
    /// <value>An empty string removes the label.</value>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RangeXaml), nameof(IsHeaderVisible))]
    public partial string Header { get; set; } = "Volume";

    /// <summary>
    ///     Gets or sets the smallest value of the slider with a header.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RangeXaml))]
    public partial double Minimum { get; set; }

    /// <summary>
    ///     Gets or sets the largest value of the slider with a header.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RangeXaml))]
    public partial double Maximum { get; set; } = 100;

    /// <summary>
    ///     Gets or sets the orientation of the slider with a header.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RangeXaml), nameof(RangeHeight), nameof(RangeAlignment))]
    public partial Orientation Orientation { get; set; } = Orientation.Horizontal;

    /// <summary>
    ///     Gets or sets a value indicating whether the slider with a header puts its minimum at the end of the track.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RangeXaml))]
    public partial bool IsDirectionReversed { get; set; }

    /// <summary>
    ///     Gets or sets the side of the track that has the tick marks of the slider with a header.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RangeXaml))]
    public partial TickPlacement TickPlacement { get; set; } = TickPlacement.None;

    /// <summary>
    ///     Gets or sets the distance between the tick marks of the slider with a header.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RangeXaml))]
    public partial double TickFrequency { get; set; } = 10;

    /// <summary>
    ///     Gets or sets a value indicating whether the thumb of the slider with a header moves only to the tick marks.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RangeXaml))]
    public partial bool IsSnapToTickEnabled { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the slider with a header is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RangeXaml))]
    public partial bool IsRangeEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets the value of the slider with a header.
    /// </summary>
    [ObservableProperty]
    public partial double RangeValue { get; set; } = 40;

    /// <summary>
    ///     Gets the line under the slider with a header that reports its value.
    /// </summary>
    /// <value>An empty string until the first change of the value.</value>
    [ObservableProperty]
    public partial string RangeOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the step of an arrow key in the keyboard example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(KeyboardXaml))]
    public partial double SmallChange { get; set; } = 1;

    /// <summary>
    ///     Gets or sets the step of the Page Up and Page Down keys in the keyboard example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(KeyboardXaml))]
    public partial double LargeChange { get; set; } = 10;

    /// <summary>
    ///     Gets or sets the value of the keyboard example.
    /// </summary>
    [ObservableProperty]
    public partial double KeyboardValue { get; set; } = 50;

    /// <summary>
    ///     Gets the line under the keyboard example that reports its value.
    /// </summary>
    /// <value>An empty string until the first change of the value.</value>
    [ObservableProperty]
    public partial string KeyboardOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets a value indicating whether the label above the slider with a header is shown.
    /// </summary>
    public bool IsHeaderVisible => !string.IsNullOrEmpty(Header);

    /// <summary>
    ///     Gets the height of the slider with a header: a fixed height for a vertical slider, and the height of the track for a horizontal one.
    /// </summary>
    public double RangeHeight => Orientation == Orientation.Vertical ? VerticalHeight : double.NaN;

    /// <summary>
    ///     Gets the horizontal alignment of the slider with a header: the start of the example for a vertical slider, and its full width for a horizontal one.
    /// </summary>
    public HorizontalAlignment RangeAlignment => Orientation == Orientation.Vertical ? HorizontalAlignment.Left : HorizontalAlignment.Stretch;

    /// <summary>
    ///     Gets the XAML of the slider with a header with the current options.
    /// </summary>
    /// <remarks>
    ///     The XAML omits the label when <see cref="Header" /> is empty.
    ///     It writes <see cref="TickFrequency" /> only for tick marks or snapping, the two features that read it.
    /// </remarks>
    public string RangeXaml
    {
        get
        {
            var isVertical = Orientation == Orientation.Vertical;
            var slider = XamlSnippet.WriteElement("Slider",
            [
                ("x:Name", IsHeaderVisible ? "VolumeSlider" : null),
                ("Height", isVertical ? Format(VerticalHeight) : null),
                ("Minimum", Format(Minimum)),
                ("Maximum", Format(Maximum)),
                ("Orientation", isVertical ? Orientation.ToString() : null),
                XamlSnippet.Attribute("IsDirectionReversed", IsDirectionReversed, defaultValue: false),
                XamlSnippet.Attribute("TickPlacement", TickPlacement, TickPlacement.None),
                ("TickFrequency", TickPlacement != TickPlacement.None || IsSnapToTickEnabled ? Format(TickFrequency) : null),
                XamlSnippet.Attribute("IsSnapToTickEnabled", IsSnapToTickEnabled, defaultValue: false),
                XamlSnippet.Attribute("IsEnabled", IsRangeEnabled, defaultValue: true),
                ("Value", "{Binding Volume}")
            ]);

            if (!IsHeaderVisible)
            {
                return slider;
            }

            var label = XamlSnippet.WriteElement("Label",
            [
                ("Padding", "0"),
                ("Content", Header),
                ("Target", "VolumeSlider")
            ]);

            return XamlSnippet.WriteElement("StackPanel", [("Spacing", "8")], $"{label}\n{slider}");
        }
    }

    /// <summary>
    ///     Gets the XAML of the keyboard example with the current options.
    /// </summary>
    public string KeyboardXaml => XamlSnippet.WriteElement("Slider",
    [
        ("SmallChange", Format(SmallChange)),
        ("LargeChange", Format(LargeChange)),
        ("Value", "{Binding Value}")
    ]);

    partial void OnRangeValueChanged(double value)
    {
        RangeOutput = FormatValue(value);
    }

    partial void OnKeyboardValueChanged(double value)
    {
        KeyboardOutput = FormatValue(value);
    }

    private static string Format(double value)
    {
        return value.ToString("0.##", CultureInfo.InvariantCulture);
    }

    private static string FormatValue(double value)
    {
        return $"Value: {value.ToString("0", CultureInfo.InvariantCulture)}";
    }
}
