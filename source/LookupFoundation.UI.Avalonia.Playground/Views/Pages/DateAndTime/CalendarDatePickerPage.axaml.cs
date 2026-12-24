using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.DateAndTime;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.DateAndTime;

/// <summary>
///     Represents the page with the examples of the calendar date picker.
/// </summary>
/// <remarks>
///     A calendar date picker reports a rejected text through an event.
///     The page passes each rejected text to the view model.
///     The blacked-out dates of a calendar date picker exist after its template is applied: the page adds and removes the range of the view model.
/// </remarks>
public sealed partial class CalendarDatePickerPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="CalendarDatePickerPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public CalendarDatePickerPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="CalendarDatePickerPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public CalendarDatePickerPage(CalendarDatePickerViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }

    private void OnDeliveryPickerTemplateApplied(object? sender, TemplateAppliedEventArgs eventArgs)
    {
        if (DataContext is CalendarDatePickerViewModel viewModel)
        {
            UpdateBlackoutDates(viewModel.IsBlackoutShown);
        }
    }

    private void OnBlackoutCheckBoxIsCheckedChanged(object? sender, RoutedEventArgs eventArgs)
    {
        UpdateBlackoutDates(sender is CheckBox { IsChecked: true });
    }

    private void UpdateBlackoutDates(bool isBlackoutShown)
    {
        if (DeliveryPicker.BlackoutDates is not { } blackoutDates || DataContext is not CalendarDatePickerViewModel viewModel)
        {
            return;
        }

        blackoutDates.Clear();

        if (!isBlackoutShown)
        {
            return;
        }

        // A blacked-out range can't contain the selected date.
        var range = viewModel.BlackoutRange;
        if (viewModel.DeliveryDate >= range.Start && viewModel.DeliveryDate <= range.End)
        {
            viewModel.DeliveryDate = null;
        }

        blackoutDates.Add(range);
    }

    private void OnDeliveryPickerDateValidationError(object? sender, CalendarDatePickerDateValidationErrorEventArgs eventArgs)
    {
        (DataContext as CalendarDatePickerViewModel)?.RejectDeliveryText(eventArgs.Text);
    }
}
