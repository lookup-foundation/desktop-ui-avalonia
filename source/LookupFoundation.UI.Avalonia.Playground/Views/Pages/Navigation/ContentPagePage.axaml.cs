using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Navigation;

/// <summary>
///     Represents the page with the examples of the content page.
/// </summary>
public sealed partial class ContentPagePage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ContentPagePage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public ContentPagePage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ContentPagePage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public ContentPagePage(ContentPageViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
