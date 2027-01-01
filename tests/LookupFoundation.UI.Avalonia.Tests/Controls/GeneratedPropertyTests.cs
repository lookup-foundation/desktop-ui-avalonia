using System.Reflection;
using Avalonia;
using LookupFoundation.UI.Avalonia.Controls;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class GeneratedPropertyTests
{
    [Test]
    public async Task Register_PropertyWithoutAPublicSetter_IsReadOnly()
    {
        // Arrange
        var properties = typeof(InfoBadge).Assembly.GetExportedTypes()
            .Where(type => typeof(AvaloniaObject).IsAssignableFrom(type))
            .SelectMany(type => type.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
                .Where(field => typeof(AvaloniaProperty).IsAssignableFrom(field.FieldType))
                .Select(field => (Property: (AvaloniaProperty)field.GetValue(obj: null)!, Accessor: type.GetProperty(field.Name[..^"Property".Length]))))
            .Where(entry => entry.Accessor is not null)
            .ToList();

        // Act
        var mismatches = properties
            .Where(entry => entry.Property.IsReadOnly != entry.Accessor!.SetMethod is not { IsPublic: true })
            .Select(entry => $"{entry.Property.OwnerType.Name}.{entry.Property.Name}")
            .ToList();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(properties.Count(entry => entry.Property.IsReadOnly)).IsGreaterThan(0);
            await Assert.That(mismatches).IsEmpty()
                .Because("a property whose setter is not public rejects a value set from outside the control");
        }
    }
}
