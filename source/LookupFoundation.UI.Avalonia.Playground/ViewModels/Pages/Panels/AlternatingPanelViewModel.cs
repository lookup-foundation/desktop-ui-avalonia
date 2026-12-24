using Avalonia.Layout;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Panels;

/// <summary>
///     Represents the view model of the alternating panel page: the options of the striped rows example and the XAML of each example.
/// </summary>
[UsedImplicitly]
public sealed partial class AlternatingPanelViewModel : ObservableObject
{
    /// <summary>
    ///     The days of the rows of both examples.
    /// </summary>
    private static readonly string[] Weekdays = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday"];

    /// <summary>
    ///     Gets the opening hours of each day of the rows, drawn from the sample data.
    /// </summary>
    public IReadOnlyList<string> Hours { get; } = SampleFaker.Create().OpeningHours(Weekdays.Length);

    /// <summary>
    ///     Gets the orientations the striped rows example offers.
    /// </summary>
    public IReadOnlyList<Orientation> Orientations { get; } = [Orientation.Vertical, Orientation.Horizontal];

    /// <summary>
    ///     Gets or sets the direction in which the striped rows example stacks its items.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RowsXaml))]
    public partial Orientation Orientation { get; set; } = Orientation.Vertical;

    /// <summary>
    ///     Gets or sets the gap between the items of the striped rows example, in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RowsXaml))]
    public partial double Spacing { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the striped rows example shows the row of the second day.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RowsXaml))]
    public partial bool IsSecondRowVisible { get; set; } = true;

    /// <summary>
    ///     Gets the XAML of the striped rows example with the current options.
    /// </summary>
    public string RowsXaml => XamlSnippet.WriteElement("ui:AlternatingPanel",
        [
            XamlSnippet.Attribute("Orientation", Orientation, Orientation.Vertical),
            XamlSnippet.Attribute("Spacing", Spacing, defaultValue: 0)
        ],
        WriteRows(isSecondRowVisible: IsSecondRowVisible));

    /// <summary>
    ///     Gets the XAML of the brushes example.
    /// </summary>
    public string BrushesXaml => XamlSnippet.WriteElement("ui:AlternatingPanel", [],
        XamlSnippet.WriteElement("ui:AlternatingPanel.AlternationBrushes", [],
            XamlSnippet.WriteElement("ui:BrushCollection", [],
                XamlSnippet.WriteElement("SolidColorBrush", [("Color", "{DynamicResource SubtleFillColorTransparent}")]),
                XamlSnippet.WriteElement("SolidColorBrush", [("Opacity", "0.12"), ("Color", "{DynamicResource SystemAccentColor}")]))),
        WriteRows(isSecondRowVisible: true));

    private string WriteRows(bool isSecondRowVisible)
    {
        return string.Join(separator: '\n', Weekdays.Select((day, index) => XamlSnippet.WriteElement("Grid",
            [
                ("ColumnDefinitions", "*,Auto"),
                ("IsVisible", index == 1 && !isSecondRowVisible ? "False" : null)
            ],
            XamlSnippet.WriteElement("TextBlock", [("Margin", "12,8"), ("Text", day)]),
            XamlSnippet.WriteElement("TextBlock", [("Grid.Column", "1"), ("Margin", "12,8"), ("Text", Hours[index])]))));
    }
}
