using System.Globalization;
using Avalonia.Animation;
using Avalonia.Data.Converters;
using LookupFoundation.UI.Avalonia.Navigation;
using LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Navigation;

namespace LookupFoundation.UI.Avalonia.Playground.Views.Pages.Navigation;

/// <summary>
///     Provides the converters that turn the transition that an example picks into the page transition of a control.
/// </summary>
public static class PageTransitionConverters
{
    /// <summary>
    ///     The duration of every page transition of the examples.
    /// </summary>
    private static readonly TimeSpan Duration = TimeSpan.Parse(PageTransitionKindExtensions.DurationXaml, CultureInfo.InvariantCulture);

    /// <summary>
    ///     Converts a <see cref="PageTransitionKind" /> to a new page transition, or to <see langword="null" /> for <see cref="PageTransitionKind.None" />.
    /// </summary>
    public static readonly IValueConverter FromKind = new FuncValueConverter<PageTransitionKind, IPageTransition?>(static kind => kind switch
    {
        PageTransitionKind.HorizontalSlide => new PageSlide(Duration),
        PageTransitionKind.VerticalSlide => new PageSlide(Duration, PageSlide.SlideAxis.Vertical),
        PageTransitionKind.CrossFade => new CrossFade(Duration),
        PageTransitionKind.DrillIn => new DrillInTransition(),
        _ => null
    });
}
