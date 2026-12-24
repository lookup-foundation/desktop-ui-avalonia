using System.Globalization;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

/// <summary>
///     Represents the view model of the drawer page page: the options of the first example, the XAML of each example, and the state of the drawer.
/// </summary>
[UsedImplicitly]
public sealed partial class DrawerPageViewModel : ObservableObject
{
    /// <summary>
    ///     The width of the open drawer that the XAML omits.
    /// </summary>
    private const double DefaultDrawerLength = 320;

    /// <summary>
    ///     The width of the strip of icons of a closed compact drawer that the XAML omits.
    /// </summary>
    private const double DefaultCompactDrawerLength = 48;

    /// <summary>
    ///     The XAML of the styles of the drawer.
    /// </summary>
    /// <remarks>
    ///     The closed drawer hides the labels.
    ///     An entry fits the compact rail.
    ///     A drawer above or below the content lists the entries in a row.
    /// </remarks>
    private static readonly string DrawerStylesXaml = XamlSnippet.WriteElement("DrawerPage.Styles", [],
        XamlSnippet.WriteElement("Style", [("Selector", "DrawerPage[IsOpen=False] TextBlock.label")],
            XamlSnippet.WriteElement("Setter", [("Property", "IsVisible"), ("Value", "False")])),
        XamlSnippet.WriteElement("Style", [("Selector", "DrawerPage ListBoxItem")],
            XamlSnippet.WriteElement("Setter", [("Property", "MinWidth"), ("Value", "0")]),
            XamlSnippet.WriteElement("Setter", [("Property", "Padding"), ("Value", "14,0")])),
        XamlSnippet.WriteElement("Style", [("Selector", "DrawerPage[DrawerPlacement=Top] ListBox, DrawerPage[DrawerPlacement=Bottom] ListBox")],
            XamlSnippet.WriteElement("Setter", [("Property", "ItemsPanel")],
                XamlSnippet.WriteElement("ItemsPanelTemplate", [],
                    XamlSnippet.WriteElement("StackPanel",
                    [
                        ("Margin", "0,6,0,0"),
                        ("VerticalAlignment", "Top"),
                        ("Orientation", "Horizontal")
                    ])))));

    /// <summary>
    ///     Gets the XAML of the drawer with a header, a footer, and an icon of the pane button.
    /// </summary>
    public static string HeaderFooterXaml { get; } = XamlSnippet.WriteElement("DrawerPage",
        [
            ("DrawerLayoutBehavior", "Split"),
            ("DrawerLength", "200"),
            ("DrawerIcon", "{x:Static ui:Symbol.PanelLeft}"),
            ("IsOpen", "True")
        ],
        XamlSnippet.WriteElement("DrawerPage.DrawerIconTemplate", [],
            XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "ui:Symbol")],
                XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "{Binding}")]))),
        XamlSnippet.WriteElement("DrawerPage.DrawerHeader", [],
            XamlSnippet.WriteElement("TextBlock",
            [
                ("Theme", "{StaticResource BodyStrongTextBlockStyle}"),
                ("Margin", "16,12"),
                ("Text", "Mailboxes")
            ])),
        XamlSnippet.WriteElement("DrawerPage.Drawer", [],
            XamlSnippet.WriteElement("ListBox", [("SelectedIndex", "0")],
                XamlSnippet.WriteElement("ListBoxItem", [("Content", "Inbox")]),
                XamlSnippet.WriteElement("ListBoxItem", [("Content", "Sent")]),
                XamlSnippet.WriteElement("ListBoxItem", [("Content", "Drafts")]))),
        XamlSnippet.WriteElement("DrawerPage.DrawerFooter", [],
            XamlSnippet.WriteElement("Button", [("Margin", "12"), ("Content", "Add a mailbox")])),
        XamlSnippet.WriteElement("ContentPage", [("Header", "Inbox")],
            XamlSnippet.WriteElement("TextBlock", [("Margin", "16"), ("Text", "No new messages")])));

    /// <summary>
    ///     Gets the layouts the drawer offers.
    /// </summary>
    public IReadOnlyList<DrawerLayoutBehavior> LayoutBehaviors { get; } =
        [DrawerLayoutBehavior.Overlay, DrawerLayoutBehavior.Split, DrawerLayoutBehavior.CompactOverlay, DrawerLayoutBehavior.CompactInline];

    /// <summary>
    ///     Gets the behaviors the drawer offers.
    /// </summary>
    public IReadOnlyList<DrawerBehavior> Behaviors { get; } = [DrawerBehavior.Auto, DrawerBehavior.Flyout, DrawerBehavior.Locked, DrawerBehavior.Disabled];

    /// <summary>
    ///     Gets the sides the drawer can take.
    /// </summary>
    public IReadOnlyList<DrawerPlacement> Placements { get; } = [DrawerPlacement.Left, DrawerPlacement.Right, DrawerPlacement.Top, DrawerPlacement.Bottom];

    /// <summary>
    ///     Gets the titles of the sections the drawer lists, in the order of the list.
    /// </summary>
    public IReadOnlyList<string> SectionTitles { get; } = ["Home", "Mail", "Calendar", "Settings"];

    /// <summary>
    ///     Gets or sets how the drawer shares the space with the content.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DrawerXaml))]
    public partial DrawerLayoutBehavior LayoutBehavior { get; set; } = DrawerLayoutBehavior.CompactInline;

    /// <summary>
    ///     Gets or sets how the drawer opens.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DrawerXaml), nameof(CanToggleDrawer))]
    public partial DrawerBehavior Behavior { get; set; } = DrawerBehavior.Auto;

    /// <summary>
    ///     Gets a value indicating whether the drawer opens and closes with the behavior.
    /// </summary>
    /// <remarks>
    ///     A locked drawer is always open.
    ///     A disabled drawer is always closed.
    /// </remarks>
    public bool CanToggleDrawer => Behavior is DrawerBehavior.Auto or DrawerBehavior.Flyout;

    /// <summary>
    ///     Gets or sets the side of the drawer.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DrawerXaml))]
    public partial DrawerPlacement Placement { get; set; } = DrawerPlacement.Left;

    /// <summary>
    ///     Gets or sets the width of the open drawer, in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DrawerXaml))]
    public partial double DrawerLength { get; set; } = 200;

    /// <summary>
    ///     Gets or sets the width of the strip of icons of a closed compact drawer, in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DrawerXaml))]
    public partial double CompactDrawerLength { get; set; } = DefaultCompactDrawerLength;

    /// <summary>
    ///     Gets or sets the width of the drawer page below which the drawer opens over the content, in pixels.
    /// </summary>
    /// <remarks>A value of 0 never switches the layout.</remarks>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DrawerXaml))]
    public partial double DrawerBreakpointLength { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether a swipe opens and closes the drawer.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DrawerXaml))]
    public partial bool IsGestureEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the drawer is open.
    /// </summary>
    /// <remarks>
    ///     The pane button, a click outside an overlay drawer, and the behavior change the value.
    ///     The drawer writes the value back.
    /// </remarks>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DrawerXaml))]
    public partial bool IsOpen { get; set; } = true;

    /// <summary>
    ///     Gets or sets the position of the section selected in the drawer.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedSectionTitle))]
    public partial int SelectedSectionIndex { get; set; }

    /// <summary>
    ///     Gets the title of the section selected in the drawer: the text that the content page shows as its header.
    /// </summary>
    public string SelectedSectionTitle => SelectedSectionIndex >= 0 ? SectionTitles[SelectedSectionIndex] : string.Empty;

    /// <summary>
    ///     Gets the XAML of the drawer page with the current options.
    /// </summary>
    public string DrawerXaml => XamlSnippet.WriteElement("DrawerPage",
        [
            XamlSnippet.Attribute("DrawerLayoutBehavior", LayoutBehavior, DrawerLayoutBehavior.Overlay),
            XamlSnippet.Attribute("DrawerBehavior", Behavior, DrawerBehavior.Auto),
            XamlSnippet.Attribute("DrawerPlacement", Placement, DrawerPlacement.Left),
            XamlSnippet.Attribute("DrawerLength", DrawerLength, DefaultDrawerLength),
            XamlSnippet.Attribute("CompactDrawerLength", CompactDrawerLength, DefaultCompactDrawerLength),
            ("DrawerBreakpointLength", DrawerBreakpointLength > 0 ? DrawerBreakpointLength.ToString(CultureInfo.InvariantCulture) : null),
            XamlSnippet.Attribute("IsGestureEnabled", IsGestureEnabled, defaultValue: true),
            XamlSnippet.Attribute("IsOpen", IsOpen, defaultValue: false)
        ],
        DrawerStylesXaml,
        XamlSnippet.WriteElement("DrawerPage.Drawer", [],
            XamlSnippet.WriteElement("ListBox", [("SelectedIndex", "{Binding SelectedSectionIndex}")],
                SectionTitles.Select(WriteSectionItem))),
        XamlSnippet.WriteElement("ContentPage", [("Header", "{Binding SelectedSectionTitle}")],
            XamlSnippet.WriteElement("TextBlock", [("Margin", "16"), ("Text", "{Binding SelectedSectionTitle}")])));

    /// <summary>
    ///     Writes the XAML of the list box item of a section, with the icon and the title of the section.
    /// </summary>
    /// <param name="title">The title of the section and the name of its icon.</param>
    /// <returns>The XAML of the item.</returns>
    private static string WriteSectionItem(string title)
    {
        return XamlSnippet.WriteElement("ListBoxItem", [],
            XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "16")],
                $"{XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", title)])}\n{XamlSnippet.WriteElement("TextBlock", [("Classes", "label"), ("Text", title)])}"));
    }
}
