using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Media;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents the automation peer that exposes a <see cref="ColorSwatch" /> to UI automation as an image named after its color.
/// </summary>
/// <remarks>
///     The name is the hexadecimal code of the color, for example <c>#1E90FF</c>, with the opacity first for a translucent color, for example <c>#801E90FF</c>.
///     The name of a missing color is the text of the theme resource <c>ColorSwatchNoColorName</c>.
///     A name set through <see cref="AutomationProperties.NameProperty" /> takes precedence over the color.
/// </remarks>
[PublicAPI]
public class ColorSwatchAutomationPeer : ControlAutomationPeer
{
    /// <summary>
    ///     The key of the resource whose text is the name of a missing color.
    /// </summary>
    private const string NoColorNameResourceKey = "ColorSwatchNoColorName";

    /// <summary>
    ///     Initializes a new instance of the <see cref="ColorSwatchAutomationPeer" /> class.
    /// </summary>
    /// <param name="owner">The swatch the peer exposes.</param>
    public ColorSwatchAutomationPeer(ColorSwatch owner) : base(owner)
    {
        owner.PropertyChanged += OnOwnerPropertyChanged;
    }

    /// <summary>
    ///     Gets the swatch the peer exposes.
    /// </summary>
    public new ColorSwatch Owner => (ColorSwatch)base.Owner;

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
    {
        return AutomationControlType.Image;
    }

    /// <inheritdoc />
    protected override string GetClassNameCore()
    {
        return nameof(ColorSwatch);
    }

    /// <inheritdoc />
    protected override string? GetNameCore()
    {
        var name = AutomationProperties.GetName(Owner);

        return string.IsNullOrEmpty(name) ? GetColorName(Owner.Color) : name;
    }

    private void OnOwnerPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == ColorSwatch.ColorProperty)
        {
            RaisePropertyChangedEvent(AutomationElementIdentifiers.NameProperty, GetColorName((Color?)change.OldValue), GetName());
        }
    }

    private string? GetColorName(Color? color)
    {
        if (color is not { } value)
        {
            return Owner.TryFindResource(NoColorNameResourceKey, out var name) ? name as string : null;
        }

        return value.A == byte.MaxValue ? $"#{value.R:X2}{value.G:X2}{value.B:X2}" : $"#{value.A:X2}{value.R:X2}{value.G:X2}{value.B:X2}";
    }
}
