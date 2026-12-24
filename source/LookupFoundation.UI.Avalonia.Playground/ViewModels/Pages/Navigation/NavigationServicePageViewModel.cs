using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Navigation;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

/// <summary>
///     Represents the view model of a page that the navigation service example opens: the text that names the page.
/// </summary>
public sealed partial class NavigationServicePageViewModel : ObservableObject, INavigationAware
{
    /// <summary>
    ///     Gets the text that the page shows.
    /// </summary>
    /// <value>An empty string until the page receives its header.</value>
    [ObservableProperty]
    public partial string Text { get; private set; } = string.Empty;

    /// <inheritdoc />
    /// <remarks>
    ///     The page shows the text of the header that the parameter names.
    ///     A <see langword="null" /> parameter doesn't change the text.
    /// </remarks>
    public void OnNavigatedTo(object? parameter)
    {
        if (parameter is string header)
        {
            Text = NavigationPageViewModel.PageText(header);
        }
    }
}
