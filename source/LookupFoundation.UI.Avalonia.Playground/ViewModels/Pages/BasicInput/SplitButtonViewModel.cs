using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Humanizer;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

/// <summary>
///     Represents the view model of the split button page: the options of each example, the XAML they produce, and the commands they run.
/// </summary>
[UsedImplicitly]
public sealed partial class SplitButtonViewModel : ObservableObject
{
    /// <summary>
    ///     The list style of bullets.
    /// </summary>
    public const string BulletStyle = "Bullets";

    /// <summary>
    ///     The list style of numbers.
    /// </summary>
    public const string NumberStyle = "Numbers";

    /// <summary>
    ///     The formats the menu of the export split button offers, with the format at start first.
    /// </summary>
    private static readonly string[] ExportFormats = ["PDF", "PNG", "Text"];

    /// <summary>
    ///     Gets or sets the content of the standard split button.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial string StandardContent { get; set; } = "Save";

    /// <summary>
    ///     Gets or sets a value indicating whether the standard split button has the subtle class of a toolbar.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial bool IsStandardSubtle { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the standard split button is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial bool IsStandardEnabled { get; set; } = true;

    /// <summary>
    ///     Gets the command that the standard split button ran last.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardOutput))]
    public partial string? LastSaveCommand { get; private set; }

    /// <summary>
    ///     Gets the format the export split button exports to when a person clicks its primary part.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ExportContent))]
    public partial string ExportFormat { get; private set; } = ExportFormats[0];

    /// <summary>
    ///     Gets the number of exports the export split button ran.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ExportOutput))]
    public partial int ExportCount { get; private set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the toggle split button turns the list on.
    /// </summary>
    [ObservableProperty]
    public partial bool IsListOn { get; set; }

    /// <summary>
    ///     Gets the style of the list the toggle split button turns on: <see cref="BulletStyle" /> or <see cref="NumberStyle" />.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ListSymbol))]
    public partial string ListStyle { get; private set; } = BulletStyle;

    /// <summary>
    ///     Gets the line under the standard split button that names the command that it ran last.
    /// </summary>
    /// <value>An empty string until the first command.</value>
    public string StandardOutput => LastSaveCommand is null ? string.Empty : $"Ran {LastSaveCommand}";

    /// <summary>
    ///     Gets the XAML of the standard split button with the current options.
    /// </summary>
    public string StandardXaml
    {
        get
        {
            var menu = XamlSnippet.WriteElement("MenuFlyout", [],
                $"{WriteMenuItem("Save as", "SaveAsCommand")}\n{WriteMenuItem("Save a copy", "SaveCopyCommand")}");

            return XamlSnippet.WriteElement("SplitButton",
                [
                    ("Classes", IsStandardSubtle ? "subtle" : null),
                    ("Content", StandardContent),
                    XamlSnippet.Attribute("IsEnabled", IsStandardEnabled, defaultValue: true),
                    ("Command", "{Binding SaveCommand}")
                ],
                XamlSnippet.WriteElement("SplitButton.Flyout", [], menu));
        }
    }

    /// <summary>
    ///     Gets the content of the export split button: the name of the format of its primary part.
    /// </summary>
    public string ExportContent => $"Export as {ExportFormat}";

    /// <summary>
    ///     Gets the line under the export split button that reports the exports.
    /// </summary>
    /// <value>An empty string until the first export.</value>
    public string ExportOutput => ExportCount == 0 ? string.Empty : $"Exported {"file".ToQuantity(ExportCount)}, the last as {ExportFormat}";

    /// <summary>
    ///     Gets the XAML of the export split button.
    /// </summary>
    /// <remarks>The content and the parameter of the main part bind to the last choice.</remarks>
    public string ExportXaml { get; } = XamlSnippet.WriteElement("SplitButton",
        [
            ("Content", "{Binding ExportContent}"),
            ("Command", "{Binding ExportCommand}"),
            ("CommandParameter", "{Binding ExportFormat}")
        ],
        XamlSnippet.WriteElement("SplitButton.Flyout", [],
            XamlSnippet.WriteElement("MenuFlyout", [],
                ExportFormats.Select(format => WriteMenuItem(format, "ExportCommand", format)))));

    /// <summary>
    ///     Gets the icon that shows the style of the list on the toggle split button.
    /// </summary>
    public Symbol ListSymbol => ListStyle == NumberStyle ? Symbol.TextNumberListLtr : Symbol.TextBulletListLtr;

    /// <summary>
    ///     Gets the XAML of the toggle split button.
    /// </summary>
    /// <remarks>The icon of the main part binds to the chosen style of the list.</remarks>
    public string ListXaml { get; } = XamlSnippet.WriteElement("ToggleSplitButton",
        [
            ("IsChecked", "{Binding IsListOn}"),
            ("ToolTip.Tip", "List"),
            ("AutomationProperties.Name", "List")
        ],
        XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "{Binding ListSymbol}")]),
        XamlSnippet.WriteElement("ToggleSplitButton.Flyout", [],
            XamlSnippet.WriteElement("MenuFlyout", [],
                WriteListStyleItem(BulletStyle, nameof(Symbol.TextBulletListLtr)),
                WriteListStyleItem(NumberStyle, nameof(Symbol.TextNumberListLtr)))));

    [RelayCommand]
    private void Save()
    {
        LastSaveCommand = "Save";
    }

    [RelayCommand]
    private void SaveAs()
    {
        LastSaveCommand = "Save as";
    }

    [RelayCommand]
    private void SaveCopy()
    {
        LastSaveCommand = "Save a copy";
    }

    [RelayCommand]
    private void Export(string format)
    {
        ExportFormat = format;
        ExportCount++;
    }

    [RelayCommand]
    private void ChooseListStyle(string style)
    {
        ListStyle = style;
        IsListOn = true;
    }

    private static string WriteListStyleItem(string style, string symbol)
    {
        return XamlSnippet.WriteElement("MenuItem",
            [
                ("Header", style),
                ("Command", "{Binding ChooseListStyleCommand}"),
                ("CommandParameter", style)
            ],
            XamlSnippet.WriteElement("MenuItem.Icon", [], XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", symbol)])));
    }

    private static string WriteMenuItem(string header, string command, string? parameter = null)
    {
        return XamlSnippet.WriteElement("MenuItem",
        [
            ("Header", header),
            ("Command", $"{{Binding {command}}}"),
            ("CommandParameter", parameter)
        ]);
    }
}
