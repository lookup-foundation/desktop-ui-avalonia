using Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.NativeAot.Views;

/// <summary>
///     Represents the view that shows the menu, the context menu, and the command bar.
/// </summary>
public sealed partial class MenusAndToolbarsView : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="MenusAndToolbarsView" /> class.
    /// </summary>
    public MenusAndToolbarsView()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Opens the menu, the context menu, and the overflow menu of the command bar.
    /// </summary>
    public void OpenPopups()
    {
        FileMenu.IsSubMenuOpen = true;
        ContextMenuTarget.ContextMenu!.Open(ContextMenuTarget);
        Commands.IsOpen = true;
    }
}
