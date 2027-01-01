using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.SampleData;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Collections;
using TreeDataGrid.Controls.A.Models.TreeDataGrid;
using TreeDataGrid.Controls.A.Presentation;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Collections;

/// <summary>
///     Represents the page with the examples of the tree data grid.
/// </summary>
public sealed partial class TreeDataGridPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="TreeDataGridPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public TreeDataGridPage()
    {
        InitializeComponent();

        IconTree.PresentationOptions = CreateFileNamePresentation("IconNameTemplate");
        LoadingTree.PresentationOptions = CreateFileNamePresentation("LoadingNameTemplate");
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="TreeDataGridPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public TreeDataGridPage(TreeDataGridViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }

    private static TreeDataGridPresentationOptions<FileEntry> CreateFileNamePresentation(string templateKey)
    {
        return new TreeDataGridPresentationOptions<FileEntry>
        {
            Columns =
            {
                [TreeDataGridViewModel.FileNamePresentationKey] = column => new TemplateColumn<FileEntry>(column.Header, templateKey)
            }
        };
    }
}
