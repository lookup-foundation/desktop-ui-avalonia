using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Navigation;
using LookupFoundation.UI.Avalonia.Notifications;
using LookupFoundation.UI.Avalonia.Playground.Appearance;
using LookupFoundation.UI.Avalonia.Playground.ViewModels;
using Microsoft.Extensions.Logging;

namespace LookupFoundation.UI.Avalonia.Playground.Views;

/// <summary>
///     Represents the playground's main window: the title bar with the search box, the navigation pane, and the page host.
/// </summary>
/// <remarks>A consumer replaces the window by registering a derived window before or after the playground defaults.</remarks>
[PublicAPI]
public partial class PlaygroundWindow : Window
{
    /// <summary>
    ///     The class that the title bar has when the search box doesn't fit next to the application title and the button labels.
    /// </summary>
    private const string NarrowTitleBarClass = "narrow";

    /// <summary>
    ///     The class that the title bar has when the search box doesn't fit even without the application title and the button labels.
    /// </summary>
    /// <remarks>The title bar shows the search button in place of the search box.</remarks>
    private const string CollapsedSearchClass = "searchCollapsed";

    /// <summary>
    ///     The class that the collapsed title bar has while the search box is open over the application header and the appearance controls.
    /// </summary>
    private const string OpenSearchClass = "searchOpen";

    /// <summary>
    ///     The logger that records a failure to open the home page, or <see langword="null" /> in the Avalonia previewer.
    /// </summary>
    private readonly ILogger<PlaygroundWindow>? _logger;

    /// <summary>
    ///     The title bar width that fits the search box at its minimum width next to the application title and the button labels.
    /// </summary>
    /// <remarks>The window measures the width when it adds <see cref="NarrowTitleBarClass" /> to the title bar.</remarks>
    private double _fullTitleBarMinWidth;

    /// <summary>
    ///     The title bar width that fits the search box at its minimum width without the application title and the button labels.
    /// </summary>
    /// <remarks>The window measures the width when it adds <see cref="CollapsedSearchClass" /> to the title bar.</remarks>
    private double _narrowTitleBarMinWidth;

    /// <summary>
    ///     Initializes a new instance of the <see cref="PlaygroundWindow" /> class for the Avalonia previewer.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public PlaygroundWindow()
    {
        InitializeComponent();
        KeyBindings.Add(new KeyBinding { Gesture = new KeyGesture(Key.F, KeyModifiers.Control), Command = new RelayCommand(OpenSearch) });
        BreadcrumbBar.ItemClicked += OnBreadcrumbBarItemClicked;
        TitleBar.SizeChanged += OnTitleBarSizeChanged;
        AppearanceBar.SizeChanged += OnTitleBarSizeChanged;
        SearchBox.KeyDown += OnSearchBoxKeyDown;
        SearchBox.LostFocus += OnSearchBoxLostFocus;
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="PlaygroundWindow" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that describes the navigation pane and the home page.</param>
    /// <param name="appearance">The view model of the theme, density, and backdrop controls of the title bar.</param>
    /// <param name="navigationService">The service that shows the pages in the window's navigation page.</param>
    /// <param name="notificationService">The service that shows notifications in the window.</param>
    /// <param name="contentDialogService">The service that shows content dialogs over the window.</param>
    /// <param name="windowAppearanceService">The service that applies the requested window backdrop.</param>
    /// <param name="logger">The logger that records a failure to open the home page.</param>
    public PlaygroundWindow(
        PlaygroundViewModel viewModel,
        AppearanceViewModel appearance,
        INavigationService navigationService,
        INotificationService notificationService,
        IContentDialogService contentDialogService,
        IWindowAppearanceService windowAppearanceService,
        ILogger<PlaygroundWindow> logger) : this()
    {
        _logger = logger;
        windowAppearanceService.Register(this);
        AppearanceBar.DataContext = appearance;
        notificationService.SetHost(this);
        contentDialogService.SetHost(DialogHost);
        navigationService.SetHost(Pages);
        DataContext = viewModel;
    }

    /// <inheritdoc />
    protected override async void OnLoaded(RoutedEventArgs eventArgs)
    {
        try
        {
            base.OnLoaded(eventArgs);

            if (DataContext is not PlaygroundViewModel viewModel)
            {
                return;
            }

            await viewModel.ShowHomePageAsync();
        }
        catch (Exception exception)
        {
            if (_logger is not null)
            {
                LogHomePageFailed(_logger, exception);
            }
        }
    }

    [LoggerMessage(LogLevel.Error, "Home page could not be opened")]
    private static partial void LogHomePageFailed(ILogger logger, Exception exception);

    private void OnPaneToggleClick(object? sender, RoutedEventArgs eventArgs)
    {
        Drawer.IsOpen = !Drawer.IsOpen;
    }

    /// <summary>
    ///     Switches the title bar between the full, the narrow, and the collapsed layout.
    /// </summary>
    /// <remarks>
    ///     The window adds <see cref="NarrowTitleBarClass" /> to the title bar when the column of the search box becomes narrower than <see cref="global::Avalonia.Layout.Layoutable.MinWidth" /> of the search box.
    ///     It adds <see cref="CollapsedSearchClass" /> when the column is still too narrow without the title and the labels.
    ///     It removes each class when the title bar grows to the width that the window measured when it added the class.
    ///     A change of the button labels resizes the appearance bar and runs the check again.
    /// </remarks>
    private void UpdateTitleBarLayout()
    {
        var titleBarWidth = TitleBar.Bounds.Width;
        var classes = TitleBar.Classes;

        if (classes.Contains(CollapsedSearchClass))
        {
            if (titleBarWidth < _narrowTitleBarMinWidth)
            {
                return;
            }

            classes.Remove(OpenSearchClass);
            classes.Remove(CollapsedSearchClass);
            if (titleBarWidth >= _fullTitleBarMinWidth)
            {
                classes.Remove(NarrowTitleBarClass);
            }

            return;
        }

        if (classes.Contains(NarrowTitleBarClass) && titleBarWidth >= _fullTitleBarMinWidth)
        {
            classes.Remove(NarrowTitleBarClass);
            return;
        }

        var searchColumnWidth = TitleBar.ColumnDefinitions[Grid.GetColumn(SearchBox)].ActualWidth;
        if (searchColumnWidth >= SearchBox.MinWidth)
        {
            return;
        }

        var requiredWidth = titleBarWidth - searchColumnWidth + SearchBox.MinWidth;
        if (classes.Contains(NarrowTitleBarClass))
        {
            _narrowTitleBarMinWidth = requiredWidth;
            classes.Add(CollapsedSearchClass);
        }
        else
        {
            _fullTitleBarMinWidth = requiredWidth;
            classes.Add(NarrowTitleBarClass);
        }
    }

    /// <summary>
    ///     Moves the keyboard focus to the search box and opens the search box when the title bar shows the search button in its place.
    /// </summary>
    private void OpenSearch()
    {
        TitleBar.Classes.Set(OpenSearchClass, TitleBar.Classes.Contains(CollapsedSearchClass));
        SearchBox.Focus();
    }

    private void OnTitleBarSizeChanged(object? sender, SizeChangedEventArgs eventArgs)
    {
        UpdateTitleBarLayout();
    }

    private void OnSearchButtonClick(object? sender, RoutedEventArgs eventArgs)
    {
        OpenSearch();
    }

    /// <summary>
    ///     Closes the open search box on Escape when the search box has no drop-down to close.
    /// </summary>
    private void OnSearchBoxKeyDown(object? sender, KeyEventArgs eventArgs)
    {
        if (eventArgs.Key != Key.Escape || !TitleBar.Classes.Contains(OpenSearchClass))
        {
            return;
        }

        TitleBar.Classes.Remove(OpenSearchClass);
        SearchButton.Focus();
        eventArgs.Handled = true;
    }

    /// <summary>
    ///     Closes the open search box when the keyboard focus leaves it for a control outside its drop-down.
    /// </summary>
    private void OnSearchBoxLostFocus(object? sender, FocusChangedEventArgs eventArgs)
    {
        if (SearchBox.IsDropDownOpen || eventArgs.NewFocusedElement is Visual visual && SearchBox.IsVisualAncestorOf(visual))
        {
            return;
        }

        TitleBar.Classes.Remove(OpenSearchClass);
    }

    private void OnBreadcrumbBarItemClicked(object? sender, BreadcrumbBarItemClickedEventArgs eventArgs)
    {
        if (eventArgs.Item is NavigationBreadcrumb breadcrumb && DataContext is PlaygroundViewModel viewModel)
        {
            viewModel.GoToBreadcrumbCommand.Execute(breadcrumb);
        }
    }
}
