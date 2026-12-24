using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a label that shows a short text, such as the value of a property, with an optional <see cref="Icon" /> before it.
/// </summary>
/// <remarks>
///     <para>
///         The theme draws the content in the caption size and the secondary text color on a subtle fill with the corner radius of a control.
///         The badge is 24 pixels high with one line of text.
///     </para>
///     <para>
///         The badge doesn't take the focus and has no pointer states.
///         An <see cref="InfoBadge" /> shows a count or a status dot.
///     </para>
/// </remarks>
[PseudoClasses(IconPseudoClass)]
[PublicAPI]
public partial class Badge : ContentControl
{
    /// <summary>
    ///     The pseudo-class that a badge takes when it has an <see cref="Icon" />.
    /// </summary>
    private const string IconPseudoClass = ":icon";

    /// <summary>
    ///     Gets or sets the icon before the content.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the badge shows only its content.</value>
    /// <remarks>The theme draws the icon 12 pixels high, 4 pixels before the content.</remarks>
    [GeneratedStyledProperty]
    public partial IconElement? Icon { get; set; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Badge);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IconProperty)
        {
            PseudoClasses.Set(IconPseudoClass, change.NewValue is not null);
        }
    }
}
