using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Humanizer;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

/// <summary>
///     Represents the view model of the hyperlink button page: the options of each example, the XAML they produce, and the output of the clicks.
/// </summary>
[UsedImplicitly]
public sealed partial class HyperlinkButtonViewModel : ObservableObject
{
    /// <summary>
    ///     Gets the XAML of the example that places a hyperlink button in a line of text.
    /// </summary>
    public const string InlineXaml = """
                                     <TextBlock TextWrapping="Wrap">
                                         Deleted files stay in the trash for 30 days.
                                         <InlineUIContainer BaselineAlignment="TextBottom">
                                             <HyperlinkButton
                                                 Padding="0"
                                                 Content="Learn how to restore them"
                                                 NavigateUri="https://example.com/trash" />
                                         </InlineUIContainer>
                                     </TextBlock>
                                     """;

    /// <summary>
    ///     Gets or sets the content of the standard hyperlink button.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial string StandardContent { get; set; } = "Open example.com";

    /// <summary>
    ///     Gets or sets the text of the web address the standard hyperlink button opens.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml), nameof(NavigateUri))]
    public partial string NavigateUriText { get; set; } = "https://example.com";

    /// <summary>
    ///     Gets or sets a value indicating whether the standard hyperlink button draws the color of a visited link.
    /// </summary>
    /// <remarks>The button sets the value after it opens its web address.</remarks>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial bool IsVisited { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the standard hyperlink button is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StandardXaml))]
    public partial bool IsStandardEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the command hyperlink button ends with a chevron.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CommandXaml))]
    public partial bool IsChevronVisible { get; set; } = true;

    /// <summary>
    ///     Gets the number of clicks on the command hyperlink button.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CommandOutput))]
    public partial int CommandClickCount { get; private set; }

    /// <summary>
    ///     Gets the web address the standard hyperlink button opens.
    /// </summary>
    /// <value><see langword="null" /> when <see cref="NavigateUriText" /> isn't an absolute address.</value>
    public Uri? NavigateUri => Uri.TryCreate(NavigateUriText, UriKind.Absolute, out var uri) ? uri : null;

    /// <summary>
    ///     Gets the XAML of the standard hyperlink button with the current options.
    /// </summary>
    public string StandardXaml => XamlSnippet.WriteElement("HyperlinkButton",
    [
        ("Content", StandardContent),
        ("NavigateUri", string.IsNullOrEmpty(NavigateUriText) ? null : NavigateUriText),
        XamlSnippet.Attribute("IsVisited", IsVisited, defaultValue: false),
        XamlSnippet.Attribute("IsEnabled", IsStandardEnabled, defaultValue: true)
    ]);

    /// <summary>
    ///     Gets the report of the clicks on the command hyperlink button.
    /// </summary>
    /// <value>An empty string until the first click.</value>
    public string CommandOutput => CommandClickCount == 0 ? string.Empty : $"Clicked {"time".ToQuantity(CommandClickCount)}";

    /// <summary>
    ///     Gets the XAML of the command hyperlink button with the current options.
    /// </summary>
    public string CommandXaml
    {
        get
        {
            if (!IsChevronVisible)
            {
                return XamlSnippet.WriteElement("HyperlinkButton", [("Content", "All files"), ("Command", "{Binding ShowFilesCommand}")]);
            }

            var label = XamlSnippet.WriteElement("TextBlock", [("Text", "All files")]);
            var chevron = XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "ChevronRight"), ("FontSize", "12")]);
            var panel = XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "4")], $"{label}\n{chevron}");

            return XamlSnippet.WriteElement("HyperlinkButton", [("Command", "{Binding ShowFilesCommand}")], panel);
        }
    }

    [RelayCommand]
    private void ShowFiles()
    {
        CommandClickCount++;
    }
}
