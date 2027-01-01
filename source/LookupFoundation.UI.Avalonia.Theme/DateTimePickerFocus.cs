using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;

namespace LookupFoundation.UI.Avalonia.Theme;

// Lookup Foundation: DatePicker and TimePicker of Avalonia focus the first column without a navigation method, which hides its focus frame
/// <summary>
/// Shows the focus frame on the first column of a date or time flyout that the keyboard opened.
/// </summary>
internal static class DateTimePickerFocus
{
    /// <summary>
    /// Defines the IsEnabled attached property of a column.
    /// </summary>
    public static readonly AttachedProperty<bool> IsEnabledProperty = AvaloniaProperty.RegisterAttached<DateTimePickerPanel, bool>("IsEnabled", typeof(DateTimePickerFocus));

    static DateTimePickerFocus()
    {
        InputElement.GettingFocusEvent.AddClassHandler<DateTimePickerPanel>(OnGettingFocus);
    }

    public static bool GetIsEnabled(DateTimePickerPanel column)
    {
        return column.GetValue(IsEnabledProperty);
    }

    public static void SetIsEnabled(DateTimePickerPanel column, bool value)
    {
        column.SetValue(IsEnabledProperty, value);
    }

    private static void OnGettingFocus(DateTimePickerPanel column, FocusChangingEventArgs e)
    {
        if (GetIsEnabled(column)
            && e.NavigationMethod == NavigationMethod.Unspecified
            && e.OldFocusedElement is Button button
            && button.Classes.Contains(":focus-visible")
            && e.TryCancel())
        {
            column.Focus(NavigationMethod.Tab);
        }
    }
}
