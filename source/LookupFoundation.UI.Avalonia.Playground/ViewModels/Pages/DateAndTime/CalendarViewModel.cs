using System.Globalization;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using Humanizer;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.DateAndTime;

/// <summary>
///     Represents the view model of the calendar page: the options of each example, the XAML they produce, and the dates they report.
/// </summary>
/// <remarks>The dates of the examples start from today on the injected clock.</remarks>
[UsedImplicitly]
public sealed partial class CalendarViewModel : ObservableObject
{
    /// <summary>
    ///     The number of days between today and the date that the range example selects first.
    /// </summary>
    private const int BookingDayOffset = 7;

    /// <summary>
    ///     The number of months that the range example shows after today.
    /// </summary>
    private const int RangeMonths = 2;

    /// <summary>
    ///     The number of days between today and the first blacked-out date of the selection example.
    /// </summary>
    private const int BlackoutDayOffset = 7;

    /// <summary>
    ///     The number of blacked-out days of the selection example.
    /// </summary>
    private const int BlackoutDayCount = 7;

    /// <summary>
    ///     Initializes a new instance of the <see cref="CalendarViewModel" /> class.
    /// </summary>
    /// <param name="timeProvider">The clock that dates today.</param>
    public CalendarViewModel(TimeProvider timeProvider)
    {
        FirstDate = timeProvider.GetLocalNow().Date;
        LastDate = FirstDate.AddMonths(RangeMonths);
        var blackoutStart = FirstDate.AddDays(BlackoutDayOffset);
        BlackoutRange = new CalendarDateRange(blackoutStart, blackoutStart.AddDays(BlackoutDayCount - 1));
        BookingDate = FirstDate.AddDays(BookingDayOffset);
        RangeOutput = string.Empty;
    }

    /// <summary>
    ///     Gets the selection modes the selection example offers.
    /// </summary>
    public IReadOnlyList<CalendarSelectionMode> SelectionModes { get; } = Enum.GetValues<CalendarSelectionMode>();

    /// <summary>
    ///     Gets the first days of the week the selection example offers.
    /// </summary>
    public IReadOnlyList<DayOfWeek> FirstDaysOfWeek { get; } = [DayOfWeek.Monday, DayOfWeek.Sunday, DayOfWeek.Saturday];

    /// <summary>
    ///     Gets the week number rules the selection example offers.
    /// </summary>
    public IReadOnlyList<CalendarWeekRule> WeekNumberRules { get; } = Enum.GetValues<CalendarWeekRule>();

    /// <summary>
    ///     Gets the display modes the range example offers.
    /// </summary>
    public IReadOnlyList<CalendarMode> DisplayModes { get; } = [CalendarMode.Month, CalendarMode.Year, CalendarMode.Decade];

    /// <summary>
    ///     Gets the first date the range example shows: today.
    /// </summary>
    public DateTime FirstDate { get; }

    /// <summary>
    ///     Gets the last date the range example shows: two months after today.
    /// </summary>
    public DateTime LastDate { get; }

    /// <summary>
    ///     Gets the dates the selection example blacks out: the seven days from a week after today.
    /// </summary>
    public CalendarDateRange BlackoutRange { get; }

    /// <summary>
    ///     Gets or sets how the selection example selects dates.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectionXaml), nameof(IsSingleRange))]
    public partial CalendarSelectionMode SelectionMode { get; set; } = CalendarSelectionMode.SingleDate;

    /// <summary>
    ///     Gets or sets a value indicating whether a second click ends the range of a single range selection.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectionXaml))]
    public partial bool IsTapRangeSelectionAllowed { get; set; } = true;

    /// <summary>
    ///     Gets or sets the first day of the week in the selection example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectionXaml))]
    public partial DayOfWeek FirstDayOfWeek { get; set; } = DayOfWeek.Monday;

    /// <summary>
    ///     Gets or sets a value indicating whether the selection example marks today.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectionXaml))]
    public partial bool IsTodayHighlighted { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the selection example shows the number of each week.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectionXaml))]
    public partial bool IsWeekNumberVisible { get; set; }

    /// <summary>
    ///     Gets or sets the rule that numbers the weeks of the selection example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectionXaml))]
    public partial CalendarWeekRule WeekNumberRule { get; set; } = CalendarWeekRule.FirstFourDayWeek;

    /// <summary>
    ///     Gets or sets a value indicating whether the selection example blacks out the dates of <see cref="BlackoutRange" />.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectionXaml))]
    public partial bool IsBlackoutShown { get; set; }

    /// <summary>
    ///     Gets the line under the selection example that describes the selected dates.
    /// </summary>
    /// <value>An empty string until the first change of the selection.</value>
    [ObservableProperty]
    public partial string SelectionOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the view the range example shows: the days of a month, the months of a year, or the years of a decade.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RangeXaml))]
    public partial CalendarMode DisplayMode { get; set; } = CalendarMode.Month;

    /// <summary>
    ///     Gets or sets a value indicating whether the range example shows only the dates from today to two months after today.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DisplayDateStart), nameof(DisplayDateEnd), nameof(RangeXaml))]
    public partial bool IsRangeLimited { get; set; } = true;

    /// <summary>
    ///     Gets or sets the date selected in the range example.
    /// </summary>
    [ObservableProperty]
    public partial DateTime? BookingDate { get; set; }

    /// <summary>
    ///     Gets the line under the range example that names the selected date.
    /// </summary>
    /// <value>An empty string until the first change of the selection.</value>
    [ObservableProperty]
    public partial string RangeOutput { get; private set; }

    /// <summary>
    ///     Gets a value indicating whether the selection example selects one range of dates.
    /// </summary>
    public bool IsSingleRange => SelectionMode == CalendarSelectionMode.SingleRange;

    /// <summary>
    ///     Gets the first date the range example shows.
    /// </summary>
    /// <value><see langword="null" /> when <see cref="IsRangeLimited" /> is <see langword="false" />.</value>
    public DateTime? DisplayDateStart => IsRangeLimited ? FirstDate : null;

    /// <summary>
    ///     Gets the last date the range example shows.
    /// </summary>
    /// <value><see langword="null" /> when <see cref="IsRangeLimited" /> is <see langword="false" />.</value>
    public DateTime? DisplayDateEnd => IsRangeLimited ? LastDate : null;

    /// <summary>
    ///     Gets the XAML of the selection example with the current options.
    /// </summary>
    /// <remarks>The XAML writes the blacked-out range with the dates it shows, as the arguments of a <see cref="CalendarDateRange" />.</remarks>
    public string SelectionXaml => XamlSnippet.WriteElement("Calendar",
        [
            XamlSnippet.Attribute("SelectionMode", SelectionMode, CalendarSelectionMode.SingleDate),
            ("AllowTapRangeSelection", IsSingleRange && !IsTapRangeSelectionAllowed ? "False" : null),
            ("FirstDayOfWeek", FirstDayOfWeek.ToString()),
            XamlSnippet.Attribute("IsTodayHighlighted", IsTodayHighlighted, defaultValue: true),
            XamlSnippet.Attribute("IsWeekNumberVisible", IsWeekNumberVisible, defaultValue: false),
            ("WeekNumberRule", IsWeekNumberVisible ? WeekNumberRule.ToString() : null),
            ("SelectedDatesChanged", "OnCalendarSelectedDatesChanged")
        ],
        IsBlackoutShown ? XamlSnippet.WriteElement("Calendar.BlackoutDates", [], WriteDateRange(BlackoutRange)) : null);

    /// <summary>
    ///     Gets the XAML of the range example with the current options.
    /// </summary>
    public string RangeXaml => XamlSnippet.WriteElement("Calendar",
    [
        XamlSnippet.Attribute("DisplayMode", DisplayMode, CalendarMode.Month),
        ("DisplayDateStart", IsRangeLimited ? "{Binding FirstDate}" : null),
        ("DisplayDateEnd", IsRangeLimited ? "{Binding LastDate}" : null),
        ("SelectedDate", "{Binding BookingDate}")
    ]);

    /// <summary>
    ///     Describes the dates selected in the selection example.
    /// </summary>
    /// <param name="dates">The selected dates, in any order.</param>
    public void ReportSelection(IReadOnlyCollection<DateTime> dates)
    {
        ArgumentNullException.ThrowIfNull(dates);

        SelectionOutput = dates.Count switch
        {
            0 => "Selected: none",
            1 => $"Selected: {dates.First():D}",
            var count => $"Selected: {"day".ToQuantity(count)}, from {dates.Min():d} to {dates.Max():d}"
        };
    }

    private static string WriteDateRange(CalendarDateRange range)
    {
        var arguments = XamlSnippet.WriteElement("x:Arguments", [], $"{WriteDate(range.Start)}\n{WriteDate(range.End)}");

        return XamlSnippet.WriteElement("CalendarDateRange", [], arguments);
    }

    private static string WriteDate(DateTime date)
    {
        return $"<sys:DateTime>{date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}</sys:DateTime>";
    }

    partial void OnBookingDateChanged(DateTime? value)
    {
        RangeOutput = value is { } date ? $"Selected: {date:D}" : "Selected: none";
    }
}
