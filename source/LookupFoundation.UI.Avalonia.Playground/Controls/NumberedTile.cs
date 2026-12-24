using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;

namespace LookupFoundation.UI.Avalonia.Playground.Controls;

/// <summary>
///     Represents a filled tile with a number in its center, the child of the panel examples.
/// </summary>
/// <remarks>
///     The fill repeats in a cycle of four.
///     Neighboring tiles differ in color.
///     Tile 1 takes the accent fill.
///     Tiles 2, 3, and 4 take the success, caution, and critical fills through the <c>:success</c>, <c>:caution</c>, and <c>:critical</c> pseudo-classes.
/// </remarks>
[PseudoClasses(SuccessPseudoClass, CautionPseudoClass, CriticalPseudoClass)]
public sealed partial class NumberedTile : TemplatedControl
{
    /// <summary>
    ///     The pseudo-class that gives the second tile of a cycle the success fill.
    /// </summary>
    private const string SuccessPseudoClass = ":success";

    /// <summary>
    ///     The pseudo-class that gives the third tile of a cycle the caution fill.
    /// </summary>
    private const string CautionPseudoClass = ":caution";

    /// <summary>
    ///     The pseudo-class that gives the fourth tile of a cycle the critical fill.
    /// </summary>
    private const string CriticalPseudoClass = ":critical";

    /// <summary>
    ///     The number of fills in a cycle.
    /// </summary>
    private const int FillCount = 4;

    /// <summary>
    ///     Initializes a new instance of the <see cref="NumberedTile" /> class.
    /// </summary>
    public NumberedTile()
    {
        UpdateFill();
    }

    /// <summary>
    ///     Gets or sets the number in the center of the tile.
    /// </summary>
    /// <value>Defaults to 1.</value>
    [GeneratedStyledProperty(DefaultValue = 1)]
    public partial int Number { get; set; }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == NumberProperty)
        {
            UpdateFill();
        }
    }

    private void UpdateFill()
    {
        var fillIndex = ((Number - 1) % FillCount + FillCount) % FillCount;

        PseudoClasses.Set(SuccessPseudoClass, fillIndex == 1);
        PseudoClasses.Set(CautionPseudoClass, fillIndex == 2);
        PseudoClasses.Set(CriticalPseudoClass, fillIndex == 3);
    }
}
