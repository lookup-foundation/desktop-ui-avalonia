using System.Collections.ObjectModel;
using System.ComponentModel;
using Bogus;
using CommunityToolkit.Mvvm.ComponentModel;
using Humanizer;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;
using TreeDataGrid.Abstractions;
using TreeDataGrid.Abstractions.Models;
using TreeDataGridGridLinesVisibility = TreeDataGrid.Controls.A.TreeDataGridGridLinesVisibility;
using TreeDataGridSelectionMode = TreeDataGrid.Controls.A.TreeDataGridSelectionMode;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Collections;

/// <summary>
///     Represents the view model of the tree data grid page: the sources of the examples, the options of the folder example, the code they produce, and the output of the selection.
/// </summary>
[UsedImplicitly]
public sealed partial class TreeDataGridViewModel : ObservableObject
{
    /// <summary>
    ///     The key of the presentation that draws the names of the entries with a template of the page.
    /// </summary>
    public const string FileNamePresentationKey = "FileName";

    /// <summary>
    ///     The time that a simulated request for the files of a folder takes.
    /// </summary>
    public static readonly TimeSpan LoadingDuration = TimeSpan.FromSeconds(1.5);

    /// <summary>
    ///     The entry that a folder shows while its files load.
    /// </summary>
    /// <remarks>The template of the page draws an entry without a name as a skeleton.</remarks>
    private static readonly FileEntry LoadingPlaceholder = new() { Name = string.Empty };

    /// <summary>
    ///     The generator that draws the files of a loaded folder.
    /// </summary>
    private readonly Faker _faker = SampleFaker.Create();

    /// <summary>
    ///     The folders whose files are loaded or requested.
    /// </summary>
    private readonly HashSet<FileEntry> _requestedFolders = [];

    /// <summary>
    ///     The clock that measures the time a folder takes to load.
    /// </summary>
    private readonly TimeProvider _timeProvider;

    /// <summary>
    ///     Initializes a new instance of the <see cref="TreeDataGridViewModel" /> class.
    /// </summary>
    /// <param name="timeProvider">The clock that measures the time a folder takes to load.</param>
    public TreeDataGridViewModel(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;

        var folders = _faker.Folders();
        Folders = CreateSource(folders);
        Folders.Expand(new IndexPath(0));
        Folders.RowSelection!.SelectionChanged += (_, _) => OnPropertyChanged(nameof(FoldersOutput));

        IconFolders = CreateTemplateSource(folders);
        IconFolders.Expand(new IndexPath(0));

        LoadingFolders = CreateTemplateSource([.. Enumerable.Range(start: 0, count: 3).Select(_ => new FileEntry { Name = _faker.FolderName(), Children = new ObservableCollection<FileEntry> { LoadingPlaceholder } })]);
        LoadingFolders.RowExpanding += OnLoadingFolderExpanding;
    }

    /// <summary>
    ///     Gets a source with a folder and a file for a tree data grid of the state matrix.
    /// </summary>
    /// <remarks>Each read creates a source: the source stores the selection, and the grids of the matrix don't share it.</remarks>
    public static HierarchicalTreeDataGridSource<FileEntry> StateFolders => CreateStateSource(sortDirection: null);

    /// <summary>
    ///     Gets a source sorted by name from A to Z for a tree data grid of the state matrix.
    /// </summary>
    public static HierarchicalTreeDataGridSource<FileEntry> AscendingStateFolders => CreateStateSource(ListSortDirection.Ascending);

    /// <summary>
    ///     Gets a source sorted by name from Z to A for a tree data grid of the state matrix.
    /// </summary>
    public static HierarchicalTreeDataGridSource<FileEntry> DescendingStateFolders => CreateStateSource(ListSortDirection.Descending);

    /// <summary>
    ///     Gets the selection modes the folder example offers.
    /// </summary>
    public IReadOnlyList<TreeDataGridSelectionMode> SelectionModes { get; } = [TreeDataGridSelectionMode.Row, TreeDataGridSelectionMode.Row | TreeDataGridSelectionMode.Multiple];

    /// <summary>
    ///     Gets the grid lines the folder example offers.
    /// </summary>
    public IReadOnlyList<TreeDataGridGridLinesVisibility> GridLines { get; } = Enum.GetValues<TreeDataGridGridLinesVisibility>();

    /// <summary>
    ///     Gets the source of the folder example.
    /// </summary>
    public HierarchicalTreeDataGridSource<FileEntry> Folders { get; }

    /// <summary>
    ///     Gets the source of the example with icons.
    /// </summary>
    public HierarchicalTreeDataGridSource<FileEntry> IconFolders { get; }

    /// <summary>
    ///     Gets the source of the example whose folders load their files when a person expands them.
    /// </summary>
    public HierarchicalTreeDataGridSource<FileEntry> LoadingFolders { get; }

    /// <summary>
    ///     Gets or sets the selection mode of the folder example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FoldersXaml))]
    public partial TreeDataGridSelectionMode SelectionMode { get; set; } = TreeDataGridSelectionMode.Row;

    /// <summary>
    ///     Gets or sets the lines between the cells of the folder example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FoldersXaml))]
    public partial TreeDataGridGridLinesVisibility GridLinesVisibility { get; set; } = TreeDataGridGridLinesVisibility.None;

    /// <summary>
    ///     Gets or sets a value indicating whether every second row of the folder example has a background.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FoldersXaml))]
    public partial bool AreAlternatingRowsEnabled { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the folder example shows its column headers.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FoldersXaml))]
    public partial bool ShowColumnHeaders { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether a person can resize the columns of the folder example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FoldersXaml))]
    public partial bool CanUserResizeColumns { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether a person can sort the folder example by a column.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FoldersXaml))]
    public partial bool CanUserSortColumns { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the folder example is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FoldersXaml))]
    public partial bool IsGridEnabled { get; set; } = true;

    /// <summary>
    ///     Gets the line under the folder example that reports the selected entries.
    /// </summary>
    /// <value>An empty string until the first selection.</value>
    public string FoldersOutput => Folders.RowSelection!.SelectedItems switch
    {
        [] => string.Empty,
        [var entry] => $"Selected: {entry?.Name}",
        var entries => $"Selected: {"entry".ToQuantity(entries.Count)}"
    };

    /// <summary>
    ///     Gets the XAML of the folder example with the current options.
    /// </summary>
    public string FoldersXaml => XamlSnippet.WriteElement("TreeDataGrid",
    [
        ("Model", "{Binding Folders}"),
        XamlSnippet.Attribute("SelectionMode", SelectionMode, TreeDataGridSelectionMode.Row),
        XamlSnippet.Attribute("GridLinesVisibility", GridLinesVisibility, TreeDataGridGridLinesVisibility.None),
        XamlSnippet.Attribute("AreAlternatingRowsEnabled", AreAlternatingRowsEnabled, defaultValue: false),
        XamlSnippet.Attribute("ShowColumnHeaders", ShowColumnHeaders, defaultValue: true),
        XamlSnippet.Attribute("CanUserResizeColumns", CanUserResizeColumns, defaultValue: false),
        XamlSnippet.Attribute("CanUserSortColumns", CanUserSortColumns, defaultValue: true),
        XamlSnippet.Attribute("IsEnabled", IsGridEnabled, defaultValue: true)
    ]);

    /// <summary>
    ///     Gets the C# that creates the source of the folder example.
    /// </summary>
    public string FoldersCode { get; } =
        """
        // using TreeDataGrid.Abstractions;
        // using TreeDataGrid.Abstractions.Models;
        Folders = new HierarchicalTreeDataGridSource<FileEntry>(entries)
        {
            Columns =
            {
                new HierarchicalExpanderColumn<FileEntry>(
                    new TextColumn<FileEntry, string>("Name", entry => entry.Name, GridLength.Star),
                    entry => entry.Children),
                new TextColumn<FileEntry, string>("Details", entry => entry.Details, new GridLength(200))
            }
        };
        """;

    /// <summary>
    ///     Gets the XAML of the example with icons.
    /// </summary>
    public string IconFoldersXaml { get; } = string.Join(separator: '\n',
        XamlSnippet.WriteElement("DataTemplate", [("x:Key", "IconNameTemplate"), ("x:DataType", "models:FileEntry")],
            XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "8")],
                XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Folder"), ("IsVisible", "{Binding IsFolder}")]),
                XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Document"), ("IsVisible", "{Binding !IsFolder}")]),
                XamlSnippet.WriteElement("TextBlock", [("Text", "{Binding Name}")]))),
        string.Empty,
        XamlSnippet.WriteElement("TreeDataGrid", [("x:Name", "FolderTree"), ("Model", "{Binding Folders}"), ("ShowColumnHeaders", "False")]));

    /// <summary>
    ///     Gets the C# that connects the column of the example with icons to its template.
    /// </summary>
    public string IconFoldersCode { get; } =
        """
        // The view model names the presentation of the column
        // using TreeDataGrid.Abstractions.Models;
        new HierarchicalExpanderColumn<FileEntry>(
            new TemplateColumn<FileEntry>("Name", "FileName", GridLength.Star),
            entry => entry.Children)

        // The view maps the name to a template before it sets the data context
        // using TreeDataGrid.Controls.A.Models.TreeDataGrid;
        // using TreeDataGrid.Controls.A.Presentation;
        FolderTree.PresentationOptions = new TreeDataGridPresentationOptions<FileEntry>
        {
            Columns =
            {
                ["FileName"] = column => new TemplateColumn<FileEntry>(column.Header, "IconNameTemplate")
            }
        };
        """;

    /// <summary>
    ///     Gets the XAML of the example whose folders load their files.
    /// </summary>
    public string LoadingFoldersXaml { get; } = string.Join(separator: '\n',
        XamlSnippet.WriteElement("DataTemplate", [("x:Key", "LoadingNameTemplate"), ("x:DataType", "models:FileEntry")],
            XamlSnippet.WriteElement("Panel", [],
                XamlSnippet.WriteElement("ui:Skeleton", [("Width", "160"), ("IsVisible", "{Binding Name, Converter={x:Static StringConverters.IsNullOrEmpty}}")]),
                XamlSnippet.WriteElement("TextBlock", [("Text", "{Binding Name}")]))),
        string.Empty,
        XamlSnippet.WriteElement("TreeDataGrid", [("x:Name", "FolderTree"), ("Model", "{Binding Folders}"), ("ShowColumnHeaders", "False")]));

    /// <summary>
    ///     Gets the C# that loads the files of an expanded folder.
    /// </summary>
    public string LoadingFoldersCode { get; } =
        """
        // The children of each folder start with a placeholder: new ObservableCollection<FileEntry> { new() { Name = string.Empty } }
        Folders.RowExpanding += OnFolderExpanding;

        private async void OnFolderExpanding(object? sender, RowEventArgs<HierarchicalRow<FileEntry>> eventArgs)
        {
            var folder = eventArgs.Row.Model;
            if (!_requestedFolders.Add(folder))
            {
                return;
            }

            var files = (ObservableCollection<FileEntry>)folder.Children!;
            foreach (var file in await LoadFilesAsync(folder))
            {
                files.Add(file);
            }

            files.RemoveAt(0);
        }
        """;

    private static HierarchicalTreeDataGridSource<FileEntry> CreateSource(IReadOnlyList<FileEntry> entries)
    {
        return new HierarchicalTreeDataGridSource<FileEntry>(entries)
        {
            Columns =
            {
                new HierarchicalExpanderColumn<FileEntry>(new TextColumn<FileEntry, string>("Name", entry => entry.Name, GridLength.Star), entry => entry.Children),
                new TextColumn<FileEntry, string>("Details", entry => entry.Details, new GridLength(200))
            }
        };
    }

    private static HierarchicalTreeDataGridSource<FileEntry> CreateTemplateSource(IReadOnlyList<FileEntry> entries)
    {
        return new HierarchicalTreeDataGridSource<FileEntry>(entries)
        {
            Columns =
            {
                new HierarchicalExpanderColumn<FileEntry>(new TemplateColumn<FileEntry>("Name", FileNamePresentationKey, GridLength.Star), entry => entry.Children)
            }
        };
    }

    private static HierarchicalTreeDataGridSource<FileEntry> CreateStateSource(ListSortDirection? sortDirection)
    {
        var source = new HierarchicalTreeDataGridSource<FileEntry>([new FileEntry { Name = "Letters", Children = [new FileEntry { Name = "Invitation to the summer party.docx" }] }])
        {
            Columns =
            {
                new HierarchicalExpanderColumn<FileEntry>(new TextColumn<FileEntry, string>("Name", entry => entry.Name, GridLength.Star), entry => entry.Children)
            }
        };

        source.ExpandAll();
        if (sortDirection is { } direction)
        {
            source.SortBy(source.Columns[0], direction);
        }

        return source;
    }

    // The playground logs an exception that the handler doesn't catch.
    // ReSharper disable once AsyncVoidEventHandlerMethod
    private async void OnLoadingFolderExpanding(object? sender, RowEventArgs<HierarchicalRow<FileEntry>> eventArgs)
    {
        var folder = eventArgs.Row.Model;
        if (!_requestedFolders.Add(folder))
        {
            return;
        }

        await Task.Delay(LoadingDuration, _timeProvider);

        var files = (ObservableCollection<FileEntry>)folder.Children!;
        foreach (var file in _faker.Files(count: 4))
        {
            files.Add(file);
        }

        files.RemoveAt(0);
    }
}
