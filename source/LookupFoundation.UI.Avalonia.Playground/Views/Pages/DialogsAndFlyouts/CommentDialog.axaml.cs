using LookupFoundation.UI.Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.DialogsAndFlyouts;

/// <summary>
///     Represents the comment dialog of the content dialog page: a field with a counter, and the buttons of the options of the page.
/// </summary>
/// <remarks>The dialog binds to the view model of the page.</remarks>
public sealed partial class CommentDialog : ContentDialog
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="CommentDialog" /> class.
    /// </summary>
    public CommentDialog()
    {
        InitializeComponent();
    }
}
