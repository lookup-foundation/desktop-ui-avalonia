using System.Windows.Input;
using Avalonia.Media;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Inspection;

namespace LookupFoundation.UI.Avalonia.Playground.SampleData;

/// <summary>
///     Contains the values that the state matrix of the value templates shows.
/// </summary>
[PublicAPI]
public static class StateValues
{
    private static readonly ICommand EnabledCommand = new RelayCommand(() => { });
    private static readonly ICommand DisabledCommand = new RelayCommand(() => { }, () => false);

    /// <summary>
    ///     Gets a number with a unit.
    /// </summary>
    public static FormattedValue Quantity { get; } = new QuantityValue("900", "mm");

    /// <summary>
    ///     Gets a number without a unit.
    /// </summary>
    public static FormattedValue Number { get; } = new QuantityValue("42", string.Empty);

    /// <summary>
    ///     Gets a direction.
    /// </summary>
    public static FormattedValue Vector { get; } = new VectorValue("0", "-1", "0");

    /// <summary>
    ///     Gets a short text.
    /// </summary>
    public static FormattedValue Text { get; } = new TextValue("Entrance door");

    /// <summary>
    ///     Gets a text that is wider than its cell.
    /// </summary>
    public static FormattedValue LongText { get; } = new TextValue("A wide entrance door made of oak");

    /// <summary>
    ///     Gets an empty text.
    /// </summary>
    public static FormattedValue EmptyText { get; } = new TextValue(string.Empty);

    /// <summary>
    ///     Gets a text of three lines.
    /// </summary>
    public static FormattedValue Lines { get; } = new TextValue("Oak veneer\nThree hinges\nOne lock");

    /// <summary>
    ///     Gets the path of a file.
    /// </summary>
    public static FormattedValue Path { get; } = new PathValue(@"C:\Manuals\Door.pdf");

    /// <summary>
    ///     Gets an opaque color.
    /// </summary>
    public static FormattedValue Color { get; } = new ColorValue(Colors.DodgerBlue);

    /// <summary>
    ///     Gets a translucent color.
    /// </summary>
    public static FormattedValue TranslucentColor { get; } = new ColorValue(global::Avalonia.Media.Color.FromArgb(a: 128, Colors.DodgerBlue.R, Colors.DodgerBlue.G, Colors.DodgerBlue.B));

    /// <summary>
    ///     Gets a link with a detail.
    /// </summary>
    public static FormattedValue Link { get; } = new LinkValue("Entrance door", "Product", EnabledCommand);

    /// <summary>
    ///     Gets a link with a disabled command.
    /// </summary>
    public static FormattedValue DisabledLink { get; } = new LinkValue("Entrance door", "Product", DisabledCommand);

    /// <summary>
    ///     Gets a missing object.
    /// </summary>
    public static FormattedValue MissingObject { get; } = new NullValue();

    /// <summary>
    ///     Gets a missing text.
    /// </summary>
    public static FormattedValue MissingText { get; } = new NullValue(NullValueKind.Text);

    /// <summary>
    ///     Gets a missing number.
    /// </summary>
    public static FormattedValue MissingNumber { get; } = new NullValue(NullValueKind.Number);

    /// <summary>
    ///     Gets a missing color.
    /// </summary>
    public static FormattedValue MissingColor { get; } = new NullValue(NullValueKind.Color);

    /// <summary>
    ///     Gets an exception.
    /// </summary>
    public static FormattedValue Error { get; } = new ErrorValue("TimeoutException", "The price list answered after 30 seconds.");

    /// <summary>
    ///     Gets the state of a member without a value.
    /// </summary>
    public static FormattedValue State { get; } = new StateValue("Calculated at checkout");
}
