using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Collections;

/// <summary>
///     Represents the view model of the tree view page: the sample folders, the options of the folder example, the XAML they produce, and the output of the selection.
/// </summary>
[UsedImplicitly]
public sealed partial class TreeViewViewModel : ObservableObject
{
    /// <summary>
    ///     Gets the folders and files the folder example shows.
    /// </summary>
    public IReadOnlyList<FileEntry> Folders { get; } = SampleFaker.Create().Folders();

    /// <summary>
    ///     Gets the selection modes the folder example offers.
    /// </summary>
    public IReadOnlyList<SelectionMode> SelectionModes { get; } = [SelectionMode.Single, SelectionMode.Multiple];

    /// <summary>
    ///     Gets or sets the selection mode of the folder example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FoldersXaml))]
    public partial SelectionMode SelectionMode { get; set; } = SelectionMode.Single;

    /// <summary>
    ///     Gets or sets a value indicating whether the folder example opens every folder.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FoldersXaml))]
    public partial bool IsEveryFolderExpanded { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the folder example is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FoldersXaml))]
    public partial bool IsTreeEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets the entry that the folder example has selected last.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FoldersOutput))]
    public partial FileEntry? SelectedEntry { get; set; }

    /// <summary>
    ///     Gets the line under the folder example that reports the selected entry.
    /// </summary>
    /// <value>An empty string until the first selection.</value>
    public string FoldersOutput => SelectedEntry is null ? string.Empty : $"Selected: {SelectedEntry.Name}";

    /// <summary>
    ///     Gets the XAML of the folder example with the current options.
    /// </summary>
    public string FoldersXaml => XamlSnippet.WriteElement("TreeView",
        [
            ("ItemsSource", "{Binding Folders}"),
            ("SelectedItem", "{Binding SelectedEntry}"),
            XamlSnippet.Attribute("SelectionMode", SelectionMode, SelectionMode.Single),
            XamlSnippet.Attribute("IsEnabled", IsTreeEnabled, defaultValue: true)
        ],
        IsEveryFolderExpanded
            ? XamlSnippet.WriteElement("TreeView.Styles", [], XamlSnippet.WriteElement("Style", [("Selector", "TreeViewItem")],
                XamlSnippet.WriteElement("Setter", [("Property", "IsExpanded"), ("Value", "True")])))
            : null,
        XamlSnippet.WriteElement("TreeView.ItemTemplate", [], XamlSnippet.WriteElement("TreeDataTemplate", [("x:DataType", "models:FileEntry"), ("ItemsSource", "{Binding Children}")],
            XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "8")],
                XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Folder"), ("IsVisible", "{Binding IsFolder}")]),
                XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Document"), ("IsVisible", "{Binding !IsFolder}")]),
                XamlSnippet.WriteElement("TextBlock", [("Text", "{Binding Name}")])))));

    /// <summary>
    ///     Gets the XAML of the example with the items in XAML.
    /// </summary>
    public string StaticItemsXaml { get; } = XamlSnippet.WriteElement("TreeView", [],
        XamlSnippet.WriteElement("TreeViewItem", [("Header", "Getting started"), ("IsExpanded", "True")],
            XamlSnippet.WriteElement("TreeViewItem", [("Header", "Installation")]), XamlSnippet.WriteElement("TreeViewItem", [("Header", "First steps")])),
        XamlSnippet.WriteElement("TreeViewItem", [("Header", "Guides")],
            XamlSnippet.WriteElement("TreeViewItem", [("Header", "Layout")]), XamlSnippet.WriteElement("TreeViewItem", [("Header", "Styling")])),
        XamlSnippet.WriteElement("TreeViewItem", [("Header", "Glossary")]));
}
