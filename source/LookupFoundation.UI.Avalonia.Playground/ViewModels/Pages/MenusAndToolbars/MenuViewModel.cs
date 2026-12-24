using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.MenusAndToolbars;

/// <summary>
///     Represents the view model of the menu page: the commands of the menu bar, the commands of the edit items with the state they run on, and the toggled view items.
/// </summary>
[UsedImplicitly]
public sealed partial class MenuViewModel : ObservableObject
{
    /// <summary>
    ///     The binding of the items of the first example to their command.
    /// </summary>
    private const string RunCommandBinding = "{Binding RunCommand}";

    /// <summary>
    ///     Gets the XAML of the first example.
    /// </summary>
    public static string MenuBarXaml { get; } = XamlSnippet.WriteElement("Menu", [],
        XamlSnippet.WriteElement("MenuItem", [("Header", "_File")],
            WriteItem("_New", RunCommandBinding, "New", "Ctrl+N", "DocumentAdd"),
            WriteItem("_Open", RunCommandBinding, "Open", "Ctrl+O", "FolderOpen"),
            XamlSnippet.WriteElement("MenuItem", [("Header", "_Export as")],
                WriteItem("_PDF", RunCommandBinding, "PDF"),
                WriteItem("_Word document", RunCommandBinding, "Word document"),
                WriteItem("Plain _text", RunCommandBinding, "Plain text")),
            WriteItem("_Save", RunCommandBinding, "Save", "Ctrl+S", "Save"),
            WriteItem("Save _as", RunCommandBinding, "Save as", "Ctrl+Shift+S"),
            XamlSnippet.WriteElement("Separator", []),
            WriteItem("E_xit", RunCommandBinding, "Exit")),
        XamlSnippet.WriteElement("MenuItem", [("Header", "_Edit")],
            WriteItem("_Undo", RunCommandBinding, "Undo", "Ctrl+Z", "ArrowUndo"),
            WriteItem("_Redo", RunCommandBinding, "Redo", "Ctrl+Y", "ArrowRedo"),
            XamlSnippet.WriteElement("Separator", []),
            WriteItem("_Find", RunCommandBinding, "Find", "Ctrl+F", "Search")),
        XamlSnippet.WriteElement("MenuItem", [("Header", "_Help")],
            WriteItem("_Keyboard shortcuts", RunCommandBinding, "Keyboard shortcuts"),
            WriteItem("_About", RunCommandBinding, "About")));

    /// <summary>
    ///     Gets the XAML of the Edit menu of the command example.
    /// </summary>
    public static string EditMenuXaml { get; } = XamlSnippet.WriteElement("Menu", [],
        XamlSnippet.WriteElement("MenuItem", [("Header", "_Edit")],
            WriteItem("Cu_t", "{Binding CutCommand}", parameter: null, "Ctrl+X", "Cut"),
            WriteItem("_Copy", "{Binding CopyCommand}", parameter: null, "Ctrl+C", "Copy"),
            WriteItem("_Paste", "{Binding PasteCommand}", parameter: null, "Ctrl+V", "ClipboardPaste")));

    /// <summary>
    ///     Gets the line under the first example that names the item clicked last.
    /// </summary>
    /// <value>An empty string until the first click.</value>
    [ObservableProperty]
    public partial string MenuBarOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets or sets a value indicating whether the document of the command example has selected text.
    /// </summary>
    /// <remarks>Cut and Copy run only on selected text.</remarks>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CutCommand), nameof(CopyCommand))]
    public partial bool HasSelection { get; set; } = true;

    /// <summary>
    ///     Gets a value indicating whether the clipboard of the command example contains text.
    /// </summary>
    /// <remarks>Paste runs only with text on the clipboard.</remarks>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(PasteCommand))]
    public partial bool HasClipboardText { get; private set; }

    /// <summary>
    ///     Gets the line under the command example that names the command run last.
    /// </summary>
    /// <value>An empty string until the first command.</value>
    [ObservableProperty]
    public partial string EditOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets or sets a value indicating whether the toggle example shows the status bar.
    /// </summary>
    [ObservableProperty]
    public partial bool IsStatusBarVisible { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the toggle example wraps long lines.
    /// </summary>
    [ObservableProperty]
    public partial bool IsWordWrapEnabled { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the toggle example lays the items out in a list.
    /// </summary>
    [ObservableProperty]
    public partial bool IsListLayout { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the toggle example lays the items out in a grid.
    /// </summary>
    [ObservableProperty]
    public partial bool IsGridLayout { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the View menu of the toggle example stays open after a click on an item.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ViewMenuXaml))]
    public partial bool StaysOpenOnClick { get; set; }

    /// <summary>
    ///     Gets the XAML of the View menu of the toggle example with the current options.
    /// </summary>
    public string ViewMenuXaml => XamlSnippet.WriteElement("Menu", [],
        XamlSnippet.WriteElement("MenuItem", [("Header", "_View")],
            WriteToggleItem("Status bar", "CheckBox", groupName: null, nameof(IsStatusBarVisible)),
            WriteToggleItem("Word wrap", "CheckBox", groupName: null, nameof(IsWordWrapEnabled)),
            XamlSnippet.WriteElement("Separator", []),
            WriteToggleItem("List", "Radio", "Layout", nameof(IsListLayout)),
            WriteToggleItem("Grid", "Radio", "Layout", nameof(IsGridLayout))));

    [RelayCommand]
    private void Run(string item)
    {
        MenuBarOutput = $"Clicked {item}";
    }

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private void Cut()
    {
        HasClipboardText = true;
        HasSelection = false;
        EditOutput = "Cut the selected text";
    }

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private void Copy()
    {
        HasClipboardText = true;
        EditOutput = "Copied the selected text";
    }

    [RelayCommand(CanExecute = nameof(HasClipboardText))]
    private void Paste()
    {
        EditOutput = "Pasted the text";
    }

    /// <summary>
    ///     Writes a menu item that runs a command.
    /// </summary>
    /// <param name="header">The header of the item, with an underscore before its access key.</param>
    /// <param name="command">The binding to the command.</param>
    /// <param name="parameter">The parameter of the command, or <see langword="null" /> for none.</param>
    /// <param name="inputGesture">The shortcut the item shows, or <see langword="null" /> for none.</param>
    /// <param name="symbol">The name of the icon, or <see langword="null" /> for none.</param>
    /// <returns>The XAML of the menu item.</returns>
    private static string WriteItem(string header, string command, string? parameter, string? inputGesture = null, string? symbol = null)
    {
        return XamlSnippet.WriteElement("MenuItem",
            [
                ("Header", header),
                ("InputGesture", inputGesture),
                ("Command", command),
                ("CommandParameter", parameter)
            ],
            symbol is null ? null : XamlSnippet.WriteElement("MenuItem.Icon", [], XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", symbol)])));
    }

    /// <summary>
    ///     Writes a check or radio menu item of the toggle example with the current options.
    /// </summary>
    /// <param name="header">The header of the item.</param>
    /// <param name="toggleType">The toggle type of the item.</param>
    /// <param name="groupName">The group of a radio item, or <see langword="null" /> for a check item.</param>
    /// <param name="property">The name of the bound view model property.</param>
    /// <returns>The XAML of the menu item.</returns>
    private string WriteToggleItem(string header, string toggleType, string? groupName, string property)
    {
        return XamlSnippet.WriteElement("MenuItem",
        [
            ("Header", header),
            ("ToggleType", toggleType),
            ("GroupName", groupName),
            XamlSnippet.Attribute("StaysOpenOnClick", StaysOpenOnClick, defaultValue: false),
            ("IsChecked", $"{{Binding {property}}}")
        ]);
    }
}
