using System.Globalization;
using LookupFoundation.UI.Avalonia.Converters;
using Microsoft.Extensions.Time.Testing;

namespace LookupFoundation.UI.Avalonia.Tests.Converters;

internal sealed class DateTimeConvertersTests
{
    [Test]
    public async Task ToRelativeTime_TimeOfTwoHoursAgo_ReadsTheSystemClock()
    {
        // Arrange
        var date = DateTime.UtcNow.AddHours(-2);

        // Act
        var text = DateTimeConverters.ToRelativeTime.Convert(date, typeof(string), parameter: null, CultureInfo.InvariantCulture);

        // Assert
        await Assert.That(text).IsEqualTo("2 hours ago");
    }

    [Test]
    [Arguments("2025-04-14T22:30+02:00", "2025-04-15T00:30+02:00", "2 hours ago")]
    [Arguments("2025-04-14T00:10+02:00", "2025-04-15T00:30+02:00", "yesterday")]
    [Arguments("2025-04-13T23:30+02:00", "2025-04-15T00:30+02:00", "2 days ago")]
    [Arguments("2025-04-14T11:00+02:00", "2025-04-15T12:00+02:00", "yesterday")]
    [Arguments("2025-04-12T12:00+02:00", "2025-04-15T12:00+02:00", "3 days ago")]
    [Arguments("2025-04-16T13:00+02:00", "2025-04-15T12:00+02:00", "tomorrow")]
    public async Task ToRelativeText_TimesOfDifferentDays_CountsTheDaysOfTheLocalCalendar(string date, string now, string expectedText)
    {
        // Act
        var text = DateTimeConverters.ToRelativeText(ParseTime(date).LocalDateTime, CreateBerlinClock(now));

        // Assert
        await Assert.That(text).IsEqualTo(expectedText);
    }

    [Test]
    [Arguments("2025-10-26T02:30+02:00", "2025-10-26T02:10+01:00", "40 minutes ago")]
    [Arguments("2025-10-26T02:10+01:00", "2025-10-26T02:30+02:00", "40 minutes from now")]
    [Arguments("2025-10-26T01:00+02:00", "2025-10-26T03:00+01:00", "3 hours ago")]
    [Arguments("2025-03-30T01:50+01:00", "2025-03-30T03:10+02:00", "20 minutes ago")]
    [Arguments("2025-03-29T13:00+01:00", "2025-03-30T13:30+02:00", "23 hours ago")]
    public async Task ToRelativeText_ClocksChangeWithinTheDay_StatesTheElapsedTime(string date, string now, string expectedText)
    {
        // Act
        var text = DateTimeConverters.ToRelativeText(ParseTime(date).LocalDateTime, CreateBerlinClock(now));

        // Assert
        await Assert.That(text).IsEqualTo(expectedText);
    }

    [Test]
    [Arguments("2025-10-25T12:00+02:00", "2025-10-26T11:30+01:00", "yesterday")]
    [Arguments("2025-10-26T11:30+01:00", "2025-10-25T12:00+02:00", "tomorrow")]
    [Arguments("2025-10-26T00:10+02:00", "2025-10-26T23:40+01:00", "23 hours ago")]
    public async Task ToRelativeText_DayOfTwentyFiveHours_CountsTheDaysOfTheLocalCalendar(string date, string now, string expectedText)
    {
        // Act
        var text = DateTimeConverters.ToRelativeText(ParseTime(date).LocalDateTime, CreateBerlinClock(now));

        // Assert
        await Assert.That(text).IsEqualTo(expectedText);
    }

    [Test]
    public async Task ToRelativeText_UtcTime_ReadsTheTimeAsUtc()
    {
        // Arrange
        var date = new DateTime(year: 2025, month: 7, day: 15, hour: 8, minute: 0, second: 0, DateTimeKind.Utc);

        // Act
        var text = DateTimeConverters.ToRelativeText(date, CreateBerlinClock("2025-07-15T12:00+02:00"));

        // Assert
        await Assert.That(text).IsEqualTo("2 hours ago");
    }

    [Test]
    public async Task ToRelativeText_TimeWithoutKind_ReadsTheTimeAsLocal()
    {
        // Arrange
        var date = DateTime.SpecifyKind(ParseTime("2025-07-15T10:00+02:00").LocalDateTime, DateTimeKind.Unspecified);

        // Act
        var text = DateTimeConverters.ToRelativeText(date, CreateBerlinClock("2025-07-15T12:00+02:00"));

        // Assert
        await Assert.That(text).IsEqualTo("2 hours ago");
    }

    [Test]
    public async Task ToRelativeText_DefaultTime_StatesTheYears()
    {
        // Act
        var text = DateTimeConverters.ToRelativeText(date: default, CreateBerlinClock("2025-07-15T12:00+02:00"));

        // Assert
        await Assert.That(text).IsEqualTo("2025 years ago");
    }

    [Test]
    [Arguments("de-DE", "14.04.2025 09:30")]
    [Arguments("", "04/14/2025 09:30")]
    public async Task ToDateTimeString_CurrentCulture_FormatsTheShortDateAndTimeOfTheCulture(string cultureName, string expectedText)
    {
        // Arrange
        var date = new DateTime(year: 2025, month: 4, day: 14, hour: 9, minute: 30, second: 0, DateTimeKind.Local);
        var originalCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(cultureName);

        // Act
        object? text;
        try
        {
            text = DateTimeConverters.ToDateTimeString.Convert(date, typeof(string), parameter: null, CultureInfo.InvariantCulture);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }

        // Assert
        await Assert.That(text).IsEqualTo(expectedText).Because("the converter reads the culture of the thread, not the culture of the binding");
    }

    private static DateTimeOffset ParseTime(string time)
    {
        return DateTimeOffset.Parse(time, CultureInfo.InvariantCulture);
    }

    private static FakeTimeProvider CreateBerlinClock(string now)
    {
        var timeProvider = new FakeTimeProvider(ParseTime(now));
        timeProvider.SetLocalTimeZone(TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin"));

        return timeProvider;
    }
}
