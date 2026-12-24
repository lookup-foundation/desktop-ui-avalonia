using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Templates;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a card that shows content and an optional <see cref="Footer" />.
/// </summary>
[PseudoClasses(FooterPseudoClass)]
[PublicAPI]
public partial class Card : ContentControl
{
    /// <summary>
    ///     The pseudo-class that a card takes when it has a <see cref="Footer" />.
    /// </summary>
    private const string FooterPseudoClass = ":footer";

    /// <summary>
    ///     Gets or sets the content at the bottom of the card.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the card shows no footer.</value>
    [GeneratedStyledProperty]
    public partial object? Footer { get; set; }

    /// <summary>
    ///     Gets or sets the data template that renders <see cref="Footer" />.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IDataTemplate? FooterTemplate { get; set; }

    /// <summary>
    ///     Gets a value indicating whether the card has a <see cref="Footer" />.
    /// </summary>
    [GeneratedDirectProperty]
    public partial bool HasFooter { get; private set; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Card);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == FooterProperty)
        {
            HasFooter = change.NewValue is not null;
            PseudoClasses.Set(FooterPseudoClass, change.NewValue is not null);
        }
    }
}
