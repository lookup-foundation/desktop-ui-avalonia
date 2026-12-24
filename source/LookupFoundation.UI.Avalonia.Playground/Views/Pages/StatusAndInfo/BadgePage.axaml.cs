using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.StatusAndInfo;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.StatusAndInfo;

/// <summary>
///     Represents the page with the examples of the badge.
/// </summary>
public sealed partial class BadgePage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="BadgePage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public BadgePage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="BadgePage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the options of the examples.</param>
    public BadgePage(BadgeViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
