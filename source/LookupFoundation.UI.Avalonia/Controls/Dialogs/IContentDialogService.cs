// Portions of this file derive from WPF UI (https://github.com/lepoco/wpfui), copyright Leszek Pomianowski and WPF UI Contributors, licensed under the MIT license.
// See THIRD-PARTY-NOTICES.md in the repository root.

using Avalonia.Controls.Presenters;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Defines a contract that shows a <see cref="ContentDialog" /> in the dialog host of a window.
/// </summary>
/// <remarks>
///     The window that owns the host passes it to <see cref="SetHost" /> once.
///     The host shows one dialog at a time.
///     A call to <see cref="ShowAsync" /> while another dialog is open throws.
///     The open dialog stays open.
///     Call every member on the UI thread.
/// </remarks>
/// <example>
///     <code lang="xml">
/// &lt;ContentPresenter x:Name="DialogHost" Grid.RowSpan="2" /&gt;
/// </code>
///     <code lang="csharp">
/// contentDialogService.SetHost(DialogHost);
/// 
/// var result = await contentDialogService.ShowAsync(new ContentDialog
/// {
///     Title = "Discard the changes?",
///     PrimaryButtonText = "Discard",
///     CloseButtonText = "Cancel"
/// });
/// </code>
/// </example>
[PublicAPI]
public interface IContentDialogService
{
    /// <summary>
    ///     Sets the <see cref="ContentPresenter" /> that shows the dialogs over the content of the window.
    /// </summary>
    /// <param name="host">The presenter that shows the dialogs.</param>
    /// <exception cref="ArgumentNullException"><paramref name="host" /> is <see langword="null" />.</exception>
    /// <exception cref="InvalidOperationException">A host was set before.</exception>
    void SetHost(ContentPresenter host);

    /// <summary>
    ///     Gets the presenter that shows the dialogs.
    /// </summary>
    /// <returns>The presenter passed to <see cref="SetHost" />, or <see langword="null" /> before the host is set.</returns>
    ContentPresenter? GetHost();

    /// <summary>
    ///     Shows the specified dialog in the host and waits until it closes.
    /// </summary>
    /// <param name="dialog">The dialog to show.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken" /> that closes the dialog.</param>
    /// <returns>
    ///     A task that represents the asynchronous display operation.
    ///     The task result contains the result of the button that closed the dialog, or <see cref="ContentDialogResult.None" /> when no primary or secondary button closed it.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="dialog" /> is <see langword="null" />.</exception>
    /// <exception cref="InvalidOperationException">No host was set, the dialog belongs to another host, the dialog is already open, or the host already shows a dialog.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken" /> is canceled.</exception>
    /// <remarks>
    ///     The task completes when the dialog closes.
    ///     If <paramref name="cancellationToken" /> is canceled, the dialog closes without raising <see cref="ContentDialog.Closing" />.
    ///     The task then ends in the canceled state.
    /// </remarks>
    Task<ContentDialogResult> ShowAsync(ContentDialog dialog, CancellationToken cancellationToken = default);
}
