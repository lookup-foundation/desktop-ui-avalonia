using System.Globalization;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

/// <summary>
///     Represents the view model of the viewbox page: the options of each example and the XAML they produce.
/// </summary>
[UsedImplicitly]
public sealed partial class ViewboxViewModel : ObservableObject
{
    /// <summary>
    ///     The widths of the boxes of the fit example, from the widest.
    /// </summary>
    private static readonly int[] FitWidths = [320, 140, 80];

    /// <summary>
    ///     Gets the ways in which the viewbox of the scaling example can stretch its child.
    /// </summary>
    public IReadOnlyList<Stretch> Stretches { get; } = [Stretch.None, Stretch.Fill, Stretch.Uniform, Stretch.UniformToFill];

    /// <summary>
    ///     Gets the directions in which the viewbox of the scaling example can scale its child.
    /// </summary>
    public IReadOnlyList<StretchDirection> StretchDirections { get; } = [StretchDirection.UpOnly, StretchDirection.DownOnly, StretchDirection.Both];

    /// <summary>
    ///     Gets or sets how the viewbox of the scaling example stretches its child.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ScaleXaml))]
    public partial Stretch Stretch { get; set; } = Stretch.Uniform;

    /// <summary>
    ///     Gets or sets the direction in which the viewbox of the scaling example scales its child.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ScaleXaml))]
    public partial StretchDirection StretchDirection { get; set; } = StretchDirection.Both;

    /// <summary>
    ///     Gets or sets the width of the viewbox of the scaling example, in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ScaleXaml))]
    public partial double BoxWidth { get; set; } = 240;

    /// <summary>
    ///     Gets the XAML of the scaling example with the current options.
    /// </summary>
    public string ScaleXaml => XamlSnippet.WriteElement("Viewbox",
        [
            ("Width", BoxWidth.ToString(CultureInfo.InvariantCulture)),
            ("Height", "120"),
            XamlSnippet.Attribute("Stretch", Stretch, Stretch.Uniform),
            XamlSnippet.Attribute("StretchDirection", StretchDirection, StretchDirection.Both)
        ],
        XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "8")],
            XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Star")]),
            XamlSnippet.WriteElement("TextBlock", [("Text", "Favorites")])));

    /// <summary>
    ///     Gets the title the viewboxes of the fit example shrink, drawn from the sample data.
    /// </summary>
    public string Title { get; } = SampleFaker.Create().DocumentName("pdf");

    /// <summary>
    ///     Gets the XAML of the fit example.
    /// </summary>
    public string FitTextXaml => XamlSnippet.WriteElement("StackPanel", [("Spacing", "8")],
        FitWidths.Select(width => XamlSnippet.WriteElement("Viewbox",
            [("Width", width.ToString(CultureInfo.InvariantCulture)), ("StretchDirection", "DownOnly")],
            XamlSnippet.WriteElement("TextBlock", [("Theme", "{StaticResource SubtitleTextBlockStyle}"), ("Text", Title)]))));
}
