using LookupFoundation.UI.Avalonia.Playground.Markup;

namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

/// <summary>
///     Provides the extensions that write the XAML of a <see cref="PageTransitionKind" />.
/// </summary>
public static class PageTransitionKindExtensions
{
    /// <summary>
    ///     The duration of every page transition of the examples, as XAML writes it.
    /// </summary>
    public const string DurationXaml = "0:0:0.3";

    /// <summary>
    ///     Defines extensions for <see cref="PageTransitionKind" />.
    /// </summary>
    /// <param name="kind">The transition to write.</param>
    extension(PageTransitionKind kind)
    {
        /// <summary>
        ///     Writes the property element that sets the page transition of a control.
        /// </summary>
        /// <param name="ownerTag">The element name of the control, such as <c>Carousel</c>.</param>
        /// <returns>The XAML of the property element, or <see langword="null" /> for <see cref="PageTransitionKind.None" />.</returns>
        public string? WritePropertyElement(string ownerTag)
        {
            var transition = kind switch
            {
                PageTransitionKind.HorizontalSlide => XamlSnippet.WriteElement("PageSlide", [("Duration", DurationXaml)]),
                PageTransitionKind.VerticalSlide => XamlSnippet.WriteElement("PageSlide", [("Duration", DurationXaml), ("Orientation", "Vertical")]),
                PageTransitionKind.CrossFade => XamlSnippet.WriteElement("CrossFade", [("Duration", DurationXaml)]),
                PageTransitionKind.DrillIn => XamlSnippet.WriteElement("ui:DrillInTransition", []),
                _ => null
            };

            return transition is null ? null : XamlSnippet.WriteElement($"{ownerTag}.PageTransition", [], transition);
        }
    }
}
