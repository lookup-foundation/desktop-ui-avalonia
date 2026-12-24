using System.Reflection;
using System.Text.RegularExpressions;
using Avalonia;
using LookupFoundation.UI.Avalonia.Controls;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
public sealed partial class GeneratedPropertyTests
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

    [Test]
    public async Task Source_LibraryControls_RegisterNoPropertyByHand()
    {
        // Arrange
        var sourceDirectory = Path.Combine(FindRepositoryRoot(), "source", "LookupFoundation.UI.Avalonia");

        // Act
        var handRegistrations = Directory.EnumerateFiles(sourceDirectory, "*.cs", SearchOption.AllDirectories)
            .Where(path => !path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
            .Where(path => HandRegistration().IsMatch(File.ReadAllText(path)))
            .Select(path => Path.GetRelativePath(sourceDirectory, path))
            .ToList();

        // Assert
        await Assert.That(handRegistrations).IsEmpty()
            .Because("a control of the library declares every property with GeneratedStyledProperty, GeneratedDirectProperty, or GeneratedAttachedProperty");
    }

    private static string FindRepositoryRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "LookupFoundation.UI.Avalonia.slnx")))
            {
                return directory.FullName;
            }
        }

        throw new DirectoryNotFoundException($"No folder above '{AppContext.BaseDirectory}' contains LookupFoundation.UI.Avalonia.slnx.");
    }

    [GeneratedRegex(@"AvaloniaProperty\.Register(Attached|Direct)?\s*<|\.AddOwner\s*<")]
    private static partial Regex HandRegistration();
}
