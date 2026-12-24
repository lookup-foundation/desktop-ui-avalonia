using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.DateAndTime;

/// <summary>
///     Represents the view model of the date picker page: the options of each example and the XAML they produce.
/// </summary>
/// <remarks>The dates of the examples start from today on the injected clock.</remarks>
[UsedImplicitly]
public sealed partial class DatePickerViewModel : ObservableObject
{
    /// <summary>
    ///     The default format of the day list.
    /// </summary>
    private const string DefaultDayFormat = "%d";

    /// <summary>
    ///     The default format of the month list.
    /// </summary>
    private const string DefaultMonthFormat = "MMMM";

    /// <summary>
    ///     The default format of the year list.
    /// </summary>
    private const string DefaultYearFormat = "yyyy";

    /// <summary>
    ///     The number of years after the current year that the format example offers.
    /// </summary>
    private const int FutureYears = 5;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DatePickerViewModel" /> class.
    /// </summary>
    /// <param name="timeProvider">The clock that dates today.</param>
    public DatePickerViewModel(TimeProvider timeProvider)
    {
        var now = timeProvider.GetLocalNow();
        var today = new DateTimeOffset(now.Date, now.Offset);
        MinYear = new DateTimeOffset(today.Year, month: 1, day: 1, hour: 0, minute: 0, second: 0, today.Offset);
        MaxYear = MinYear.AddYears(FutureYears);
        EventDate = today;
        FormatDate = today;
    }

    /// <summary>
    ///     Gets the date the date rows of the state matrix show.
    /// </summary>
    public static DateTimeOffset StateDate { get; } = new(year: 2026, month: 11, day: 14, hour: 0, minute: 0, second: 0, TimeSpan.Zero);

    /// <summary>
    ///     Gets the validation error that the error row of the state matrix shows.
    /// </summary>
    public static IReadOnlyList<object> StateErrors { get; } = ["The date is in the past. Pick a date from today on."];

    /// <summary>
    ///     Gets the day formats the format example offers.
    /// </summary>
    public IReadOnlyList<string> DayFormats { get; } = [DefaultDayFormat, "dd"];

    /// <summary>
    ///     Gets the month formats the format example offers.
    /// </summary>
    public IReadOnlyList<string> MonthFormats { get; } = [DefaultMonthFormat, "MMM", "MM"];

    /// <summary>
    ///     Gets the year formats the format example offers.
    /// </summary>
    public IReadOnlyList<string> YearFormats { get; } = [DefaultYearFormat, "yy"];

    /// <summary>
    ///     Gets the first year the format example offers: the current year.
    /// </summary>
    public DateTimeOffset MinYear { get; }

    /// <summary>
    ///     Gets the last year the format example offers: five years after the current year.
    /// </summary>
    public DateTimeOffset MaxYear { get; }

    /// <summary>
    ///     Gets or sets the text of the label above the header example.
    /// </summary>
    /// <value>An empty string removes the label.</value>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeaderXaml), nameof(IsHeaderVisible))]
    public partial string Header { get; set; } = "Event date";

    /// <summary>
    ///     Gets or sets a value indicating whether the header example shows the day.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeaderXaml))]
    public partial bool IsDayVisible { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the header example shows the month.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeaderXaml))]
    public partial bool IsMonthVisible { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the header example shows the year.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeaderXaml))]
    public partial bool IsYearVisible { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the header example is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeaderXaml))]
    public partial bool IsHeaderExampleEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets the date of the header example.
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ClearDateCommand))]
    public partial DateTimeOffset? EventDate { get; set; }

    /// <summary>
    ///     Gets or sets the format of the day list of the format example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FormatXaml))]
    public partial string DayFormat { get; set; } = DefaultDayFormat;

    /// <summary>
    ///     Gets or sets the format of the month list of the format example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FormatXaml))]
    public partial string MonthFormat { get; set; } = DefaultMonthFormat;

    /// <summary>
    ///     Gets or sets the format of the year list of the format example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FormatXaml))]
    public partial string YearFormat { get; set; } = DefaultYearFormat;

    /// <summary>
    ///     Gets or sets the date of the format example.
    /// </summary>
    [ObservableProperty]
    public partial DateTimeOffset? FormatDate { get; set; }

    /// <summary>
    ///     Gets a value indicating whether the label above the header example is shown.
    /// </summary>
    public bool IsHeaderVisible => !string.IsNullOrEmpty(Header);

    /// <summary>
    ///     Gets the XAML of the header example with the current options.
    /// </summary>
    /// <remarks>The XAML omits the label when <see cref="Header" /> is empty.</remarks>
    public string HeaderXaml
    {
        get
        {
            var picker = XamlSnippet.WriteElement("DatePicker",
            [
                ("x:Name", IsHeaderVisible ? "EventDatePicker" : null),
                XamlSnippet.Attribute("DayVisible", IsDayVisible, defaultValue: true),
                XamlSnippet.Attribute("MonthVisible", IsMonthVisible, defaultValue: true),
                XamlSnippet.Attribute("YearVisible", IsYearVisible, defaultValue: true),
                XamlSnippet.Attribute("IsEnabled", IsHeaderExampleEnabled, defaultValue: true),
                ("SelectedDate", "{Binding EventDate}")
            ]);

            if (!IsHeaderVisible)
            {
                return picker;
            }

            var label = XamlSnippet.WriteElement("Label",
            [
                ("Padding", "0"),
                ("Content", Header),
                ("Target", "EventDatePicker")
            ]);

            return XamlSnippet.WriteElement("StackPanel", [("Spacing", "8")], $"{label}\n{picker}");
        }
    }

    /// <summary>
    ///     Gets the XAML of the format example with the current options.
    /// </summary>
    public string FormatXaml => XamlSnippet.WriteElement("DatePicker",
    [
        XamlSnippet.Attribute("DayFormat", DayFormat, DefaultDayFormat),
        XamlSnippet.Attribute("MonthFormat", MonthFormat, DefaultMonthFormat),
        XamlSnippet.Attribute("YearFormat", YearFormat, DefaultYearFormat),
        ("MinYear", "{Binding MinYear}"),
        ("MaxYear", "{Binding MaxYear}"),
        ("SelectedDate", "{Binding FormatDate}")
    ]);

    [RelayCommand(CanExecute = nameof(CanClearDate))]
    private void ClearDate()
    {
        EventDate = null;
    }

    private bool CanClearDate()
    {
        return EventDate is not null;
    }
}
