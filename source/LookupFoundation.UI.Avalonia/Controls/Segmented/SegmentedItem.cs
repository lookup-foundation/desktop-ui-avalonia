// Portions of this file derive from the Windows Community Toolkit (https://github.com/CommunityToolkit/Windows), copyright .NET Foundation and Contributors, licensed under the MIT license.
// See THIRD-PARTY-NOTICES.md in the repository root.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Layout;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a segment of a <see cref="Segmented" /> control.
/// </summary>
/// <remarks>
///     The segment shows <see cref="Icon" /> to the left of its content, or above it when the <see cref="Segmented" /> control is vertical.
///     A segment with only an icon or only content shows only that part.
///     The segment draws its selected fill itself only when the <see cref="Segmented" /> control that hosts it has no selection indicator in its template.
/// </remarks>
[PseudoClasses(IconLeftPseudoClass, IconTopPseudoClass, IconOnlyPseudoClass, ContentOnlyPseudoClass, VerticalPseudoClass, SelectionIndicatorPseudoClass)]
[PublicAPI]
public sealed partial class SegmentedItem : ListBoxItem
{
    /// <summary>
    ///     The pseudo-class that a segment takes when it shows its icon to the left of its content.
    /// </summary>
    private const string IconLeftPseudoClass = ":icon-left";

    /// <summary>
    ///     The pseudo-class that a segment takes when it shows its icon above its content.
    /// </summary>
    private const string IconTopPseudoClass = ":icon-top";

    /// <summary>
    ///     The pseudo-class that a segment takes when it shows only an icon.
    /// </summary>
    private const string IconOnlyPseudoClass = ":icon-only";

    /// <summary>
    ///     The pseudo-class that a segment takes when it has no icon.
    /// </summary>
    private const string ContentOnlyPseudoClass = ":content-only";

    /// <summary>
    ///     The pseudo-class that a segment takes when its control arranges the segments vertically.
    /// </summary>
    private const string VerticalPseudoClass = ":vertical";

    /// <summary>
    ///     The pseudo-class that a segment takes when its control draws the selected fill in place of the segment.
    /// </summary>
    private const string SelectionIndicatorPseudoClass = ":selection-indicator";

    /// <summary>
    ///     A value indicating whether the control arranges the segments vertically.
    /// </summary>
    private bool _isVertical;

    /// <summary>
    ///     Initializes a new instance of the <see cref="SegmentedItem" /> class.
    /// </summary>
    public SegmentedItem()
    {
        UpdateContentState();
    }

    /// <summary>
    ///     Gets or sets the icon that the segment shows next to its content.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the segment shows only the content.</value>
    [GeneratedStyledProperty]
    public partial IconElement? Icon { get; set; }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IconProperty || change.Property == ContentProperty)
        {
            UpdateContentState();
        }
        else if ((change.Property == BoundsProperty || change.Property == IsVisibleProperty) && IsSelected && ItemsControl.ItemsControlFromItemContainer(this) is Segmented segmented)
        {
            // A panel of the same total size arranges its segments without arranging the control that places the selected fill
            segmented.InvalidateArrange();
        }
    }

    internal void UpdateOrientation(Orientation orientation)
    {
        _isVertical = orientation == Orientation.Vertical;
        PseudoClasses.Set(VerticalPseudoClass, _isVertical);
        UpdateContentState();
    }

    internal void UpdateSelectionIndicator(bool hasSelectionIndicator)
    {
        PseudoClasses.Set(SelectionIndicatorPseudoClass, hasSelectionIndicator);
    }

    private void UpdateContentState()
    {
        var hasIcon = Icon is not null;
        var hasContent = Content is not (null or string { Length: 0 });

        PseudoClasses.Set(IconLeftPseudoClass, hasIcon && hasContent && !_isVertical);
        PseudoClasses.Set(IconTopPseudoClass, hasIcon && hasContent && _isVertical);
        PseudoClasses.Set(IconOnlyPseudoClass, hasIcon && !hasContent);
        PseudoClasses.Set(ContentOnlyPseudoClass, !hasIcon);
    }
}
