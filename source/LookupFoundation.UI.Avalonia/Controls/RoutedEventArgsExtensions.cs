using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Provides extension methods for <see cref="RoutedEventArgs" />.
/// </summary>
internal static class RoutedEventArgsExtensions
{
    /// <summary>
    ///     Defines extensions for <see cref="RoutedEventArgs" />.
    /// </summary>
    /// <param name="eventArgs">The data of the event.</param>
    extension(RoutedEventArgs eventArgs)
    {
        /// <summary>
        ///     Determines whether the event comes from a button inside the specified container.
        /// </summary>
        /// <param name="container">A visual that contains the source of the event.</param>
        /// <returns><see langword="true" /> if the source is a button or is in a button; otherwise, <see langword="false" />.</returns>
        public bool IsFromButton(Visual container)
        {
            return (eventArgs.Source as Visual)?.GetSelfAndVisualAncestors().TakeWhile(ancestor => !ReferenceEquals(ancestor, container)).Any(ancestor => ancestor is Button) == true;
        }
    }
}
