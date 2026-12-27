using System.Globalization;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using LookupFoundation.UI.Avalonia.Playground.Markup;
using LookupFoundation.UI.Avalonia.Playground.SampleData;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Layout;

/// <summary>
///     Represents the view model of the separator page: the options of the horizontal example and the XAML it produces.
/// </summary>
[UsedImplicitly]
public sealed partial class SeparatorViewModel : ObservableObject
{
    /// <summary>
    ///     The space above and below the separator of the horizontal example at start.
    /// </summary>
    private const double DefaultSpacing = 12;

    /// <summary>
    ///     Initializes a new instance of the <see cref="SeparatorViewModel" /> class with the contact of the horizontal example drawn from the sample data.
    /// </summary>
    public SeparatorViewModel()
    {
        var faker = SampleFaker.Create();
        var firstName = faker.Name.FirstName();
        var lastName = faker.Name.LastName();
        PersonName = $"{firstName} {lastName}";
        Email = faker.Internet.Email(firstName, lastName, provider: "example.com").ToLowerInvariant();
    }

    /// <summary>
    ///     Gets the name above the separator of the horizontal example.
    /// </summary>
    public string PersonName { get; }

    /// <summary>
    ///     Gets the email address below the separator of the horizontal example.
    /// </summary>
    public string Email { get; }

    /// <summary>
    ///     Gets the spaces above and below the separator that the horizontal example offers.
    /// </summary>
    public IReadOnlyList<double> Spacings { get; } = [4, 8, 12, 16, 24];

    /// <summary>
    ///     Gets or sets the space above and below the separator of the horizontal example.
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HorizontalXaml), nameof(SeparatorMargin))]
    public partial double Spacing { get; set; } = DefaultSpacing;

    /// <summary>
    ///     Gets the margin of the separator of the horizontal example.
    /// </summary>
    public Thickness SeparatorMargin => new(horizontal: 0, Spacing);

    /// <summary>
    ///     Gets the XAML of the horizontal example with the current spacing.
    /// </summary>
    public string HorizontalXaml => XamlSnippet.WriteElement("StackPanel", [],
        XamlSnippet.WriteElement("TextBlock", [("Text", PersonName)]),
        XamlSnippet.WriteElement("Separator", [("Margin", $"0,{Spacing.ToString(CultureInfo.InvariantCulture)}")]),
        XamlSnippet.WriteElement("TextBlock", [("Text", Email)]));

    /// <summary>
    ///     Gets the XAML of the vertical example.
    /// </summary>
    public string VerticalXaml { get; } = XamlSnippet.WriteElement("StackPanel", [("Orientation", "Horizontal"), ("Spacing", "4")],
        CommandButton("Cut"),
        CommandButton("Copy"),
        XamlSnippet.WriteElement("Separator", [("Width", "1"), ("Height", "20"), ("Margin", "4,0")]),
        CommandButton("Print"));

    /// <summary>
    ///     Gets the XAML of the menu example.
    /// </summary>
    public string MenuXaml { get; } = XamlSnippet.WriteElement("Button", [("Content", "Edit")],
        XamlSnippet.WriteElement("Button.Flyout", [],
            XamlSnippet.WriteElement("MenuFlyout", [],
                XamlSnippet.WriteElement("MenuItem", [("Header", "Cut")]),
                XamlSnippet.WriteElement("MenuItem", [("Header", "Copy")]),
                XamlSnippet.WriteElement("MenuItem", [("Header", "-")]),
                XamlSnippet.WriteElement("MenuItem", [("Header", "Select all")]))));

    private static string CommandButton(string symbol)
    {
        return XamlSnippet.WriteElement("Button", [("Classes", "subtle icon"), ("ToolTip.Tip", symbol)], XamlSnippet.WriteElement("ui:SymbolIcon", [("Symbol", symbol)]));
    }
}
