using Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.NativeAot.Views;

/// <summary>
///     Represents the view that shows the text and the text input controls.
/// </summary>
public sealed partial class TextView : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="TextView" /> class.
    /// </summary>
    public TextView()
    {
        InitializeComponent();
        Suggestions.ItemsSource = new[] { "Bergen", "Lisbon", "Vienna" };
    }

    /// <summary>
    ///     Opens the drop-down list of the auto-complete box and the tooltip of the trimmed text.
    /// </summary>
    public void OpenPopups()
    {
        Suggestions.IsDropDownOpen = true;
        ToolTip.SetIsOpen(TrimmedTextBlock, value: true);
    }
}
