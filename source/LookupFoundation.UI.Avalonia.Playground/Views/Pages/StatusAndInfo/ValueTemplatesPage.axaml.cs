using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.StatusAndInfo;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.StatusAndInfo;

/// <summary>
///     Represents the page with the examples of the value templates.
/// </summary>
public sealed partial class ValueTemplatesPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ValueTemplatesPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public ValueTemplatesPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ValueTemplatesPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the options of the examples.</param>
    public ValueTemplatesPage(ValueTemplatesViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
