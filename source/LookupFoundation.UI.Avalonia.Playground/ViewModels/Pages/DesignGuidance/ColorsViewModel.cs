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
        CreateGroup("Text",
            "Colors for text on any surface, from primary text down to disabled text. Links use the accent text, and inverse text goes on an inverse surface.",
            CreateTextColor("TextFillColorPrimaryBrush"),
            CreateTextColor("TextFillColorSecondaryBrush"),
            CreateTextColor("TextFillColorTertiaryBrush"),
            CreateTextColor("TextFillColorDisabledBrush"),
            CreateTextColor("TextFillColorInverseBrush", "AcrylicBackgroundFillColorDefaultInverseBrush"),
            CreateTextColor("AccentTextFillColorPrimaryBrush"),
            CreateTextColor("AccentTextFillColorSecondaryBrush"),
            CreateTextColor("AccentTextFillColorTertiaryBrush"),
            CreateTextColor("AccentTextFillColorDisabledBrush")),
        CreateGroup("Text on fills",
            "Text and icons on a colored fill, like the label of an accent button or the icon of an info badge.",
            CreateTextColor("TextOnAccentFillColorPrimaryBrush", "AccentFillColorDefaultBrush"),
            CreateTextColor("TextOnAccentFillColorSecondaryBrush", "AccentFillColorDefaultBrush"),
            CreateTextColor("TextOnAccentFillColorDisabledBrush", "AccentFillColorDisabledBrush"),
            CreateTextColor("TextOnAccentFillColorSelectedTextBrush", "AccentFillColorSelectedTextBackgroundBrush")),
        CreateGroup("Accent colors",
            "The shades of the accent color. Avalonia takes the color from the operating system. Accent fills, accent text, and the focus ring take their colors from these shades.",
            CreateColor("SystemAccentColorDark3"),
            CreateColor("SystemAccentColorDark2"),
            CreateColor("SystemAccentColorDark1"),
            CreateColor("SystemAccentColor"),
            CreateColor("SystemAccentColorLight1"),
            CreateColor("SystemAccentColorLight2"),
            CreateColor("SystemAccentColorLight3")),
        CreateGroup("Accent fills",
            "Fills for accent buttons and for selected or checked controls. Default is the rest state. Secondary is for pointer-over. Tertiary is for pressed.",
            CreateColor("AccentFillColorDefaultBrush"),
            CreateColor("AccentFillColorSecondaryBrush"),
            CreateColor("AccentFillColorTertiaryBrush"),
            CreateColor("AccentFillColorDisabledBrush"),
            CreateColor("AccentFillColorSelectedTextBackgroundBrush")),
        CreateGroup("Control fills",
            "Fills for standard controls in each state. Extra fills cover toggles that are off and controls on top of an image.",
            CreateColor("ControlFillColorDefaultBrush"),
            CreateColor("ControlFillColorSecondaryBrush"),
            CreateColor("ControlFillColorTertiaryBrush"),
            CreateColor("ControlFillColorDisabledBrush"),
            CreateColor("ControlFillColorTransparentBrush"),
            CreateColor("ControlFillColorInputActiveBrush"),
            CreateColor("ControlSolidFillColorDefaultBrush"),
            CreateColor("ControlStrongFillColorDefaultBrush"),
            CreateColor("ControlStrongFillColorDisabledBrush"),
            CreateColor("ControlAltFillColorTransparentBrush"),
            CreateColor("ControlAltFillColorSecondaryBrush"),
            CreateColor("ControlAltFillColorTertiaryBrush"),
            CreateColor("ControlAltFillColorQuarternaryBrush"),
            CreateColor("ControlAltFillColorDisabledBrush"),
            CreateColor("ControlOnImageFillColorDefaultBrush"),
            CreateColor("ControlOnImageFillColorSecondaryBrush"),
            CreateColor("ControlOnImageFillColorTertiaryBrush"),
            CreateColor("ControlOnImageFillColorDisabledBrush")),
        CreateGroup("Subtle fills",
            "Subtle buttons and list items are transparent at rest. These fills appear under the pointer and when pressed.",
            CreateColor("SubtleFillColorTransparentBrush"),
            CreateColor("SubtleFillColorSecondaryBrush"),
            CreateColor("SubtleFillColorTertiaryBrush"),
            CreateColor("SubtleFillColorDisabledBrush")),
        CreateGroup("Strokes",
            "Borders for controls, cards, and surfaces. Elevation borders darken toward the bottom edge, and a focused text box draws its bottom edge in the accent. The group has dividers and the focus visual.",
            CreateColor("ControlStrokeColorDefaultBrush"),
            CreateColor("ControlStrokeColorSecondaryBrush"),
            CreateColor("ControlStrokeColorOnAccentDefaultBrush"),
            CreateColor("ControlStrokeColorOnAccentSecondaryBrush"),
            CreateColor("ControlStrokeColorOnAccentTertiaryBrush"),
            CreateColor("ControlStrokeColorOnAccentDisabledBrush"),
            CreateColor("ControlStrokeColorForStrongFillWhenOnImageBrush"),
            CreateColor("ControlStrongStrokeColorDefaultBrush"),
            CreateColor("ControlStrongStrokeColorDisabledBrush"),
            CreateColor("ControlElevationBorderBrush"),
            CreateColor("CircleElevationBorderBrush"),
            CreateColor("AccentControlElevationBorderBrush"),
            CreateColor("TextControlElevationBorderBrush"),
            CreateColor("TextControlElevationBorderBrushFocused"),
            CreateColor("CardStrokeColorDefaultBrush"),
            CreateColor("CardStrokeColorDefaultSolidBrush"),
            CreateColor("SurfaceStrokeColorDefaultBrush"),
            CreateColor("SurfaceStrokeColorFlyoutBrush"),
            CreateColor("SurfaceStrokeColorInverseBrush"),
            CreateColor("DividerStrokeColorDefaultBrush"),
            CreateColor("FocusStrokeColorOuterBrush"),
            CreateColor("FocusStrokeColorInnerBrush")),
        CreateGroup("Surfaces",
            "Backgrounds for windows, layers, cards, and flyouts. Smoke dims the page behind a dialog. An alternating panel tints every second row with PanelAlternatingColorSecondary.",
            CreateColor("SolidBackgroundFillColorBaseBrush"),
            CreateColor("ApplicationPageBackgroundThemeBrush"),
            CreateColor("SolidBackgroundFillColorBaseAltBrush"),
            CreateColor("SolidBackgroundFillColorSecondaryBrush"),
            CreateColor("SolidBackgroundFillColorTertiaryBrush"),
            CreateColor("SolidBackgroundFillColorQuarternaryBrush"),
            CreateColor("SolidBackgroundFillColorTransparentBrush"),
            CreateColor("LayerFillColorDefaultBrush"),
            CreateColor("LayerFillColorAltBrush"),
            CreateColor("LayerOnAcrylicFillColorDefaultBrush"),
            CreateColor("LayerOnAccentAcrylicFillColorDefaultBrush"),
            CreateColor("LayerOnMicaBaseAltFillColorDefaultBrush"),
            CreateColor("LayerOnMicaBaseAltFillColorSecondaryBrush"),
            CreateColor("LayerOnMicaBaseAltFillColorTertiaryBrush"),
            CreateColor("LayerOnMicaBaseAltFillColorTransparentBrush"),
            CreateColor("CardBackgroundFillColorDefaultBrush"),
            CreateColor("CardBackgroundFillColorSecondaryBrush"),
            CreateColor("AcrylicBackgroundFillColorDefaultBrush"),
            CreateColor("AcrylicBackgroundFillColorBaseBrush"),
            CreateColor("AcrylicInAppFillColorDefaultBrush"),
            CreateColor("AcrylicInAppFillColorBaseBrush"),
            CreateColor("AcrylicBackgroundFillColorDefaultInverseBrush"),
            CreateColor("AcrylicInAppFillColorDefaultInverseBrush"),
            CreateColor("AccentAcrylicBackgroundFillColorDefaultBrush"),
            CreateColor("AccentAcrylicBackgroundFillColorBaseBrush"),
            CreateColor("AccentAcrylicInAppFillColorDefaultBrush"),
            CreateColor("AccentAcrylicInAppFillColorBaseBrush"),
            CreateColor("SmokeFillColorDefaultBrush"),
            CreateColor("PanelAlternatingColorPrimary"),
            CreateColor("PanelAlternatingColorSecondary")),
        CreateGroup("Signals",
            "Status colors for attention, success, caution, critical, and neutral. Each has a fill for icons and badges and a background for bars and cards.",
            CreateColor("SystemFillColorAttentionBrush"),
            CreateColor("SystemFillColorAttentionBackgroundBrush"),
            CreateColor("SystemFillColorSolidAttentionBackgroundBrush"),
            CreateColor("SystemFillColorSuccessBrush"),
            CreateColor("SystemFillColorSuccessBackgroundBrush"),
            CreateColor("SystemFillColorCautionBrush"),
            CreateColor("SystemFillColorCautionBackgroundBrush"),
            CreateColor("SystemFillColorCriticalBrush"),
            CreateColor("SystemFillColorCriticalBackgroundBrush"),
            CreateColor("SystemFillColorNeutralBrush"),
            CreateColor("SystemFillColorNeutralBackgroundBrush"),
            CreateColor("SystemFillColorSolidNeutralBrush"),
            CreateColor("SystemFillColorSolidNeutralBackgroundBrush")),
        CreateGroup("Shadows",
            "Shadows under content dialogs, notifications, and a window that draws its own frame. Set BoxShadow of a border to one of them to give another surface the same shadow.",
            CreateColor("ContentDialogBoxShadows"),
            CreateColor("NotificationCardBoxShadows"),
            CreateColor("WindowDrawnDecorationsWindowBorderBoxShadow"))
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

    private static ColorGroup CreateGroup(string name, string description, params ColorResource[] colors)
    {
        return new ColorGroup { Name = name, Description = description, Colors = colors };
    }

    private static ColorResource CreateColor(string key)
    {
        return new ColorResource { Key = key };
    }

    private static ColorResource CreateTextColor(string key, string? fillKey = null)
    {
        return new ColorResource { Key = key, IsText = true, FillKey = fillKey };
    }
}
