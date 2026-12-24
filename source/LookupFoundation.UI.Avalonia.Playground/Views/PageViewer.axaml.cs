using Avalonia.Controls;
using Microsoft.Extensions.DependencyInjection;

namespace LookupFoundation.UI.Avalonia.Playground.Views;

/// <summary>
///     Represents a window that displays a page sized to its content.
/// </summary>
[PublicAPI]
public sealed partial class PageViewer : Window
{
    /// <summary>
    ///     The service provider that resolves the shown pages.
    /// </summary>
    private readonly IServiceProvider _serviceProvider;

    /// <summary>
    ///     Initializes a new instance of the <see cref="PageViewer" /> class for the Avalonia previewer.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public PageViewer()
    {
        _serviceProvider = null!;
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="PageViewer" /> class.
    /// </summary>
    /// <param name="serviceProvider">The provider that resolves the shown page.</param>
    public PageViewer(IServiceProvider serviceProvider) : this()
    {
        _serviceProvider = serviceProvider;
    }

    /// <summary>
    ///     Resolves the page and shows it.
    /// </summary>
    /// <typeparam name="T">The type of the page to resolve and show.</typeparam>
    public void ShowPage<T>() where T : Control
    {
        Present(_serviceProvider.GetRequiredService<T>());
    }

    /// <summary>
    ///     Resolves the page, invokes <paramref name="configure" />, and displays the page.
    /// </summary>
    /// <typeparam name="T">The type of the page to resolve and show.</typeparam>
    /// <param name="configure">A callback that configures the resolved page before it is shown.</param>
    public void ShowPage<T>(Action<T, IServiceProvider> configure) where T : Control
    {
        var page = _serviceProvider.GetRequiredService<T>();
        configure.Invoke(page, _serviceProvider);
        Present(page);
    }

    /// <summary>
    ///     Resolves the page, awaits <paramref name="configure" />, and displays the configured page.
    /// </summary>
    /// <typeparam name="T">The type of the page to resolve and show.</typeparam>
    /// <param name="configure">An asynchronous callback that configures the resolved page before it is shown.</param>
    /// <returns>A task that represents the asynchronous show operation.</returns>
    /// <remarks>
    ///     A configuration failure propagates to the caller without displaying the page.
    /// </remarks>
    public async Task ShowPageAsync<T>(Func<T, IServiceProvider, Task> configure) where T : Control
    {
        var page = _serviceProvider.GetRequiredService<T>();
        await configure.Invoke(page, _serviceProvider);
        Present(page);
    }

    private void Present(Control page)
    {
        Viewer.Content = page;

        if (WindowStartupLocation == WindowStartupLocation.CenterScreen)
        {
            Viewer.SizeChanged += OnViewerSizeChanged;
        }

        Show();
    }

    private void OnViewerSizeChanged(object? sender, SizeChangedEventArgs eventArgs)
    {
        if (eventArgs.PreviousSize.Height == 0 || eventArgs.PreviousSize.Width == 0)
        {
            return;
        }

        Viewer.SizeChanged -= OnViewerSizeChanged;

        // The first page to size the viewer moves the window back to the center of the screen.
        if (SizeToContent is SizeToContent.WidthAndHeight or SizeToContent.Width)
        {
            var left = Bounds.Left - (Bounds.Width - MinWidth) / 2;
            Position = Position.WithX((int)left);
        }

        if (SizeToContent is SizeToContent.WidthAndHeight or SizeToContent.Height)
        {
            var top = Bounds.Top - (Bounds.Height - MinHeight) / 2;
            Position = Position.WithY((int)top);
        }
    }
}
