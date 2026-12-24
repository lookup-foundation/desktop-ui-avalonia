using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using Humanizer;
using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

/// <summary>
///     Represents the view model of the navigation page page: the headers of the pages, the options of the navigation bar, and the navigation the view reports.
/// </summary>
/// <remarks>
///     A page is a view.
///     The view pushes and pops the pages.
///     The view model names the next page and reports each navigation.
/// </remarks>
[UsedImplicitly]
public sealed partial class NavigationPageViewModel : ObservableObject
{
    /// <summary>
    ///     The height of the navigation bar that the XAML omits.
    /// </summary>
    private const double DefaultBarHeight = 48;

    /// <summary>
    ///     Gets the header of the form the modal example opens.
    /// </summary>
    public const string FormHeader = "New folder";

    /// <summary>
    ///     Gets the header of the page that the navigation service example pushes.
    /// </summary>
    public const string ServiceDetailHeader = "Accent color";

    /// <summary>
    ///     Gets the C# of the navigation service example with the current page transition.
    /// </summary>
    public string ServiceCode => $"""
        var navigationService = new NavigationService(pageFactory);
        navigationService.SetHost(Pages);

        {WriteServiceTransitionCode()}

        // Navigated is raised when the navigation page shows the new page
        navigationService.Navigated += (_, _) => GoBackButton.IsEnabled = navigationService.CanGoBack;

        // A tab before the current one slides in from the left
        var effect = index < currentIndex ? SlideNavigationTransitionEffect.FromLeft : SlideNavigationTransitionEffect.FromRight;
        await navigationService.SetRootAsync(typeof(GeneralPage), "General", parameter: null, effect);

        await navigationService.PushAsync(typeof(AccentColorPage), "Accent color");
        await navigationService.GoBackAsync();
        """;

    /// <summary>
    ///     Gets the XAML of the modal example.
    /// </summary>
    public static string ModalXaml { get; } = XamlSnippet.WriteElement("NavigationPage", [("x:Name", "FormPages")],
        XamlSnippet.WriteElement("ContentPage", [("Header", "Folders")],
            XamlSnippet.WriteElement("Button",
            [
                ("Margin", "16"),
                ("VerticalAlignment", "Top"),
                ("Content", FormHeader),
                ("Click", "OnNewFolderClick")
            ])));

    /// <summary>
    ///     Gets the layouts of the navigation bar the first example offers.
    /// </summary>
    public IReadOnlyList<BarLayoutBehavior> BarLayoutBehaviors { get; } = [BarLayoutBehavior.Inset, BarLayoutBehavior.Overlay];

    /// <summary>
    ///     Gets the headers of the pages the first example opens, from the root page to the deepest one.
    /// </summary>
    public IReadOnlyList<string> PageHeaders { get; } = ["Settings", "Personalization", "Colors", "Accent color"];

    /// <summary>
    ///     Gets the headers of the tabs of the navigation service example, from left to right.
    /// </summary>
    public IReadOnlyList<string> ServiceTabs { get; } = ["General", "Personalization", "Accounts"];

    /// <summary>
    ///     Gets the page transitions the navigation service example offers.
    /// </summary>
    public IReadOnlyList<PageTransitionKind> ServiceTransitions { get; } = [PageTransitionKind.DrillIn, PageTransitionKind.None];

    /// <summary>
    ///     Gets or sets the page transition of the navigation page of the navigation service example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ServiceCode))]
    public partial PageTransitionKind ServiceTransition { get; set; } = PageTransitionKind.DrillIn;

    /// <summary>
    ///     Gets or sets a value indicating whether the navigation service example shows a page above the page of its tab.
    /// </summary>
    /// <remarks>The page sets the value at the start of each transition of the example.</remarks>
    [ObservableProperty]
    public partial bool CanServiceGoBack { get; set; }

    /// <summary>
    ///     Gets the line under the navigation service example that names the last navigation.
    /// </summary>
    /// <value>An empty string until the first navigation.</value>
    [ObservableProperty]
    public partial string ServiceOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets or sets a value indicating whether a page that the first example opens shows the navigation bar.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StackXaml))]
    public partial bool HasNavigationBar { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether a page that the first example opens shows the back button.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StackXaml))]
    public partial bool HasBackButton { get; set; } = true;

    /// <summary>
    ///     Gets or sets a value indicating whether the back button of a page that the first example opens is enabled.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StackXaml))]
    public partial bool IsBackButtonEnabled { get; set; } = true;

    /// <summary>
    ///     Gets or sets how the navigation bar of a page that the first example opens shares the space with the content.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StackXaml))]
    public partial BarLayoutBehavior BarLayoutBehavior { get; set; } = BarLayoutBehavior.Inset;

    /// <summary>
    ///     Gets or sets the height of the navigation bar of the first example, in pixels.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StackXaml))]
    public partial double BarHeight { get; set; } = DefaultBarHeight;

    /// <summary>
    ///     Gets or sets a value indicating whether the first example draws a shadow under the navigation bar.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StackXaml))]
    public partial bool HasShadow { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether a swipe from the left edge of the first example returns to the page below.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StackXaml))]
    public partial bool IsGestureEnabled { get; set; } = true;

    /// <summary>
    ///     Gets the number of pages in the stack of the first example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanPush), nameof(CanPop), nameof(NextHeader))]
    public partial int StackDepth { get; private set; } = 1;

    /// <summary>
    ///     Gets a value indicating whether the first example has a deeper page to open.
    /// </summary>
    public bool CanPush => StackDepth < PageHeaders.Count;

    /// <summary>
    ///     Gets a value indicating whether the first example has a page above the root page.
    /// </summary>
    public bool CanPop => StackDepth > 1;

    /// <summary>
    ///     Gets the header of the page that the first example opens next.
    /// </summary>
    /// <value>An empty string when the deepest page is open.</value>
    public string NextHeader => CanPush ? PageHeaders[StackDepth] : string.Empty;

    /// <summary>
    ///     Gets the line under the first example that names the last navigation and counts the pages of the stack.
    /// </summary>
    /// <value>An empty string until the first navigation.</value>
    [ObservableProperty]
    public partial string StackOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the line under the modal example that names the last change to the form.
    /// </summary>
    /// <value>An empty string until the form opens.</value>
    [ObservableProperty]
    public partial string ModalOutput { get; private set; } = string.Empty;

    /// <summary>
    ///     Gets the XAML of the first example with the current options.
    /// </summary>
    /// <remarks>The root page takes the options that every page the example opens takes.</remarks>
    public string StackXaml => XamlSnippet.WriteElement("NavigationPage",
        [
            ("x:Name", "Pages"),
            XamlSnippet.Attribute("BarHeight", BarHeight, DefaultBarHeight),
            XamlSnippet.Attribute("HasShadow", HasShadow, defaultValue: false),
            XamlSnippet.Attribute("IsGestureEnabled", IsGestureEnabled, defaultValue: true)
        ],
        XamlSnippet.WriteElement("ContentPage",
            [
                ("Header", PageHeaders[0]),
                XamlSnippet.Attribute("NavigationPage.HasNavigationBar", HasNavigationBar, defaultValue: true),
                XamlSnippet.Attribute("NavigationPage.HasBackButton", HasBackButton, defaultValue: true),
                XamlSnippet.Attribute("NavigationPage.IsBackButtonEnabled", IsBackButtonEnabled, defaultValue: true),
                XamlSnippet.Attribute("NavigationPage.BarLayoutBehavior", BarLayoutBehavior, BarLayoutBehavior.Inset)
            ],
            XamlSnippet.WriteElement("TextBlock", [("Margin", "16"), ("Text", PageText(PageHeaders[0]))])));

    /// <summary>
    ///     Writes the text that a page of the first example shows.
    /// </summary>
    /// <param name="header">The header of the page.</param>
    /// <returns>A sentence that names the page.</returns>
    public static string PageText(string header)
    {
        return $"This is the {header} page.";
    }

    /// <summary>
    ///     Reports a navigation of the first example.
    /// </summary>
    /// <param name="navigation">The verb in the past tense and the header of the page, such as "Pushed Colors".</param>
    /// <param name="stackDepth">The number of pages in the stack after the navigation.</param>
    public void ReportNavigation(string navigation, int stackDepth)
    {
        StackDepth = stackDepth;
        StackOutput = $"{navigation}, {"page".ToQuantity(stackDepth)} on the stack";
    }

    /// <summary>
    ///     Reports a navigation of the navigation service example.
    /// </summary>
    /// <param name="navigation">The verb in the past tense and the header of the page, such as "Opened General".</param>
    public void ReportServiceNavigation(string navigation)
    {
        ServiceOutput = navigation;
    }

    /// <summary>
    ///     Reports that the modal example opened its form.
    /// </summary>
    public void ReportFormOpened()
    {
        ModalOutput = $"Opened {FormHeader}";
    }

    /// <summary>
    ///     Reports that the form of the modal example created a folder.
    /// </summary>
    /// <param name="folderName">The name in the form, or an empty string.</param>
    public void ReportFolderCreated(string? folderName)
    {
        ModalOutput = $"Created {(string.IsNullOrWhiteSpace(folderName) ? FormHeader : folderName.Trim())}";
    }

    /// <summary>
    ///     Writes the C# that sets the page transition of the navigation service example, with its comment.
    /// </summary>
    /// <returns>The comment line and the assignment.</returns>
    private string WriteServiceTransitionCode()
    {
        return ServiceTransition == PageTransitionKind.None
            ? "// Every page appears at once, the root pages included\nPages.PageTransition = null;"
            : "// A pushed page drills in, and Go back drills out to the page below\nPages.PageTransition = new DrillInTransition();";
    }
}
