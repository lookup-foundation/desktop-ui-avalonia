using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.DesignGuidance;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.DesignGuidance;

/// <summary>
///     Represents the design-guidance page that lists the steps of the type ramp with the size, the line height, and the weight of each.
/// </summary>
/// <remarks>
///     The page reads each value from a text block in its step.
///     The table shows the values of the current theme.
/// </remarks>
public sealed partial class TypographyPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="TypographyPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public TypographyPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="TypographyPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the text of the hierarchy example and the XAML of the examples.</param>
    public TypographyPage(TypographyViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
