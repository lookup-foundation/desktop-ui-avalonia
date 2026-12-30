using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.StatusAndInfo;

/// <summary>
///     Represents the view model of the tooltip page: the options of each example, the XAML they produce, and the file the rich tooltip describes.
/// </summary>
[UsedImplicitly]
public sealed partial class ToolTipViewModel : ObservableObject
{
    /// <summary>
    ///     The time, in milliseconds, that the pointer rests on a control before its tooltip opens by default.
    /// </summary>
    private const int DefaultShowDelay = 400;

    /// <summary>
    ///     Gets the placements the button example offers.
    /// </summary>
    public IReadOnlyList<PlacementMode> Placements { get; } = [PlacementMode.Pointer, PlacementMode.Top, PlacementMode.Bottom, PlacementMode.Left, PlacementMode.Right];

    /// <summary>
    ///     Gets the delays the button example offers, in milliseconds.
    /// </summary>
    public IReadOnlyList<int> ShowDelays { get; } = [0, DefaultShowDelay, 1000];

    /// <summary>
    ///     Gets the file the rich content example describes.
    /// </summary>
    public FileEntry File { get; } = SampleFaker.Create().File("docx");

    /// <summary>
    ///     Gets or sets the text of the tooltip of the button example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ButtonXaml))]
    public partial string Tip { get; set; } = "Save (Ctrl+S)";

    /// <summary>
    ///     Gets or sets where the tooltip of the button example opens: at the pointer or next to the button.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ButtonXaml))]
    public partial PlacementMode Placement { get; set; } = PlacementMode.Pointer;

    /// <summary>
    ///     Gets or sets the time, in milliseconds, that the pointer rests on the button before its tooltip opens.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ButtonXaml))]
    public partial int ShowDelay { get; set; } = DefaultShowDelay;

    /// <summary>
    ///     Gets or sets a value indicating whether the disabled button shows its tooltip.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DisabledXaml))]
    public partial bool IsShownOnDisabled { get; set; } = true;

    /// <summary>
    ///     Gets the XAML of the button example with the current options.
    /// </summary>
    public string ButtonXaml => XamlSnippet.WriteElement("Button",
        [
            ("ToolTip.Tip", string.IsNullOrEmpty(Tip) ? null : Tip),
            XamlSnippet.Attribute("ToolTip.Placement", Placement, PlacementMode.Pointer),
            XamlSnippet.Attribute("ToolTip.ShowDelay", ShowDelay, DefaultShowDelay)
        ],
        content: XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Save")]));

    /// <summary>
    ///     Gets the XAML of the rich content example with the name and the details of the file it shows.
    /// </summary>
    public string RichXaml
    {
        get
        {
            var tip = XamlSnippet.WriteElement("StackPanel", [("Spacing", "2")],
                $"""
                 {XamlSnippet.WriteElement("TextBlock", [("Theme", "{StaticResource BodyStrongTextBlockStyle}"), ("Text", File.Name)])}
                 {XamlSnippet.WriteElement("TextBlock", [("Text", File.Details)])}
                 """);

            return XamlSnippet.WriteElement("StackPanel",
                [("Background", "Transparent"), ("Orientation", "Horizontal"), ("Spacing", "12")],
                $"""
                 {XamlSnippet.WriteElement("ToolTip.Tip", [], tip)}
                 {XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Document"), ("FontSize", "24")])}
                 {XamlSnippet.WriteElement("TextBlock", [("VerticalAlignment", "Center"), ("Text", File.Name)])}
                 """);
        }
    }

    /// <summary>
    ///     Gets the XAML of the disabled button example with the current option.
    /// </summary>
    public string DisabledXaml => XamlSnippet.WriteElement("Button",
    [
        ("Content", "Delete"),
        ("IsEnabled", "False"),
        ("ToolTip.Tip", "The file is shared. Ask the owner to delete it."),
        XamlSnippet.Attribute("ToolTip.ShowOnDisabled", IsShownOnDisabled, defaultValue: false)
    ]);

    /// <summary>
    ///     Gets the XAML of the button whose tooltip has a long text.
    /// </summary>
    public string LongTextXaml { get; } = XamlSnippet.WriteElement("Button", [("Content", "Save"), ("ToolTip.Tip", "Save the document under its current name. Use Save as to make a copy under a new name.")]);
}
