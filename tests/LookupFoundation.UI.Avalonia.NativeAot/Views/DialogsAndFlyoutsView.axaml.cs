using Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.NativeAot.Views;

/// <summary>
///     Represents the view that shows the flyout, the notification card, and the host of the content dialog.
/// </summary>
public sealed partial class DialogsAndFlyoutsView : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="DialogsAndFlyoutsView" /> class.
    /// </summary>
    public DialogsAndFlyoutsView()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Opens the flyout.
    /// </summary>
    public void OpenPopups()
    {
        FlyoutTarget.Flyout!.ShowAt(FlyoutTarget);
    }
}
