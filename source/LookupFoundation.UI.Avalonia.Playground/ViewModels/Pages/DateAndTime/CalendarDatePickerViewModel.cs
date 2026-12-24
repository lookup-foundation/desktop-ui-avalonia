using System.Globalization;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.DateAndTime;

/// <summary>
///     Represents the view model of the calendar date picker page: the options of each example, the XAML they produce, and the typed dates the range example rejects.
/// </summary>
/// <remarks>The date range of the range example starts from today on the injected clock.</remarks>
[UsedImplicitly]
public sealed partial class CalendarDatePickerViewModel : ObservableObject
{
    /// <summary>
    ///     The number of days after today that the range example offers.
    /// </summary>
    private const int RangeDays = 30;

    /// <summary>
    ///     The number of days between today and the first blacked-out date of the range example.
    /// </summary>
    private const int BlackoutDayOffset = 7;

    /// <summary>
    ///     The number of blacked-out days of the range example.
    /// </summary>
    private const int BlackoutDayCount = 7;

    /// <summary>
    ///     Initializes a new instance of the <see cref="CalendarDatePickerViewModel" /> class.
    /// </summary>
    /// <param name="timeProvider">The clock that dates today.</param>
    public CalendarDatePickerViewModel(TimeProvider timeProvider)
    {
        FirstDate = timeProvider.GetLocalNow().Date;
        LastDate = FirstDate.AddDays(RangeDays);

        var blackoutStart = FirstDate.AddDays(BlackoutDayOffset);
        BlackoutRange = new CalendarDateRange(blackoutStart, blackoutStart.AddDays(BlackoutDayCount - 1));
    }

    /// <summary>
    ///     Gets the date the date rows of the state matrix show.
    /// </summary>
    public static DateTime StateDate { get; } = new(year: 2026, month: 11, day: 14);

    /// <summary>
    ///     Gets the validation error that the error row of the state matrix shows.
    /// </summary>
    public static IReadOnlyList<object> StateErrors { get; } = ["The date is in the past. Pick a date from today on."];

    /// <summary>
    ///     Gets the date formats the header example offers.
    /// </summary>
    public IReadOnlyList<CalendarDatePickerFormat> DateFormats { get; } = Enum.GetValues<CalendarDatePickerFormat>();

    /// <summary>
    ///     Gets the first days of the week the range example offers.
    /// </summary>
    public IReadOnlyList<DayOfWeek> FirstDaysOfWeek { get; } = [DayOfWeek.Monday, DayOfWeek.Sunday, DayOfWeek.Saturday];

    /// <summary>
    ///     Gets the week number rules the range example offers.
    /// </summary>
    public IReadOnlyList<CalendarWeekRule> WeekNumberRules { get; } = Enum.GetValues<CalendarWeekRule>();

    /// <summary>
    ///     Gets the first date the range example offers: today.
    /// </summary>
    public DateTime FirstDate { get; }

    /// <summary>
    ///     Gets the last date the range example offers: 30 days after today.
    /// </summary>
    public DateTime LastDate { get; }

    /// <summary>
    ///     Gets the dates the range example blacks out: the seven days from a week after today.
    /// </summary>
    public CalendarDateRange BlackoutRange { get; }

    /// <summary>
    ///     Gets or sets the text of the label above the header example.
    /// </summary>
    /// <value>An empty string removes the label.</value>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeaderXaml), nameof(IsHeaderVisible))]
    public partial string Header { get; set; } = "Start date";

    /// <summary>
    ///     Gets or sets the text that the header example shows while it has no date.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeaderXaml))]
    public partial string PlaceholderText { get; set; } = "Pick a date";

    /// <summary>
    ///     Gets or sets the date format of the header example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeaderXaml), nameof(IsCustomFormat))]
    public partial CalendarDatePickerFormat SelectedDateFormat { get; set; } = CalendarDatePickerFormat.Short;

    /// <summary>
    ///     Gets or sets the format string of the header example when <see cref="SelectedDateFormat" /> is <see cref="CalendarDatePickerFormat.Custom" />.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeaderXaml))]
    public partial string CustomDateFormatString { get; set; } = "yyyy-MM-dd";

    /// <summary>
    ///     Gets or sets a value indicating whether the header example is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeaderXaml))]
    public partial bool IsHeaderExampleEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the placeholder of the header example moves above the date when the box has a date.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeaderXaml))]
    public partial bool IsPlaceholderFloating { get; set; }

    /// <summary>
    ///     Gets or sets the date of the header example.
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ClearDateCommand))]
    public partial DateTime? StartDate { get; set; }

    /// <summary>
    ///     Gets or sets the first day of the week in the calendar of the range example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RangeXaml))]
    public partial DayOfWeek FirstDayOfWeek { get; set; } = DayOfWeek.Monday;

    /// <summary>
    ///     Gets or sets a value indicating whether the calendar of the range example marks today.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RangeXaml))]
    public partial bool IsTodayHighlighted { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the calendar of the range example shows the number of each week.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RangeXaml))]
    public partial bool IsWeekNumberVisible { get; set; }

    /// <summary>
    ///     Gets or sets the rule that numbers the weeks of the calendar of the range example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RangeXaml))]
    public partial CalendarWeekRule WeekNumberRule { get; set; } = CalendarWeekRule.FirstFourDayWeek;

    /// <summary>
    ///     Gets or sets a value indicating whether the calendar of the range example blacks out the dates of <see cref="BlackoutRange" />.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RangeXaml))]
    public partial bool IsBlackoutShown { get; set; }

    /// <summary>
    ///     Gets or sets the date of the range example.
    /// </summary>
    [ObservableProperty]
    public partial DateTime? DeliveryDate { get; set; }

    /// <summary>
    ///     Gets the line under the range example that names the typed text that the picker rejected last.
    /// </summary>
    /// <value>An empty string until the first rejected text.</value>
    [ObservableProperty]
    public partial string RangeOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets a value indicating whether the label above the header example is shown.
    /// </summary>
    public bool IsHeaderVisible => !string.IsNullOrEmpty(Header);

    /// <summary>
    ///     Gets a value indicating whether the header example takes its format from <see cref="CustomDateFormatString" />.
    /// </summary>
    public bool IsCustomFormat => SelectedDateFormat == CalendarDatePickerFormat.Custom;

    /// <summary>
    ///     Gets the XAML of the header example with the current options.
    /// </summary>
    /// <remarks>The XAML omits the label when <see cref="Header" /> is empty.</remarks>
    public string HeaderXaml
    {
        get
        {
            var picker = XamlSnippet.WriteElement("CalendarDatePicker",
            [
                ("x:Name", IsHeaderVisible ? "StartDatePicker" : null),
                ("PlaceholderText", string.IsNullOrEmpty(PlaceholderText) ? null : PlaceholderText),
                XamlSnippet.Attribute("SelectedDateFormat", SelectedDateFormat, CalendarDatePickerFormat.Short),
                ("CustomDateFormatString", IsCustomFormat ? CustomDateFormatString : null),
                XamlSnippet.Attribute("UseFloatingPlaceholder", IsPlaceholderFloating, defaultValue: false),
                XamlSnippet.Attribute("IsEnabled", IsHeaderExampleEnabled, defaultValue: true),
                ("SelectedDate", "{Binding StartDate}")
            ]);

            if (!IsHeaderVisible)
            {
                return picker;
            }

            var label = XamlSnippet.WriteElement("Label",
            [
                ("Padding", "0"),
                ("Content", Header),
                ("Target", "StartDatePicker")
            ]);

            return XamlSnippet.WriteElement("StackPanel", [("Spacing", "8")], $"{label}\n{picker}");
        }
    }

    /// <summary>
    ///     Gets the XAML of the range example with the current options.
    /// </summary>
    /// <remarks>
    ///     The blacked-out dates of a calendar date picker belong to the calendar of its template, and XAML can't add them.
    ///     The XAML names the <c>TemplateApplied</c> handler that adds them.
    /// </remarks>
    public string RangeXaml => XamlSnippet.WriteElement("CalendarDatePicker",
    [
        ("PlaceholderText", "Within 30 days"),
        ("DisplayDateStart", "{Binding FirstDate}"),
        ("DisplayDateEnd", "{Binding LastDate}"),
        ("FirstDayOfWeek", FirstDayOfWeek.ToString()),
        XamlSnippet.Attribute("IsTodayHighlighted", IsTodayHighlighted, defaultValue: true),
        XamlSnippet.Attribute("IsWeekNumberVisible", IsWeekNumberVisible, defaultValue: false),
        ("WeekNumberRule", IsWeekNumberVisible ? WeekNumberRule.ToString() : null),
        ("SelectedDate", "{Binding DeliveryDate}"),
        ("DateValidationError", "OnDeliveryPickerDateValidationError"),
        ("TemplateApplied", IsBlackoutShown ? "OnDeliveryPickerTemplateApplied" : null)
    ]);

    /// <summary>
    ///     Reports a typed text the range example rejected.
    /// </summary>
    /// <param name="text">The text that the picker couldn't read as a date in the range.</param>
    public void RejectDeliveryText(string text)
    {
        RangeOutput = $"Rejected: {text}";
    }

    [RelayCommand(CanExecute = nameof(CanClearDate))]
    private void ClearDate()
    {
        StartDate = null;
    }

    private bool CanClearDate()
    {
        return StartDate is not null;
    }
}
