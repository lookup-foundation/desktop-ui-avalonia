namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

/// <summary>
///     Determines the animation that an example plays between two pages.
/// </summary>
/// <remarks>The view turns the animation into a page transition.</remarks>
public enum PageTransitionKind
{
    /// <summary>
    ///     Shows the next page at once, without an animation.
    /// </summary>
    None,

    /// <summary>
    ///     Slides the pages sideways with a <c>PageSlide</c>.
    /// </summary>
    HorizontalSlide,

    /// <summary>
    ///     Slides the pages up or down with a vertical <c>PageSlide</c>.
    /// </summary>
    VerticalSlide,

    /// <summary>
    ///     Fades the old page out and the new page in with a <c>CrossFade</c>.
    /// </summary>
    CrossFade,

    /// <summary>
    ///     Grows the new page into place as it fades in with a <c>DrillInTransition</c>.
    /// </summary>
    DrillIn
}
