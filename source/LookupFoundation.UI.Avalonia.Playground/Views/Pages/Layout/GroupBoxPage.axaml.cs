using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Layout;

/// <summary>
///     Represents the page with the examples of the group box.
/// </summary>
public sealed partial class GroupBoxPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="GroupBoxPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public GroupBoxPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="GroupBoxPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public GroupBoxPage(GroupBoxViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
