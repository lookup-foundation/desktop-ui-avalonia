using CommunityToolkit.Mvvm.ComponentModel;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.DesignGuidance;

/// <summary>
///     Represents the view model of the colors page: the colors, the brushes, and the shadows of the theme and the library in groups by purpose, and a filter by key.
/// </summary>
[UsedImplicitly]
public sealed partial class ColorsViewModel : ObservableObject
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ColorsViewModel" /> class.
    /// </summary>
    public ColorsViewModel()
    {
        FilteredGroups = Groups;
    }

    /// <summary>
    ///     Gets every group of colors, brushes, and shadows the page lists.
    /// </summary>
    public static IReadOnlyList<ColorGroup> Groups { get; } =
    [
        Group("Text",
            "Colors for text on any surface, from primary text down to disabled text. Links use the accent text, and inverse text goes on an inverse surface.",
            Text("TextFillColorPrimaryBrush"),
            Text("TextFillColorSecondaryBrush"),
            Text("TextFillColorTertiaryBrush"),
            Text("TextFillColorDisabledBrush"),
            TextOn("TextFillColorInverseBrush", "AcrylicBackgroundFillColorDefaultInverseBrush"),
            Text("AccentTextFillColorPrimaryBrush"),
            Text("AccentTextFillColorSecondaryBrush"),
            Text("AccentTextFillColorTertiaryBrush"),
            Text("AccentTextFillColorDisabledBrush")),
        Group("Text on fills",
            "Text and icons on a colored fill, like the label of an accent button or the icon of an info badge.",
            TextOn("TextOnAccentFillColorPrimaryBrush", "AccentFillColorDefaultBrush"),
            TextOn("TextOnAccentFillColorSecondaryBrush", "AccentFillColorDefaultBrush"),
            TextOn("TextOnAccentFillColorDisabledBrush", "AccentFillColorDisabledBrush"),
            TextOn("TextOnAccentFillColorSelectedTextBrush", "AccentFillColorSelectedTextBackgroundBrush")),
        Group("Accent colors",
            "The shades of the accent color. Avalonia takes the color from the operating system. Accent fills, accent text, and the focus ring take their colors from these shades.",
            Resource("SystemAccentColorDark3"),
            Resource("SystemAccentColorDark2"),
            Resource("SystemAccentColorDark1"),
            Resource("SystemAccentColor"),
            Resource("SystemAccentColorLight1"),
            Resource("SystemAccentColorLight2"),
            Resource("SystemAccentColorLight3")),
        Group("Accent fills",
            "Fills for accent buttons and for selected or checked controls. Default is the rest state. Secondary is for pointer-over. Tertiary is for pressed.",
            Resource("AccentFillColorDefaultBrush"),
            Resource("AccentFillColorSecondaryBrush"),
            Resource("AccentFillColorTertiaryBrush"),
            Resource("AccentFillColorDisabledBrush"),
            Resource("AccentFillColorSelectedTextBackgroundBrush")),
        Group("Control fills",
            "Fills for standard controls in each state. Extra fills cover toggles that are off and controls on top of an image.",
            Resource("ControlFillColorDefaultBrush"),
            Resource("ControlFillColorSecondaryBrush"),
            Resource("ControlFillColorTertiaryBrush"),
            Resource("ControlFillColorDisabledBrush"),
            Resource("ControlFillColorTransparentBrush"),
            Resource("ControlFillColorInputActiveBrush"),
            Resource("ControlSolidFillColorDefaultBrush"),
            Resource("ControlStrongFillColorDefaultBrush"),
            Resource("ControlStrongFillColorDisabledBrush"),
            Resource("ControlAltFillColorTransparentBrush"),
            Resource("ControlAltFillColorSecondaryBrush"),
            Resource("ControlAltFillColorTertiaryBrush"),
            Resource("ControlAltFillColorQuarternaryBrush"),
            Resource("ControlAltFillColorDisabledBrush"),
            Resource("ControlOnImageFillColorDefaultBrush"),
            Resource("ControlOnImageFillColorSecondaryBrush"),
            Resource("ControlOnImageFillColorTertiaryBrush"),
            Resource("ControlOnImageFillColorDisabledBrush")),
        Group("Subtle fills",
            "Subtle buttons and list items are transparent at rest. These fills appear under the pointer and when pressed.",
            Resource("SubtleFillColorTransparentBrush"),
            Resource("SubtleFillColorSecondaryBrush"),
            Resource("SubtleFillColorTertiaryBrush"),
            Resource("SubtleFillColorDisabledBrush")),
        Group("Strokes",
            "Borders for controls, cards, and surfaces. Elevation borders darken toward the bottom edge, and a focused text box draws its bottom edge in the accent. The group has dividers and the focus visual.",
            Resource("ControlStrokeColorDefaultBrush"),
            Resource("ControlStrokeColorSecondaryBrush"),
            Resource("ControlStrokeColorOnAccentDefaultBrush"),
            Resource("ControlStrokeColorOnAccentSecondaryBrush"),
            Resource("ControlStrokeColorOnAccentTertiaryBrush"),
            Resource("ControlStrokeColorOnAccentDisabledBrush"),
            Resource("ControlStrokeColorForStrongFillWhenOnImageBrush"),
            Resource("ControlStrongStrokeColorDefaultBrush"),
            Resource("ControlStrongStrokeColorDisabledBrush"),
            Resource("ControlElevationBorderBrush"),
            Resource("CircleElevationBorderBrush"),
            Resource("AccentControlElevationBorderBrush"),
            Resource("TextControlElevationBorderBrush"),
            Resource("TextControlElevationBorderBrushFocused"),
            Resource("CardStrokeColorDefaultBrush"),
            Resource("CardStrokeColorDefaultSolidBrush"),
            Resource("SurfaceStrokeColorDefaultBrush"),
            Resource("SurfaceStrokeColorFlyoutBrush"),
            Resource("SurfaceStrokeColorInverseBrush"),
            Resource("DividerStrokeColorDefaultBrush"),
            Resource("FocusStrokeColorOuterBrush"),
            Resource("FocusStrokeColorInnerBrush")),
        Group("Surfaces",
            "Backgrounds for windows, layers, cards, and flyouts. Smoke dims the page behind a dialog. An alternating panel tints every second row with PanelAlternatingColorSecondary.",
            Resource("SolidBackgroundFillColorBaseBrush"),
            Resource("ApplicationPageBackgroundThemeBrush"),
            Resource("SolidBackgroundFillColorBaseAltBrush"),
            Resource("SolidBackgroundFillColorSecondaryBrush"),
            Resource("SolidBackgroundFillColorTertiaryBrush"),
            Resource("SolidBackgroundFillColorQuarternaryBrush"),
            Resource("SolidBackgroundFillColorTransparentBrush"),
            Resource("LayerFillColorDefaultBrush"),
            Resource("LayerFillColorAltBrush"),
            Resource("LayerOnAcrylicFillColorDefaultBrush"),
            Resource("LayerOnAccentAcrylicFillColorDefaultBrush"),
            Resource("LayerOnMicaBaseAltFillColorDefaultBrush"),
            Resource("LayerOnMicaBaseAltFillColorSecondaryBrush"),
            Resource("LayerOnMicaBaseAltFillColorTertiaryBrush"),
            Resource("LayerOnMicaBaseAltFillColorTransparentBrush"),
            Resource("CardBackgroundFillColorDefaultBrush"),
            Resource("CardBackgroundFillColorSecondaryBrush"),
            Resource("AcrylicBackgroundFillColorDefaultBrush"),
            Resource("AcrylicBackgroundFillColorBaseBrush"),
            Resource("AcrylicInAppFillColorDefaultBrush"),
            Resource("AcrylicInAppFillColorBaseBrush"),
            Resource("AcrylicBackgroundFillColorDefaultInverseBrush"),
            Resource("AcrylicInAppFillColorDefaultInverseBrush"),
            Resource("AccentAcrylicBackgroundFillColorDefaultBrush"),
            Resource("AccentAcrylicBackgroundFillColorBaseBrush"),
            Resource("AccentAcrylicInAppFillColorDefaultBrush"),
            Resource("AccentAcrylicInAppFillColorBaseBrush"),
            Resource("SmokeFillColorDefaultBrush"),
            Resource("PanelAlternatingColorPrimary"),
            Resource("PanelAlternatingColorSecondary")),
        Group("Signals",
            "Status colors for attention, success, caution, critical, and neutral. Each has a fill for icons and badges and a background for bars and cards.",
            Resource("SystemFillColorAttentionBrush"),
            Resource("SystemFillColorAttentionBackgroundBrush"),
            Resource("SystemFillColorSolidAttentionBackgroundBrush"),
            Resource("SystemFillColorSuccessBrush"),
            Resource("SystemFillColorSuccessBackgroundBrush"),
            Resource("SystemFillColorCautionBrush"),
            Resource("SystemFillColorCautionBackgroundBrush"),
            Resource("SystemFillColorCriticalBrush"),
            Resource("SystemFillColorCriticalBackgroundBrush"),
            Resource("SystemFillColorNeutralBrush"),
            Resource("SystemFillColorNeutralBackgroundBrush"),
            Resource("SystemFillColorSolidNeutralBrush"),
            Resource("SystemFillColorSolidNeutralBackgroundBrush")),
        Group("Shadows",
            "Shadows under content dialogs, notifications, and a window that draws its own frame. Set BoxShadow of a border to one of them to give your own surface the same shadow.",
            Resource("ContentDialogBoxShadows"),
            Resource("NotificationCardBoxShadows"),
            Resource("WindowDrawnDecorationsWindowBorderBoxShadow"))
    ];

    /// <summary>
    ///     Gets the number of resources the page lists.
    /// </summary>
    public static int ColorCount { get; } = Groups.Sum(group => group.Colors.Count);

    /// <summary>
    ///     Gets or sets the text that filters the resource keys.
    /// </summary>
    /// <remarks>The filter ignores the case and the spaces of the text: <c>accent fill</c> matches <c>AccentFillColorDefaultBrush</c>.</remarks>
    [ObservableProperty]
    public partial string SearchText { get; set; } = string.Empty;

    /// <summary>
    ///     Gets the groups with the resources whose keys contain <see cref="SearchText" />, without the groups that have no match.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MatchCount))]
    public partial IReadOnlyList<ColorGroup> FilteredGroups { get; private set; }

    /// <summary>
    ///     Gets the number of resources that match <see cref="SearchText" />.
    /// </summary>
    public int MatchCount => FilteredGroups.Sum(group => group.Colors.Count);

    partial void OnSearchTextChanged(string value)
    {
        var searchTerm = value.Replace(" ", string.Empty, StringComparison.Ordinal);
        if (searchTerm.Length == 0)
        {
            FilteredGroups = Groups;

            return;
        }

        FilteredGroups = Groups
            .Select(group => group with { Colors = group.Colors.Where(color => color.Key.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ToArray() })
            .Where(group => group.Colors.Count > 0)
            .ToArray();
    }

    private static ColorGroup Group(string name, string description, params ColorResource[] colors)
    {
        return new ColorGroup { Name = name, Description = description, Colors = colors };
    }

    private static ColorResource Resource(string key)
    {
        return new ColorResource { Key = key };
    }

    private static ColorResource Text(string key)
    {
        return new ColorResource { Key = key, IsText = true };
    }

    private static ColorResource TextOn(string key, string fillKey)
    {
        return new ColorResource { Key = key, IsText = true, FillKey = fillKey };
    }
}
