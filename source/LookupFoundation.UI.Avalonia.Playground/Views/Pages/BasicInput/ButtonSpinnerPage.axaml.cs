using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.BasicInput;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.BasicInput;

/// <summary>
///     Represents the page with the examples of the button spinner.
/// </summary>
/// <remarks>
///     A button spinner reports a spin through an event.
///     The page passes each spin to the view model.
/// </remarks>
public sealed partial class ButtonSpinnerPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ButtonSpinnerPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public ButtonSpinnerPage()
    {
        InitializeComponent();
        SizeSpinner.Spin += OnSizeSpinnerSpin;
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ButtonSpinnerPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public ButtonSpinnerPage(ButtonSpinnerViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }

    private void OnSizeSpinnerSpin(object? sender, SpinEventArgs eventArgs)
    {
        (DataContext as ButtonSpinnerViewModel)?.StepSize(eventArgs.Direction, eventArgs.UsingMouseWheel);
    }
}
