// Portions of this file derive from WPF UI (https://github.com/lepoco/wpfui), copyright Leszek Pomianowski and WPF UI Contributors, licensed under the MIT license.
// See THIRD-PARTY-NOTICES.md in the repository root.

using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a modal dialog that a <see cref="ContentPresenter" /> shows over the content of a window, with a title, content, and up to three buttons.
/// </summary>
/// <remarks>
///     <para>
///         A host shows one dialog at a time.
///         A dialog is open in one host at a time.
///     </para>
///     <para>
///         The dialog shows the primary, the secondary, and the close button when <see cref="PrimaryButtonText" />, <see cref="SecondaryButtonText" />, and <see cref="CloseButtonText" /> aren't empty.
///         The buttons share the row at the bottom of the dialog in equal widths, from the close button at the left to the primary button at the right.
///         A single button takes the right half of the row.
///     </para>
///     <para>
///         A click on a button runs the command of the button and closes the dialog.
///         <see cref="ShowAsync" /> returns the result of the button.
///         Esc presses the close button.
///         Enter presses the button that <see cref="DefaultButton" /> specifies.
///     </para>
///     <para>
///         By default, the dialog box is centered in its host and is as tall as its content.
///         Content taller than the host scrolls inside the dialog.
///         <see cref="ScrollViewer.IsScrollChainingEnabledProperty" /> set on the dialog specifies whether the wheel passes to the surrounding scroll viewer at the start and at the end of the content.
///     </para>
///     <para><see cref="global::Avalonia.Controls.Primitives.TemplatedControl.Padding" /> sets the space between the edge of the dialog box and its title, content, and buttons.</para>
///     <para>The dialog box paints the <c>ContentDialogBackground</c> resource.</para>
///     <para>Call every member on the UI thread.</para>
/// </remarks>
/// <example>
///     <code lang="xml">
/// &lt;ContentPresenter x:Name="DialogHost" Grid.RowSpan="2" /&gt;
/// </code>
///     <code lang="csharp">
/// var dialog = new ContentDialog(DialogHost)
/// {
///     Title = "Delete the file?",
///     Content = "The file moves to the Recycle Bin.",
///     PrimaryButtonText = "Delete",
///     CloseButtonText = "Cancel",
///     DefaultButton = ContentDialogButton.Primary
/// };
/// 
/// var result = await dialog.ShowAsync(cancellationToken);
/// </code>
/// </example>
[PublicAPI]
[TemplatePart(DialogBorderPartName, typeof(Border))]
[TemplatePart(PrimaryButtonPartName, typeof(Button))]
[TemplatePart(SecondaryButtonPartName, typeof(Button))]
[TemplatePart(CloseButtonPartName, typeof(Button))]
[PseudoClasses(PrimaryButtonPseudoClass, SecondaryButtonPseudoClass, CloseButtonPseudoClass)]
public partial class ContentDialog : ContentControl
{
    /// <summary>
    ///     The name of the template part that draws the dialog box and takes <see cref="DialogWidth" /> and <see cref="DialogHeight" />.
    /// </summary>
    private const string DialogBorderPartName = "PART_DialogBorder";

    /// <summary>
    ///     The name of the template part that shows the primary button.
    /// </summary>
    private const string PrimaryButtonPartName = "PART_PrimaryButton";

    /// <summary>
    ///     The name of the template part that shows the secondary button.
    /// </summary>
    private const string SecondaryButtonPartName = "PART_SecondaryButton";

    /// <summary>
    ///     The name of the template part that shows the close button.
    /// </summary>
    private const string CloseButtonPartName = "PART_CloseButton";

    /// <summary>
    ///     The pseudo-class that a dialog takes when it shows the primary button.
    /// </summary>
    private const string PrimaryButtonPseudoClass = ":primary-button";

    /// <summary>
    ///     The pseudo-class that a dialog takes when it shows the secondary button.
    /// </summary>
    private const string SecondaryButtonPseudoClass = ":secondary-button";

    /// <summary>
    ///     The pseudo-class that a dialog takes when it shows the close button.
    /// </summary>
    private const string CloseButtonPseudoClass = ":close-button";

    /// <summary>Identifies the <see cref="Opened" /> routed event.</summary>
    public static readonly RoutedEvent<RoutedEventArgs> OpenedEvent = RoutedEvent.Register<ContentDialog, RoutedEventArgs>(nameof(Opened), RoutingStrategies.Bubble);

    /// <summary>Identifies the <see cref="Closing" /> routed event.</summary>
    public static readonly RoutedEvent<CancelRoutedEventArgs> ClosingEvent = RoutedEvent.Register<ContentDialog, CancelRoutedEventArgs>(nameof(Closing), RoutingStrategies.Bubble);

    /// <summary>Identifies the <see cref="Closed" /> routed event.</summary>
    public static readonly RoutedEvent<RoutedEventArgs> ClosedEvent = RoutedEvent.Register<ContentDialog, RoutedEventArgs>(nameof(Closed), RoutingStrategies.Bubble);

    /// <summary>
    ///     The completion source of the open dialog that <see cref="ShowAsync" /> awaits, or <see langword="null" /> while the dialog is closed.
    /// </summary>
    private TaskCompletionSource<ContentDialogResult>? _closeCompletion;

    /// <summary>
    ///     The close button of the template, or <see langword="null" /> before the template is applied.
    /// </summary>
    private Button? _closeButton;

    /// <summary>
    ///     The template part that draws the dialog box, or <see langword="null" /> before the template is applied.
    /// </summary>
    private Border? _dialogBorder;

    /// <summary>
    ///     The primary button of the template, or <see langword="null" /> before the template is applied.
    /// </summary>
    private Button? _primaryButton;

    /// <summary>
    ///     The secondary button of the template, or <see langword="null" /> before the template is applied.
    /// </summary>
    private Button? _secondaryButton;

    static ContentDialog()
    {
        AffectsMeasure<ContentDialog>(DialogWidthProperty, DialogHeightProperty, DialogMarginProperty);
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ContentDialog" /> class.
    /// </summary>
    public ContentDialog()
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ContentDialog" /> class.
    /// </summary>
    /// <param name="host">The presenter that displays the dialog.</param>
    /// <exception cref="ArgumentNullException"><paramref name="host" /> is <see langword="null" />.</exception>
    public ContentDialog(ContentPresenter? host)
    {
        Host = host ?? throw new ArgumentNullException(nameof(host));
    }

    /// <summary>
    ///     Gets or sets the presenter that displays the dialog.
    /// </summary>
    /// <remarks>A change while the dialog is open applies to the next <see cref="ShowAsync" />.</remarks>
    internal ContentPresenter? Host { get; set; }

    /// <summary>
    ///     Gets or sets the title of the <see cref="ContentDialog" />.
    /// </summary>
    [GeneratedStyledProperty]
    public partial object? Title { get; set; }

    /// <summary>
    ///     Gets or sets the title template of the <see cref="ContentDialog" />.
    /// </summary>
    [GeneratedStyledProperty]
    public partial IDataTemplate? TitleTemplate { get; set; }

    /// <summary>
    ///     Gets or sets the text of the primary button.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the dialog doesn't show the primary button.</value>
    [GeneratedStyledProperty]
    public partial string? PrimaryButtonText { get; set; }

    /// <summary>
    ///     Gets or sets the text of the secondary button.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the dialog doesn't show the secondary button.</value>
    [GeneratedStyledProperty]
    public partial string? SecondaryButtonText { get; set; }

    /// <summary>
    ///     Gets or sets the text of the close button.
    /// </summary>
    /// <value>Defaults to <see langword="null" />: the dialog doesn't show the close button.</value>
    [GeneratedStyledProperty]
    public partial string? CloseButtonText { get; set; }

    /// <summary>
    ///     Gets or sets the command that the primary button runs.
    /// </summary>
    /// <remarks>
    ///     A click on the primary button runs the command when <see cref="ICommand.CanExecute" /> returns <see langword="true" />.
    ///     The dialog then closes with <see cref="ContentDialogResult.Primary" />.
    ///     The command doesn't disable the button: <see cref="IsPrimaryButtonEnabled" /> does.
    /// </remarks>
    [GeneratedStyledProperty]
    public partial ICommand? PrimaryButtonCommand { get; set; }

    /// <summary>
    ///     Gets or sets the parameter of <see cref="PrimaryButtonCommand" />.
    /// </summary>
    [GeneratedStyledProperty]
    public partial object? PrimaryButtonCommandParameter { get; set; }

    /// <summary>
    ///     Gets or sets the command that the secondary button runs.
    /// </summary>
    /// <remarks>
    ///     A click on the secondary button runs the command when <see cref="ICommand.CanExecute" /> returns <see langword="true" />.
    ///     The dialog then closes with <see cref="ContentDialogResult.Secondary" />.
    ///     The command doesn't disable the button: <see cref="IsSecondaryButtonEnabled" /> does.
    /// </remarks>
    [GeneratedStyledProperty]
    public partial ICommand? SecondaryButtonCommand { get; set; }

    /// <summary>
    ///     Gets or sets the parameter of <see cref="SecondaryButtonCommand" />.
    /// </summary>
    [GeneratedStyledProperty]
    public partial object? SecondaryButtonCommandParameter { get; set; }

    /// <summary>
    ///     Gets or sets the command that the close button runs.
    /// </summary>
    /// <remarks>
    ///     A click on the close button runs the command when <see cref="ICommand.CanExecute" /> returns <see langword="true" />.
    ///     The dialog then closes with <see cref="ContentDialogResult.None" />.
    ///     The command doesn't disable the button.
    /// </remarks>
    [GeneratedStyledProperty]
    public partial ICommand? CloseButtonCommand { get; set; }

    /// <summary>
    ///     Gets or sets the parameter of <see cref="CloseButtonCommand" />.
    /// </summary>
    [GeneratedStyledProperty]
    public partial object? CloseButtonCommandParameter { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the primary button is enabled.
    /// </summary>
    /// <value>Defaults to <see langword="true" />.</value>
    /// <remarks>A disabled primary button doesn't close the dialog.</remarks>
    [GeneratedStyledProperty(DefaultValue = true)]
    public partial bool IsPrimaryButtonEnabled { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the secondary button is enabled.
    /// </summary>
    /// <value>Defaults to <see langword="true" />.</value>
    /// <remarks>A disabled secondary button doesn't close the dialog.</remarks>
    [GeneratedStyledProperty(DefaultValue = true)]
    public partial bool IsSecondaryButtonEnabled { get; set; }

    /// <summary>
    ///     Gets or sets the button that has the accent style and that Enter presses.
    /// </summary>
    /// <value>Defaults to <see cref="ContentDialogButton.None" />.</value>
    /// <remarks>Enter doesn't press a disabled or a hidden default button.</remarks>
    [GeneratedStyledProperty]
    public partial ContentDialogButton DefaultButton { get; set; }

    /// <summary>
    ///     Gets or sets the width of the dialog box in its host.
    /// </summary>
    /// <value>Defaults to <see cref="double.NaN" />.</value>
    /// <remarks>
    ///     <para>
    ///         The width is an exact size.
    ///         <see cref="ContentControl.HorizontalContentAlignment" /> only places the dialog box.
    ///     </para>
    ///     <para>The dialog box is never wider than <see cref="DialogMaxWidth" />, or than the host minus the left and right <see cref="DialogMargin" />.</para>
    ///     <para>When the value is not finite, <see cref="ContentControl.HorizontalContentAlignment" /> sets the width.</para>
    /// </remarks>
    [GeneratedStyledProperty(DefaultValue = double.NaN)]
    public partial double DialogWidth { get; set; }

    /// <summary>
    ///     Gets or sets the height of the dialog box in its host.
    /// </summary>
    /// <value>Defaults to <see cref="double.NaN" />.</value>
    /// <remarks>
    ///     <para>
    ///         The height is an exact size.
    ///         <see cref="ContentControl.VerticalContentAlignment" /> only places the dialog box.
    ///     </para>
    ///     <para>The dialog box is never taller than <see cref="DialogMaxHeight" />, or than the host minus the top and bottom <see cref="DialogMargin" />.</para>
    ///     <para>Content taller than the dialog box scrolls.</para>
    ///     <para>When the value is not finite, <see cref="ContentControl.VerticalContentAlignment" /> sets the height.</para>
    /// </remarks>
    [GeneratedStyledProperty(DefaultValue = double.NaN)]
    public partial double DialogHeight { get; set; }

    /// <summary>
    ///     Gets or sets the maximum width of the <see cref="ContentDialog" />.
    /// </summary>
    /// <value>Defaults to 1000 in the theme of the library.</value>
    [GeneratedStyledProperty(DefaultValue = double.PositiveInfinity)]
    public partial double DialogMaxWidth { get; set; }

    /// <summary>
    ///     Gets or sets the maximum height of the <see cref="ContentDialog" />.
    /// </summary>
    /// <value>Defaults to 850 in the theme of the library.</value>
    [GeneratedStyledProperty(DefaultValue = double.PositiveInfinity)]
    public partial double DialogMaxHeight { get; set; }

    /// <summary>
    ///     Gets or sets the margin of the dialog panel inside the overlay.
    /// </summary>
    /// <value>Defaults to 24 on every side in the theme of the library.</value>
    /// <remarks>
    ///     The dialog is never taller than the host minus the margin.
    ///     Taller content scrolls inside the dialog.
    /// </remarks>
    [GeneratedStyledProperty]
    public partial Thickness DialogMargin { get; set; }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(ContentDialog);

    /// <summary>
    ///     An event that is raised after the dialog opens.
    /// </summary>
    public event EventHandler<RoutedEventArgs> Opened
    {
        add => AddHandler(OpenedEvent, value);
        remove => RemoveHandler(OpenedEvent, value);
    }

    /// <summary>
    ///     An event that is raised before the dialog closes.
    /// </summary>
    /// <remarks>
    ///     A handler cancels the close through <see cref="CancelRoutedEventArgs.Cancel" />.
    ///     When a button closes the dialog, the event is raised after the command of the button runs.
    /// </remarks>
    public event EventHandler<CancelRoutedEventArgs> Closing
    {
        add => AddHandler(ClosingEvent, value);
        remove => RemoveHandler(ClosingEvent, value);
    }

    /// <summary>
    ///     An event that is raised after the dialog closes.
    /// </summary>
    public event EventHandler<RoutedEventArgs> Closed
    {
        add => AddHandler(ClosedEvent, value);
        remove => RemoveHandler(ClosedEvent, value);
    }

    /// <summary>
    ///     Shows the dialog in its host and waits until it closes.
    /// </summary>
    /// <param name="cancellationToken">A <see cref="CancellationToken" /> that closes the dialog.</param>
    /// <returns>
    ///     A task that represents the asynchronous display operation.
    ///     The task result contains the result of the button that closed the dialog, or <see cref="ContentDialogResult.None" /> when no primary or secondary button closed it.
    /// </returns>
    /// <exception cref="InvalidOperationException">The dialog has no host, the dialog is already open, or the host already shows a dialog.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken" /> is canceled.</exception>
    /// <remarks>
    ///     <para>The task completes when a button or <see cref="Hide" /> closes the dialog, or when the dialog is detached from the visual tree, such as when its window closes.</para>
    ///     <para>
    ///         If <paramref name="cancellationToken" /> is canceled, the dialog closes without raising <see cref="Closing" />.
    ///         The task then ends in the canceled state.
    ///     </para>
    ///     <para>Every close removes the dialog from the host and raises <see cref="Closed" />.</para>
    /// </remarks>
    public async Task<ContentDialogResult> ShowAsync(CancellationToken cancellationToken = default)
    {
        var host = Host ?? throw new InvalidOperationException("The content dialog has no host. Create the dialog with the dialog presenter of the window or show it through the content dialog service, and then try again.");

        if (_closeCompletion is not null)
        {
            throw new InvalidOperationException("The content dialog is already open. Wait until the dialog closes, and then try again.");
        }

        if (host.Content is not null)
        {
            throw new InvalidOperationException("The host shows another content dialog. Wait until that dialog closes, and then try again.");
        }

        cancellationToken.ThrowIfCancellationRequested();

        var closeCompletion = new TaskCompletionSource<ContentDialogResult>();
        _closeCompletion = closeCompletion;

        try
        {
            await using var cancellationRegistration = cancellationToken.Register(
                static (state, token) => ((TaskCompletionSource<ContentDialogResult>)state!).TrySetCanceled(token),
                closeCompletion);

            host.Content = this;

            return await closeCompletion.Task;
        }
        finally
        {
            _closeCompletion = null;

            if (ReferenceEquals(host.Content, this))
            {
                host.Content = null;
            }

            OnClosed();
        }
    }

    /// <summary>
    ///     Raises <see cref="Closing" /> and closes the dialog with <see cref="ContentDialogResult.None" /> unless a subscriber cancels the event.
    /// </summary>
    /// <remarks>
    ///     The method does nothing while the dialog is closed.
    ///     It runs no command of a button.
    /// </remarks>
    public virtual void Hide()
    {
        HideWithResult(ContentDialogResult.None);
    }

    /// <summary>
    ///     Raises the <see cref="Closed" /> event.
    /// </summary>
    protected virtual void OnClosed()
    {
        var closedEventArgs = new RoutedEventArgs(ClosedEvent);
        RaiseEvent(closedEventArgs);
    }

    /// <inheritdoc />
    /// <remarks>
    ///     An open dialog that is detached from the visual tree closes with <see cref="ContentDialogResult.None" />.
    ///     <see cref="ShowAsync" /> then completes.
    /// </remarks>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs eventArgs)
    {
        base.OnDetachedFromVisualTree(eventArgs);

        _ = _closeCompletion?.TrySetResult(ContentDialogResult.None);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs eventArgs)
    {
        base.OnApplyTemplate(eventArgs);

        _primaryButton?.Click -= OnPrimaryButtonClick;
        _secondaryButton?.Click -= OnSecondaryButtonClick;
        _closeButton?.Click -= OnCloseButtonClick;

        _dialogBorder = eventArgs.NameScope.Find<Border>(DialogBorderPartName);
        _primaryButton = eventArgs.NameScope.Find<Button>(PrimaryButtonPartName);
        _secondaryButton = eventArgs.NameScope.Find<Button>(SecondaryButtonPartName);
        _closeButton = eventArgs.NameScope.Find<Button>(CloseButtonPartName);

        _primaryButton?.Click += OnPrimaryButtonClick;
        _secondaryButton?.Click += OnSecondaryButtonClick;
        _closeButton?.Click += OnCloseButtonClick;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == PrimaryButtonTextProperty)
        {
            PseudoClasses.Set(PrimaryButtonPseudoClass, !string.IsNullOrEmpty(change.GetNewValue<string?>()));
        }
        else if (change.Property == SecondaryButtonTextProperty)
        {
            PseudoClasses.Set(SecondaryButtonPseudoClass, !string.IsNullOrEmpty(change.GetNewValue<string?>()));
        }
        else if (change.Property == CloseButtonTextProperty)
        {
            PseudoClasses.Set(CloseButtonPseudoClass, !string.IsNullOrEmpty(change.GetNewValue<string?>()));
        }
    }

    /// <inheritdoc />
    /// <remarks>The dialog box takes <see cref="DialogWidth" /> and <see cref="DialogHeight" />, capped by the available size minus <see cref="DialogMargin" />.</remarks>
    protected override Size MeasureOverride(Size availableSize)
    {
        if (_dialogBorder is not null)
        {
            var margin = DialogMargin;
            _dialogBorder.Width = GetDialogLength(DialogWidth, availableSize.Width - margin.Left - margin.Right);
            _dialogBorder.Height = GetDialogLength(DialogHeight, availableSize.Height - margin.Top - margin.Bottom);
        }

        return base.MeasureOverride(availableSize);
    }

    /// <inheritdoc />
    /// <remarks>
    ///     <para>
    ///         Esc presses the close button.
    ///         When the dialog doesn't show the close button, Esc closes the dialog with <see cref="ContentDialogResult.None" />.
    ///     </para>
    ///     <para>Enter presses the default button when the dialog shows it enabled.</para>
    ///     <para>
    ///         The dialog ignores a key that a control of the content handles.
    ///         For example, Enter in a text box with <see cref="TextBox.AcceptsReturn" /> adds a line.
    ///     </para>
    /// </remarks>
    protected override void OnKeyDown(KeyEventArgs eventArgs)
    {
        base.OnKeyDown(eventArgs);

        if (eventArgs.Handled)
        {
            return;
        }

        if (eventArgs.Key == Key.Escape)
        {
            if (_closeButton is { IsEffectivelyVisible: true, IsEffectivelyEnabled: true })
            {
                PressButton(ContentDialogButton.Close);
            }
            else
            {
                HideWithResult(ContentDialogResult.None);
            }

            eventArgs.Handled = true;
        }
        else if (eventArgs.Key == Key.Enter && GetButton(DefaultButton) is { IsEffectivelyVisible: true, IsEffectivelyEnabled: true })
        {
            PressButton(DefaultButton);
            eventArgs.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnLoaded(RoutedEventArgs eventArgs)
    {
        base.OnLoaded(eventArgs);

        if (!Design.IsDesignMode)
        {
            _ = Focus();
            RaiseEvent(new RoutedEventArgs(OpenedEvent));
        }
    }

    /// <summary>
    ///     Gets the length of the dialog box along one axis.
    /// </summary>
    /// <param name="length">The length that <see cref="DialogWidth" /> or <see cref="DialogHeight" /> specifies.</param>
    /// <param name="availableLength">The length of the host minus the margins along the axis.</param>
    /// <returns>The length capped by <paramref name="availableLength" />, or <see cref="double.NaN" /> when <paramref name="length" /> is not finite.</returns>
    private static double GetDialogLength(double length, double availableLength)
    {
        return double.IsFinite(length) ? Math.Clamp(length, min: 0, Math.Max(val1: 0, availableLength)) : double.NaN;
    }

    /// <summary>
    ///     Gets the template part that shows the specified button.
    /// </summary>
    /// <param name="button">The button to find.</param>
    /// <returns>The button of the template, or <see langword="null" /> for <see cref="ContentDialogButton.None" /> or a button that the template doesn't contain.</returns>
    private Button? GetButton(ContentDialogButton button)
    {
        return button switch
        {
            ContentDialogButton.Primary => _primaryButton,
            ContentDialogButton.Secondary => _secondaryButton,
            ContentDialogButton.Close => _closeButton,
            _ => null
        };
    }

    private void OnPrimaryButtonClick(object? sender, RoutedEventArgs eventArgs)
    {
        PressButton(ContentDialogButton.Primary);
    }

    private void OnSecondaryButtonClick(object? sender, RoutedEventArgs eventArgs)
    {
        PressButton(ContentDialogButton.Secondary);
    }

    private void OnCloseButtonClick(object? sender, RoutedEventArgs eventArgs)
    {
        PressButton(ContentDialogButton.Close);
    }

    /// <summary>
    ///     Runs the command of the specified button when the command can execute, and closes the dialog with the result of the button.
    /// </summary>
    /// <param name="button">The button to press.</param>
    /// <remarks>The method does nothing while the dialog is closed.</remarks>
    private void PressButton(ContentDialogButton button)
    {
        if (_closeCompletion is null)
        {
            return;
        }

        var (command, commandParameter, result) = button switch
        {
            ContentDialogButton.Primary => (PrimaryButtonCommand, PrimaryButtonCommandParameter, ContentDialogResult.Primary),
            ContentDialogButton.Secondary => (SecondaryButtonCommand, SecondaryButtonCommandParameter, ContentDialogResult.Secondary),
            _ => (CloseButtonCommand, CloseButtonCommandParameter, ContentDialogResult.None)
        };

        if (command is not null && command.CanExecute(commandParameter))
        {
            command.Execute(commandParameter);
        }

        HideWithResult(result);
    }

    /// <summary>
    ///     Raises <see cref="Closing" /> and closes the dialog with the specified result unless a subscriber cancels the event.
    /// </summary>
    /// <param name="result">The result that <see cref="ShowAsync" /> returns.</param>
    /// <remarks>The method does nothing while the dialog is closed.</remarks>
    private void HideWithResult(ContentDialogResult result)
    {
        if (_closeCompletion is not { } closeCompletion)
        {
            return;
        }

        var closingEventArgs = new CancelRoutedEventArgs(ClosingEvent);
        RaiseEvent(closingEventArgs);

        if (!closingEventArgs.Cancel)
        {
            _ = closeCompletion.TrySetResult(result);
        }
    }
}
