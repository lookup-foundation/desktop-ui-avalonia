using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.LogicalTree;
using Avalonia.Metadata;

namespace LookupFoundation.UI.Avalonia.Playground.Controls;

/// <summary>
///     Represents a variant of a control that a <see cref="StateMatrix" /> shows in every interaction state.
/// </summary>
[PublicAPI]
public sealed class StateMatrixRow
{
    /// <summary>
    ///     Gets or sets the name of the variant at the start of the row.
    /// </summary>
    public string Header { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the template that creates the control of each cell.
    /// </summary>
    /// <remarks>The matrix builds the template once per cell, with a <see langword="null" /> data context.</remarks>
    [Content]
    public IDataTemplate? Template { get; set; }

    /// <summary>
    ///     Gets or sets the name of the template part that takes the pointer-over and pressed states.
    /// </summary>
    /// <value><see langword="null" /> forces the states on the control itself.</value>
    /// <remarks>A composite control draws these states on a part, such as <c>PART_PrimaryButton</c> of a <see cref="SplitButton" />.</remarks>
    public string? StatePartName { get; set; }

    /// <summary>
    ///     Gets or sets the name of the control in the template that takes the states.
    /// </summary>
    /// <value><see langword="null" /> forces the states on the root control of the template.</value>
    /// <remarks>The template of a control that works only inside a host, such as a top-level menu item in a <see cref="Menu" />, wraps the control in the host and names the control.</remarks>
    public string? StateControlName { get; set; }

    /// <summary>
    ///     Gets the pseudo-classes that the matrix forces on the control or on its parts, in one state or in every state.
    /// </summary>
    /// <remarks>The matrix adds these pseudo-classes to the pseudo-classes of the state.</remarks>
    public AvaloniaList<StateMatrixPseudoClass> PseudoClasses { get; } = [];

    /// <summary>
    ///     Creates the control of one cell.
    /// </summary>
    /// <returns>A new instance of the control.</returns>
    /// <exception cref="InvalidOperationException"><see cref="Template" /> is <see langword="null" /> or builds no control.</exception>
    public Control Build()
    {
        return Template?.Build(null)
               ?? throw new InvalidOperationException($"The state matrix row '{Header}' has no template. Add a data template with the control of the row.");
    }

    /// <summary>
    ///     Finds the control that takes the states in a control that <see cref="Build" /> created.
    /// </summary>
    /// <param name="control">The root control of the template.</param>
    /// <returns>The control that <see cref="StateControlName" /> names, or <paramref name="control" /> without a name.</returns>
    /// <exception cref="InvalidOperationException">The template has no control that <see cref="StateControlName" /> names.</exception>
    public Control FindStateControl(Control control)
    {
        if (StateControlName is null)
        {
            return control;
        }

        return control.GetSelfAndLogicalDescendants().OfType<Control>().FirstOrDefault(descendant => descendant.Name == StateControlName)
               ?? throw new InvalidOperationException($"The template of the state matrix row '{Header}' has no control named '{StateControlName}'. Name the control that takes the states.");
    }
}
