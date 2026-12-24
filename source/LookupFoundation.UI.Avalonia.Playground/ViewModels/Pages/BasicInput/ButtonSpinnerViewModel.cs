using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

/// <summary>
///     Represents the view model of the button spinner page: the options of the size spinner, the size it shows, and the XAML of the example.
/// </summary>
[UsedImplicitly]
public sealed partial class ButtonSpinnerViewModel : ObservableObject
{
    /// <summary>
    ///     The theme of a button spinner without a <c>Theme</c> value.
    /// </summary>
    public const string DefaultTheme = "Default";

    /// <summary>
    ///     The named theme of the button spinner that opens its spin buttons in a flyout.
    /// </summary>
    public const string CompactTheme = "CompactButtonSpinnerTheme";

    /// <summary>
    ///     Gets the validation error that the error row of the state matrix shows.
    /// </summary>
    public static IReadOnlyList<object> StateErrors { get; } = ["The size is not available. Pick another size."];

    /// <summary>
    ///     Gets the sizes of the size spinner, from the smallest to the largest.
    /// </summary>
    public IReadOnlyList<string> Sizes { get; } = ["Small", "Medium", "Large", "Extra large"];

    /// <summary>
    ///     Gets the sides of the spin buttons the size example offers.
    /// </summary>
    public IReadOnlyList<Location> Locations { get; } = [Location.Right, Location.Left];

    /// <summary>
    ///     Gets the themes the size example offers.
    /// </summary>
    public IReadOnlyList<string> Themes { get; } = [DefaultTheme, CompactTheme];

    /// <summary>
    ///     Gets the position of the size in <see cref="Sizes" />.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Size), nameof(ValidSpinDirection))]
    public partial int SizeIndex { get; private set; } = 1;

    /// <summary>
    ///     Gets or sets the side of the content that has the spin buttons of the size example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SizeXaml))]
    public partial Location ButtonSpinnerLocation { get; set; } = Location.Right;

    /// <summary>
    ///     Gets or sets a value indicating whether the size example shows its spin buttons.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SizeXaml))]
    public partial bool IsButtonSpinnerVisible { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the size example spins from its buttons, the keyboard, and the mouse wheel.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SizeXaml))]
    public partial bool IsSpinAllowed { get; set; } = true;

    /// <summary>
    ///     Gets or sets the theme of the size example: <see cref="DefaultTheme" /> or <see cref="CompactTheme" />.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SizeXaml), nameof(IsCompactTheme))]
    public partial string SpinnerTheme { get; set; } = DefaultTheme;

    /// <summary>
    ///     Gets the report of the last spin of the size example.
    /// </summary>
    /// <value>An empty string until the first spin.</value>
    [ObservableProperty]
    public partial string SizeOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the size the size spinner shows.
    /// </summary>
    public string Size => Sizes[SizeIndex];

    /// <summary>
    ///     Gets the directions in which the size spinner can spin from the current size.
    /// </summary>
    public ValidSpinDirections ValidSpinDirection => SizeIndex switch
    {
        0 => ValidSpinDirections.Increase,
        var index when index == Sizes.Count - 1 => ValidSpinDirections.Decrease,
        _ => ValidSpinDirections.Increase | ValidSpinDirections.Decrease
    };

    /// <summary>
    ///     Gets a value indicating whether the size example has the compact theme.
    /// </summary>
    public bool IsCompactTheme => SpinnerTheme == CompactTheme;

    /// <summary>
    ///     Gets the XAML of the size example with the current options.
    /// </summary>
    public string SizeXaml => XamlSnippet.WriteElement("ButtonSpinner",
        [
            ("Theme", IsCompactTheme ? $"{{StaticResource {CompactTheme}}}" : null),
            ("ButtonSpinnerLocation", ButtonSpinnerLocation == Location.Left ? "Left" : null),
            XamlSnippet.Attribute("ShowButtonSpinner", IsButtonSpinnerVisible, defaultValue: true),
            XamlSnippet.Attribute("AllowSpin", IsSpinAllowed, defaultValue: true),
            ("ValidSpinDirection", "{Binding ValidSpinDirection}"),
            ("Spin", "OnSizeSpinnerSpin")
        ],
        content: """<TextBlock Text="{Binding Size}" />""");

    /// <summary>
    ///     Steps the size of the size example one size up or down.
    /// </summary>
    /// <param name="direction">The direction of the spin.</param>
    /// <param name="isMouseWheel">A value indicating whether the mouse wheel started the spin.</param>
    /// <remarks>The size stays at the end of the list, where the spinner disables the button of that direction.</remarks>
    public void StepSize(SpinDirection direction, bool isMouseWheel)
    {
        var index = direction == SpinDirection.Increase ? SizeIndex + 1 : SizeIndex - 1;
        if (index < 0 || index >= Sizes.Count)
        {
            return;
        }

        SizeIndex = index;
        var change = direction == SpinDirection.Increase ? $"Increased to {Size}" : $"Decreased to {Size}";
        SizeOutput = isMouseWheel ? $"{change} with the mouse wheel" : change;
    }
}
