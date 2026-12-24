using System.Globalization;
using LookupFoundation.UI.Avalonia.Converters;

namespace LookupFoundation.UI.Avalonia.Tests.Converters;

public sealed class BooleanConvertersTests
{
    [Test]
    [Arguments(true, 1d)]
    [Arguments(false, 0d)]
    public async Task ToOpacity_Value_IsOpaqueOnlyWhenTrue(bool value, double expectedOpacity)
    {
        // Act
        var opacity = BooleanConverters.ToOpacity.Convert(value, typeof(double), parameter: null, CultureInfo.InvariantCulture);

        // Assert
        await Assert.That(opacity).IsEqualTo(expectedOpacity);
    }

    [Test]
    [Arguments(0d, false)]
    [Arguments(0.5d, true)]
    [Arguments(1d, true)]
    public async Task ToOpacity_ConvertBack_IsTrueForAnyVisibleOpacity(double opacity, bool expectedValue)
    {
        // Act
        var value = BooleanConverters.ToOpacity.ConvertBack(opacity, typeof(bool), parameter: null, CultureInfo.InvariantCulture);

        // Assert
        await Assert.That(value).IsEqualTo(expectedValue);
    }
}
