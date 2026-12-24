using System.Windows.Input;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.Styling;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents an inline message about the state of the application: a title, a message, an optional action, and a close button, in the color of its severity.
/// </summary>
/// <remarks>
///     <para>
///         The info bar takes no space while <see cref="IsOpen" /> is <see langword="false" /> (the default).
///         It stays in the layout where it is placed and pushes the content after it down when it opens.
///     </para>
///     <para>
///         The title, the message, and the action button share a row when they fit the width and stack in a column otherwise.
///         The info bar shows <see cref="ContentControl.Content" /> under them, across the width of the text.
///     </para>
///     <para>
///         The close button raises <see cref="CloseButtonClick" />, runs <see cref="CloseButtonCommand" />, and closes the info bar.
///         A <see cref="Closing" /> handler can cancel the close.
///     </para>
/// </remarks>
[TemplatePart(CloseButtonPartName, typeof(Button))]
[PseudoClasses(OpenPseudoClass, NoBannerContentPseudoClass)]
[PublicAPI]
public partial class InfoBar : ContentControl
{
    /// <summary>
    ///     The name of the template part that shows the close button.
    /// </summary>
    private const string CloseButtonPartName = "PART_CloseButton";

    /// <summary>
    ///     The pseudo-class that an info bar takes when it is open.
    /// </summary>
    private const string OpenPseudoClass = ":open";

    /// <summary>
    ///     The pseudo-class that an info bar takes when it has no title, message, or action button.
    /// </summary>
    private const string NoBannerContentPseudoClass = ":no-banner-content";

    /// <summary>
    ///     The close button of the template.
    /// </summary>
    private Button? _closeButton;

    /// <summary>
    ///     A value indicating whether the info bar reopens after a canceled close.
    /// </summary>
    /// <remarks>The reopening raises no events.</remarks>
    private bool _isRevertingClose;

    /// <summary>
    ///     The reason that the next close reports to <see cref="Closing" /> and <see cref="Closed" />.
    /// </summary>
    private InfoBarCloseReason _lastCloseReason = InfoBarCloseReason.Programmatic;

    /// <summary>
    ///     Initializes a new instance of the <see cref="InfoBar" /> class.
    /// </summary>
    public InfoBar()
    {
        UpdateBannerContent();
    }

    /// <summary>
    ///     Gets or sets a value indicating whether the info bar is shown.
    /// </summary>
    /// <value>Defaults to <see langword="false" />.</value>
    [GeneratedStyledProperty(DefaultBindingMode = BindingMode.TwoWay)]
    public partial bool IsOpen { get; set; }

    /// <summary>
    ///     Gets or sets the title, in semibold text before the message.
    /// </summary>
    [GeneratedStyledProperty]
    public partial string? Title { get; set; }

    /// <summary>
    ///     Gets or sets the message.
    /// </summary>
    [GeneratedStyledProperty]
    public partial string? Message { get; set; }

    /// <summary>
    ///     Gets or sets the severity that selects the background, the icon, and the icon color.
    /// </summary>
    /// <value>Defaults to <see cref="InfoBarSeverity.Informational" />.</value>
    [GeneratedStyledProperty]
    public partial InfoBarSeverity Severity { get; set; }

    /// <summary>
    ///     Gets or sets the icon shown in place of the icon of <see cref="Severity" />.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the info bar shows the icon of <see cref="Severity" />.</value>
    [GeneratedStyledProperty]
    public partial IconElement? Icon { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the info bar shows an icon.
    /// </summary>
    /// <value>Defaults to <see langword="true" />.</value>
    [GeneratedStyledProperty(DefaultValue = true)]
    public partial bool IsIconVisible { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the info bar shows its close button.
    /// </summary>
    /// <value>Defaults to <see langword="true" />.</value>
    [GeneratedStyledProperty(DefaultValue = true)]
    public partial bool IsClosable { get; set; }

    /// <summary>
    ///     Gets or sets the theme of the close button.
    /// </summary>
    /// <value>Defaults to the <c>InfoBarCloseButtonTheme</c> resource of the info bar theme.</value>
    [GeneratedStyledProperty]
    public partial ControlTheme? CloseButtonTheme { get; set; }

    /// <summary>
    ///     Gets or sets the command the close button runs.
    /// </summary>
    [GeneratedStyledProperty]
    public partial ICommand? CloseButtonCommand { get; set; }

    /// <summary>
    ///     Gets or sets the parameter of <see cref="CloseButtonCommand" />.
    /// </summary>
    [GeneratedStyledProperty]
    public partial object? CloseButtonCommandParameter { get; set; }

    /// <summary>
    ///     Gets or sets the button for an action on the message, shown after the message.
    /// </summary>
    /// <remarks>
    ///     A <see cref="global::Avalonia.Controls.HyperlinkButton" /> takes the accent text color and the height of a button.
    ///     Its text lines up with the message.
    /// </remarks>
    [GeneratedStyledProperty]
    public partial Button? ActionButton { get; set; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(InfoBar);

    /// <summary>
    ///     An event that is raised when the user clicks the close button, before the info bar closes.
    /// </summary>
    public event EventHandler? CloseButtonClick;

    /// <summary>
    ///     An event that is raised when <see cref="IsOpen" /> changes to <see langword="false" />, before the info bar hides.
    /// </summary>
    public event EventHandler<InfoBarClosingEventArgs>? Closing;

    /// <summary>
    ///     An event that is raised after the info bar hides.
    /// </summary>
    public event EventHandler<InfoBarClosedEventArgs>? Closed;

    /// <summary>
    ///     An event that is raised after <see cref="IsOpen" /> changes to <see langword="true" />.
    /// </summary>
    public event EventHandler? Opened;

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs eventArgs)
    {
        base.OnApplyTemplate(eventArgs);

        _closeButton?.Click -= OnCloseButtonClick;
        _closeButton = eventArgs.NameScope.Find<Button>(CloseButtonPartName);
        _closeButton?.Click += OnCloseButtonClick;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsOpenProperty)
        {
            OnIsOpenChanged(change.GetNewValue<bool>());
        }
        else if (IsBannerProperty(change.Property))
        {
            UpdateBannerContent();
        }
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new InfoBarAutomationPeer(this);
    }

    private void OnIsOpenChanged(bool isOpen)
    {
        if (_isRevertingClose)
        {
            return;
        }

        if (isOpen)
        {
            _lastCloseReason = InfoBarCloseReason.Programmatic;
            UpdateVisibility(isOpen: true);
            Opened?.Invoke(this, EventArgs.Empty);

            return;
        }

        var closingArgs = new InfoBarClosingEventArgs(_lastCloseReason);
        Closing?.Invoke(this, closingArgs);

        if (closingArgs.Cancel)
        {
            RevertClose();

            return;
        }

        UpdateVisibility(isOpen: false);
        Closed?.Invoke(this, new InfoBarClosedEventArgs(_lastCloseReason));
    }

    private void RevertClose()
    {
        _lastCloseReason = InfoBarCloseReason.Programmatic;
        _isRevertingClose = true;
        try
        {
            SetCurrentValue(IsOpenProperty, value: true);
        }
        finally
        {
            _isRevertingClose = false;
        }
    }

    private void UpdateVisibility(bool isOpen)
    {
        PseudoClasses.Set(OpenPseudoClass, isOpen);
        (ControlAutomationPeer.FromElement(this) as InfoBarAutomationPeer)?.AnnounceName();
    }

    private void UpdateBannerContent()
    {
        var hasBannerContent = !string.IsNullOrEmpty(Title) || !string.IsNullOrEmpty(Message) || ActionButton is not null;

        PseudoClasses.Set(NoBannerContentPseudoClass, !hasBannerContent);
    }

    private void OnCloseButtonClick(object? sender, RoutedEventArgs eventArgs)
    {
        CloseButtonClick?.Invoke(this, EventArgs.Empty);
        _lastCloseReason = InfoBarCloseReason.CloseButton;
        SetCurrentValue(IsOpenProperty, value: false);
    }

    private static bool IsBannerProperty(AvaloniaProperty property)
    {
        return property == TitleProperty || property == MessageProperty || property == ActionButtonProperty;
    }
}
