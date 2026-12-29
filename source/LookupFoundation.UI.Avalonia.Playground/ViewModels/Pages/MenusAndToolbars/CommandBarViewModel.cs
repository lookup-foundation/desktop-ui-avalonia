using System.Globalization;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Humanizer;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.MenusAndToolbars;

/// <summary>
///     Represents the view model of the command bar page: the options of each example, the XAML they produce, and the commands they report.
/// </summary>
[UsedImplicitly]
public sealed partial class CommandBarViewModel : ObservableObject
{
    /// <summary>
    ///     The initial width of the overflow example, in pixels.
    /// </summary>
    private const double DefaultBarWidth = 600;

    /// <summary>
    ///     The labels and the icons of the commands of the overflow example, in their order.
    /// </summary>
    private static readonly string[] FileCommands = ["Copy", "Cut", "Rename", "Share", "Delete"];

    /// <summary>
    ///     Gets the label positions the command example offers.
    /// </summary>
    public IReadOnlyList<CommandBarDefaultLabelPosition> LabelPositions { get; } = Enum.GetValues<CommandBarDefaultLabelPosition>();

    /// <summary>
    ///     Gets the visibilities of the overflow button the command example offers.
    /// </summary>
    public IReadOnlyList<CommandBarOverflowButtonVisibility> OverflowButtonVisibilities { get; } = Enum.GetValues<CommandBarOverflowButtonVisibility>();

    /// <summary>
    ///     Gets the text at the start of the overflow example: the number of selected files.
    /// </summary>
    public string SelectionSummary { get; } = $"{"file".ToQuantity(SampleFaker.Create().Random.Int(2, 9))} selected";

    /// <summary>
    ///     Gets or sets the position of the labels of the command example, next to or under the icons, or hidden.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CommandXaml))]
    public partial CommandBarDefaultLabelPosition DefaultLabelPosition { get; set; } = CommandBarDefaultLabelPosition.Bottom;

    /// <summary>
    ///     Gets or sets when the command example shows the button that opens the overflow menu.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CommandXaml))]
    public partial CommandBarOverflowButtonVisibility OverflowButtonVisibility { get; set; } = CommandBarOverflowButtonVisibility.Auto;

    /// <summary>
    ///     Gets or sets a value indicating whether the overflow menu of the command example stays open after a click outside it.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CommandXaml))]
    public partial bool IsSticky { get; set; }

    /// <summary>
    ///     Gets the line under the command example that names the command clicked last.
    /// </summary>
    /// <value>An empty string until the first click.</value>
    [ObservableProperty]
    public partial string CommandOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets or sets a value indicating whether the overflow example moves the commands that don't fit into the overflow menu.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(OverflowXaml))]
    public partial bool IsDynamicOverflowEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets the order in which the first command of the overflow example moves to the overflow menu.
    /// </summary>
    /// <remarks>
    ///     A command with a higher order moves sooner.
    ///     The other commands have the order 0.
    /// </remarks>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(OverflowXaml))]
    public partial int CopyOverflowOrder { get; set; }

    /// <summary>
    ///     Gets or sets the position of the width slider of the overflow example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RoundedBarWidth), nameof(OverflowXaml))]
    public partial double BarWidth { get; set; } = DefaultBarWidth;

    /// <summary>
    ///     Gets the largest width of the overflow example, in whole pixels.
    /// </summary>
    public double RoundedBarWidth => Math.Round(BarWidth);

    /// <summary>
    ///     Gets the line under the overflow example that names the command clicked last.
    /// </summary>
    /// <value>An empty string until the first click.</value>
    [ObservableProperty]
    public partial string FileOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the XAML of the command example with the current options.
    /// </summary>
    public string CommandXaml => XamlSnippet.WriteElement("CommandBar",
        [
            ("HorizontalAlignment", "Left"),
            XamlSnippet.Attribute("DefaultLabelPosition", DefaultLabelPosition, CommandBarDefaultLabelPosition.Bottom),
            XamlSnippet.Attribute("OverflowButtonVisibility", OverflowButtonVisibility, CommandBarOverflowButtonVisibility.Auto),
            XamlSnippet.Attribute("IsSticky", IsSticky, defaultValue: false)
        ],
        WriteButton("Add", "Add", "{Binding RunCommand}"),
        WriteButton("Edit", "Edit", "{Binding RunCommand}"),
        WriteButton("Share", "Share", "{Binding RunCommand}"),
        XamlSnippet.WriteElement("CommandBarSeparator", []),
        XamlSnippet.WriteElement("CommandBarToggleButton", [("Label", "Favorite")],
            XamlSnippet.WriteElement("CommandBarToggleButton.Icon", [], XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Star")]))),
        XamlSnippet.WriteElement("CommandBar.SecondaryCommands", [],
            WriteButton("Print", "Print", "{Binding RunCommand}"),
            WriteButton("Settings", "Settings", "{Binding RunCommand}")));

    /// <summary>
    ///     Gets the XAML of the overflow example with the current options.
    /// </summary>
    public string OverflowXaml => XamlSnippet.WriteElement("CommandBar",
        [
            XamlSnippet.Attribute("MaxWidth", RoundedBarWidth, double.NaN),
            XamlSnippet.Attribute("IsDynamicOverflowEnabled", IsDynamicOverflowEnabled, defaultValue: false)
        ],
        new[]
        {
            XamlSnippet.WriteElement("CommandBar.Content", [],
                XamlSnippet.WriteElement("TextBlock",
                [
                    ("Margin", "12,0"),
                    ("VerticalAlignment", "Center"),
                    ("Text", SelectionSummary)
                ]))
        }.Concat(FileCommands.Select((label, index) => WriteButton(label, label, "{Binding RunFileCommand}", index == 0 && CopyOverflowOrder > 0 ? CopyOverflowOrder.ToString(CultureInfo.InvariantCulture) : null))));

    [RelayCommand]
    private void Run(string command)
    {
        CommandOutput = $"Clicked {command}";
    }

    [RelayCommand]
    private void RunFile(string command)
    {
        FileOutput = $"Clicked {command}";
    }

    /// <summary>
    ///     Writes a command button that passes its label to the command.
    /// </summary>
    /// <param name="label">The label of the button and the parameter of the command.</param>
    /// <param name="symbol">The name of the icon.</param>
    /// <param name="command">The binding to the command.</param>
    /// <param name="dynamicOverflowOrder">The order in which the button moves to the overflow menu, or <see langword="null" /> for the default.</param>
    /// <returns>The XAML of the button.</returns>
    private static string WriteButton(string label, string symbol, string command, string? dynamicOverflowOrder = null)
    {
        return XamlSnippet.WriteElement("CommandBarButton",
            [
                ("Label", label),
                ("DynamicOverflowOrder", dynamicOverflowOrder),
                ("Command", command),
                ("CommandParameter", label)
            ],
            XamlSnippet.WriteElement("CommandBarButton.Icon", [], XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", symbol)])));
    }
}
