using Avalonia.Controls;
using Avalonia.Interactivity;
using LookupFoundation.UI.Avalonia.Playground.SampleData;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Collections;
using TreeDataGrid.Controls.A.Models.TreeDataGrid;
using TreeDataGrid.Controls.A.Presentation;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Collections;

/// <summary>
///     Represents the page with the examples of the sticky rows of a tree.
/// </summary>
public sealed partial class StickyRowsPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="StickyRowsPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public StickyRowsPage()
    {
        InitializeComponent();

        FolderTree.PresentationOptions = CreateFileNamePresentation();
        TargetTree.PresentationOptions = CreateFileNamePresentation();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="StickyRowsPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public StickyRowsPage(StickyRowsViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }

    private static TreeDataGridPresentationOptions<FileEntry> CreateFileNamePresentation()
    {
        return new TreeDataGridPresentationOptions<FileEntry>
        {
            Columns =
            {
                [StickyRowsViewModel.FileNamePresentationKey] = column => new TemplateColumn<FileEntry>(column.Header, "FileNameTemplate")
            }
        };
    }

    private void OnNextFileClick(object? sender, RoutedEventArgs eventArgs)
    {
        if (DataContext is StickyRowsViewModel viewModel)
        {
            TargetTree.RowsPresenter?.BringIntoView(viewModel.SelectNextFile());
        }
    }
}
