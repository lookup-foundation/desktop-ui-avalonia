using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.DateAndTime;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.DateAndTime;

/// <summary>
///     Represents the page with the examples of the date picker.
/// </summary>
public sealed partial class DatePickerPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="DatePickerPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public DatePickerPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="DatePickerPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public DatePickerPage(DatePickerViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
