using System.Globalization;
using Avalonia.Layout;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.StatusAndInfo;

/// <summary>
///     Represents the view model of the progress bar page: the options of the progress bar and the XAML they produce.
/// </summary>
[UsedImplicitly]
public sealed partial class ProgressBarViewModel : ObservableObject
{
    /// <summary>
    ///     The progress text format of a progress bar that doesn't set one: the percentage without decimals.
    /// </summary>
    public const string DefaultTextFormat = "{1:0}%";

    /// <summary>
    ///     Gets the progress text formats the example offers: the percentage, and the value of the maximum.
    /// </summary>
    /// <remarks>The format receives the value, the percentage, the minimum, and the maximum, in this order.</remarks>
    public IReadOnlyList<string> TextFormats { get; } = [DefaultTextFormat, "{0:0} of {3:0}"];

    /// <summary>
    ///     Gets the orientations the example offers.
    /// </summary>
    public IReadOnlyList<Orientation> Orientations { get; } = [Orientation.Horizontal, Orientation.Vertical];

    /// <summary>
    ///     Gets or sets the value of the bar, from 0 to 100.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial double Value { get; set; } = 40;

    /// <summary>
    ///     Gets or sets a value indicating whether the bar runs without a value.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial bool IsIndeterminate { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the bar shows its progress as text.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial bool IsProgressTextVisible { get; set; }

    /// <summary>
    ///     Gets or sets the format of the progress text of the bar.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial string TextFormat { get; set; } = DefaultTextFormat;

    /// <summary>
    ///     Gets or sets the orientation of the bar.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    public partial Orientation Orientation { get; set; } = Orientation.Horizontal;

    /// <summary>
    ///     Gets the XAML of the bar with the current options.
    /// </summary>
    /// <remarks>
    ///     The XAML omits the value of an indeterminate bar, the default format, and the format of a bar that shows no text.
    ///     A format starts with the <c>{}</c> escape.
    ///     The escape stops XAML from reading the format as a markup extension.
    /// </remarks>
    public string Xaml => XamlSnippet.WriteElement("ProgressBar",
    [
        XamlSnippet.Attribute("Orientation", Orientation, Orientation.Horizontal),
        XamlSnippet.Attribute("IsIndeterminate", IsIndeterminate, defaultValue: false),
        ("Value", IsIndeterminate ? null : Value.ToString(CultureInfo.InvariantCulture)),
        XamlSnippet.Attribute("ShowProgressText", IsProgressTextVisible, defaultValue: false),
        ("ProgressTextFormat", IsProgressTextVisible && TextFormat != DefaultTextFormat ? $"{{}}{TextFormat}" : null)
    ]);

    /// <summary>
    ///     Gets the XAML of the indeterminate bar and the vertical bar.
    /// </summary>
    public string VariantsXaml { get; } = string.Join(separator: '\n',
        XamlSnippet.WriteElement("ProgressBar", [("IsIndeterminate", "True")]),
        XamlSnippet.WriteElement("ProgressBar", [("Orientation", "Vertical"), ("Value", "60")]));
}
