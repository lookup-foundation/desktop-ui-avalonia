using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Text;

/// <summary>
///     Represents the view model of the key visual page: the options of the first example and the XAML that the examples produce.
/// </summary>
[UsedImplicitly]
public sealed partial class KeyVisualViewModel : ObservableObject
{
    /// <summary>
    ///     Gets the names of the keys that the first example offers.
    /// </summary>
    public IReadOnlyList<string> Keys { get; } = ["Ctrl", "F7", "Left", "Right", "Up", "Down", "Enter", "Backspace", "Shift", "Win"];

    /// <summary>
    ///     Gets or sets the name of the key of the first example: one of <see cref="Keys" />.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(KeyXaml))]
    public partial string Key { get; set; } = "Left";

    /// <summary>
    ///     Gets or sets a value indicating whether the key of the first example shows a symbol in place of its name.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(KeyXaml))]
    public partial bool RenderKeyAsGlyph { get; set; } = true;

    /// <summary>
    ///     Gets the XAML of the key of the first example with the current options.
    /// </summary>
    public string KeyXaml => WriteKey(Key, RenderKeyAsGlyph);

    /// <summary>
    ///     Gets the XAML of the shortcut with several keys.
    /// </summary>
    public string ShortcutXaml { get; } = WriteShortcut(WriteKey("Ctrl"), WriteKey("Shift"), WriteKey("Right", renderKeyAsGlyph: true));

    /// <summary>
    ///     Gets the XAML of the settings cards with the shortcut of each command.
    /// </summary>
    public string SettingsXaml { get; } = XamlSnippet.WriteElement("ui:SettingsGroup", [("Header", "Shortcuts")],
        WriteCard("Save all files", WriteShortcut(WriteKey("Ctrl"), WriteKey("Shift"), WriteKey("S"))),
        WriteCard("Previous page", WriteShortcut(WriteKey("Alt"), WriteKey("Left", renderKeyAsGlyph: true))),
        WriteCard("Full screen", WriteKey("F11")));

    private static string WriteCard(string header, string content)
    {
        return XamlSnippet.WriteElement("ui:SettingsCard", [("Header", header)], content);
    }

    private static string WriteShortcut(params IEnumerable<string> keys)
    {
        return XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "4")], keys);
    }

    private static string WriteKey(string name, bool renderKeyAsGlyph = false)
    {
        return XamlSnippet.WriteElement("ui:KeyVisual", [("Content", name), XamlSnippet.Attribute("RenderKeyAsGlyph", renderKeyAsGlyph, defaultValue: false)]);
    }
}
