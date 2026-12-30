using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

/// <summary>
///     Represents the view model of the color picker page: the options of the picker, the picked colors, and the XAML of each example.
/// </summary>
[UsedImplicitly]
public sealed partial class ColorPickerViewModel : ObservableObject
{
    /// <summary>
    ///     Gets the XAML of the color view example.
    /// </summary>
    public static string ViewXaml { get; } = XamlSnippet.WriteElement("ColorView", [("Color", "{Binding Color}")]);

    /// <summary>
    ///     Gets or sets the color of the picker.
    /// </summary>
    [ObservableProperty]
    public partial Color PickerColor { get; set; } = Colors.DodgerBlue;

    /// <summary>
    ///     Gets or sets a value indicating whether a person can change the opacity of the picked color.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PickerXaml))]
    public partial bool IsAlphaEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the picker shows the opacity.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PickerXaml))]
    public partial bool IsAlphaVisible { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the picker is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PickerXaml))]
    public partial bool IsPickerEnabled { get; set; } = true;

    /// <summary>
    ///     Gets the line under the picker that reports its color.
    /// </summary>
    /// <value>An empty string until the first change of the color.</value>
    [ObservableProperty]
    public partial string PickerOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the color of the picker with shades.
    /// </summary>
    [ObservableProperty]
    public partial Color ShadesColor { get; set; } = Colors.SteelBlue;

    /// <summary>
    ///     Gets or sets the width of the picker with shades, in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShadesXaml))]
    public partial double ShadesWidth { get; set; } = 240;

    /// <summary>
    ///     Gets the line under the picker with shades that reports its color.
    /// </summary>
    /// <value>An empty string until the first change of the color.</value>
    [ObservableProperty]
    public partial string ShadesOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the color of the color view.
    /// </summary>
    [ObservableProperty]
    public partial Color ViewColor { get; set; } = Colors.SeaGreen;

    /// <summary>
    ///     Gets the line under the color view that reports its color.
    /// </summary>
    /// <value>An empty string until the first change of the color.</value>
    [ObservableProperty]
    public partial string ViewOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the color of the previewer.
    /// </summary>
    [ObservableProperty]
    public partial HsvColor PreviewerColor { get; set; } = Colors.SteelBlue.ToHsv();

    /// <summary>
    ///     Gets or sets a value indicating whether the previewer shows lighter and darker shades of the color.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PreviewerXaml))]
    public partial bool IsAccentColorsVisible { get; set; } = true;

    /// <summary>
    ///     Gets the line under the previewer that reports its color.
    /// </summary>
    /// <value>An empty string until the first change of the color.</value>
    [ObservableProperty]
    public partial string PreviewerOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the XAML of the picker with the current options.
    /// </summary>
    public string PickerXaml => XamlSnippet.WriteElement("ColorPicker",
    [
        ("Color", "{Binding Color}"),
        XamlSnippet.Attribute("IsAlphaEnabled", IsAlphaEnabled, defaultValue: true),
        XamlSnippet.Attribute("IsAlphaVisible", IsAlphaVisible, defaultValue: true),
        XamlSnippet.Attribute("IsEnabled", IsPickerEnabled, defaultValue: true)
    ]);

    /// <summary>
    ///     Gets the XAML of the picker with shades with the current options.
    /// </summary>
    public string ShadesXaml => XamlSnippet.WriteElement("ColorPicker",
    [
        ("Classes", "shades"),
        XamlSnippet.Attribute("Width", ShadesWidth, double.NaN),
        ("Color", "{Binding Color}")
    ]);

    /// <summary>
    ///     Gets the XAML of the previewer with the current options.
    /// </summary>
    public string PreviewerXaml => XamlSnippet.WriteElement("ColorPreviewer",
    [
        ("HsvColor", "{Binding Color}"),
        XamlSnippet.Attribute("IsAccentColorsVisible", IsAccentColorsVisible, defaultValue: true)
    ]);

    partial void OnPickerColorChanged(Color value)
    {
        PickerOutput = FormatOutput(value);
    }

    partial void OnShadesColorChanged(Color value)
    {
        ShadesOutput = FormatOutput(value);
    }

    partial void OnViewColorChanged(Color value)
    {
        ViewOutput = FormatOutput(value);
    }

    partial void OnPreviewerColorChanged(HsvColor value)
    {
        PreviewerOutput = FormatOutput(value.ToRgb());
    }

    private static string FormatOutput(Color color)
    {
        return $"Color: #{color.ToUInt32():X8}";
    }
}
