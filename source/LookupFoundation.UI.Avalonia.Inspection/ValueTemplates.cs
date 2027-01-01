using Avalonia.Controls;
using Avalonia.Controls.Templates;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Represents the data template that shows a <see cref="FormattedValue" /> in the style of its type.
/// </summary>
/// <remarks>
///     The data templates of an application contain one instance.
///     It shows the types of values of this library.
///     A derived type of an application requires a data template of the application.
///     The resources <c>TextValueOneHiddenLineFormat</c> and <c>TextValueHiddenLinesFormat</c> of an application replace the texts <c>+{0} line</c> and <c>+{0:N0} lines</c> after the first line of a text.
/// </remarks>
/// <example>
///     <code>
///     &lt;Application.DataTemplates&gt;
///         &lt;inspection:ValueTemplates /&gt;
///     &lt;/Application.DataTemplates&gt;
///     </code>
/// </example>
[PublicAPI]
public sealed class ValueTemplates : IRecyclingDataTemplate
{
    private readonly ValueTemplateDictionary _templates = [];

    /// <inheritdoc />
    public bool Match(object? data)
    {
        return data is FormattedValue value && ValueTemplateDictionary.FindKey(value) is not null;
    }

    /// <inheritdoc />
    public Control? Build(object? param)
    {
        return Build(param, existing: null);
    }

    /// <inheritdoc />
    /// <remarks>
    ///     The control of a value shows a value of every type.
    ///     A list reuses the control when a row scrolls out of view.
    /// </remarks>
    public Control? Build(object? data, Control? existing)
    {
        if (data is not FormattedValue value || ValueTemplateDictionary.FindKey(value) is not { } key)
        {
            return null;
        }

        var presenter = existing as ValuePresenter ?? new ValuePresenter(_templates);
        presenter.Show(value, key);

        return presenter;
    }
}
