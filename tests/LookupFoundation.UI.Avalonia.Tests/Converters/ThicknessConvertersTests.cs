using System.Globalization;
using Avalonia;
using LookupFoundation.UI.Avalonia.Converters;

namespace LookupFoundation.UI.Avalonia.Tests.Converters;

internal sealed class ThicknessConvertersTests
{
    private static readonly Thickness Padding = new(left: 10, top: 5, right: 12, bottom: 6);

    [Test]
    [Arguments(false, false, false, false, 10d, 12d)]
    [Arguments(true, false, false, false, 0d, 12d)]
    [Arguments(false, true, false, false, 10d, 0d)]
    [Arguments(false, false, true, false, 10d, 0d)]
    [Arguments(false, false, false, true, 10d, 0d)]
    public async Task ToTextBoxIconPadding_IconsAndButtons_RemovesThePaddingOfEachOccupiedSide(bool hasLeftIcon, bool hasRightIcon, bool hasClearButton, bool hasRevealButton, double expectedLeft, double expectedRight)
    {
        // Arrange
        object?[] values = [Padding, hasLeftIcon, hasRightIcon, hasClearButton, hasRevealButton];

        // Act
        var padding = ThicknessConverters.ToTextBoxIconPadding.Convert(values, typeof(Thickness), parameter: null, CultureInfo.InvariantCulture);

        // Assert
        await Assert.That(padding).IsEqualTo(new Thickness(expectedLeft, Padding.Top, expectedRight, Padding.Bottom));
    }

    [Test]
    public async Task ToTextBoxIconPadding_ValuesMissing_ReturnsUnsetValue()
    {
        // Arrange
        object?[] values = [Padding, true];

        // Act
        var padding = ThicknessConverters.ToTextBoxIconPadding.Convert(values, typeof(Thickness), parameter: null, CultureInfo.InvariantCulture);

        // Assert
        await Assert.That(padding).IsSameReferenceAs(AvaloniaProperty.UnsetValue);
    }

    [Test]
    [Arguments(0, 0d)]
    [Arguments(1, 16d)]
    [Arguments(3, 48d)]
    public async Task ToLeftIndentation_Depth_IndentsByTheDepthTimesTheIndentation(int depth, double expectedLeft)
    {
        // Act
        var indentation = ThicknessConverters.ToLeftIndentation.Convert(depth, typeof(Thickness), parameter: 16d, CultureInfo.InvariantCulture);

        // Assert
        await Assert.That(indentation).IsEqualTo(new Thickness(expectedLeft, top: 0, right: 0, bottom: 0));
    }
}
