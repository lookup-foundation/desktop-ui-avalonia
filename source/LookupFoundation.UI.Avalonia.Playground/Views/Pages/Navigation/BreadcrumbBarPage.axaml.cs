using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Navigation;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Navigation;

/// <summary>
///     Represents the page with the examples of the breadcrumb bar.
/// </summary>
/// <remarks>
///     The breadcrumb bar reports a click through an event.
///     The page passes each click to the view model.
/// </remarks>
public sealed partial class BreadcrumbBarPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="BreadcrumbBarPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public BreadcrumbBarPage()
    {
        InitializeComponent();
        TextBar.ItemClicked += OnTextBarItemClicked;
        FolderBar.ItemClicked += OnFolderBarItemClicked;
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="BreadcrumbBarPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public BreadcrumbBarPage(BreadcrumbBarViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }

    private void OnTextBarItemClicked(object? sender, BreadcrumbBarItemClickedEventArgs eventArgs)
    {
        (DataContext as BreadcrumbBarViewModel)?.ReportBreadcrumbClick(eventArgs.Index, eventArgs.Item);
    }

    private void OnFolderBarItemClicked(object? sender, BreadcrumbBarItemClickedEventArgs eventArgs)
    {
        if (eventArgs.Item is BreadcrumbFolder folder && DataContext is BreadcrumbBarViewModel viewModel)
        {
            viewModel.OpenFolderCommand.Execute(folder);
        }
    }
}
