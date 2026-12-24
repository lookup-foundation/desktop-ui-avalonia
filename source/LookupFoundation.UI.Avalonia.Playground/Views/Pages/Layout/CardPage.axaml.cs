using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Layout;

/// <summary>
///     Represents the page with the examples of the card.
/// </summary>
public sealed partial class CardPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="CardPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public CardPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="CardPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public CardPage(CardViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
