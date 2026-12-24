using Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.NativeAot.Views;

/// <summary>
///     Represents the view that shows the calendar and the date and time pickers.
/// </summary>
public sealed partial class DateAndTimeView : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="DateAndTimeView" /> class.
    /// </summary>
    public DateAndTimeView()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     Opens the calendar of the date picker.
    /// </summary>
    public void OpenPopups()
    {
        MeetingDate.IsDropDownOpen = true;
    }
}
