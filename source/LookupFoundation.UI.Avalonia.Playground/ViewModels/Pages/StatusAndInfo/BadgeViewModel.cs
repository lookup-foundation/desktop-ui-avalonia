using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.StatusAndInfo;

/// <summary>
///     Represents the view model of the badge page: the options of the first example and the XAML that the examples produce.
/// </summary>
[UsedImplicitly]
public sealed partial class BadgeViewModel : ObservableObject
{
    /// <summary>
    ///     The icon choice of a badge without an icon.
    /// </summary>
    public const string NoIcon = "None";

    /// <summary>
    ///     The material of the product in both examples.
    /// </summary>
    private static readonly ProductProperty SampleMaterial = SampleFaker.Create().MaterialProperty();

    /// <summary>
    ///     The names of the properties with the values Yes and No in the list of properties.
    /// </summary>
    private static readonly List<string> SampleYesNoPropertyNames = SampleFaker.Create().YesNoPropertyNames(2);

    /// <summary>
    ///     Gets the icons the first example offers: no icon, or the name of a symbol.
    /// </summary>
    public IReadOnlyList<string> Icons { get; } = [NoIcon, nameof(Symbol.Checkmark), nameof(Symbol.SubtractCircle)];

    /// <summary>
    ///     Gets or sets the text the badge of the first example shows.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BadgeXaml))]
    public partial string Content { get; set; } = SampleMaterial.Value;

    /// <summary>
    ///     Gets or sets the icon of the badge of the first example: one of <see cref="Icons" />.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasCheckmark), nameof(HasSubtractCircle), nameof(BadgeXaml))]
    public partial string Icon { get; set; } = NoIcon;

    /// <summary>
    ///     Gets a value indicating whether the badge of the first example shows a check mark.
    /// </summary>
    public bool HasCheckmark => Icon == nameof(Symbol.Checkmark);

    /// <summary>
    ///     Gets a value indicating whether the badge of the first example shows a minus sign in a circle.
    /// </summary>
    public bool HasSubtractCircle => Icon == nameof(Symbol.SubtractCircle);

    /// <summary>
    ///     Gets the material in the list of properties, with the name of the property.
    /// </summary>
    public ProductProperty Material => SampleMaterial;

    /// <summary>
    ///     Gets the name of the property with the value Yes in the list of properties.
    /// </summary>
    public string YesPropertyName { get; } = SampleYesNoPropertyNames[0];

    /// <summary>
    ///     Gets the name of the property with the value No in the list of properties.
    /// </summary>
    public string NoPropertyName { get; } = SampleYesNoPropertyNames[1];

    /// <summary>
    ///     Gets the XAML of the badge of the first example with the current options.
    /// </summary>
    public string BadgeXaml => WriteBadge(Content, Icon == NoIcon ? null : Icon, []);

    /// <summary>
    ///     Gets the XAML of the list of properties with a badge for each value.
    /// </summary>
    public string PropertiesXaml { get; } = XamlSnippet.WriteElement("Grid",
        [("ColumnDefinitions", "Auto,*"), ("RowDefinitions", "Auto,Auto,Auto"), ("ColumnSpacing", "24"), ("RowSpacing", "8")],
        XamlSnippet.WriteElement("TextBlock", [("VerticalAlignment", "Center"), ("Text", SampleMaterial.Name)]),
        WriteBadge(SampleMaterial.Value, symbol: null, [("Grid.Column", "1")]),
        XamlSnippet.WriteElement("TextBlock", [("Grid.Row", "1"), ("VerticalAlignment", "Center"), ("Text", SampleYesNoPropertyNames[0])]),
        WriteBadge("Yes", nameof(Symbol.Checkmark), [("Grid.Row", "1"), ("Grid.Column", "1")]),
        XamlSnippet.WriteElement("TextBlock", [("Grid.Row", "2"), ("VerticalAlignment", "Center"), ("Text", SampleYesNoPropertyNames[1])]),
        WriteBadge("No", nameof(Symbol.SubtractCircle), [("Grid.Row", "2"), ("Grid.Column", "1")]));

    /// <summary>
    ///     Gets the XAML of the badge with a long text.
    /// </summary>
    public string LongTextXaml { get; } = WriteBadge("Brushed stainless steel", symbol: null, [("MaxWidth", "120")]);

    /// <summary>
    ///     Gets the XAML of the badges with a state.
    /// </summary>
    public string StateXaml { get; } = XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "8")],
        WriteBadge("In stock", symbol: null, []),
        WriteBadge("Last item", symbol: null, [("Classes", "caution")]),
        WriteBadge("Sold out", symbol: null, [("Classes", "critical")]));

    private static string WriteBadge(string content, string? symbol, IEnumerable<(string Name, string? Value)> layout)
    {
        var icon = symbol is null ? null : XamlSnippet.WriteElement("ui:Badge.Icon", [], XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", symbol)]));
        return XamlSnippet.WriteElement("ui:Badge", [.. layout, ("Content", content)], icon);
    }
}
