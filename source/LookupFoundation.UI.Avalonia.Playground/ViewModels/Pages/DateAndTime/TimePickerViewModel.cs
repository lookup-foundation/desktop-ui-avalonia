using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.DateAndTime;

/// <summary>
///     Represents the view model of the time picker page: the options of each example and the XAML they produce.
/// </summary>
[UsedImplicitly]
public sealed partial class TimePickerViewModel : ObservableObject
{
    /// <summary>
    ///     The clock identifier of the 12-hour clock with an AM and PM list.
    /// </summary>
    public const string TwelveHourClock = "12HourClock";

    /// <summary>
    ///     The clock identifier of the 24-hour clock.
    /// </summary>
    public const string TwentyFourHourClock = "24HourClock";

    /// <summary>
    ///     Gets the time the time rows of the state matrix show.
    /// </summary>
    public static TimeSpan StateTime { get; } = new(hours: 9, minutes: 30, seconds: 0);

    /// <summary>
    ///     Gets the validation error that the error row of the state matrix shows.
    /// </summary>
    public static IReadOnlyList<object> StateErrors { get; } = ["The time is outside the opening hours. Pick a time from 8:00 to 18:00."];

    /// <summary>
    ///     Gets the clock identifiers the header example offers.
    /// </summary>
    public IReadOnlyList<string> ClockIdentifiers { get; } = [TwelveHourClock, TwentyFourHourClock];

    /// <summary>
    ///     Gets the minute steps the step example offers.
    /// </summary>
    public IReadOnlyList<int> MinuteIncrements { get; } = [1, 5, 15, 30];

    /// <summary>
    ///     Gets the second steps the step example offers.
    /// </summary>
    public IReadOnlyList<int> SecondIncrements { get; } = [1, 5, 15, 30];

    /// <summary>
    ///     Gets or sets the text of the label above the header example.
    /// </summary>
    /// <value>An empty string removes the label.</value>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeaderXaml), nameof(IsHeaderVisible))]
    public partial string Header { get; set; } = "Start time";

    /// <summary>
    ///     Gets or sets the clock of the header example: <see cref="TwelveHourClock" /> or <see cref="TwentyFourHourClock" />.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeaderXaml))]
    public partial string ClockIdentifier { get; set; } = TwelveHourClock;

    /// <summary>
    ///     Gets or sets a value indicating whether the header example is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HeaderXaml))]
    public partial bool IsHeaderExampleEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets the time of the header example.
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ClearTimeCommand))]
    public partial TimeSpan? StartTime { get; set; } = new TimeSpan(hours: 9, minutes: 30, seconds: 0);

    /// <summary>
    ///     Gets or sets the step of the minute list of the step example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StepXaml))]
    public partial int MinuteIncrement { get; set; } = 15;

    /// <summary>
    ///     Gets or sets a value indicating whether the step example shows a list of seconds.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StepXaml))]
    public partial bool UseSeconds { get; set; }

    /// <summary>
    ///     Gets or sets the step of the second list of the step example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StepXaml))]
    public partial int SecondIncrement { get; set; } = 1;

    /// <summary>
    ///     Gets or sets the time of the step example.
    /// </summary>
    [ObservableProperty]
    public partial TimeSpan? ReminderTime { get; set; } = new TimeSpan(hours: 14, minutes: 0, seconds: 0);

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
            var picker = XamlSnippet.WriteElement("TimePicker",
            [
                ("x:Name", IsHeaderVisible ? "StartTimePicker" : null),
                ("ClockIdentifier", ClockIdentifier),
                XamlSnippet.Attribute("IsEnabled", IsHeaderExampleEnabled, defaultValue: true),
                ("SelectedTime", "{Binding StartTime}")
            ]);

            if (!IsHeaderVisible)
            {
                return picker;
            }

            var label = XamlSnippet.WriteElement("Label",
            [
                ("Padding", "0"),
                ("Content", Header),
                ("Target", "StartTimePicker")
            ]);

            return XamlSnippet.WriteElement("StackPanel", [("Spacing", "8")], $"{label}\n{picker}");
        }
    }

    /// <summary>
    ///     Gets the XAML of the step example with the current options.
    /// </summary>
    public string StepXaml => XamlSnippet.WriteElement("TimePicker",
    [
        ("ClockIdentifier", TwentyFourHourClock),
        XamlSnippet.Attribute("MinuteIncrement", MinuteIncrement, defaultValue: 1),
        XamlSnippet.Attribute("UseSeconds", UseSeconds, defaultValue: false),
        ("SecondIncrement", UseSeconds && SecondIncrement != 1 ? SecondIncrement.ToString(CultureInfo.InvariantCulture) : null),
        ("SelectedTime", "{Binding ReminderTime}")
    ]);

    [RelayCommand(CanExecute = nameof(CanClearTime))]
    private void ClearTime()
    {
        StartTime = null;
    }

    private bool CanClearTime()
    {
        return StartTime is not null;
    }
}
