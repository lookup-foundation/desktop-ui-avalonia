// Portions of this file derive from WPF UI (https://github.com/lepoco/wpfui), copyright Leszek Pomianowski and WPF UI Contributors, licensed under the MIT license.
// See THIRD-PARTY-NOTICES.md in the repository root.

using Avalonia.Controls.Presenters;
using LookupFoundation.UI.Avalonia.Hosting;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a service that shows content dialogs in the host of one window.
/// </summary>
[PublicAPI]
public sealed class ContentDialogService : IContentDialogService
{
    /// <summary>
    ///     The name of the service in an exception message.
    /// </summary>
    private const string ServiceName = "content dialog service";

    /// <summary>
    ///     The presenter that shows the dialogs, or <see langword="null" /> until <see cref="SetHost" /> sets one.
    /// </summary>
    private ContentPresenter? _host;

    /// <inheritdoc />
    public void SetHost(ContentPresenter host)
    {
        ArgumentNullException.ThrowIfNull(host);

        if (_host is not null)
        {
            throw HostExceptions.CreateHostAlreadySet(ServiceName);
        }

        _host = host;
    }

    /// <inheritdoc />
    public ContentPresenter? GetHost()
    {
        return _host;
    }

    /// <inheritdoc />
    public Task<ContentDialogResult> ShowAsync(ContentDialog dialog, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dialog);

        var host = _host ?? throw HostExceptions.CreateHostNotSet(ServiceName, "dialog presenter");

        if (dialog.Host is not null && !ReferenceEquals(dialog.Host, host))
        {
            throw new InvalidOperationException("The content dialog belongs to the host of another window. Show the dialog through the content dialog service of that window.");
        }

        dialog.Host = host;

        return dialog.ShowAsync(cancellationToken);
    }
}
