using System.Globalization;
using LookupFoundation.UI.Avalonia.Converters;

namespace LookupFoundation.UI.Avalonia.Tests.Converters;

internal sealed class BooleanConvertersTests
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

    [Test]
    [Arguments(false, 0)]
    [Arguments(true, 1)]
    public async Task ToIndex_Value_IsTheIndexOfTheOption(bool value, int expectedIndex)
    {
        // Act
        var index = BooleanConverters.ToIndex.Convert(value, typeof(int), parameter: null, CultureInfo.InvariantCulture);

        // Assert
        await Assert.That(index).IsEqualTo(expectedIndex);
    }

    [Test]
    [Arguments(-1, false)]
    [Arguments(0, false)]
    [Arguments(1, true)]
    [Arguments(2, false)]
    public async Task ToIndex_ConvertBack_IsTrueOnlyForTheSecondOption(int index, bool expectedValue)
    {
        // Act
        var value = BooleanConverters.ToIndex.ConvertBack(index, typeof(bool), parameter: null, CultureInfo.InvariantCulture);

        // Assert
        await Assert.That(value).IsEqualTo(expectedValue);
    }
}
