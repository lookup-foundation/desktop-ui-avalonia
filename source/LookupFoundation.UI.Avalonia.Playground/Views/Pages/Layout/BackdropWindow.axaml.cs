using Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Layout;

/// <summary>
///     Represents the window that the window page opens: a text over the requested effect.
/// </summary>
/// <remarks>The window binds to the view model of the page.</remarks>
public sealed partial class BackdropWindow : Window
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="BackdropWindow" /> class.
    /// </summary>
    public BackdropWindow()
    {
        InitializeComponent();
    }
}
