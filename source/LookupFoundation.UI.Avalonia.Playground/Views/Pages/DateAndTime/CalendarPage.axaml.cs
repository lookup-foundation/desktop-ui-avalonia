using Avalonia.Controls;
using Avalonia.Interactivity;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.DateAndTime;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.DateAndTime;

/// <summary>
///     Represents the page with the examples of the calendar.
/// </summary>
/// <remarks>
///     A calendar reports a change of its selected dates through an event.
///     The page passes the dates to the view model.
///     The blacked-out dates of a calendar are a collection without a setter: the page adds and removes the range of the view model.
/// </remarks>
public sealed partial class CalendarPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="CalendarPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public CalendarPage()
    {
        InitializeComponent();
        SelectionCalendar.SelectedDatesChanged += OnSelectionCalendarSelectedDatesChanged;
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="CalendarPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public CalendarPage(CalendarViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }

    private void OnBlackoutCheckBoxIsCheckedChanged(object? sender, RoutedEventArgs eventArgs)
    {
        var blackoutDates = SelectionCalendar.BlackoutDates;
        blackoutDates.Clear();

        if (sender is not CheckBox { IsChecked: true } || DataContext is not CalendarViewModel viewModel)
        {
            return;
        }

        // A blacked-out range can't contain a selected date.
        var range = viewModel.BlackoutRange;
        if (SelectionCalendar.SelectedDates.Any(date => date >= range.Start && date <= range.End))
        {
            SelectionCalendar.SelectedDates.Clear();
        }

        blackoutDates.Add(range);
    }

    private void OnSelectionCalendarSelectedDatesChanged(object? sender, SelectionChangedEventArgs eventArgs)
    {
        (DataContext as CalendarViewModel)?.ReportSelection([.. SelectionCalendar.SelectedDates]);
    }
}
