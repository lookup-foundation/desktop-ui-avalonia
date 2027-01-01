using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;
using TreeDataGrid.Abstractions;
using TreeDataGrid.Abstractions.Models;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Collections;

/// <summary>
///     Represents the view model of the sticky rows page: the folders of the examples, the options of the first example, and the code of each example.
/// </summary>
[UsedImplicitly]
public sealed partial class StickyRowsViewModel : ObservableObject
{
    /// <summary>
    ///     The key of the presentation that draws the names of the entries with a template of the page.
    /// </summary>
    public const string FileNamePresentationKey = "FileName";

    /// <summary>
    ///     Initializes a new instance of the <see cref="StickyRowsViewModel" /> class.
    /// </summary>
    public StickyRowsViewModel()
    {
        var folders = SampleFaker.Create().NestedFolders();

        Folders = CreateSource(folders);
        Folders.Columns.Add(new TextColumn<FileEntry, string>("Details", entry => entry.Details, new GridLength(200)));

        TargetFolders = CreateSource(folders);
    }

    /// <summary>
    ///     Gets the source of the first example.
    /// </summary>
    public HierarchicalTreeDataGridSource<FileEntry> Folders { get; }

    /// <summary>
    ///     Gets the source of the example that scrolls to a file.
    /// </summary>
    public HierarchicalTreeDataGridSource<FileEntry> TargetFolders { get; }

    /// <summary>
    ///     Gets or sets a value indicating whether the tree of the first example has sticky rows.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FoldersXaml))]
    public partial bool HasStickyRows { get; set; } = true;

    /// <summary>
    ///     Gets or sets the maximum number of sticky rows of the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FoldersXaml))]
    public partial int MaxRows { get; set; }

    /// <summary>
    ///     Gets or sets the height of the tree of the first example.
    /// </summary>
    [ObservableProperty]
    public partial double TreeHeight { get; set; } = 400;

    /// <summary>
    ///     Gets the XAML of the first example with the current options.
    /// </summary>
    public string FoldersXaml => XamlSnippet.WriteElement("TreeDataGrid", [("Model", "{Binding Folders}"), XamlSnippet.Attribute("ui:StickyRows.IsEnabled", HasStickyRows, defaultValue: false), XamlSnippet.Attribute("ui:StickyRows.MaxRows", MaxRows, defaultValue: 0)]);

    /// <summary>
    ///     Gets the XAML of the example that scrolls to a file.
    /// </summary>
    public string TargetFoldersXaml { get; } = XamlSnippet.WriteElement("TreeDataGrid", [("x:Name", "FolderTree"), ("Model", "{Binding Folders}"), ("ShowColumnHeaders", "False"), ("ui:StickyRows.IsEnabled", "True")]);

    /// <summary>
    ///     Gets the C# that scrolls to a file.
    /// </summary>
    public string TargetFoldersCode { get; } =
        """
        var rowIndex = Folders.Rows.ModelIndexToRowIndex(filePath);
        FolderTree.RowsPresenter?.BringIntoView(rowIndex);
        """;

    /// <summary>
    ///     Selects the first file of the next folder in the example that scrolls to a file.
    /// </summary>
    /// <returns>The index of the selected row.</returns>
    public int SelectNextFile()
    {
        var rows = TargetFolders.Rows;
        var selectedIndex = rows.ModelIndexToRowIndex(TargetFolders.RowSelection!.SelectedIndex);
        var files = Enumerable.Range(start: 1, rows.Count - 1).Where(index => IsFolder(index - 1) && !IsFolder(index)).ToList();
        var nextFile = files.FirstOrDefault(index => index > selectedIndex, files[0]);

        TargetFolders.RowSelection.SelectedIndex = rows.RowIndexToModelIndex(nextFile);
        return nextFile;

        bool IsFolder(int index)
        {
            return rows[index].Model is FileEntry { IsFolder: true };
        }
    }

    private static HierarchicalTreeDataGridSource<FileEntry> CreateSource(IReadOnlyList<FileEntry> folders)
    {
        var source = new HierarchicalTreeDataGridSource<FileEntry>(folders)
        {
            Columns =
            {
                new HierarchicalExpanderColumn<FileEntry>(new TemplateColumn<FileEntry>("Name", FileNamePresentationKey, GridLength.Star), entry => entry.Children)
            }
        };

        source.ExpandAll();
        return source;
    }
}
