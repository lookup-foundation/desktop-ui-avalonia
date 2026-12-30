using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

/// <summary>
///     Represents the view model of the expander page: the options of each example, and the XAML they produce.
/// </summary>
[UsedImplicitly]
public sealed partial class ExpanderViewModel : ObservableObject
{
    /// <summary>
    ///     Gets the directions in which the expander with a header can open.
    /// </summary>
    public IReadOnlyList<ExpandDirection> ExpandDirections { get; } = [ExpandDirection.Down, ExpandDirection.Up, ExpandDirection.Left, ExpandDirection.Right];

    /// <summary>
    ///     Gets or sets the direction in which the expander with a header opens.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeaderXaml))]
    public partial ExpandDirection ExpandDirection { get; set; } = ExpandDirection.Down;

    /// <summary>
    ///     Gets or sets a value indicating whether the expander with a header shows its content.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeaderXaml))]
    public partial bool IsExpanded { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the expander with a header is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeaderXaml))]
    public partial bool IsHeaderExampleEnabled { get; set; } = true;

    /// <summary>
    ///     Gets the address inside the expander with a header, drawn from the sample data.
    /// </summary>
    public string Address { get; } = SampleFaker.Create().Address.FullAddress();

    /// <summary>
    ///     Gets the XAML of the expander with a header with the current options.
    /// </summary>
    public string HeaderXaml => XamlSnippet.WriteElement("Expander",
        [
            ("Header", "Shipping address"),
            XamlSnippet.Attribute("ExpandDirection", ExpandDirection, ExpandDirection.Down),
            XamlSnippet.Attribute("IsExpanded", IsExpanded, defaultValue: false),
            XamlSnippet.Attribute("IsEnabled", IsHeaderExampleEnabled, defaultValue: true)
        ],
        XamlSnippet.WriteElement("TextBlock", [("Text", Address)]));

    /// <summary>
    ///     Gets the XAML of the expander with an icon and a description in its header.
    /// </summary>
    public string RichHeaderXaml { get; } = WriteRichHeaderXaml();

    private static string WriteRichHeaderXaml()
    {
        var titles = XamlSnippet.WriteElement("StackPanel", [],
            XamlSnippet.WriteElement("TextBlock", [("Text", "Notifications")]),
            XamlSnippet.WriteElement("TextBlock",
            [
                ("Theme", "{StaticResource CaptionTextBlockStyle}"),
                ("Foreground", "{DynamicResource TextFillColorSecondaryBrush}"),
                ("Text", "Events that show a notification")
            ]));

        var header = XamlSnippet.WriteElement("Expander.Header", [],
            XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "12")],
                XamlSnippet.WriteElement("ui:SymbolIcon", [("FontSize", "20"), ("Symbol", "Alert")]),
                titles));

        var choices = XamlSnippet.WriteElement("StackPanel", [("Spacing", "8")],
            XamlSnippet.WriteElement("CheckBox", [("Content", "New comments"), ("IsChecked", "True")]),
            XamlSnippet.WriteElement("CheckBox", [("Content", "Mentions"), ("IsChecked", "True")]),
            XamlSnippet.WriteElement("CheckBox", [("Content", "Weekly summary")]));

        return XamlSnippet.WriteElement("Expander", [("HorizontalAlignment", "Stretch"), ("HorizontalContentAlignment", "Stretch")], header, choices);
    }
}
