using Avalonia.Controls;
using Avalonia.Interactivity;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.BasicInput;

/// <summary>
///     Represents the page with the examples of the button.
/// </summary>
/// <remarks>The page passes each click event of the keyboard example to the view model.</remarks>
public sealed partial class ButtonPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ButtonPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public ButtonPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ButtonPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public ButtonPage(ButtonViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }

    private void OnSaveButtonClick(object? sender, RoutedEventArgs eventArgs)
    {
        (DataContext as ButtonViewModel)?.ClickKeyboardButton();
    }
}
