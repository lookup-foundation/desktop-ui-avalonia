using System.Globalization;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Text;

/// <summary>
///     Represents the view model of the numeric up-down page: the options of each example, the XAML they produce, and the output of the value changes.
/// </summary>
[UsedImplicitly]
public sealed partial class NumericUpDownViewModel : ObservableObject
{
    /// <summary>
    ///     The text that the clear button example shows at start while it has no value.
    /// </summary>
    private const string DefaultPlaceholderText = "Quantity";

    /// <summary>
    ///     The value of the format example at start: a number with decimals and a group separator in every format.
    /// </summary>
    private const decimal DefaultPrice = 1250.5m;

    /// <summary>
    ///     Gets the validation error that the error row of the state matrix shows.
    /// </summary>
    public static IReadOnlyList<object> StateErrors { get; } = ["The value is not a whole number. Enter a whole number."];

    /// <summary>
    ///     Gets the sides of the spin buttons that the first example offers.
    /// </summary>
    public IReadOnlyList<Location> SpinnerLocations { get; } = [Location.Right, Location.Left];

    /// <summary>
    ///     Gets the format strings that the format example offers.
    /// </summary>
    public IReadOnlyList<string> FormatStrings { get; } = ["0.0", "N2", "C2", "F0"];

    /// <summary>
    ///     Gets or sets the value of the first example.
    /// </summary>
    [ObservableProperty]
    public partial decimal? Quantity { get; set; } = 10;

    /// <summary>
    ///     Gets or sets the smallest value of the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(QuantityXaml))]
    public partial decimal Minimum { get; set; }

    /// <summary>
    ///     Gets or sets the largest value of the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(QuantityXaml))]
    public partial decimal Maximum { get; set; } = 100;

    /// <summary>
    ///     Gets or sets the step of the spin buttons and the arrow keys in the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(QuantityXaml))]
    public partial decimal Increment { get; set; } = 1;

    /// <summary>
    ///     Gets or sets the side of the spin buttons in the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(QuantityXaml))]
    public partial Location SpinnerLocation { get; set; } = Location.Right;

    /// <summary>
    ///     Gets or sets a value indicating whether the first example shows its spin buttons.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(QuantityXaml))]
    public partial bool IsButtonSpinnerVisible { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the first example moves a typed value outside its range to the nearest limit.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(QuantityXaml))]
    public partial bool IsValueClipped { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the first example rejects typing and spinning.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(QuantityXaml))]
    public partial bool IsReadOnly { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the first example is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(QuantityXaml))]
    public partial bool IsQuantityEnabled { get; set; } = true;

    /// <summary>
    ///     Gets the line under the first example that reports the latest change of the value.
    /// </summary>
    /// <value>An empty string until the first change of the value.</value>
    [ObservableProperty]
    public partial string QuantityOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the value of the format example.
    /// </summary>
    [ObservableProperty]
    public partial decimal? Price { get; set; } = DefaultPrice;

    /// <summary>
    ///     Gets or sets the format string of the format example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FormatXaml))]
    public partial string FormatString { get; set; } = "N2";

    /// <summary>
    ///     Gets the line under the format example that reports the value without its format.
    /// </summary>
    /// <value>An empty string until the first change of the value.</value>
    [ObservableProperty]
    public partial string PriceOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the text that the clear button example shows while it has no value.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ClearXaml))]
    public partial string PlaceholderText { get; set; } = DefaultPlaceholderText;

    /// <summary>
    ///     Gets or sets a value indicating whether the clear button example shows the button that clears its value.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ClearXaml))]
    public partial bool HasClearButton { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the clear button example shows an icon before the number.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ClearXaml))]
    public partial bool HasIcon { get; set; } = true;

    /// <summary>
    ///     Gets the XAML of the first example with the current options.
    /// </summary>
    public string QuantityXaml => XamlSnippet.WriteElement("NumericUpDown",
    [
        ("Value", "{Binding Quantity}"),
        ("Minimum", Format(Minimum)),
        ("Maximum", Format(Maximum)),
        XamlSnippet.Attribute("Increment", Increment, defaultValue: 1),
        XamlSnippet.Attribute("ButtonSpinnerLocation", SpinnerLocation, Location.Right),
        XamlSnippet.Attribute("ShowButtonSpinner", IsButtonSpinnerVisible, defaultValue: true),
        XamlSnippet.Attribute("ClipValueToMinMax", IsValueClipped, defaultValue: false),
        XamlSnippet.Attribute("IsReadOnly", IsReadOnly, defaultValue: false),
        XamlSnippet.Attribute("IsEnabled", IsQuantityEnabled, defaultValue: true)
    ]);

    /// <summary>
    ///     Gets the XAML of the format example with the current format string.
    /// </summary>
    public string FormatXaml => XamlSnippet.WriteElement("NumericUpDown",
    [
        ("Value", Format(DefaultPrice)),
        ("Increment", "0.5"),
        ("FormatString", FormatString)
    ]);

    /// <summary>
    ///     Gets the XAML of the clear button example with the current options.
    /// </summary>
    public string ClearXaml => XamlSnippet.WriteElement("NumericUpDown",
        [
            ("Classes", HasClearButton ? "clearButton" : null),
            ("PlaceholderText", string.IsNullOrEmpty(PlaceholderText) ? null : PlaceholderText),
            ("Minimum", "0")
        ],
        HasIcon
            ? XamlSnippet.WriteElement("NumericUpDown.InnerLeftContent", [], XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", "Box")]))
            : null);

    partial void OnQuantityChanged(decimal? oldValue, decimal? newValue)
    {
        QuantityOutput = (oldValue, newValue) switch
        {
            (_, null) => "Cleared",
            (null, { } value) => $"Set to {Format(value)}",
            ({ } previous, { } value) => $"Changed from {Format(previous)} to {Format(value)}"
        };
    }

    partial void OnPriceChanged(decimal? value)
    {
        PriceOutput = value is null ? "Value: none" : $"Value: {Format(value.Value)}";
    }

    private static string Format(decimal value)
    {
        return value.ToString(CultureInfo.InvariantCulture);
    }
}
