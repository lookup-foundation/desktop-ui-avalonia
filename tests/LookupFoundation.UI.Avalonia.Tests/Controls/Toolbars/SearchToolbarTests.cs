using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Icons;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
public sealed class SearchToolbarTests
{
    private const double ToolsWidth = 60;
    private const double EndToolsWidth = 32;
    private const double HeaderWidth = 50;
    private const double ButtonWidth = 32;
    private const double Spacing = 8;
    private const double MinSearchWidth = 160;
    private const double MaxSearchWidth = 240;
    private const double SmallestWidth = ToolsWidth + Spacing + ButtonWidth + Spacing + EndToolsWidth;
    private const double SmallestWidthWithTextBox = ToolsWidth + Spacing + MinSearchWidth + Spacing + EndToolsWidth;
    private const double SmallestWidthWithLargestTextBox = ToolsWidth + Spacing + MaxSearchWidth + Spacing + EndToolsWidth;
    private const double NarrowWidth = SmallestWidthWithTextBox - 1;

    [Test]
    [Arguments(SmallestWidthWithTextBox, MinSearchWidth)]
    [Arguments(SmallestWidthWithLargestTextBox - 1, MaxSearchWidth - 1)]
    [Arguments(SmallestWidthWithLargestTextBox, MaxSearchWidth)]
    [Arguments(SmallestWidthWithLargestTextBox + 100, MaxSearchWidth)]
    public async Task SearchBox_WideToolbar_IsBetweenTheTools(double width, double expectedWidth)
    {
        // Arrange
        var toolbar = CreateToolbar(width);

        // Act
        using var window = ControlWindow.Show(toolbar, width: 600);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(FindSearchButton(toolbar).IsEffectivelyVisible).IsFalse();
            await Assert.That(GetPlace(toolbar.SearchBox!, toolbar)).IsEqualTo(new Rect(width - EndToolsWidth - Spacing - expectedWidth, y: 0, expectedWidth, height: 32));
            await Assert.That(GetPlace((Control)toolbar.EndTools!, toolbar).Right).IsEqualTo(width);
        }
    }

    [Test]
    [Arguments(NarrowWidth)]
    [Arguments(SmallestWidth)]
    public async Task SearchBox_NarrowToolbar_IsButton(double width)
    {
        // Arrange
        var toolbar = CreateToolbar(width);

        // Act
        using var window = ControlWindow.Show(toolbar);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(toolbar.SearchBox!.IsEffectivelyVisible).IsFalse();
            await Assert.That(GetPlace(FindSearchButton(toolbar), toolbar)).IsEqualTo(new Rect(width - EndToolsWidth - Spacing - ButtonWidth, y: 0, ButtonWidth, height: 32));
            await Assert.That(GetPlace((Control)toolbar.Content!, toolbar).Width).IsGreaterThanOrEqualTo(ToolsWidth);
        }
    }

    [Test]
    public async Task SearchBox_OverriddenWidths_LimitTheTextBox()
    {
        // Arrange
        var toolbar = CreateToolbar(width: 500);
        toolbar.Resources["SearchToolbarSearchBoxMinWidth"] = 300.0;
        toolbar.Resources["SearchToolbarSearchBoxMaxWidth"] = 350.0;
        using var window = ControlWindow.Show(toolbar, width: 600);

        // Act
        var largestWidth = toolbar.SearchBox!.Bounds.Width;
        Resize(toolbar, ToolsWidth + Spacing + 300 + Spacing + EndToolsWidth - 1);

        // Assert
        await Assert.That(largestWidth).IsEqualTo(350);
        await Assert.That(toolbar.SearchBox.IsEffectivelyVisible).IsFalse();
    }

    [Test]
    public async Task SearchBox_Null_ToolbarHasNoSearch()
    {
        // Arrange
        var toolbar = CreateToolbar(NarrowWidth);
        toolbar.SearchBox = null;

        // Act
        using var window = ControlWindow.Show(toolbar);

        // Assert
        await Assert.That(FindSearchButton(toolbar).IsEffectivelyVisible).IsFalse();
        await Assert.That(((Control)toolbar.Content!).Bounds.Width).IsEqualTo(NarrowWidth - Spacing - EndToolsWidth);
    }

    [Test]
    public async Task IsSearchAlwaysCollapsed_WideToolbar_ShowsButton()
    {
        // Arrange
        var toolbar = CreateToolbar(width: 500);
        using var window = ControlWindow.Show(toolbar, width: 600);

        // Act
        toolbar.IsSearchAlwaysCollapsed = true;
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(FindSearchButton(toolbar).IsEffectivelyVisible).IsTrue();
        await Assert.That(toolbar.SearchBox!.IsEffectivelyVisible).IsFalse();
    }

    [Test]
    public async Task SearchButton_Click_OpensTheSearchOverTheToolbar()
    {
        // Arrange
        var toolbar = CreateToolbar(NarrowWidth);
        ((Control)toolbar.Content!).Height = 40;
        toolbar.SearchBox!.Text = "Lisbon";
        using var window = ControlWindow.Show(toolbar);

        // Act
        window.Click(FindSearchButton(toolbar));

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(toolbar.IsSearchOpen).IsTrue();
            await Assert.That(toolbar.Bounds.Height).IsEqualTo(40).Because("the tools give the toolbar its height");
            await Assert.That(toolbar.SearchBox.Bounds.Width).IsEqualTo(NarrowWidth);
            await Assert.That(toolbar.SearchBox.IsKeyboardFocusWithin).IsTrue();
            await Assert.That(toolbar.SearchBox.CaretIndex).IsEqualTo("Lisbon".Length);
            await Assert.That(((Control)toolbar.Content).IsEffectivelyVisible).IsFalse();
            await Assert.That(((Control)toolbar.EndTools!).IsEffectivelyVisible).IsFalse();
            await Assert.That(FindSearchButton(toolbar).IsEffectivelyVisible).IsFalse();
        }
    }

    [Test]
    [Arguments(NarrowWidth, true)]
    [Arguments(SmallestWidthWithTextBox, false)]
    public async Task OpenSearch_WidthOfToolbar_FocusesTheTextBox(double width, bool isOpen)
    {
        // Arrange
        var toolbar = CreateToolbar(width);
        using var window = ControlWindow.Show(toolbar);

        // Act
        toolbar.OpenSearch();
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(toolbar.IsSearchOpen).IsEqualTo(isOpen);
        await Assert.That(toolbar.SearchBox!.IsKeyboardFocusWithin).IsTrue();
    }

    [Test]
    public async Task SearchButton_EscapeInTheSearch_ShowsTheText()
    {
        // Arrange
        var toolbar = CreateToolbar(NarrowWidth);
        toolbar.SearchToolTip = "Search (Ctrl+F)";
        using var window = ControlWindow.Show(toolbar);
        var button = FindSearchButton(toolbar);
        var tipWithoutText = ToolTip.GetTip(button);
        toolbar.OpenSearch();
        window.Window.KeyTextInput("Lisbon");

        // Act
        window.Press(Key.Escape);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(toolbar.IsSearchOpen).IsFalse();
            await Assert.That(button.IsFocused).IsTrue();
            await Assert.That(toolbar.SearchBox!.Text).IsEqualTo("Lisbon");
            await Assert.That(tipWithoutText).IsEqualTo("Search (Ctrl+F)");
            await Assert.That(ToolTip.GetTip(button)).IsEqualTo("Search (Ctrl+F): Lisbon");
            await Assert.That(GetIconBrush(button)).IsEqualTo((IBrush?)button.FindResource(button.ActualThemeVariant, "AccentTextFillColorPrimaryBrush"));
        }
    }

    [Test]
    public async Task IsEnabled_FalseWithATextInTheSearch_HasDisabledColors()
    {
        // Arrange
        var toolbar = CreateToolbar(NarrowWidth);
        toolbar.Header = "Files";
        toolbar.SearchBox!.Text = "Lisbon";
        using var window = ControlWindow.Show(toolbar);

        // Act
        toolbar.IsEnabled = false;
        Dispatcher.UIThread.RunJobs();

        // Assert
        var disabledBrush = (IBrush?)toolbar.FindResource(toolbar.ActualThemeVariant, "TextFillColorDisabledBrush");
        await Assert.That(GetIconBrush(FindSearchButton(toolbar))).IsEqualTo(disabledBrush);
        await Assert.That(FindHeaderPresenter(toolbar).Foreground).IsEqualTo(disabledBrush);
    }

    [Test]
    public async Task SearchButton_DisabledTextBox_IsDisabled()
    {
        // Arrange
        var toolbar = CreateToolbar(NarrowWidth);
        using var window = ControlWindow.Show(toolbar);
        var isEnabled = FindSearchButton(toolbar).IsEffectivelyEnabled;

        // Act
        toolbar.SearchBox!.IsEnabled = false;

        // Assert
        await Assert.That(isEnabled).IsTrue();
        await Assert.That(FindSearchButton(toolbar).IsEffectivelyEnabled).IsFalse();
    }

    [Test]
    public async Task SearchToolTip_Default_NamesTheSearch()
    {
        // Arrange
        var toolbar = CreateToolbar(NarrowWidth);

        // Act
        using var window = ControlWindow.Show(toolbar);

        // Assert
        await Assert.That(ToolTip.GetTip(FindSearchButton(toolbar))).IsEqualTo("Search");
    }

    [Test]
    [Arguments(false, "Lisbon", false)]
    [Arguments(true, "Lisbon", true)]
    [Arguments(true, "", false)]
    public async Task IsSearchOpen_LostFocus_DependsOnTheText(bool isSticky, string text, bool isOpen)
    {
        // Arrange
        var toolbar = CreateToolbar(NarrowWidth);
        toolbar.IsSearchSticky = isSticky;
        toolbar.SearchBox!.Text = text;
        var otherButton = new Button();
        using var window = ControlWindow.Show(new StackPanel { Children = { toolbar, otherButton } });
        toolbar.OpenSearch();

        // Act
        otherButton.Focus();
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(toolbar.IsSearchOpen).IsEqualTo(isOpen);
    }

    [Test]
    public async Task IsSearchOpen_ContextMenuOfTheTextBox_RemainsOpen()
    {
        // Arrange
        var toolbar = CreateToolbar(NarrowWidth);
        using var window = ControlWindow.Show(toolbar);
        toolbar.OpenSearch();
        Dispatcher.UIThread.RunJobs();

        // Act
        toolbar.SearchBox!.ContextFlyout!.ShowAt(toolbar.SearchBox);
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(toolbar.SearchBox.ContextFlyout.IsOpen).IsTrue();
        await Assert.That(toolbar.IsSearchOpen).IsTrue();
    }

    [Test]
    public async Task IsSearchOpen_FocusedTextBoxInAShrinkingToolbar_IsTrueUntilTheToolbarGrows()
    {
        // Arrange
        var toolbar = CreateToolbar(SmallestWidthWithTextBox);
        using var window = ControlWindow.Show(toolbar);
        toolbar.OpenSearch();
        var searchBox = toolbar.SearchBox!;

        // Act
        Resize(toolbar, NarrowWidth);
        var isOpenInTheNarrowToolbar = toolbar.IsSearchOpen;
        var isFocusedInTheNarrowToolbar = searchBox.IsKeyboardFocusWithin;
        Resize(toolbar, SmallestWidthWithTextBox);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isOpenInTheNarrowToolbar).IsTrue();
            await Assert.That(isFocusedInTheNarrowToolbar).IsTrue();
            await Assert.That(toolbar.IsSearchOpen).IsFalse();
            await Assert.That(searchBox.IsKeyboardFocusWithin).IsTrue();
            await Assert.That(searchBox.Bounds.Width).IsEqualTo(MinSearchWidth);
        }
    }

    [Test]
    [Arguments(HeaderWidth + Spacing + SmallestWidthWithTextBox, HeaderWidth, true)]
    [Arguments(HeaderWidth + Spacing + SmallestWidthWithTextBox - 1, HeaderWidth, false)]
    [Arguments(HeaderWidth + Spacing + SmallestWidth, HeaderWidth, false)]
    [Arguments(HeaderWidth + Spacing + SmallestWidth - 1, 0, false)]
    [Arguments(SmallestWidth, 0, false)]
    public async Task Header_WidthOfToolbar_DisappearsAfterTheTextBox(double width, double expectedWidth, bool hasTextBox)
    {
        // Arrange
        var toolbar = CreateToolbar(width);
        toolbar.Header = new Border { Width = HeaderWidth };

        // Act
        using var window = ControlWindow.Show(toolbar, width: 600);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(FindHeaderPresenter(toolbar).Bounds.Width).IsEqualTo(expectedWidth);
            await Assert.That(toolbar.SearchBox!.IsEffectivelyVisible).IsEqualTo(hasTextBox);
            await Assert.That(GetPlace((Control)toolbar.Content!, toolbar).X).IsEqualTo(expectedWidth > 0 ? HeaderWidth + Spacing : 0);
            await Assert.That(GetPlace((Control)toolbar.Content!, toolbar).Width).IsGreaterThanOrEqualTo(ToolsWidth);
        }
    }

    [Test]
    [Arguments(HorizontalAlignment.Left, HeaderWidth + Spacing)]
    [Arguments(HorizontalAlignment.Right, 500 - EndToolsWidth - Spacing - ButtonWidth - Spacing - ToolsWidth)]
    public async Task HorizontalContentAlignment_CollapsedSearch_AlignsTheTools(HorizontalAlignment alignment, double expectedStart)
    {
        // Arrange
        var toolbar = CreateToolbar(width: 500);
        toolbar.Header = new Border { Width = HeaderWidth };
        toolbar.IsSearchAlwaysCollapsed = true;
        toolbar.HorizontalContentAlignment = alignment;
        ((Control)toolbar.Content!).Width = ToolsWidth;

        // Act
        using var window = ControlWindow.Show(toolbar, width: 600);

        // Assert
        await Assert.That(GetPlace((Control)toolbar.Content, toolbar).X).IsEqualTo(expectedStart);
    }

    [Test]
    public async Task EndToolsTemplate_ToolsFromData_RendersThem()
    {
        // Arrange
        var toolbar = CreateToolbar(width: 500);
        toolbar.EndTools = "Sort";
        toolbar.EndToolsTemplate = new FuncDataTemplate<string>((text, _) => new Button { Content = text, Width = EndToolsWidth });

        // Act
        using var window = ControlWindow.Show(toolbar, width: 600);

        // Assert
        var button = toolbar.GetVisualDescendants().OfType<Button>().Single(static button => button.Content is "Sort");
        await Assert.That(GetPlace(button, toolbar).Right).IsEqualTo(500);
    }

    private static SearchToolbar CreateToolbar(double width)
    {
        return new SearchToolbar
        {
            Width = width,
            Content = new Border { MinWidth = ToolsWidth, Height = 32 },
            SearchBox = new TextBox(),
            EndTools = new Border { Width = EndToolsWidth, Height = 32 }
        };
    }

    private static Button FindSearchButton(SearchToolbar toolbar)
    {
        return toolbar.GetVisualDescendants().OfType<Button>().Single(static button => button.Name is "PART_SearchButton");
    }

    private static ContentPresenter FindHeaderPresenter(SearchToolbar toolbar)
    {
        return toolbar.GetVisualDescendants().OfType<ContentPresenter>().Single(static presenter => presenter.Name is "PART_HeaderPresenter");
    }

    private static IBrush? GetIconBrush(Button button)
    {
        return button.GetVisualDescendants().OfType<SymbolIcon>().Single().Foreground;
    }

    private static Rect GetPlace(Control control, SearchToolbar toolbar)
    {
        return new Rect(control.TranslatePoint(new Point(x: 0, y: 0), toolbar)!.Value, control.Bounds.Size);
    }

    private static void Resize(SearchToolbar toolbar, double width)
    {
        toolbar.Width = width;
        Dispatcher.UIThread.RunJobs();
    }
}
