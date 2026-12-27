using Avalonia.Controls;
using Avalonia.VisualTree;

namespace LookupFoundation.UI.Avalonia.NativeAot.Views;

/// <summary>
///     Represents the view that shows the buttons, the selection controls, and the range controls.
/// </summary>
public sealed partial class BasicInputView : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="BasicInputView" /> class.
    /// </summary>
    public BasicInputView()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Opens the drop-down list of the combo box and the flyout of the color picker.
    /// </summary>
    public void OpenPopups()
    {
        Sizes.IsDropDownOpen = true;

        var colorButton = FaceColor.GetVisualDescendants().OfType<DropDownButton>().First();
        colorButton.Flyout!.ShowAt(colorButton);
    }
}
