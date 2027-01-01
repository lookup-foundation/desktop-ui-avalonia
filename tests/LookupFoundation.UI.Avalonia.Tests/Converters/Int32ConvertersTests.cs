using System.Globalization;
using Avalonia;
using LookupFoundation.UI.Avalonia.Converters;

namespace LookupFoundation.UI.Avalonia.Tests.Converters;

internal sealed class Int32ConvertersTests
{
    [Test]
    [Arguments(-1, false, false)]
    [Arguments(0, false, true)]
    [Arguments(1, true, false)]
    public async Task Convert_NumberAroundZero_TellsWhetherItIsPositiveOrZero(int number, bool expectedIsPositive, bool expectedIsZero)
    {
        // Act
        var isPositive = Int32Converters.IsPositive.Convert(number, typeof(bool), parameter: null, CultureInfo.InvariantCulture);
        var isZero = Int32Converters.IsZero.Convert(number, typeof(bool), parameter: null, CultureInfo.InvariantCulture);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isPositive).IsEqualTo(expectedIsPositive);
            await Assert.That(isZero).IsEqualTo(expectedIsZero);
        }
    }

    [Test]
    [Arguments(1L)]
    [Arguments(1d)]
    public async Task Convert_NumberOfAnotherType_ReturnsTheUnsetValue(object number)
    {
        // Act
        var isPositive = Int32Converters.IsPositive.Convert(number, typeof(bool), parameter: null, CultureInfo.InvariantCulture);
        var isZero = Int32Converters.IsZero.Convert(number, typeof(bool), parameter: null, CultureInfo.InvariantCulture);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isPositive).IsSameReferenceAs(AvaloniaProperty.UnsetValue).Because("the converters take only an int");
            await Assert.That(isZero).IsSameReferenceAs(AvaloniaProperty.UnsetValue);
        }
    }
}
