using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

/// <summary>
///     Represents the view model of the navigation anchor page: the options of each example, the XAML they produce, and the output of the clicks.
/// </summary>
[UsedImplicitly]
public sealed partial class NavigationAnchorViewModel : ObservableObject
{
    /// <summary>
    ///     The labels of the sections the example with a shared command opens, in their order.
    /// </summary>
    private static readonly string[] HomeSections = ["Recent", "Shared with me", "Favorites"];

    /// <summary>
    ///     Gets the XAML of the example with a shared command.
    /// </summary>
    public static string HomeXaml { get; } = XamlSnippet.WriteElement("StackPanel", [("Spacing", "4")],
        HomeSections.Select(section => WriteAnchor(section, "{Binding OpenHomeSectionCommand}", isEnabled: true)));

    /// <summary>
    ///     Gets the files that the first example previews under its anchor.
    /// </summary>
    public IReadOnlyList<FileEntry> RecentFiles { get; } = SampleFaker.Create().Files().Take(3).ToList();

    /// <summary>
    ///     Gets or sets the label of the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SectionXaml))]
    public partial string Label { get; set; } = "Recent files";

    /// <summary>
    ///     Gets or sets a value indicating whether the anchor of the first example is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SectionXaml))]
    public partial bool IsAnchorEnabled { get; set; } = true;

    /// <summary>
    ///     Gets the line under the first example that names the section opened last.
    /// </summary>
    /// <value>An empty string until the first click.</value>
    [ObservableProperty]
    public partial string SectionOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the line under the example with a shared command that names the section opened last.
    /// </summary>
    /// <value>An empty string until the first click.</value>
    [ObservableProperty]
    public partial string HomeOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the XAML of the first example with the current options.
    /// </summary>
    public string SectionXaml
    {
        get
        {
            var preview = XamlSnippet.WriteElement("ItemsControl", [("Margin", "12,0,0,0"), ("ItemsSource", "{Binding RecentFiles}")],
                XamlSnippet.WriteElement("ItemsControl.ItemTemplate", [],
                    XamlSnippet.WriteElement("DataTemplate", [("x:DataType", "models:FileEntry")],
                        XamlSnippet.WriteElement("StackPanel", [("Margin", "0,4")],
                            XamlSnippet.WriteElement("TextBlock", [("Text", "{Binding Name}")]),
                            XamlSnippet.WriteElement("TextBlock",
                            [
                                ("Theme", "{StaticResource CaptionTextBlockStyle}"),
                                ("Foreground", "{DynamicResource TextFillColorSecondaryBrush}"),
                                ("Text", "{Binding Details}")
                            ])))));

            return XamlSnippet.WriteElement("StackPanel", [("Spacing", "8")],
                $"{WriteAnchor(Label, "{Binding OpenSectionCommand}", IsAnchorEnabled)}\n{preview}");
        }
    }

    /// <summary>
    ///     Writes a navigation anchor that passes its label to the command.
    /// </summary>
    /// <param name="label">The label of the anchor and the parameter of the command.</param>
    /// <param name="command">The binding to the command.</param>
    /// <param name="isEnabled">A value indicating whether the anchor is enabled.</param>
    /// <returns>The XAML of the anchor.</returns>
    private static string WriteAnchor(string label, string command, bool isEnabled)
    {
        return XamlSnippet.WriteElement("ui:NavigationAnchor",
        [
            ("HorizontalAlignment", "Left"),
            ("Label", label),
            ("Command", command),
            ("CommandParameter", label),
            XamlSnippet.Attribute("IsEnabled", isEnabled, defaultValue: true)
        ]);
    }

    [RelayCommand]
    private void OpenSection(string? section)
    {
        SectionOutput = $"Opened {section}";
    }

    [RelayCommand]
    private void OpenHomeSection(string? section)
    {
        HomeOutput = $"Opened {section}";
    }
}
