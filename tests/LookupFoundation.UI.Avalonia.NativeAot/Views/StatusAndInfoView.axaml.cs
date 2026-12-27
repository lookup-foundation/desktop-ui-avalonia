using Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.NativeAot.Views;

/// <summary>
///     Represents the view that shows the badges, the empty state, the progress controls, the info bar, and the tooltip.
/// </summary>
public sealed partial class StatusAndInfoView : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="StatusAndInfoView" /> class.
    /// </summary>
    public StatusAndInfoView()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Opens the tooltip.
    /// </summary>
    public void OpenPopups()
    {
        ToolTip.SetIsOpen(ToolTipTarget, value: true);
    }
}
