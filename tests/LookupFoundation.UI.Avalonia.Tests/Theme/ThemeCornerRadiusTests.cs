using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Theme;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class ThemeCornerRadiusTests
{
    [Test]
    [Arguments(nameof(CheckBox))]
    [Arguments(nameof(TextBox))]
    [Arguments(nameof(ComboBox))]
    public async Task CornerRadius_StockControl_IsTheFluent2ControlRadius(string controlName)
    {
        // Arrange
        var control = CreateControl(controlName);

        // Act
        using var window = ControlWindow.Show(control);

        // Assert
        await Assert.That(control.CornerRadius).IsEqualTo(new CornerRadius(4));
    }

    [Test]
    [Arguments(nameof(FlyoutPresenter))]
    [Arguments(nameof(MenuFlyoutPresenter))]
    public async Task CornerRadius_Overlay_IsTheFluent2OverlayRadius(string overlayName)
    {
        // Arrange
        var overlay = CreateControl(overlayName);

        // Act
        using var window = ControlWindow.Show(overlay);

        // Assert
        await Assert.That(overlay.CornerRadius).IsEqualTo(new CornerRadius(8));
    }

    private static TemplatedControl CreateControl(string controlName)
    {
        return controlName switch
        {
            nameof(CheckBox) => new CheckBox { Content = "Check" },
            nameof(TextBox) => new TextBox { Text = "Text" },
            nameof(ComboBox) => new ComboBox { ItemsSource = new[] { "Item" }, SelectedIndex = 0 },
            nameof(FlyoutPresenter) => new FlyoutPresenter { Content = "Content" },
            nameof(MenuFlyoutPresenter) => new MenuFlyoutPresenter { Items = { new MenuItem { Header = "Item" } } },
            _ => throw new ArgumentOutOfRangeException(nameof(controlName), controlName, message: null)
        };
    }
}
