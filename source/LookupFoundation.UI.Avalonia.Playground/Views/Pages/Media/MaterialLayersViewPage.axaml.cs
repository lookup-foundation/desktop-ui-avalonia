using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Media;

/// <summary>
///     Represents the page with the examples of the material layers view.
/// </summary>
public sealed partial class MaterialLayersViewPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="MaterialLayersViewPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public MaterialLayersViewPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="MaterialLayersViewPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the options of the examples.</param>
    public MaterialLayersViewPage(MaterialLayersViewViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
