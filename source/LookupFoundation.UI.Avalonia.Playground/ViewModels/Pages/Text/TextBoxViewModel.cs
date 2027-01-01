using System.Collections;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Text;

/// <summary>
///     Represents the view model of the text box page: the options of each example, the XAML they produce, and the validation of the email address.
/// </summary>
/// <remarks>The view model reports an email address without an at sign as a validation error of <see cref="Email" />.</remarks>
[UsedImplicitly]
public sealed partial class TextBoxViewModel : ObservableObject, INotifyDataErrorInfo
{
    /// <summary>
    ///     The error that the email example shows for an address without an at sign.
    /// </summary>
    public const string EmailError = "The @ sign is missing. Add an @ sign to the address.";

    /// <summary>
    ///     Gets the XAML of the validation example.
    /// </summary>
    public const string EmailXaml = """
                                    <StackPanel Spacing="4">
                                        <Label Content="_Email" Target="EmailBox" />
                                        <TextBox
                                            x:Name="EmailBox"
                                            PlaceholderText="name@example.com"
                                            Text="{Binding Email}" />
                                    </StackPanel>
                                    """;

    /// <summary>
    ///     The text box example without an icon.
    /// </summary>
    public const string NoIcon = "None";

    /// <summary>
    ///     The text box example with an icon before the text.
    /// </summary>
    public const string LeftIcon = "InnerLeftContent";

    /// <summary>
    ///     The text box example with an icon after the text.
    /// </summary>
    public const string RightIcon = "InnerRightContent";

    /// <summary>
    ///     The text that the text box example shows at start while it is empty.
    /// </summary>
    private const string DefaultPlaceholderText = "Name";

    /// <summary>
    ///     The largest number of characters that the multi-line example accepts at start.
    /// </summary>
    private const int DefaultMaxLength = 200;

    /// <summary>
    ///     Gets the validation error that the error row of the state matrix shows.
    /// </summary>
    public static IReadOnlyList<object> StateErrors { get; } = [EmailError];

    /// <summary>
    ///     Gets the icon positions the icon example offers.
    /// </summary>
    public IReadOnlyList<string> IconPositions { get; } = [LeftIcon, RightIcon, NoIcon];

    /// <summary>
    ///     Gets or sets the text of the text box example.
    /// </summary>
    [ObservableProperty]
    public partial string Name { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the text that the text box example shows while it is empty.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TextXaml))]
    public partial string PlaceholderText { get; set; } = DefaultPlaceholderText;

    /// <summary>
    ///     Gets or sets a value indicating whether the text box example shows its placeholder above the text when the user types.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TextXaml))]
    public partial bool IsPlaceholderFloating { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the text box example shows the button that clears its text.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TextXaml))]
    public partial bool HasClearButton { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the text box example rejects editing.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TextXaml))]
    public partial bool IsReadOnly { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the text box example is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TextXaml))]
    public partial bool IsTextEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets the largest number of characters the multi-line example accepts.
    /// </summary>
    /// <value>0 accepts any number of characters.</value>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MultilineXaml))]
    public partial int MaxLength { get; set; } = DefaultMaxLength;

    /// <summary>
    ///     Gets or sets a value indicating whether the search example shows the button that clears its text.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SearchXaml))]
    public partial bool HasSearchClearButton { get; set; } = true;

    /// <summary>
    ///     Gets or sets where the icon example places its icon: <see cref="LeftIcon" />, <see cref="RightIcon" />, or <see cref="NoIcon" />.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IconXaml), nameof(HasLeftIcon), nameof(HasRightIcon))]
    public partial string IconPosition { get; set; } = LeftIcon;

    /// <summary>
    ///     Gets or sets the email address of the validation example.
    /// </summary>
    [ObservableProperty]
    public partial string Email { get; set; } = string.Empty;

    /// <summary>
    ///     Gets a value indicating whether the icon example shows its icon before the text.
    /// </summary>
    public bool HasLeftIcon => IconPosition == LeftIcon;

    /// <summary>
    ///     Gets a value indicating whether the icon example shows its icon after the text.
    /// </summary>
    public bool HasRightIcon => IconPosition == RightIcon;

    /// <summary>
    ///     Gets the XAML of the text box example with the current options.
    /// </summary>
    public string TextXaml => XamlSnippet.WriteElement("TextBox",
    [
        ("Classes", HasClearButton ? "clearButton" : null),
        ("PlaceholderText", string.IsNullOrEmpty(PlaceholderText) ? null : PlaceholderText),
        XamlSnippet.Attribute("UseFloatingPlaceholder", IsPlaceholderFloating, defaultValue: false),
        XamlSnippet.Attribute("IsReadOnly", IsReadOnly, defaultValue: false),
        XamlSnippet.Attribute("IsEnabled", IsTextEnabled, defaultValue: true),
        ("Text", "{Binding Name}")
    ]);

    /// <summary>
    ///     Gets the XAML of the multi-line example with the current options.
    /// </summary>
    public string MultilineXaml => XamlSnippet.WriteElement("TextBox",
    [
        ("AcceptsReturn", "True"),
        ("TextWrapping", "Wrap"),
        ("MinLines", "3"),
        ("MaxLines", "6"),
        XamlSnippet.Attribute("MaxLength", MaxLength, defaultValue: 0),
        ("PlaceholderText", "Comment")
    ]);

    /// <summary>
    ///     Gets the XAML of the search example with the current options.
    /// </summary>
    public string SearchXaml => XamlSnippet.WriteElement("TextBox",
    [
        ("Classes", HasSearchClearButton ? "search clearButton" : "search"),
        ("PlaceholderText", "Search")
    ]);

    /// <summary>
    ///     Gets the XAML of the icon example with the current icon position.
    /// </summary>
    public string IconXaml => XamlSnippet.WriteElement("TextBox",
        [("PlaceholderText", "Web address")],
        IconPosition == NoIcon
            ? null
            : XamlSnippet.WriteElement($"TextBox.{IconPosition}", [], XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Globe")])));

    /// <summary>
    ///     Gets a value indicating whether the email box contains text without an at sign.
    /// </summary>
    private bool IsEmailInvalid => Email.Length > 0 && !Email.Contains(value: '@', StringComparison.Ordinal);

    /// <inheritdoc />
    public bool HasErrors => IsEmailInvalid;

    /// <inheritdoc />
    public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

    /// <inheritdoc />
    public IEnumerable GetErrors(string? propertyName)
    {
        return propertyName == nameof(Email) && IsEmailInvalid ? StateErrors : [];
    }

    partial void OnEmailChanged(string value)
    {
        ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(nameof(Email)));
    }
}
