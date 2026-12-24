using Avalonia;
using Assembly = System.Reflection.Assembly;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

public sealed class StockControlNameTests
{
    [Test]
    [Arguments("LookupFoundation.UI.Avalonia")]
    [Arguments("LookupFoundation.UI.Avalonia.Theme")]
    public async Task PackageAssembly_EachElementType_DerivesNoStockControlUnderItsOwnName(string assemblyName)
    {
        // Arrange
        var assembly = Assembly.Load(assemblyName);

        // Act
        var offenders = FindStockNameSubclasses(assembly.GetTypes());

        // Assert
        await Assert.That(offenders).IsEmpty()
            .Because("a stock control takes the look of the library from a class or a control theme, never from a subclass under its name");
    }

    private static List<string?> FindStockNameSubclasses(IEnumerable<Type> types)
    {
        return types
            .Where(type => typeof(StyledElement).IsAssignableFrom(type))
            .Where(type => EnumerateBaseTypes(type).Any(baseType => IsStockType(baseType) && baseType.Name == type.Name))
            .Select(type => type.FullName)
            .ToList();
    }

    private static IEnumerable<Type> EnumerateBaseTypes(Type type)
    {
        for (var baseType = type.BaseType; baseType is not null; baseType = baseType.BaseType)
        {
            yield return baseType;
        }
    }

    private static bool IsStockType(Type type)
    {
        return type.Assembly.GetName().Name is { } name && (name == "Avalonia" || name.StartsWith("Avalonia.", StringComparison.Ordinal));
    }
}
