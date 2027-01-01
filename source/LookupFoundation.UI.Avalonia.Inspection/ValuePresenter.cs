using Avalonia.Controls;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents the control of a value that switches between the views of the value types.
/// </summary>
/// <remarks>
///     A list with mixed types shows a value of another type in the same cell after each scroll.
///     The presenter creates the view of a type once and hides it while a value of another type is visible.
/// </remarks>
internal sealed class ValuePresenter : Panel
{
    private readonly ValueTemplateDictionary _templates;

    /// <summary>
    ///     The created views by the keys of their templates in <see cref="ValueTemplateDictionary" />.
    /// </summary>
    private readonly Dictionary<string, Control> _createdViews = [];

    /// <summary>
    ///     The visible view, or <see langword="null" /> before the first value.
    /// </summary>
    private Control? _visibleView;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ValuePresenter" /> class.
    /// </summary>
    /// <param name="templates">The dictionary with the template of each view.</param>
    public ValuePresenter(ValueTemplateDictionary templates)
    {
        _templates = templates;
    }

    /// <summary>
    ///     Shows a value in the view of its type.
    /// </summary>
    /// <param name="value">The value to show.</param>
    /// <param name="key">The key of the template in <see cref="ValueTemplateDictionary" />.</param>
    public void Show(FormattedValue value, string key)
    {
        if (!_createdViews.TryGetValue(key, out var view))
        {
            view = _templates.CreateView(key);
            _createdViews.Add(key, view);
        }

        view.DataContext = value;
        if (ReferenceEquals(view, _visibleView))
        {
            return;
        }

        if (view.Parent is null)
        {
            Children.Add(view);
        }

        view.IsVisible = true;
        if (_visibleView is not null)
        {
            HideView(_visibleView);
        }

        _visibleView = view;
    }

    private static void HideView(Control view)
    {
        view.IsVisible = false;

        // Only the command of a link can reference the inspected object
        if (view.DataContext is LinkValue)
        {
            view.DataContext = null;
        }
    }
}
