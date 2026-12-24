using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.MenusAndToolbars;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.MenusAndToolbars;

/// <summary>
///     Represents the page with the examples of the command bar.
/// </summary>
public sealed partial class CommandBarPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="CommandBarPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public CommandBarPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="CommandBarPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public CommandBarPage(CommandBarViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
