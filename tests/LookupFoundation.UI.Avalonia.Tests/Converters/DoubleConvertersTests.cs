using System.Globalization;
using Avalonia;
using LookupFoundation.UI.Avalonia.Converters;

namespace LookupFoundation.UI.Avalonia.Tests.Converters;

internal sealed class DoubleConvertersTests
{
    [Test]
    [Arguments(0d, 0d)]
    [Arguments(1d, 0d)]
    [Arguments(24d, 12d)]
    [Arguments(25d, 12d)]
    public async Task ToCornerRadius_Height_RoundsHalfTheHeightDown(double height, double expectedRadius)
    {
        // Act
        var cornerRadius = DoubleConverters.ToCornerRadius.Convert(height, typeof(CornerRadius), parameter: null, CultureInfo.InvariantCulture);

        // Assert
        await Assert.That(cornerRadius).IsEqualTo(new CornerRadius(expectedRadius));
    }
}
