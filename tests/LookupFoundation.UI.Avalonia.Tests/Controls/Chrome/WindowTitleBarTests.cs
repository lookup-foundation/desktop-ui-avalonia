using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Chrome;
using Avalonia.Layout;
using Avalonia.Styling;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Controls;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class WindowTitleBarTests
{
    /// <summary>
    ///     The width of a caption button of the default decorations theme.
    /// </summary>
    private const double CaptionButtonWidth = 45;

    /// <summary>
    ///     The space between two caption buttons of the default decorations theme.
    /// </summary>
    private const double CaptionButtonSpacing = 2;

    [Test]
    public async Task IsCaptionButtonsMarginTracked_WindowWithoutDrawnCaptionButtons_SetsAZeroMargin()
    {
        // Arrange
        var window = new Window { Width = 800, Height = 600 };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        window.SetValue(WindowTitleBar.CaptionButtonsMarginProperty, new Thickness(0, 0, 138, 0));

        // Act
        window.SetValue(WindowTitleBar.IsCaptionButtonsMarginTrackedProperty, true);
        Dispatcher.UIThread.RunJobs();

        // Assert
        var margin = WindowTitleBar.GetCaptionButtonsMargin(window);
        window.Close();
        await Assert.That(margin).IsEqualTo(default).Because("the headless platform draws no caption buttons");
    }

    [Test]
    public async Task IsCaptionButtonsMarginTracked_SetToFalse_ClearsTheMargin()
    {
        // Arrange
        var window = new Window { Width = 800, Height = 600 };
        window.Show();
        window.SetValue(WindowTitleBar.IsCaptionButtonsMarginTrackedProperty, true);
        Dispatcher.UIThread.RunJobs();
        window.SetValue(WindowTitleBar.CaptionButtonsMarginProperty, new Thickness(0, 0, 138, 0));

        // Act
        window.SetValue(WindowTitleBar.IsCaptionButtonsMarginTrackedProperty, false);

        // Assert
        var isMarginSet = window.IsSet(WindowTitleBar.CaptionButtonsMarginProperty);
        window.Close();
        await Assert.That(isMarginSet).IsFalse();
    }

    [Test]
    public async Task ExtendClientAreaToDecorationsHint_True_TracksTheCaptionButtonsWithTheDecorationsOfTheLibrary()
    {
        // Arrange
        var window = DrawnDecorationsWindowImpl.CreateWindow();
        window.Width = 800;
        window.Height = 600;

        // Act
        window.ExtendClientAreaToDecorationsHint = true;
        window.Show();
        Dispatcher.UIThread.RunJobs();

        // Assert
        var isTracked = WindowTitleBar.GetIsCaptionButtonsMarginTracked(window);
        var decorationsTheme = window.WindowDecorationsTheme;
        var margin = WindowTitleBar.GetCaptionButtonsMargin(window);
        var libraryTheme = window.FindResource("ExtendedWindowDrawnDecorationsTheme");
        window.Close();
        using (Assert.Multiple())
        {
            await Assert.That(isTracked).IsTrue();
            await Assert.That(decorationsTheme).IsSameReferenceAs(libraryTheme);
            await Assert.That(margin).IsEqualTo(new Thickness(0, 0, 4 * CaptionButtonWidth + 3 * CaptionButtonSpacing, 0)).Because("the full screen, minimize, maximize, and close buttons are at the right edge");
        }
    }

    [Test]
    public async Task ExtendClientAreaToDecorationsHint_False_LeavesTheTitleBarToTheDecorations()
    {
        // Arrange
        var window = DrawnDecorationsWindowImpl.CreateWindow();
        window.Width = 800;
        window.Height = 600;

        // Act
        window.Show();
        Dispatcher.UIThread.RunJobs();

        // Assert
        var isTracked = WindowTitleBar.GetIsCaptionButtonsMarginTracked(window);
        var isMarginSet = window.IsSet(WindowTitleBar.CaptionButtonsMarginProperty);
        window.Close();
        using (Assert.Multiple())
        {
            await Assert.That(isTracked).IsFalse().Because("the content of the window starts under the drawn title bar");
            await Assert.That(isMarginSet).IsFalse();
        }
    }

    [Test]
    [Arguments(TitleBarDecorations.All, 4 * CaptionButtonWidth + 3 * CaptionButtonSpacing)]
    [Arguments(TitleBarDecorations.Title | TitleBarDecorations.MinimizeButton | TitleBarDecorations.CloseButton, 2 * CaptionButtonWidth + CaptionButtonSpacing)]
    [Arguments(TitleBarDecorations.Title, 0d)]
    public async Task TitleBarDecorations_SomeCaptionButtons_CountsOnlyTheShownButtons(TitleBarDecorations decorations, double expectedRight)
    {
        // Arrange
        var window = DrawnDecorationsWindowImpl.CreateWindow();
        window.Width = 800;
        window.Height = 600;
        window.ExtendClientAreaToDecorationsHint = true;
        WindowDrawnDecorations.SetTitleBarDecorations(window, decorations);

        // Act
        window.Show();
        Dispatcher.UIThread.RunJobs();

        // Assert
        var margin = WindowTitleBar.GetCaptionButtonsMargin(window);
        window.Close();
        await Assert.That(margin).IsEqualTo(new Thickness(0, 0, expectedRight, 0));
    }

    [Test]
    public async Task CaptionButtonsMargin_ButtonsAtTheLeftEdge_SetsTheLeftMargin()
    {
        // Arrange
        var window = DrawnDecorationsWindowImpl.CreateWindow();
        window.Width = 800;
        window.Height = 600;
        window.ExtendClientAreaToDecorationsHint = true;
        window.WindowDecorationsTheme = new ControlTheme(typeof(WindowDrawnDecorations))
        {
            BasedOn = (ControlTheme)window.FindResource("ExtendedWindowDrawnDecorationsTheme")!,
            Children =
            {
                new Style(selector => selector.Nesting().Template().OfType<Panel>().Name("PART_OverlayWrapper"))
                {
                    Setters = { new Setter(Layoutable.HorizontalAlignmentProperty, HorizontalAlignment.Left) }
                }
            }
        };

        // Act
        window.Show();
        Dispatcher.UIThread.RunJobs();

        // Assert
        var margin = WindowTitleBar.GetCaptionButtonsMargin(window);
        window.Close();
        await Assert.That(margin).IsEqualTo(new Thickness(4 * CaptionButtonWidth + 3 * CaptionButtonSpacing, 0, 0, 0)).Because("a platform such as macOS draws the caption buttons at the left edge");
    }
}
