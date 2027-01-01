using System.Collections;
using System.Globalization;
using LookupFoundation.UI.Avalonia.Converters;

namespace LookupFoundation.UI.Avalonia.Tests.Converters;

internal sealed class CollectionConvertersTests
{
    [Test]
    [Arguments("null", true)]
    [Arguments("empty list", true)]
    [Arguments("list of one", false)]
    [Arguments("empty sequence", true)]
    [Arguments("sequence of one", false)]
    public async Task IsEmpty_Collection_TellsWhetherItHasNoItems(string collectionKind, bool expectedIsEmpty)
    {
        // Arrange
        IEnumerable? collection = collectionKind switch
        {
            "null" => null,
            "empty list" => new List<string>(),
            "list of one" => new List<string> { "Oslo" },
            "empty sequence" => Enumerable.Range(start: 0, count: 0).Select(index => index),
            "sequence of one" => Enumerable.Range(start: 0, count: 1).Select(index => index),
            _ => throw new ArgumentOutOfRangeException(nameof(collectionKind), collectionKind, message: null)
        };

        // Act
        var isEmpty = CollectionConverters.IsEmpty.Convert(collection, typeof(bool), parameter: null, CultureInfo.InvariantCulture);
        var isNotEmpty = CollectionConverters.IsNotEmpty.Convert(collection, typeof(bool), parameter: null, CultureInfo.InvariantCulture);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isEmpty).IsEqualTo(expectedIsEmpty);
            await Assert.That(isNotEmpty).IsEqualTo(!expectedIsEmpty);
        }
    }
}
