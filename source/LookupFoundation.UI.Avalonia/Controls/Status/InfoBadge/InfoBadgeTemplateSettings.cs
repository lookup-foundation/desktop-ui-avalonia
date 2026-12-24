using Avalonia;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Provides the calculated values to which the template of an <see cref="InfoBadge" /> binds.
/// </summary>
[PublicAPI]
public sealed partial class InfoBadgeTemplateSettings : AvaloniaObject
{
    /// <summary>
    ///     Gets the corner radius of the badge.
    /// </summary>
    /// <value>Half the height of the badge, or the corner radius set on the badge.</value>
    [GeneratedDirectProperty]
    public partial CornerRadius InfoBadgeCornerRadius { get; internal set; }
}
