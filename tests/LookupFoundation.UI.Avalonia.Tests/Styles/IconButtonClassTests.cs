using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Tests.DataGrid;
using LookupFoundation.UI.Avalonia.Tests.Theme;
using LookupFoundation.UI.Avalonia.Theme;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Styles;

[TestExecutor<HeadlessTestExecutor>]
public sealed class IconButtonClassTests
{
    [Test]
    [MatrixDataSource]
    public async Task IconButton_BesideATextBox_IsASquareWithTheHeightOfTheTextBox(
        [Matrix("Button", "ToggleButton")] string buttonType,
        [Matrix("icon", "subtle icon")] string classes,
        [Matrix(DensityStyle.Normal, DensityStyle.Compact)] DensityStyle density,
        [Matrix(1d, 1.25, 1.5, 2d)] double scaling)
    {
        // Arrange
        ThemeLookup.FindTheme(Application.Current!).DensityStyle = density;
        var button = CreateIconButton(buttonType, classes);
        var textBox = new TextBox { Text = "Text" };

        // Act
        using var window = ShowScaled(new StackPanel { Orientation = Orientation.Horizontal, Children = { textBox, button } }, scaling);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(button.Bounds.Height).IsEqualTo(density == DensityStyle.Compact ? 28 : 32);
            await Assert.That(button.Bounds.Width).IsEqualTo(button.Bounds.Height);
            await Assert.That(textBox.Bounds.Height).IsEqualTo(button.Bounds.Height).Within(0.01);
        }
    }

    [Test]
    [MatrixDataSource]
    public async Task IconButton_Icon_IsInTheCenter(
        [Matrix("Button", "ToggleButton")] string buttonType,
        [Matrix(DensityStyle.Normal, DensityStyle.Compact)] DensityStyle density,
        [Matrix(1d, 1.25, 1.5, 2d)] double scaling)
    {
        // Arrange
        ThemeLookup.FindTheme(Application.Current!).DensityStyle = density;
        var button = CreateIconButton(buttonType, "icon");

        // Act
        using var window = ShowScaled(button, scaling);

        // Assert
        var icon = button.GetVisualDescendants().OfType<SymbolIcon>().Single();
        var center = icon.TranslatePoint(new Rect(icon.Bounds.Size).Center, button)!.Value;
        var devicePixel = 1 / scaling;
        using (Assert.Multiple())
        {
            await Assert.That(center.X).IsEqualTo(button.Bounds.Width / 2).Within(devicePixel);
            await Assert.That(center.Y).IsEqualTo(button.Bounds.Height / 2).Within(devicePixel);
        }
    }

    [Test]
    [Arguments("Button")]
    [Arguments("ToggleButton")]
    public async Task IconButton_DensityChangesInAnOpenWindow_TakesTheSizeOfTheOtherDensity(string buttonType)
    {
        // Arrange
        var theme = ThemeLookup.FindTheme(Application.Current!);
        theme.DensityStyle = DensityStyle.Normal;
        var button = CreateIconButton(buttonType, "subtle icon");
        using var window = ControlWindow.Show(button);

        // Act
        theme.DensityStyle = DensityStyle.Compact;
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(button.Bounds.Size).IsEqualTo(new Size(28, 28));
    }

    [Test]
    [Arguments("Button")]
    [Arguments("ToggleButton")]
    public async Task IconButton_SizeSetByTheApplication_HasThatSize(string buttonType)
    {
        // Arrange
        var button = CreateIconButton(buttonType, "icon");
        button.Width = 40;
        button.Height = 24;

        // Act
        using var window = ControlWindow.Show(button);

        // Assert
        await Assert.That(button.Bounds.Size).IsEqualTo(new Size(40, 24));
    }

    [Test]
    [Arguments("Button")]
    [Arguments("ToggleButton")]
    public async Task IconButton_ReachedWithTab_DrawsTheFocusOutlineAroundTheSquare(string buttonType)
    {
        // Arrange
        var button = CreateIconButton(buttonType, "subtle icon");
        using var window = ControlWindow.Show(new StackPanel { Margin = new Thickness(20), Children = { button } });

        // Act
        window.Press(Key.Tab);

        // Assert
        var adorner = AdornerLayer.GetAdornerLayer(button)!.Children.Single(child => AdornerLayer.GetAdornedElement(child) == button);
        var ring = adorner.GetSelfAndVisualDescendants().OfType<Border>().First();
        var ringBounds = new Rect(ring.TranslatePoint(point: default, button)!.Value, ring.Bounds.Size);
        using (Assert.Multiple())
        {
            await Assert.That(ring.IsEffectivelyVisible).IsTrue();
            await Assert.That(ringBounds.Contains(new Rect(button.Bounds.Size))).IsTrue().Because($"the outline at {ringBounds} is around the button of {button.Bounds.Size}");
        }
    }

    [Test]
    [Arguments(DensityStyle.Normal, 32d)]
    [Arguments(DensityStyle.Compact, 24d)]
    public async Task IconButton_InADataGridCell_FitsIntoTheRow(DensityStyle density, double rowHeight)
    {
        // Arrange
        ThemeLookup.FindTheme(Application.Current!).DensityStyle = density;
        var dataGrid = DataGridFixtures.CreateDataGrid(DataGridFixtures.CreateItems());
        dataGrid.Columns.Add(new DataGridTemplateColumn { CellTemplate = new FuncDataTemplate<DataGridItem>((_, _) => CreateIconButton("Button", "subtle icon")) });

        // Act
        var window = DataGridFixtures.Show(dataGrid);

        // Assert
        await Assert.That(DataGridFixtures.Find<DataGridRow>(dataGrid).Bounds.Height).IsEqualTo(rowHeight);

        window.Close();
    }

    private static ContentControl CreateIconButton(string buttonType, string classes)
    {
        ContentControl button = buttonType == "ToggleButton" ? new ToggleButton() : new Button();
        button.Classes.AddRange(classes.Split(' '));
        button.Content = new SymbolIcon { Symbol = Symbol.Link };

        return button;
    }

    private static ControlWindow ShowScaled(Control content, double scaling)
    {
        var window = ControlWindow.Show(content);
        window.Window.SetRenderScaling(scaling);
        Dispatcher.UIThread.RunJobs();

        return window;
    }
}
