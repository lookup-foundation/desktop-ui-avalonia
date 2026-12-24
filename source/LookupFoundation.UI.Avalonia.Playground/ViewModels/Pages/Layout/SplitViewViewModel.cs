using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

/// <summary>
///     Represents the view model of the split view page: the options of the pane, the selected section, and the XAML they produce.
/// </summary>
[UsedImplicitly]
public sealed partial class SplitViewViewModel : ObservableObject
{
    /// <summary>
    ///     The width of the open pane that the theme sets and the XAML omits.
    /// </summary>
    private const double DefaultOpenPaneLength = 320;

    /// <summary>
    ///     The width of the compact pane that the theme sets and the XAML omits.
    /// </summary>
    private const double DefaultCompactPaneLength = 48;

    /// <summary>
    ///     The XAML of the styles of the split view.
    /// </summary>
    /// <remarks>
    ///     The closed pane hides the labels.
    ///     An entry fits the compact strip.
    ///     A pane above or below the content lists the entries in a row.
    /// </remarks>
    private const string SplitViewStylesXaml = """
                                               <SplitView.Styles>
                                                   <Style Selector="SplitView[IsPaneOpen=False] TextBlock.label">
                                                       <Setter Property="IsVisible" Value="False" />
                                                   </Style>
                                                   <Style Selector="SplitView ListBoxItem">
                                                       <Setter Property="MinWidth" Value="0" />
                                                       <Setter Property="Padding" Value="14,0" />
                                                   </Style>
                                                   <Style Selector="SplitView[PanePlacement=Top] ListBox, SplitView[PanePlacement=Bottom] ListBox">
                                                       <Setter Property="ItemsPanel">
                                                           <ItemsPanelTemplate>
                                                               <StackPanel VerticalAlignment="Top" Orientation="Horizontal" />
                                                           </ItemsPanelTemplate>
                                                       </Setter>
                                                   </Style>
                                               </SplitView.Styles>
                                               """;

    /// <summary>
    ///     Gets the display modes the example offers.
    /// </summary>
    public IReadOnlyList<SplitViewDisplayMode> DisplayModes { get; } =
        [SplitViewDisplayMode.Inline, SplitViewDisplayMode.CompactInline, SplitViewDisplayMode.Overlay, SplitViewDisplayMode.CompactOverlay];

    /// <summary>
    ///     Gets the sides the pane can take.
    /// </summary>
    public IReadOnlyList<SplitViewPanePlacement> PanePlacements { get; } =
        [SplitViewPanePlacement.Left, SplitViewPanePlacement.Right, SplitViewPanePlacement.Top, SplitViewPanePlacement.Bottom];

    /// <summary>
    ///     Gets the titles of the sections the pane lists, in the order of the list.
    /// </summary>
    public IReadOnlyList<string> SectionTitles { get; } = ["Home", "Mail", "Calendar", "Settings"];

    /// <summary>
    ///     Gets or sets how the pane shares the space with the content.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SplitViewXaml))]
    public partial SplitViewDisplayMode DisplayMode { get; set; } = SplitViewDisplayMode.CompactInline;

    /// <summary>
    ///     Gets or sets a value indicating whether the pane is open.
    /// </summary>
    /// <remarks>When a click outside an overlay pane closes the pane, the split view writes the change back.</remarks>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SplitViewXaml))]
    public partial bool IsPaneOpen { get; set; } = true;

    /// <summary>
    ///     Gets or sets the side of the pane.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SplitViewXaml))]
    public partial SplitViewPanePlacement PanePlacement { get; set; } = SplitViewPanePlacement.Left;

    /// <summary>
    ///     Gets or sets the width of the open pane, in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SplitViewXaml))]
    public partial double OpenPaneLength { get; set; } = 200;

    /// <summary>
    ///     Gets or sets the width of the closed pane in a compact display mode, in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SplitViewXaml))]
    public partial double CompactPaneLength { get; set; } = DefaultCompactPaneLength;

    /// <summary>
    ///     Gets or sets a value indicating whether an overlay pane dims the content behind it.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SplitViewXaml))]
    public partial bool UseLightDismissOverlayMode { get; set; }

    /// <summary>
    ///     Gets or sets the position of the section selected in the pane.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedSectionTitle))]
    public partial int SelectedSectionIndex { get; set; }

    /// <summary>
    ///     Gets the title of the section selected in the pane: the text that the content shows.
    /// </summary>
    public string SelectedSectionTitle => SelectedSectionIndex >= 0 ? SectionTitles[SelectedSectionIndex] : string.Empty;

    /// <summary>
    ///     Gets the XAML of the split view with the current options.
    /// </summary>
    public string SplitViewXaml => XamlSnippet.WriteElement("SplitView",
        [
            XamlSnippet.Attribute("DisplayMode", DisplayMode, SplitViewDisplayMode.Overlay),
            XamlSnippet.Attribute("IsPaneOpen", IsPaneOpen, defaultValue: false),
            XamlSnippet.Attribute("PanePlacement", PanePlacement, SplitViewPanePlacement.Left),
            XamlSnippet.Attribute("OpenPaneLength", OpenPaneLength, DefaultOpenPaneLength),
            XamlSnippet.Attribute("CompactPaneLength", CompactPaneLength, DefaultCompactPaneLength),
            XamlSnippet.Attribute("UseLightDismissOverlayMode", UseLightDismissOverlayMode, defaultValue: false)
        ],
        SplitViewStylesXaml,
        XamlSnippet.WriteElement("SplitView.Pane", [],
            XamlSnippet.WriteElement("ListBox", [("SelectedIndex", "{Binding SelectedSectionIndex}")],
                SectionTitles.Select(WriteSectionItem))),
        XamlSnippet.WriteElement("TextBlock", [("Margin", "16"), ("Text", "{Binding SelectedSectionTitle}")]));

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
