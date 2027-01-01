using System.Collections.Specialized;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Metadata;

namespace LookupFoundation.UI.Avalonia.Playground.Controls;

/// <summary>
///     Represents a table that shows each variant of a control in the interaction states of <see cref="ControlState" />.
/// </summary>
/// <remarks>
///     <para>
///         A cell forces its state through the pseudo-classes of the control and takes no input: the pointer doesn't change the state of a cell.
///         A row with <see cref="StateMatrixRow.StatePartName" /> forces the pointer-over and pressed states only on that template part.
///         A row with <see cref="StateMatrixRow.StateControlName" /> forces the states on that control of its template, inside the host that surrounds the control.
///         <see cref="StateMatrixRow.PseudoClasses" /> adds the pseudo-classes through which a theme draws a state or a variant, on the control or on a template part.
///     </para>
///     <para>
///         The focused cell draws the focus visual of the theme inside the cell.
///         The visual surrounds the same part of the control as the focus visual of a window, such as the fill of a list box item.
///         The visual scrolls and clips with the table.
///     </para>
///     <para>
///         <see cref="States" /> limits the columns to the states the control draws, such as only <see cref="ControlState.Rest" /> for a control that takes no input.
///     </para>
/// </remarks>
[TemplatePart(CellsPartName, typeof(Grid))]
public sealed class StateMatrix : TemplatedControl
{
    /// <summary>
    ///     The class of the state names at the top of the columns.
    /// </summary>
    public const string StateHeaderClass = "stateHeader";

    /// <summary>
    ///     The class of the variant names at the start of the rows.
    /// </summary>
    public const string RowHeaderClass = "rowHeader";

    /// <summary>
    ///     The class of the lines between the rows.
    /// </summary>
    public const string SeparatorClass = "separator";

    /// <summary>
    ///     The class of the borders that contain the controls.
    /// </summary>
    public const string CellClass = "cell";

    /// <summary>
    ///     The name of the template part that lays out the headers and the cells of the table.
    /// </summary>
    private const string CellsPartName = "PART_Cells";

    /// <summary>
    ///     The grid of the template that contains the headers and the cells of the table.
    /// </summary>
    private Grid? _cells;

    /// <summary>
    ///     The interaction states the table shows, one per column.
    /// </summary>
    private AvaloniaList<ControlState> _states = [.. Enum.GetValues<ControlState>()];

    /// <summary>
    ///     Initializes a new instance of the <see cref="StateMatrix" /> class.
    /// </summary>
    public StateMatrix()
    {
        Rows.CollectionChanged += OnCellSourceCollectionChanged;
        CellPseudoClasses.CollectionChanged += OnCellSourceCollectionChanged;
        _states.CollectionChanged += OnCellSourceCollectionChanged;
    }

    /// <summary>
    ///     Gets or sets the interaction states the table shows, one per column.
    /// </summary>
    /// <value>Defaults to every state of <see cref="ControlState" />, in the order of the enumeration.</value>
    /// <remarks>XAML sets the states as a comma-separated list, such as <c>States="Rest,Disabled"</c>.</remarks>
    public AvaloniaList<ControlState> States
    {
        get => _states;
        set
        {
            ArgumentNullException.ThrowIfNull(value);

            _states.CollectionChanged -= OnCellSourceCollectionChanged;
            _states = value;
            _states.CollectionChanged += OnCellSourceCollectionChanged;
            BuildCells();
        }
    }

    /// <summary>
    ///     Gets the variants the table shows, one per row.
    /// </summary>
    [Content]
    public AvaloniaList<StateMatrixRow> Rows { get; } = [];

    /// <summary>
    ///     Gets the pseudo-classes that the table forces on the control of every row, in addition to <see cref="StateMatrixRow.PseudoClasses" />.
    /// </summary>
    /// <remarks>A page of one control declares here the pseudo-classes through which the theme of the control draws a state.</remarks>
    public AvaloniaList<StateMatrixPseudoClass> CellPseudoClasses { get; } = [];

    /// <summary>
    ///     Finds the control that the table shows for a variant in a state.
    /// </summary>
    /// <param name="row">A row of <see cref="Rows" />.</param>
    /// <param name="state">The state of the column.</param>
    /// <returns>The control of the cell, or <see langword="null" /> before the template is applied, when <paramref name="row" /> isn't in <see cref="Rows" />, or when <see cref="States" /> doesn't list <paramref name="state" />.</returns>
    public Control? FindCellControl(StateMatrixRow row, ControlState state)
    {
        var rowIndex = Rows.IndexOf(row);
        if (_cells is null || rowIndex < 0)
        {
            return null;
        }

        var column = _states.IndexOf(state) + 1;
        var cell = _cells.Children
            .OfType<Border>()
            .FirstOrDefault(border => border.Classes.Contains(CellClass) && Grid.GetRow(border) == rowIndex + 1 && Grid.GetColumn(border) == column);

        return cell?.Child is Panel { Children: [var control, ..] } ? control : null;
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs eventArgs)
    {
        base.OnApplyTemplate(eventArgs);

        _cells?.Children.Clear();
        _cells = eventArgs.NameScope.Find<Grid>(CellsPartName);
        BuildCells();
    }

    private void OnCellSourceCollectionChanged(object? sender, NotifyCollectionChangedEventArgs eventArgs)
    {
        BuildCells();
    }

    private void BuildCells()
    {
        if (_cells is null)
        {
            return;
        }

        _cells.Children.Clear();
        _cells.ColumnDefinitions = new ColumnDefinitions("Auto," + string.Join(separator: ',', _states.Select(_ => "*")));
        _cells.RowDefinitions = new RowDefinitions(string.Join(separator: ',', Enumerable.Repeat("Auto", Rows.Count + 1)));

        for (var column = 0; column < _states.Count; column++)
        {
            AddCell(new TextBlock { Text = _states[column].ToString(), Classes = { StateHeaderClass } }, row: 0, column + 1);
        }

        for (var row = 0; row < Rows.Count; row++)
        {
            var separator = new Border { Classes = { SeparatorClass } };
            Grid.SetColumnSpan(separator, _states.Count + 1);
            AddCell(separator, row + 1, column: 0);
            AddCell(new TextBlock { Text = Rows[row].Header, Classes = { RowHeaderClass } }, row + 1, column: 0);

            for (var column = 0; column < _states.Count; column++)
            {
                AddCell(CreateCell(Rows[row], _states[column]), row + 1, column + 1);
            }
        }
    }

    private void AddCell(Control control, int row, int column)
    {
        Grid.SetRow(control, row);
        Grid.SetColumn(control, column);
        _cells!.Children.Add(control);
    }

    private Border CreateCell(StateMatrixRow row, ControlState state)
    {
        var control = row.Build();
        var stateControl = row.FindStateControl(control);
        control.IsHitTestVisible = false;
        control.Focusable = false;
        stateControl.Focusable = false;
        control.HorizontalAlignment = HorizontalAlignment.Left;
        control.VerticalAlignment = VerticalAlignment.Center;

        var content = state == ControlState.Focused ? new FocusedCellPanel() : new Panel();
        content.HorizontalAlignment = HorizontalAlignment.Left;
        content.VerticalAlignment = VerticalAlignment.Center;
        content.Children.Add(control);

        switch (state)
        {
            case ControlState.PointerOver or ControlState.Pressed:
                ApplyAfterTemplate(stateControl, row.StatePartName, target => ForceState(target, state));
                break;
            case ControlState.Focused:
                ApplyAfterTemplate(stateControl, partName: null, target => ForceState(target, state));
                content.AttachedToVisualTree += OnFocusedCellAttached;
                break;
            case ControlState.Disabled:
                stateControl.IsEnabled = false;
                break;
        }

        foreach (var pseudoClass in CellPseudoClasses.Concat(row.PseudoClasses))
        {
            if (pseudoClass.State is not null && pseudoClass.State != state)
            {
                continue;
            }

            ApplyAfterTemplate(stateControl, pseudoClass.PartName, target => ((IPseudoClasses)target.Classes).Add(pseudoClass.Name));
        }

        return new Border
        {
            Classes = { CellClass },
            Child = content
        };
    }

    /// <remarks>
    ///     A control resets its pseudo-classes when it applies its template.
    ///     The matrix applies the pseudo-classes again after each template.
    ///     A part that is a templated control, such as a button, applies its own template after the control.
    ///     The matrix applies the pseudo-classes again after the template of the part.
    /// </remarks>
    private static void ApplyAfterTemplate(Control control, string? partName, Action<Control> apply)
    {
        if (control is not TemplatedControl templatedControl)
        {
            if (partName is not null)
            {
                throw new InvalidOperationException($"The control '{control.GetType().Name}' has no template part '{partName}'. Remove the part name or use a templated control.");
            }

            apply(control);

            return;
        }

        templatedControl.TemplateApplied += (_, eventArgs) =>
        {
            var target = partName is null
                ? control
                : eventArgs.NameScope.Find<Control>(partName) ?? throw new InvalidOperationException($"The template of '{control.GetType().Name}' has no part '{partName}'. Use the name of a part of the template.");

            apply(target);

            if (partName is not null && target is TemplatedControl templatedPart)
            {
                templatedPart.TemplateApplied += (_, _) => apply(templatedPart);
            }
        };
    }

    private static void ForceState(Control control, ControlState state)
    {
        IPseudoClasses pseudoClasses = control.Classes;

        switch (state)
        {
            case ControlState.PointerOver:
                pseudoClasses.Add(":pointerover");
                break;
            case ControlState.Pressed:
                pseudoClasses.Add(":pointerover");
                pseudoClasses.Add(":pressed");
                break;
            case ControlState.Focused:
                pseudoClasses.Add(":focus");
                pseudoClasses.Add(":focus-visible");
                break;
        }
    }

    /// <remarks>
    ///     The focus visual that the window draws for a focused control is a child of the adorner layer of the window.
    ///     The adorner layer doesn't clip to the table.
    ///     The focus visual takes the corner radius of the control from its adorned element.
    /// </remarks>
    private static void OnFocusedCellAttached(object? sender, VisualTreeAttachmentEventArgs eventArgs)
    {
        var content = (Panel)sender!;
        content.AttachedToVisualTree -= OnFocusedCellAttached;

        var control = content.Children[0];
        var template = control.IsSet(FocusAdornerProperty) ? control.FocusAdorner : AdornerLayer.GetAdornerLayer(content)?.DefaultFocusAdorner;
        if (template?.Build() is not { } focusVisual)
        {
            return;
        }

        AdornerLayer.SetAdornedElement(focusVisual, control);
        focusVisual.IsHitTestVisible = false;
        content.Children.Add(focusVisual);
    }

    /// <remarks>
    ///     A window draws the focus visual of a templated control around the template part that sets <see cref="TemplatedControl.IsTemplateFocusTargetProperty" />, such as the inset fill of a combo box item.
    /// </remarks>
    private static Visual FindTemplateFocusTarget(Control control)
    {
        if (control is not TemplatedControl templatedControl)
        {
            return control;
        }

        return templatedControl.GetTemplateDescendants().OfType<Control>().FirstOrDefault(GetIsTemplateFocusTarget) ?? control;
    }

    /// <summary>
    ///     Represents the content of a focused cell: the control and the focus visual over the element that the visual adorns.
    /// </summary>
    private sealed class FocusedCellPanel : Panel
    {
        /// <remarks>
        ///     A template part can be the content of another templated part, such as <see cref="DataValidationErrors" />.
        ///     All templates of the control exist after the control is measured.
        /// </remarks>
        protected override Size MeasureOverride(Size availableSize)
        {
            if (Children is [var control, var focusVisual])
            {
                control.Measure(availableSize);
                AdornerLayer.SetAdornedElement(focusVisual, FindTemplateFocusTarget(control));
            }

            return base.MeasureOverride(availableSize);
        }

        /// <remarks>
        ///     The control precedes its focus visual among the children.
        ///     The control arranges its template before the panel reads the bounds of the adorned element.
        /// </remarks>
        protected override Size ArrangeOverride(Size finalSize)
        {
            foreach (var child in Children)
            {
                var adornedElement = AdornerLayer.GetAdornedElement(child);
                var bounds = adornedElement?.TranslatePoint(point: default, this) is { } position ? new Rect(position, adornedElement.Bounds.Size) : new Rect(finalSize);

                child.Arrange(bounds);
            }

            return finalSize;
        }
    }
}
