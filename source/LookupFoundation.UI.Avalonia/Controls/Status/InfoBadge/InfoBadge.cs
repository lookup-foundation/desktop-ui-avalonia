using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using LookupFoundation.UI.Avalonia.Icons;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a small badge that draws attention to another element with a dot, a number, or an icon.
/// </summary>
/// <remarks>
///     <para>
///         The badge shows <see cref="Value" /> when it is 0 or greater, otherwise <see cref="Icon" /> when it is set, otherwise a dot.
///         The theme draws a dot of 4 by 4 pixels and a badge at most 16 pixels high with the number in SemiBold at 12 pixels.
///         The <c>InfoBadgeValueFontSize</c> and <c>InfoBadgeValueFontWeight</c> resources set the size and the weight of the number.
///     </para>
///     <para>
///         The badge is never narrower than it is high.
///         Unless <see cref="TemplatedControl.CornerRadius" /> is set, the corner radius is half the height of the badge.
///     </para>
///     <para>
///         The badge does not position itself: an application places it over the element that it marks, such as in the same grid cell with an alignment.
///     </para>
/// </remarks>
[PseudoClasses(DotPseudoClass, ValuePseudoClass, IconPseudoClass, FontIconPseudoClass)]
[PublicAPI]
public partial class InfoBadge : TemplatedControl
{
    /// <summary>
    ///     The pseudo-class that a badge takes when it shows a dot.
    /// </summary>
    private const string DotPseudoClass = ":dot";

    /// <summary>
    ///     The pseudo-class that a badge takes when it shows a number.
    /// </summary>
    private const string ValuePseudoClass = ":value";

    /// <summary>
    ///     The pseudo-class that a badge takes when it shows an icon other than a <see cref="FontIcon" />.
    /// </summary>
    private const string IconPseudoClass = ":icon";

    /// <summary>
    ///     The pseudo-class that a badge takes when it shows a <see cref="FontIcon" />.
    /// </summary>
    private const string FontIconPseudoClass = ":font-icon";

    /// <summary>
    ///     The value of <see cref="Value" /> that shows no number.
    /// </summary>
    public const int NoValue = -1;

    /// <summary>
    ///     Initializes a new instance of the <see cref="InfoBadge" /> class.
    /// </summary>
    public InfoBadge()
    {
        TemplateSettings = new InfoBadgeTemplateSettings();
        UpdateDisplayKind();
    }

    /// <summary>
    ///     Gets or sets the number the badge shows.
    /// </summary>
    /// <value>Defaults to <see cref="NoValue" />: the badge shows no number.</value>
    /// <exception cref="ArgumentException">The assigned value is less than <see cref="NoValue" />.</exception>
    [GeneratedStyledProperty(DefaultValue = NoValue, ValidateMethodName = nameof(IsValidValue))]
    public partial int Value { get; set; }

    /// <summary>
    ///     Gets or sets the icon that the badge shows when <see cref="Value" /> shows no number.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the badge shows a dot.</value>
    /// <remarks>
    ///     A <see cref="FontIcon" /> fills the height of the badge less 2 pixels at the bottom, as WinUI 3 draws a font icon.
    ///     Any other icon has an inset of 4 pixels on each side, as WinUI 3 draws a symbol icon.
    /// </remarks>
    [GeneratedStyledProperty]
    public partial IconElement? Icon { get; set; }

    /// <summary>
    ///     Gets the values to which the template of the badge binds.
    /// </summary>
    [GeneratedDirectProperty]
    public partial InfoBadgeTemplateSettings TemplateSettings { get; private set; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(InfoBadge);

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var desiredSize = base.MeasureOverride(availableSize);

        return desiredSize.Width < desiredSize.Height ? new Size(desiredSize.Height, desiredSize.Height) : desiredSize;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ValueProperty || change.Property == IconProperty)
        {
            UpdateDisplayKind();
        }
        else if (change.Property == BoundsProperty || change.Property == CornerRadiusProperty)
        {
            UpdateCornerRadius();
        }
    }

    private void UpdateDisplayKind()
    {
        var showsValue = Value >= 0;
        var showsIcon = !showsValue && Icon is not null;

        PseudoClasses.Set(ValuePseudoClass, showsValue);
        PseudoClasses.Set(FontIconPseudoClass, showsIcon && Icon is FontIcon);
        PseudoClasses.Set(IconPseudoClass, showsIcon && Icon is not FontIcon);
        PseudoClasses.Set(DotPseudoClass, !showsValue && !showsIcon);
    }

    private void UpdateCornerRadius()
    {
        if (IsSet(CornerRadiusProperty))
        {
            TemplateSettings.InfoBadgeCornerRadius = CornerRadius;
            return;
        }

        TemplateSettings.InfoBadgeCornerRadius = new CornerRadius(Bounds.Height / 2);
    }

    private static bool IsValidValue(int value)
    {
        return value >= NoValue;
    }
}
