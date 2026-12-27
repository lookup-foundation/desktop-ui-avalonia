using System.Collections;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Humanizer;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Text;

/// <summary>
///     Represents the view model of the password box page: the options of each example, the XAML they produce, and the validation of the confirmation.
/// </summary>
/// <remarks>The view model reports a confirmation that differs from the new password as a validation error of <see cref="Confirmation" />.</remarks>
[UsedImplicitly]
public sealed partial class PasswordBoxViewModel : ObservableObject, INotifyDataErrorInfo
{
    /// <summary>
    ///     The error that the confirmation box shows when it differs from the new password.
    /// </summary>
    public const string MismatchError = "The passwords are different. Type the same password in both boxes.";

    /// <summary>
    ///     Gets the XAML of the confirmation example.
    /// </summary>
    public const string ConfirmationXaml = """
                                           <StackPanel Spacing="12">
                                               <StackPanel Spacing="4">
                                                   <Label Content="_New password" Target="NewPasswordBox" />
                                                   <TextBox
                                                       x:Name="NewPasswordBox"
                                                       Classes="revealPasswordButton"
                                                       PasswordChar="●"
                                                       Text="{Binding NewPassword}" />
                                               </StackPanel>
                                               <StackPanel Spacing="4">
                                                   <Label Content="_Confirm password" Target="ConfirmationBox" />
                                                   <TextBox
                                                       x:Name="ConfirmationBox"
                                                       Classes="revealPasswordButton"
                                                       PasswordChar="●"
                                                       Text="{Binding Confirmation}" />
                                               </StackPanel>
                                           </StackPanel>
                                           """;

    /// <summary>
    ///     The mask character of the password example at start.
    /// </summary>
    private const string DefaultPasswordChar = "●";

    /// <summary>
    ///     Gets the validation error that the error row of the state matrix shows.
    /// </summary>
    public static IReadOnlyList<object> StateErrors { get; } = [MismatchError];

    /// <summary>
    ///     Gets the mask characters the password example offers.
    /// </summary>
    public IReadOnlyList<string> PasswordChars { get; } = [DefaultPasswordChar, "*", "•"];

    /// <summary>
    ///     Gets or sets the password in the password example.
    /// </summary>
    [ObservableProperty]
    public partial string Password { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the character that masks each character of the password example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PasswordXaml), nameof(PasswordCharacter))]
    public partial string PasswordChar { get; set; } = DefaultPasswordChar;

    /// <summary>
    ///     Gets or sets a value indicating whether the password example shows the button that switches the password between hidden and shown.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PasswordXaml))]
    public partial bool HasRevealButton { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the password example shows the password as plain text.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PasswordXaml))]
    public partial bool IsPasswordRevealed { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the password example is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PasswordXaml))]
    public partial bool IsPasswordEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets the new password of the confirmation example.
    /// </summary>
    [ObservableProperty]
    public partial string NewPassword { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the repeated password of the confirmation example.
    /// </summary>
    [ObservableProperty]
    public partial string Confirmation { get; set; } = string.Empty;

    /// <summary>
    ///     Gets the mask character of the password example, or the null character when the option is empty.
    /// </summary>
    public char PasswordCharacter => string.IsNullOrEmpty(PasswordChar) ? '\0' : PasswordChar[0];

    /// <summary>
    ///     Gets the line under the password example that reports the length of the password.
    /// </summary>
    /// <value>An empty string until the first change of the password.</value>
    [ObservableProperty]
    public partial string PasswordOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the XAML of the password example with the current options.
    /// </summary>
    public string PasswordXaml => XamlSnippet.WriteElement("TextBox",
    [
        ("Classes", HasRevealButton ? "revealPasswordButton" : null),
        ("PasswordChar", PasswordChar),
        XamlSnippet.Attribute("RevealPassword", IsPasswordRevealed, defaultValue: false),
        ("PlaceholderText", "Password"),
        XamlSnippet.Attribute("IsEnabled", IsPasswordEnabled, defaultValue: true),
        ("Text", "{Binding Password}")
    ]);

    /// <summary>
    ///     Gets a value indicating whether the confirmation box contains text that differs from the new password.
    /// </summary>
    private bool IsMismatch => Confirmation.Length > 0 && NewPassword != Confirmation;

    /// <inheritdoc />
    public bool HasErrors => IsMismatch;

    /// <inheritdoc />
    public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

    /// <inheritdoc />
    public IEnumerable GetErrors(string? propertyName)
    {
        return propertyName == nameof(Confirmation) && IsMismatch ? StateErrors : [];
    }

    partial void OnPasswordChanged(string value)
    {
        PasswordOutput = $"Length: {"character".ToQuantity(value.Length)}";
    }

    partial void OnNewPasswordChanged(string value)
    {
        ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(nameof(Confirmation)));
    }

    partial void OnConfirmationChanged(string value)
    {
        ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(nameof(Confirmation)));
    }
}
