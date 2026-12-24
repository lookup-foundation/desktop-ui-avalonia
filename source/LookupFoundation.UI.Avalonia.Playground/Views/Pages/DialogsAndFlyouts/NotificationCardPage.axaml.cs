using Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.DialogsAndFlyouts;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.DialogsAndFlyouts;

/// <summary>
///     Represents the page with the examples of the notification card and the notification service.
/// </summary>
public sealed partial class NotificationCardPage : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="NotificationCardPage" /> class.
    /// </summary>
    [UsedImplicitly(Reason = "Avalonia preview")]
    public NotificationCardPage()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="NotificationCardPage" /> class.
    /// </summary>
    /// <param name="viewModel">The view model that supplies the page data and commands.</param>
    public NotificationCardPage(NotificationCardViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
