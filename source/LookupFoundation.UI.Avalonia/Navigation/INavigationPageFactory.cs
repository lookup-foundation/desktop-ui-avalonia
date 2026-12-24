using Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.Navigation;

/// <summary>
///     Defines a contract that creates the page a navigation opens.
/// </summary>
[PublicAPI]
public interface INavigationPageFactory
{
    /// <summary>
    ///     Creates the content of a page.
    /// </summary>
    /// <param name="pageType">The type of the page.</param>
    /// <returns>A <see cref="Page" />, or a control that the navigation shows inside a <see cref="ContentPage" />.</returns>
    Control Create(Type pageType);
}
