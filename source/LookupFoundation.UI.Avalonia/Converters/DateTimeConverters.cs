using System.Globalization;
using Avalonia.Data.Converters;
using Humanizer;

namespace LookupFoundation.UI.Avalonia.Converters;

/// <summary>
///     Provides value converters that operate on <see cref="DateTime" /> values.
/// </summary>
[PublicAPI]
public static class DateTimeConverters
{
    /// <summary>
    ///     Converts a <see cref="DateTime" /> to the English text of the time relative to now, for example <c>3 days ago</c>.
    /// </summary>
    /// <remarks>
    ///     A value of the kind <see cref="DateTimeKind.Utc" /> is a UTC time, and every other value is a local time.
    ///     If the application references the Humanizer package of the current UI culture, such as <c>Humanizer.Core.de</c>, the text is in that language.
    /// </remarks>
    public static readonly IValueConverter ToRelativeTime = new FuncValueConverter<DateTime, string>(static date => ToRelativeText(date, TimeProvider.System));

    /// <summary>
    ///     Converts a <see cref="DateTime" /> to the short date and the short time of the current culture, such as <c>4/14/2025 9:30 AM</c> in English (United States).
    /// </summary>
    public static readonly IValueConverter ToDateTimeString = new FuncValueConverter<DateTime, string>(static date => date.ToString("g", CultureInfo.CurrentCulture));

    /// <summary>
    ///     Converts a time to the text of the time relative to the current time of a clock.
    /// </summary>
    /// <param name="date">The time to describe.</param>
    /// <param name="timeProvider">The clock that returns the current time and the time zone of the calendar days.</param>
    /// <returns>The elapsed time, or the difference of the local dates and times if the two times are 24 hours or more apart.</returns>
    internal static string ToRelativeText(DateTime date, TimeProvider timeProvider)
    {
        var time = date.ToUniversalTime();
        var now = timeProvider.GetUtcNow().UtcDateTime;

        if (IsWithinDay(time, now))
        {
            return Configurator.DateTimeHumanizeStrategy.Humanize(time, now, culture: null);
        }

        time = TimeZoneInfo.ConvertTimeFromUtc(time, timeProvider.LocalTimeZone);
        now = TimeZoneInfo.ConvertTimeFromUtc(now, timeProvider.LocalTimeZone);

        // After the clocks go back, local times 24 hours apart differ by 23 hours, and Humanizer returns days only from a difference of 24 hours
        if (IsWithinDay(time, now))
        {
            if (time < now)
            {
                time = time.Date;
            }
            else
            {
                now = now.Date;
            }
        }

        return Configurator.DateTimeHumanizeStrategy.Humanize(time, now, culture: null);
    }

    private static bool IsWithinDay(DateTime time, DateTime now)
    {
        return (now - time).Duration() < TimeSpan.FromDays(1);
    }
}
