using Avalonia.Controls;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Icons;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class ControlIconTests
{
    [Test]
    [Arguments(nameof(SettingsCard), 20d)]
    [Arguments(nameof(SettingsExpander), 20d)]
    [Arguments(nameof(TabbedPage), 20d)]
    public async Task Icon_SymbolIconWithoutFontSize_TakesTheIconSizeOfTheControl(string controlName, double expectedFontSize)
    {
        // Arrange
        var icon = new SymbolIcon
        {
            Symbol = Symbol.Settings
        };

        Control control = controlName switch
        {
            nameof(SettingsCard) => new SettingsCard { Header = "Settings", HeaderIcon = icon },
            nameof(SettingsExpander) => new SettingsExpander { Header = "Settings", HeaderIcon = icon },
            nameof(TabbedPage) => new TabbedPage { Pages = [new ContentPage { Header = "Settings", Icon = icon }] },
            _ => throw new ArgumentOutOfRangeException(nameof(controlName), controlName, message: null)
        };

        var window = new Window
        {
            Content = control
        };

        // Act
        window.Show();
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(icon.FontSize).IsEqualTo(expectedFontSize);

        window.Close();
    }
}
