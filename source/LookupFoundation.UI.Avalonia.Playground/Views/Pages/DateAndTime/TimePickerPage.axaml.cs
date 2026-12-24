using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.DateAndTime;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.DateAndTime;

/// <summary>
///     Represents the page with the examples of the time picker.
/// </summary>
public sealed partial class TimePickerPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="TimePickerPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public TimePickerPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="TimePickerPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public TimePickerPage(TimePickerViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
