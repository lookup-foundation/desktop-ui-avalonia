using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Styling;
using LookupFoundation.UI.Avalonia.Tests.ColorPicker;
using LookupFoundation.UI.Avalonia.Tests.Inspection;
using LookupFoundation.UI.Avalonia.Tests.TreeDataGrid;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Styles;

[TestExecutor<HeadlessTestExecutor>]
public sealed partial class ResourceKeyTests
{
    [Test]
    [Arguments("Light")]
    [Arguments("Dark")]
    public async Task ResourceReferences_FirstPartyMarkup_ResolveInTheApplicationOrTheirMarkup(string variantName)
    {
        // Arrange
        var application = Application.Current!;
        foreach (var source in new[] { ColorPickerWindow.StylesSource, TreeDataGridWindow.StylesSource })
        {
            application.Styles.Add(new StyleInclude(source)
            {
                Source = source
            });
        }

        PictureExtensions.IncludePictureStyles();
        var variant = variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light;
        var markupFiles = FindFirstPartyMarkup();
        var definedKeys = markupFiles
            .SelectMany(file => DefinedKeyPattern().Matches(File.ReadAllText(file)).Select(match => match.Groups[1].Value))
            .ToHashSet(StringComparer.Ordinal);

        // Act
        var unresolved = markupFiles
            .SelectMany(file => ReferencePattern().Matches(File.ReadAllText(file)).Select(match => (Key: match.Groups[1].Value, File: Path.GetFileName(file))))
            .Where(reference => !definedKeys.Contains(reference.Key) && !application.TryGetResource(reference.Key, variant, out _))
            .Select(reference => $"{reference.Key} in {reference.File}")
            .Distinct()
            .Order(StringComparer.Ordinal)
            .ToList();

        // Assert
        await Assert.That(unresolved).IsEmpty().Because("a missing dynamic resource renders as an unset value without an error");
    }

    private static List<string> FindFirstPartyMarkup()
    {
        var sourceDirectory = FindSourceDirectory();

        return Directory.EnumerateDirectories(sourceDirectory, "LookupFoundation.UI.Avalonia*")
            .Where(directory => !directory.EndsWith(".Theme", StringComparison.Ordinal))
            .SelectMany(directory => Directory.EnumerateFiles(directory, "*.axaml", SearchOption.AllDirectories))
            .Where(file => !file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
            .ToList();
    }

    private static string FindSourceDirectory()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            var candidate = Path.Combine(directory.FullName, "source");
            if (Directory.Exists(Path.Combine(candidate, "LookupFoundation.UI.Avalonia")))
            {
                return candidate;
            }
        }

        throw new DirectoryNotFoundException("No parent directory of the test output contains source/LookupFoundation.UI.Avalonia.");
    }

    [GeneratedRegex(@"\{(?:Dynamic|Static)Resource\s+([A-Za-z0-9_.]+)\}")]
    private static partial Regex ReferencePattern();

    [GeneratedRegex("x:Key=\"([^\"{}]+)\"")]
    private static partial Regex DefinedKeyPattern();
}
