using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Layout;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Navigation;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Navigation;

/// <summary>
///     Represents the page with the examples of the navigation page.
/// </summary>
/// <remarks>
///     A page of a navigation page is a view.
///     The code-behind creates, pushes, and pops the pages and reports each navigation to the view model.
///     The navigation service example has its own service with the navigation page of the example as the host.
/// </remarks>
public sealed partial class NavigationPagePage : UserControl
{
    private readonly NavigationService _navigationService = new(new NavigationServicePageFactory());

    private TextBox? _folderNameBox;

    /// <summary>
    ///     The index of the tab of the navigation service example that shows its page, or -1 before the first tab opens.
    /// </summary>
    private int _serviceTabIndex = -1;

    /// <summary>
    ///     Initializes a new instance of the <see cref="NavigationPagePage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public NavigationPagePage()
    {
        InitializeComponent();
        Pages.Pushed += OnPagesPushed;
        Pages.Popped += OnPagesPopped;
        Pages.PoppedToRoot += OnPagesPoppedToRoot;
        FormPages.ModalPushed += OnFormPagesModalPushed;
        _navigationService.SetHost(ServicePages);
        _navigationService.Navigated += OnNavigationServiceNavigated;
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="NavigationPagePage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public NavigationPagePage(NavigationPageViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }

    private void OnPagesPushed(object? sender, NavigationEventArgs eventArgs)
    {
        (DataContext as NavigationPageViewModel)?.ReportNavigation($"Pushed {eventArgs.Page.Header}", Pages.StackDepth);
    }

    private void OnPagesPopped(object? sender, NavigationEventArgs eventArgs)
    {
        // A pop to the root page raises Popped for each page it removes and then PoppedToRoot once.
        if (eventArgs.NavigationType == NavigationType.Pop)
        {
            (DataContext as NavigationPageViewModel)?.ReportNavigation($"Popped {eventArgs.Page.Header}", Pages.StackDepth);
        }
    }

    private void OnPagesPoppedToRoot(object? sender, NavigationEventArgs eventArgs)
    {
        (DataContext as NavigationPageViewModel)?.ReportNavigation($"Popped to {eventArgs.Page.Header}", Pages.StackDepth);
    }

    private void OnFormPagesModalPushed(object? sender, ModalPushedEventArgs eventArgs)
    {
        (DataContext as NavigationPageViewModel)?.ReportFormOpened();
    }

    // The playground logs an exception that the handler doesn't catch.
    // ReSharper disable once AsyncVoidEventHandlerMethod
    private async void OnPushClick(object? sender, RoutedEventArgs eventArgs)
    {
        if (DataContext is not NavigationPageViewModel { CanPush: true } viewModel)
        {
            return;
        }

        var page = new ContentPage
        {
            Header = viewModel.NextHeader,
            Content = new TextBlock { Margin = new Thickness(16), Text = NavigationPageViewModel.PageText(viewModel.NextHeader) }
        };

        NavigationPage.SetHasNavigationBar(page, viewModel.HasNavigationBar);
        NavigationPage.SetHasBackButton(page, viewModel.HasBackButton);
        NavigationPage.SetIsBackButtonEnabled(page, viewModel.IsBackButtonEnabled);
        NavigationPage.SetBarLayoutBehavior(page, viewModel.BarLayoutBehavior);
        await Pages.PushAsync(page);
    }

    // The playground logs an exception that the handler doesn't catch.
    // ReSharper disable once AsyncVoidEventHandlerMethod
    private async void OnPopClick(object? sender, RoutedEventArgs eventArgs)
    {
        await Pages.PopAsync();
    }

    // The playground logs an exception that the handler doesn't catch.
    // ReSharper disable once AsyncVoidEventHandlerMethod
    private async void OnPopToRootClick(object? sender, RoutedEventArgs eventArgs)
    {
        await Pages.PopToRootAsync();
    }

    // The playground logs an exception that the handler doesn't catch.
    // ReSharper disable once AsyncVoidEventHandlerMethod
    private async void OnServiceTabsSelectionChanged(object? sender, SelectionChangedEventArgs eventArgs)
    {
        if (sender is not TabStrip { SelectedItem: string tab } tabs)
        {
            return;
        }

        // The first page of a navigation page appears without a slide
        var isFirstTab = _serviceTabIndex < 0;
        var effect = tabs.SelectedIndex < _serviceTabIndex ? SlideNavigationTransitionEffect.FromLeft : SlideNavigationTransitionEffect.FromRight;
        _serviceTabIndex = tabs.SelectedIndex;

        await _navigationService.SetRootAsync(typeof(NavigationServicePageViewModel), tab, tab, effect);
        ReportServiceNavigation(isFirstTab ? $"Opened {tab}" : $"Opened {tab} from the {(effect == SlideNavigationTransitionEffect.FromLeft ? "left" : "right")}");
    }

    // The playground logs an exception that the handler doesn't catch.
    // ReSharper disable once AsyncVoidEventHandlerMethod
    private async void OnServicePushClick(object? sender, RoutedEventArgs eventArgs)
    {
        const string header = NavigationPageViewModel.ServiceDetailHeader;
        await _navigationService.PushAsync(typeof(NavigationServicePageViewModel), header, header);
        ReportServiceNavigation($"Pushed {header}");
    }

    // The playground logs an exception that the handler doesn't catch.
    // ReSharper disable once AsyncVoidEventHandlerMethod
    private async void OnServiceGoBackClick(object? sender, RoutedEventArgs eventArgs)
    {
        await _navigationService.GoBackAsync();
        ReportServiceNavigation($"Returned to {ServicePages.CurrentPage?.Header}");
    }

    private void OnNavigationServiceNavigated(object? sender, EventArgs eventArgs)
    {
        (DataContext as NavigationPageViewModel)?.CanServiceGoBack = _navigationService.CanGoBack;
    }

    private void ReportServiceNavigation(string navigation)
    {
        (DataContext as NavigationPageViewModel)?.ReportServiceNavigation(navigation);
    }

    // The playground logs an exception that the handler doesn't catch.
    // ReSharper disable once AsyncVoidEventHandlerMethod
    private async void OnNewFolderClick(object? sender, RoutedEventArgs eventArgs)
    {
        var createButton = new Button { Content = "Create" };
        createButton.Click += OnCreateFolderClick;
        _folderNameBox = new TextBox { PlaceholderText = "Folder name" };

        var form = new ContentPage
        {
            Header = NavigationPageViewModel.FormHeader,
            Content = new StackPanel
            {
                Margin = new Thickness(16),
                Spacing = 12,
                VerticalAlignment = VerticalAlignment.Top,
                Children =
                {
                    _folderNameBox,
                    createButton
                }
            }
        };

        await FormPages.PushModalAsync(form);
    }

    // The playground logs an exception that the handler doesn't catch.
    // ReSharper disable once AsyncVoidEventHandlerMethod
    private async void OnCreateFolderClick(object? sender, RoutedEventArgs eventArgs)
    {
        (DataContext as NavigationPageViewModel)?.ReportFolderCreated(_folderNameBox?.Text);
        await FormPages.PopModalAsync();
    }

    /// <summary>
    ///     Represents the factory of the pages that the navigation service example opens.
    /// </summary>
    /// <remarks>Each page shows its view model through the data template of the view.</remarks>
    private sealed class NavigationServicePageFactory : INavigationPageFactory
    {
        public Control Create(Type pageType)
        {
            var viewModel = new NavigationServicePageViewModel();

            return new ContentControl
            {
                DataContext = viewModel,
                Content = viewModel
            };
        }
    }
}
