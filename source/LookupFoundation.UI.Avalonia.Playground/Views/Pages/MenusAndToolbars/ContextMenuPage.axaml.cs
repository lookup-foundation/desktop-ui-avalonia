using System.ComponentModel;
using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.MenusAndToolbars;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.MenusAndToolbars;

/// <summary>
///     Represents the page with the examples of the context menu.
/// </summary>
/// <remarks>
///     A context menu reports its opening through an event.
///     The page cancels the opening when the view model doesn't allow it.
/// </remarks>
public sealed partial class ContextMenuPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ContextMenuPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public ContextMenuPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ContextMenuPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public ContextMenuPage(ContextMenuViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }

    private void OnNoteMenuOpening(object? sender, CancelEventArgs eventArgs)
    {
        if (DataContext is not ContextMenuViewModel viewModel)
        {
            return;
        }

        eventArgs.Cancel = !viewModel.CanOpenNoteMenu;
        viewModel.ReportNoteMenuOpening();
    }
}
