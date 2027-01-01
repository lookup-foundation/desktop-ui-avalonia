using CommunityToolkit.Mvvm.ComponentModel;
using Humanizer;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

/// <summary>
///     Represents the view model of the property sizer page: the lengths that the bars change, the options of the first example, and the XAML of each example.
/// </summary>
[UsedImplicitly]
public sealed partial class PropertySizerViewModel : ObservableObject
{
    /// <summary>
    ///     The step of the arrow keys without the attribute, in pixels.
    /// </summary>
    private const double DefaultKeyboardIncrement = 8;

    /// <summary>
    ///     Gets the properties of a product that the first example lists.
    /// </summary>
    public IReadOnlyList<ProductProperty> Properties { get; } = SampleFaker.Create().ProductProperties();

    /// <summary>
    ///     Gets the steps of the arrow keys that the first example offers, in pixels.
    /// </summary>
    public IReadOnlyList<double> KeyboardIncrements { get; } = [1, DefaultKeyboardIncrement, 40];

    /// <summary>
    ///     Gets or sets the step of the arrow keys in the first example, in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ListXaml))]
    public partial double KeyboardIncrement { get; set; } = DefaultKeyboardIncrement;

    /// <summary>
    ///     Gets or sets the width of the names in the first example.
    /// </summary>
    [ObservableProperty]
    public partial double NameWidth { get; set; } = 120;

    /// <summary>
    ///     Gets or sets the height of the messages above the horizontal bar.
    /// </summary>
    [ObservableProperty]
    public partial double MessagesHeight { get; set; } = 80;

    /// <summary>
    ///     Gets or sets the width of the open pane of the split view.
    /// </summary>
    [ObservableProperty]
    public partial double PaneLength { get; set; } = 160;

    /// <summary>
    ///     Gets the line under the first example that states the width of the names.
    /// </summary>
    /// <value>An empty string until the first change.</value>
    [ObservableProperty]
    public partial string ListOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the line under the horizontal bar that states the height of the messages.
    /// </summary>
    /// <value>An empty string until the first change.</value>
    [ObservableProperty]
    public partial string HorizontalOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the line under the split view that states the width of its pane.
    /// </summary>
    /// <value>An empty string until the first change.</value>
    [ObservableProperty]
    public partial string SplitViewOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the XAML of the list with the current options.
    /// </summary>
    public string ListXaml => XamlSnippet.WriteElement("Grid", [("ColumnDefinitions", "Auto,Auto,*"), ("ColumnSpacing", "4")],
        WriteColumn(nameof(ProductProperty.Name), ("Width", "{Binding NameWidth}")),
        XamlSnippet.WriteElement("ui:PropertySizer",
        [
            ("Grid.Column", "1"),
            ("AutomationProperties.Name", "Width of the names"),
            ("Binding", "{Binding NameWidth}"),
            ("Minimum", "40"),
            ("Maximum", "240"),
            XamlSnippet.Attribute("KeyboardIncrement", KeyboardIncrement, DefaultKeyboardIncrement)
        ]),
        WriteColumn(nameof(ProductProperty.Value), ("Grid.Column", "2")));

    /// <summary>
    ///     Gets the XAML of the horizontal bar.
    /// </summary>
    public string HorizontalXaml { get; } = XamlSnippet.WriteElement("Grid", [("Height", "240"), ("RowDefinitions", "Auto,Auto,*")],
        XamlSnippet.WriteElement("TextBlock", [("Height", "{Binding MessagesHeight}"), ("Text", "Messages")]),
        XamlSnippet.WriteElement("ui:PropertySizer",
        [
            ("Grid.Row", "1"),
            ("AutomationProperties.Name", "Height of the messages"),
            ("Binding", "{Binding MessagesHeight}"),
            ("Minimum", "48"),
            ("Maximum", "180"),
            ("Orientation", "Horizontal")
        ]),
        XamlSnippet.WriteElement("TextBlock", [("Grid.Row", "2"), ("Text", "Reading pane")]));

    /// <summary>
    ///     Gets the XAML of the split view.
    /// </summary>
    public string SplitViewXaml { get; } = XamlSnippet.WriteElement("SplitView", [("DisplayMode", "Inline"), ("IsPaneOpen", "True"), ("OpenPaneLength", "{Binding PaneLength}")],
        XamlSnippet.WriteElement("SplitView.Pane", [], XamlSnippet.WriteElement("TextBlock", [("Text", "Folders")])),
        XamlSnippet.WriteElement("Grid", [("ColumnDefinitions", "Auto,*")],
            XamlSnippet.WriteElement("ui:PropertySizer",
            [
                ("AutomationProperties.Name", "Width of the folders"),
                ("Binding", "{Binding PaneLength}"),
                ("Minimum", "80"),
                ("Maximum", "280")
            ]),
            XamlSnippet.WriteElement("TextBlock", [("Grid.Column", "1"), ("Text", "Files")])));

    private static string WriteColumn(string property, (string Name, string Value) layout)
    {
        return XamlSnippet.WriteElement("ItemsControl", [layout, ("ItemsSource", "{Binding Properties}")],
            XamlSnippet.WriteElement("ItemsControl.ItemTemplate", [],
                XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "local:ProductProperty")],
                    XamlSnippet.WriteElement("TextBlock", [("Text", $"{{Binding {property}}}"), ("TextTrimming", "CharacterEllipsis")]))));
    }

    private static string FormatLength(double length)
    {
        return "pixel".ToQuantity((int)Math.Round(length));
    }

    partial void OnNameWidthChanged(double value)
    {
        ListOutput = $"Width of the names: {FormatLength(value)}";
    }

    partial void OnMessagesHeightChanged(double value)
    {
        HorizontalOutput = $"Height of the messages: {FormatLength(value)}";
    }

    partial void OnPaneLengthChanged(double value)
    {
        SplitViewOutput = $"Width of the pane: {FormatLength(value)}";
    }
}
