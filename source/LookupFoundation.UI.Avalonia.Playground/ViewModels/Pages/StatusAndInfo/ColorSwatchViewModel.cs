using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.StatusAndInfo;

/// <summary>
///     Represents the view model of the color swatch page: the options of the first example, the labels of the list, and the XAML of each example.
/// </summary>
[UsedImplicitly]
public sealed partial class ColorSwatchViewModel : ObservableObject
{
    /// <summary>
    ///     The choice of a swatch without a color.
    /// </summary>
    private const string NoColor = "None";

    /// <summary>
    ///     Gets the colors that the first example offers: names, codes, and no color.
    /// </summary>
    public IReadOnlyList<string> ColorNames { get; } = ["DodgerBlue", "White", "Black", "#801E90FF", "Transparent", NoColor];

    /// <summary>
    ///     Gets the labels in the list of colors.
    /// </summary>
    public IReadOnlyList<LabelColor> Labels { get; } =
    [
        new() { Name = "Work", Color = Color.Parse("#0F6CBD") },
        new() { Name = "Family", Color = Color.Parse("#D13438") },
        new() { Name = "Travel", Color = Color.Parse("#0F7B0F") },
        new() { Name = "Other" }
    ];

    /// <summary>
    ///     Gets or sets the color of the first example: one of <see cref="ColorNames" />.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SwatchColor), nameof(Xaml))]
    public partial string ColorName { get; set; } = "DodgerBlue";

    /// <summary>
    ///     Gets the color of the first example, or <see langword="null" /> when the example shows none.
    /// </summary>
    public Color? SwatchColor => ColorName == NoColor ? null : Color.Parse(ColorName);

    /// <summary>
    ///     Gets the XAML of the first example with the current options.
    /// </summary>
    public string Xaml => XamlSnippet.WriteElement("ui:ColorSwatch", [("Color", ColorName == NoColor ? null : ColorName)]);

    /// <summary>
    ///     Gets the XAML of the white, black, and transparent colors.
    /// </summary>
    public string VariantsXaml { get; } = string.Join(separator: '\n',
        XamlSnippet.WriteElement("ui:ColorSwatch", [("Color", "White")]),
        XamlSnippet.WriteElement("ui:ColorSwatch", [("Color", "Black")]),
        XamlSnippet.WriteElement("ui:ColorSwatch", [("Color", "#801E90FF")]),
        XamlSnippet.WriteElement("ui:ColorSwatch", [("Color", "Transparent")]));

    /// <summary>
    ///     Gets the XAML of the list of colors.
    /// </summary>
    public string ListXaml { get; } = XamlSnippet.WriteElement("ItemsControl", [("ItemsSource", "{Binding Labels}")],
        XamlSnippet.WriteElement("ItemsControl.ItemTemplate", [],
            XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "models:LabelColor")],
                XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "8")],
                    XamlSnippet.WriteElement("ui:ColorSwatch", [("Color", "{Binding Color}")]),
                    XamlSnippet.WriteElement("TextBlock", [("Text", "{Binding Name}")])))));
}
