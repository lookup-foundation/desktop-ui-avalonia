using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.MenusAndToolbars;

/// <summary>
///     Represents the view model of the context menu page: the files of the list example, the lock of the note example, and the commands each menu reports.
/// </summary>
[UsedImplicitly]
public sealed partial class ContextMenuViewModel : ObservableObject
{
    /// <summary>
    ///     Gets the XAML of the note example.
    /// </summary>
    public static string NoteXaml { get; } = XamlSnippet.WriteElement("Border",
        [
            ("Padding", "24,16"),
            ("HorizontalAlignment", "Left"),
            ("CornerRadius", "{DynamicResource OverlayCornerRadius}"),
            ("Background", "{DynamicResource SubtleFillColorSecondaryBrush}"),
            ("BorderBrush", "{DynamicResource CardStrokeColorDefaultBrush}"),
            ("BorderThickness", "1")
        ],
        XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "12")],
            XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Note"), ("FontSize", "24")]),
            XamlSnippet.WriteElement("TextBlock", [("VerticalAlignment", "Center"), ("Text", "Right-click the note")])),
        XamlSnippet.WriteElement("Border.ContextMenu", [],
            XamlSnippet.WriteElement("ContextMenu", [("Opening", "OnNoteMenuOpening")],
                WriteMenuItem("Edit", "Edit", "{Binding RunNoteCommand}"),
                WriteMenuItem("Pin", "Pin", "{Binding RunNoteCommand}"),
                XamlSnippet.WriteElement("Separator", []),
                WriteMenuItem("Delete", "Delete", "{Binding RunNoteCommand}"))));

    /// <summary>
    ///     Initializes a new instance of the <see cref="ContextMenuViewModel" /> class.
    /// </summary>
    public ContextMenuViewModel()
    {
        SelectedFile = Files[0];
    }

    /// <summary>
    ///     Gets the files of the list example.
    /// </summary>
    public IReadOnlyList<FileEntry> Files { get; } = SampleFaker.Create().Files();

    /// <summary>
    ///     Gets the placements the list example offers.
    /// </summary>
    public IReadOnlyList<PlacementMode> Placements { get; } = [PlacementMode.Pointer, PlacementMode.Bottom, PlacementMode.Right, PlacementMode.Top];

    /// <summary>
    ///     Gets or sets the file selected in the list example, the target of the commands of its context menu.
    /// </summary>
    [ObservableProperty]
    public partial FileEntry? SelectedFile { get; set; }

    /// <summary>
    ///     Gets or sets where the context menu of the list example opens: at the pointer or next to the list.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ListXaml))]
    public partial PlacementMode Placement { get; set; } = PlacementMode.Pointer;

    /// <summary>
    ///     Gets the line under the list example that names the command clicked last and its file.
    /// </summary>
    /// <value>An empty string until the first click.</value>
    [ObservableProperty]
    public partial string ListOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets or sets a value indicating whether the note of the note example is locked.
    /// </summary>
    /// <remarks>A locked note doesn't open its context menu.</remarks>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanOpenNoteMenu))]
    public partial bool IsNoteLocked { get; set; }

    /// <summary>
    ///     Gets the line under the note example that names the last opening or command.
    /// </summary>
    /// <value>An empty string until the first right-click.</value>
    [ObservableProperty]
    public partial string NoteOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets a value indicating whether the context menu of the note example opens: only while the note isn't locked.
    /// </summary>
    public bool CanOpenNoteMenu => !IsNoteLocked;

    /// <summary>
    ///     Gets the XAML of the list example with the current placement.
    /// </summary>
    public string ListXaml => XamlSnippet.WriteElement("ListBox",
        [
            ("ItemsSource", "{Binding Files}"),
            ("SelectedItem", "{Binding SelectedFile}")
        ],
        XamlSnippet.WriteElement("ListBox.ItemTemplate", [],
            XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "models:FileEntry")],
                XamlSnippet.WriteElement("Grid",
                    [
                        ("Margin", "0,8"),
                        ("ColumnDefinitions", "Auto,*"),
                        ("ColumnSpacing", "12")
                    ],
                    XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Document"), ("FontSize", "20")]),
                    XamlSnippet.WriteElement("StackPanel", [("Grid.Column", "1")],
                        XamlSnippet.WriteElement("TextBlock", [("Text", "{Binding Name}")]),
                        XamlSnippet.WriteElement("TextBlock",
                        [
                            ("Theme", "{StaticResource CaptionTextBlockStyle}"),
                            ("Foreground", "{DynamicResource TextFillColorSecondaryBrush}"),
                            ("Text", "{Binding Details}")
                        ]))))),
        XamlSnippet.WriteElement("ListBox.ContextMenu", [],
            XamlSnippet.WriteElement("ContextMenu",
                [XamlSnippet.Attribute("Placement", Placement, PlacementMode.Pointer)],
                WriteMenuItem("Open", "Open", "{Binding RunCommand}"),
                WriteMenuItem("Rename", "Rename", "{Binding RunCommand}", "F2"),
                XamlSnippet.WriteElement("Separator", []),
                WriteMenuItem("Delete", "Delete", "{Binding RunCommand}", "Delete"))));

    /// <summary>
    ///     Reports an attempt to open the context menu of the note example.
    /// </summary>
    /// <remarks>The view cancels the opening when <see cref="CanOpenNoteMenu" /> is <see langword="false" />.</remarks>
    public void ReportNoteMenuOpening()
    {
        NoteOutput = CanOpenNoteMenu ? "Opened the menu" : "Canceled the opening of the locked note";
    }

    [RelayCommand]
    private void Run(string command)
    {
        ListOutput = SelectedFile is null ? $"Clicked {command}" : $"Clicked {command} on {SelectedFile.Name}";
    }

    [RelayCommand]
    private void RunNote(string command)
    {
        NoteOutput = $"Clicked {command}";
    }

    /// <summary>
    ///     Writes a menu item with an icon that passes its header to the command.
    /// </summary>
    /// <param name="header">The header of the item and the parameter of the command.</param>
    /// <param name="symbol">The name of the icon.</param>
    /// <param name="command">The binding to the command.</param>
    /// <param name="inputGesture">The key the item shows, or <see langword="null" /> for none.</param>
    /// <returns>The XAML of the menu item.</returns>
    private static string WriteMenuItem(string header, string symbol, string command, string? inputGesture = null)
    {
        return XamlSnippet.WriteElement("MenuItem",
            [
                ("Header", header),
                ("InputGesture", inputGesture),
                ("Command", command),
                ("CommandParameter", header)
            ],
            XamlSnippet.WriteElement("MenuItem.Icon", [], XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", symbol)])));
    }
}
