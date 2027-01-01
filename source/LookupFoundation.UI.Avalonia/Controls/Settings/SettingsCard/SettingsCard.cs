// Portions of this file derive from the Windows Community Toolkit (https://github.com/CommunityToolkit/Windows), copyright .NET Foundation and Contributors, licensed under the MIT license.
// See THIRD-PARTY-NOTICES.md in the repository root.

using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Input;
using LookupFoundation.UI.Avalonia.Icons;
using AvaloniaButton = Avalonia.Controls.Button;
using AvaloniaTextBlock = Avalonia.Controls.TextBlock;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a card that shows a setting: an icon, a header, and a description on the left, and the control that changes the setting on the right.
/// </summary>
/// <remarks>
///     <para>
///         The card reacts to a click only when <see cref="IsClickEnabled" /> is <see langword="true" />: it then takes the focus, shows the pointer-over and pressed states, raises <see cref="AvaloniaButton.Click" />, runs <see cref="AvaloniaButton.Command" />, and shows <see cref="ActionIcon" />.
///         Otherwise the card is a group that only lays out its parts.
///         Its content takes the input.
///     </para>
///     <para>
///         When <see cref="ContentAlignment" /> is <see cref="SettingsCardContentAlignment.Right" />, the content moves below the header on a card narrower than <see cref="WrapThreshold" /> pixels.
///         With the same alignment, the header icon hides on a card narrower than <see cref="WrapNoIconThreshold" /> pixels.
///     </para>
///     <para>
///         When the header is a string, the card names its content after the header for assistive technology, unless the content has a name or is a button or a text block.
///     </para>
/// </remarks>
[PseudoClasses(HeaderPseudoClass, DescriptionPseudoClass, IconPseudoClass, ImageIconPseudoClass, ActionIconPseudoClass, ContentPseudoClass, WrappedPseudoClass, WrappedNoIconPseudoClass, ContentSpacingPseudoClass, SettingsGroup.GroupedPseudoClass)]
[PublicAPI]
public partial class SettingsCard : AvaloniaButton
{
    /// <summary>
    ///     The pseudo-class that a card takes when it has a header.
    /// </summary>
    private const string HeaderPseudoClass = ":header";

    /// <summary>
    ///     The pseudo-class that a card takes when it has a description.
    /// </summary>
    private const string DescriptionPseudoClass = ":description";

    /// <summary>
    ///     The pseudo-class that a card takes when it has a header icon.
    /// </summary>
    private const string IconPseudoClass = ":icon";

    /// <summary>
    ///     The pseudo-class that a card takes when its header icon is an image.
    /// </summary>
    private const string ImageIconPseudoClass = ":image-icon";

    /// <summary>
    ///     The pseudo-class that a card takes when it has an action icon.
    /// </summary>
    private const string ActionIconPseudoClass = ":action-icon";

    /// <summary>
    ///     The pseudo-class that a card takes when it has content.
    /// </summary>
    private const string ContentPseudoClass = ":content";

    /// <summary>
    ///     The pseudo-class that a card takes when it is narrower than <see cref="WrapThreshold" /> and moves its content under the header.
    /// </summary>
    private const string WrappedPseudoClass = ":wrapped";

    /// <summary>
    ///     The pseudo-class that a card takes when it is narrower than <see cref="WrapNoIconThreshold" /> and hides its header icon.
    /// </summary>
    private const string WrappedNoIconPseudoClass = ":wrapped-no-icon";

    /// <summary>
    ///     The pseudo-class that a card takes when its content is under a header or a description and needs space between them.
    /// </summary>
    private const string ContentSpacingPseudoClass = ":content-spacing";

    /// <summary>
    ///     The content that the card named after its header, or <see langword="null" /> when it named none.
    /// </summary>
    private Control? _namedContent;

    static SettingsCard()
    {
        FocusableProperty.OverrideDefaultValue<SettingsCard>(false);
    }

    /// <summary>
    ///     Gets or sets the header of the card.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the card shows no header.</value>
    [GeneratedStyledProperty]
    public partial object? Header { get; set; }

    /// <summary>
    ///     Gets or sets the text under the header that describes the setting.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the card shows no description.</value>
    [GeneratedStyledProperty]
    public partial object? Description { get; set; }

    /// <summary>
    ///     Gets or sets the icon to the left of the header.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the card shows no icon.</value>
    /// <remarks>
    ///     An icon without a set size is 20 by 20 pixels.
    ///     The card scales a larger icon into a box of at most 20 by 20 pixels.
    /// </remarks>
    [GeneratedStyledProperty]
    public partial IconElement? HeaderIcon { get; set; }

    /// <summary>
    ///     Gets or sets the icon at the right edge of a clickable card.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the card shows the <see cref="Symbol.ChevronRight" /> symbol.</value>
    /// <remarks>The card scales the icon into a box of at most 13 by 13 pixels.</remarks>
    [GeneratedStyledProperty]
    public partial IconElement? ActionIcon { get; set; }

    /// <summary>
    ///     Gets or sets the tooltip of the action icon.
    /// </summary>
    [GeneratedStyledProperty]
    public partial string? ActionIconToolTip { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the card reacts to a click.
    /// </summary>
    /// <value>Defaults to <see langword="false" />.</value>
    [GeneratedStyledProperty]
    public partial bool IsClickEnabled { get; set; }

    /// <summary>
    ///     Gets or sets where the card places its content.
    /// </summary>
    /// <value>Defaults to <see cref="SettingsCardContentAlignment.Right" />.</value>
    [GeneratedStyledProperty]
    public partial SettingsCardContentAlignment ContentAlignment { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether a clickable card shows <see cref="ActionIcon" />.
    /// </summary>
    /// <value>Defaults to <see langword="true" />.</value>
    [GeneratedStyledProperty(DefaultValue = true)]
    public partial bool IsActionIconVisible { get; set; }

    /// <summary>
    ///     Gets or sets the width, in pixels, below which the content moves under the header.
    /// </summary>
    /// <value>Defaults to 476.</value>
    /// <remarks>
    ///     The value applies to a card with <see cref="ContentAlignment" /> set to <see cref="SettingsCardContentAlignment.Right" />.
    ///     A card narrower than <see cref="WrapNoIconThreshold" /> has its content under the header with every value.
    /// </remarks>
    [GeneratedStyledProperty(DefaultValue = 476.0)]
    public partial double WrapThreshold { get; set; }

    /// <summary>
    ///     Gets or sets the width, in pixels, below which the content moves under the header and the header icon hides.
    /// </summary>
    /// <value>Defaults to 286.</value>
    /// <remarks>The value applies to a card with <see cref="ContentAlignment" /> set to <see cref="SettingsCardContentAlignment.Right" />.</remarks>
    [GeneratedStyledProperty(DefaultValue = 286.0)]
    public partial double WrapNoIconThreshold { get; set; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(SettingsCard);

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new SettingsCardAutomationPeer(this);
    }

    /// <inheritdoc />
    protected override void OnClick()
    {
        if (IsClickEnabled)
        {
            base.OnClick();
        }
    }

    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs eventArgs)
    {
        if (IsClickEnabled)
        {
            base.OnPointerPressed(eventArgs);
        }
    }

    /// <inheritdoc />
    protected override void OnPointerReleased(PointerReleasedEventArgs eventArgs)
    {
        if (IsClickEnabled)
        {
            base.OnPointerReleased(eventArgs);
        }
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs eventArgs)
    {
        if (IsClickEnabled)
        {
            base.OnKeyDown(eventArgs);
        }
    }

    /// <inheritdoc />
    protected override void OnKeyUp(KeyEventArgs eventArgs)
    {
        if (IsClickEnabled)
        {
            base.OnKeyUp(eventArgs);
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsClickEnabledProperty)
        {
            SetCurrentValue(FocusableProperty, IsClickEnabled);
        }
        else if (change.Property == HeaderProperty)
        {
            PseudoClasses.Set(HeaderPseudoClass, !IsNullOrEmpty(Header));
            UpdateContentName();
            UpdateLayoutState();
        }
        else if (change.Property == DescriptionProperty)
        {
            PseudoClasses.Set(DescriptionPseudoClass, !IsNullOrEmpty(Description));
            UpdateLayoutState();
        }
        else if (change.Property == HeaderIconProperty)
        {
            PseudoClasses.Set(IconPseudoClass, HeaderIcon is not null);
            PseudoClasses.Set(ImageIconPseudoClass, HeaderIcon is ImageIcon);
        }
        else if (change.Property == ActionIconProperty)
        {
            PseudoClasses.Set(ActionIconPseudoClass, ActionIcon is not null);
        }
        else if (change.Property == ContentProperty)
        {
            PseudoClasses.Set(ContentPseudoClass, !IsNullOrEmpty(Content));
            UpdateContentName();
            UpdateLayoutState();
        }
        else if (change.Property == ContentAlignmentProperty || change.Property == WrapThresholdProperty || change.Property == WrapNoIconThresholdProperty || change.Property == BoundsProperty)
        {
            UpdateLayoutState();
        }
    }

    /// <remarks>
    ///     The thresholds compare the width of the whole card, as the toolkit compares the width of the root grid of its template.
    /// </remarks>
    private void UpdateLayoutState()
    {
        var width = Bounds.Width;
        var isWidthDependent = ContentAlignment == SettingsCardContentAlignment.Right && width > 0;
        var isWrapped = isWidthDependent && width >= WrapNoIconThreshold && width < WrapThreshold;
        var isWrappedNoIcon = isWidthDependent && width < WrapNoIconThreshold;

        PseudoClasses.Set(WrappedPseudoClass, isWrapped);
        PseudoClasses.Set(WrappedNoIconPseudoClass, isWrappedNoIcon);

        var isContentBelow = isWrapped || isWrappedNoIcon || ContentAlignment == SettingsCardContentAlignment.Vertical;
        var hasText = !IsNullOrEmpty(Header) || !IsNullOrEmpty(Description);
        PseudoClasses.Set(ContentSpacingPseudoClass, isContentBelow && Content is not null && hasText);
    }

    private void UpdateContentName()
    {
        if (_namedContent is not null && !ReferenceEquals(_namedContent, Content))
        {
            _namedContent.ClearValue(AutomationProperties.NameProperty);
            _namedContent = null;
        }

        if (Header is not string { Length: > 0 } headerText)
        {
            return;
        }

        if (Content is not Control content || content is AvaloniaButton or AvaloniaTextBlock)
        {
            return;
        }

        if (_namedContent is null && !string.IsNullOrEmpty(AutomationProperties.GetName(content)))
        {
            return;
        }

        AutomationProperties.SetName(content, headerText);
        _namedContent = content;
    }

    private static bool IsNullOrEmpty(object? value)
    {
        return value is null or string { Length: 0 };
    }
}
