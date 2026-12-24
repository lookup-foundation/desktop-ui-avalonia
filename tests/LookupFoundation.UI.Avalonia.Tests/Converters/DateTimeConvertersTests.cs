using System.Globalization;
using LookupFoundation.UI.Avalonia.Converters;

namespace LookupFoundation.UI.Avalonia.Tests.Converters;

public sealed class DateTimeConvertersTests
{
    [Test]
    [Arguments(-2d, "2 hours ago")]
    [Arguments(-25d, "yesterday")]
    [Arguments(-72d, "3 days ago")]
    public async Task ToRelativeTime_LocalTimeInThePast_StatesTheTimeSinceThen(double hoursFromNow, string expectedText)
    {
        // Arrange
        var date = DateTime.Now.AddHours(hoursFromNow);

        // Act
        var text = DateTimeConverters.ToRelativeTime.Convert(date, typeof(string), parameter: null, CultureInfo.InvariantCulture);

        // Assert
        await Assert.That(text).IsEqualTo(expectedText);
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
}
