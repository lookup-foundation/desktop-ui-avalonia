using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Text;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Text;

/// <summary>
///     Represents the page with the examples of the password box.
/// </summary>
public sealed partial class PasswordBoxPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="PasswordBoxPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public PasswordBoxPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="PasswordBoxPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public PasswordBoxPage(PasswordBoxViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
