using Avalonia;
using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Density;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Density;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class DensityResourcesTests
{
    private const string SharedKey = "DensityResourcesTests.Shared";
    private const string NormalOnlyKey = "DensityResourcesTests.NormalOnly";

    [Test]
    [Arguments(DensityStyle.Normal, SharedKey, 32d)]
    [Arguments(DensityStyle.Compact, SharedKey, 24d)]
    [Arguments(DensityStyle.Compact, NormalOnlyKey, 8d)]
    public async Task TryGetResource_OwnerUnderTheTheme_ReturnsTheValueOfTheThemeDensity(DensityStyle density, string key, double expectedValue)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var window = new Window();
        var resources = CreateResources();

        window.Resources.MergedDictionaries.Add(resources);
        theme.DensityStyle = density;

        // Act
        var found = window.TryFindResource(key, out var value);

        // Assert
        try
        {
            using (Assert.Multiple())
            {
                await Assert.That(found).IsTrue();
                await Assert.That(value).IsEqualTo(expectedValue);
            }
        }
        finally
        {
            theme.DensityStyle = DensityStyle.Normal;
        }
    }

    [Test]
    public async Task TryGetResource_WithoutOwner_ReturnsTheNormalValue()
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        var resources = CreateResources();

        theme.DensityStyle = DensityStyle.Compact;

        // Act
        var found = resources.TryGetResource(SharedKey, theme: null, out var value);

        // Assert
        try
        {
            using (Assert.Multiple())
            {
                await Assert.That(found).IsTrue();
                await Assert.That(value).IsEqualTo(32d).Because("a provider outside a resource host finds no theme");
            }
        }
        finally
        {
            theme.DensityStyle = DensityStyle.Normal;
        }
    }

    private static DensityResources CreateResources()
    {
        return new DensityResources
        {
            Normal =
            {
                [SharedKey] = 32d,
                [NormalOnlyKey] = 8d
            },
            Compact =
            {
                [SharedKey] = 24d
            }
        };
    }
}
