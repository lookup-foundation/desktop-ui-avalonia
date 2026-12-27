using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Input;
using Avalonia.Input.Platform;

namespace LookupFoundation.UI.Avalonia.Theme;

// Lookup Foundation: the platform converter of Avalonia shows Return for the Enter key
/// <summary>
/// Converts a <see cref="KeyGesture"/> to its text on the current platform, with Enter as the name of the Enter key.
/// A platform with its own name of the key, such as the symbol of macOS, keeps that name.
/// </summary>
internal sealed class MenuItemGestureConverter : IValueConverter
{
    private static readonly Dictionary<Key, string> s_enterKeyName = new() { { Key.Enter, "Enter" } };

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not KeyGesture gesture)
        {
            return null;
        }

        var platform = KeyGestureFormatInfo.GetInstance(null);

        // Key.Enter and Key.Return are one value, and the platform returns the text of the value if it has no name for the key
        if (gesture.Key == Key.Enter && platform.FormatKey(Key.Enter) == Key.Enter.ToString())
        {
            platform = new KeyGestureFormatInfo(s_enterKeyName, platform.Meta, platform.Ctrl, platform.Alt, platform.Shift);
        }

        return gesture.ToString("p", platform);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
