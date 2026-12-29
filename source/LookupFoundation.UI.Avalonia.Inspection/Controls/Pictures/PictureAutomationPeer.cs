using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents the automation peer that exposes a picture to UI automation as an image named after its value.
/// </summary>
/// <remarks>
///     A name set through <see cref="AutomationProperties.NameProperty" /> takes precedence over the value.
///     A picture without a text for its value has only this name.
/// </remarks>
internal sealed class PictureAutomationPeer : ControlAutomationPeer
{
    private readonly Func<string?>? _getValueText;
    private readonly AvaloniaProperty[] _valueProperties;
    private string? _valueText;

    /// <summary>
    ///     Initializes a new instance of the <see cref="PictureAutomationPeer" /> class.
    /// </summary>
    /// <param name="owner">The control that draws the picture.</param>
    /// <param name="getValueText">The function that returns the text of the value, or <see langword="null" /> for a value without a text.</param>
    /// <param name="valueProperties">The properties that change the text.</param>
    public PictureAutomationPeer(Control owner, Func<string?>? getValueText = null, params AvaloniaProperty[] valueProperties) : base(owner)
    {
        _getValueText = getValueText;
        _valueProperties = valueProperties;
        _valueText = getValueText?.Invoke();
        owner.PropertyChanged += OnOwnerPropertyChanged;
    }

    /// <summary>
    ///     Creates the text of three coordinates.
    /// </summary>
    /// <param name="texts">The texts of the coordinates in the order of the axes.</param>
    /// <returns>The text with the name of each axis.</returns>
    public static string JoinCoordinates(IEnumerable<string> texts)
    {
        return string.Join(", ", AxonometricAxes.All.Zip(texts, static (axis, text) => $"{axis.Name} {text}"));
    }

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
    {
        return AutomationControlType.Image;
    }

    /// <inheritdoc />
    protected override string GetClassNameCore()
    {
        return Owner.GetType().Name;
    }

    /// <inheritdoc />
    protected override string? GetNameCore()
    {
        var name = AutomationProperties.GetName(Owner);

        return string.IsNullOrEmpty(name) ? _getValueText?.Invoke() : name;
    }

    private void OnOwnerPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (!_valueProperties.Contains(change.Property))
        {
            return;
        }

        var previousText = _valueText;
        _valueText = _getValueText?.Invoke();

        // A name of the application doesn't depend on the value
        if (_valueText != previousText && string.IsNullOrEmpty(AutomationProperties.GetName(Owner)))
        {
            RaisePropertyChangedEvent(AutomationElementIdentifiers.NameProperty, previousText, _valueText);
        }
    }
}
