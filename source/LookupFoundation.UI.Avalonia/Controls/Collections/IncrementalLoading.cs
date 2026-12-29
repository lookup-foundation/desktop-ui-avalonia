using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Loads more items with a command when a scroll viewer nears the end of its content.
/// </summary>
/// <remarks>
///     <para>
///         <see cref="CommandProperty" /> applies to a <see cref="ScrollViewer" /> and to a templated control whose template contains a scroll viewer, such as a <see cref="ListBox" />.
///         On another control, the property has no effect.
///     </para>
///     <para>
///         The command executes when the content below the viewport is shorter than the viewport, and only when <see cref="ICommand.CanExecute" /> returns <see langword="true" />.
///         The parameter of the command is <see langword="null" />.
///         The control checks the distance when the command is set, and after a layout pass that changes the vertical offset, the height of the content, or the height of the viewport.
///     </para>
///     <para>
///         If the items don't fill the viewport, the command executes again after each load until they fill it or <see cref="ICommand.CanExecute" /> returns <see langword="false" />.
///         An asynchronous command that returns <see langword="false" /> from <see cref="ICommand.CanExecute" /> while it runs, for example an <c>AsyncRelayCommand</c>, loads one page at a time.
///         If the command returns <see langword="true" /> from <see cref="ICommand.CanExecute" /> after the last item is loaded, each scroll near the end executes it again.
///     </para>
/// </remarks>
/// <example>
///     <code lang="xml">
///         &lt;ListBox ItemsSource="{Binding Files}" ui:IncrementalLoading.Command="{Binding LoadMoreFilesCommand}" /&gt;
///     </code>
/// </example>
[PublicAPI]
public static partial class IncrementalLoading
{
    /// <summary>
    ///     The height of the content below the viewport, in viewport heights, under which the command executes.
    /// </summary>
    private const double LoadingThreshold = 1.0;

    static IncrementalLoading()
    {
        CommandProperty.Changed.AddClassHandler<TemplatedControl, ICommand?>(OnCommandChanged);
    }

    /// <summary>
    ///     Gets the command that loads more items when the specified control scrolls near the end of its content.
    /// </summary>
    /// <param name="control">The scroll viewer, or the templated control whose template contains the scroll viewer.</param>
    /// <returns>The command, or <see langword="null" /> if the control doesn't load items.</returns>
    [GeneratedAttachedProperty]
    public static partial ICommand? GetCommand(TemplatedControl control);

    /// <summary>
    ///     Gets the vertical layout of the scroll viewer at the latest check of the distance, or the default layout before the first check.
    /// </summary>
    [GeneratedAttachedProperty]
    private static partial ScrollLayout GetCheckedLayout(TemplatedControl control);

    /// <remarks>
    ///     The layout manager of the window raises <see cref="global::Avalonia.Layout.Layoutable.LayoutUpdated" /> of the control after each layout pass, and only while the control is in the visual tree.
    /// </remarks>
    private static void OnCommandChanged(TemplatedControl control, AvaloniaPropertyChangedEventArgs<ICommand?> change)
    {
        control.LayoutUpdated -= OnControlLayoutUpdated;
        control.ClearValue(CheckedLayoutProperty);

        if (change.NewValue.GetValueOrDefault() is null)
        {
            return;
        }

        control.LayoutUpdated += OnControlLayoutUpdated;
        LoadIfNearEnd(control);
    }

    private static void OnControlLayoutUpdated(object? sender, EventArgs eventArgs)
    {
        if (sender is TemplatedControl control)
        {
            LoadIfNearEnd(control);
        }
    }

    /// <remarks>
    ///     The extent of a scroll viewer is at least the height of its viewport.
    ///     The desired height of the content changes when a load adds items to a list that is shorter than its viewport.
    /// </remarks>
    private static void LoadIfNearEnd(TemplatedControl control)
    {
        if (FindScrollViewer(control) is not { } scrollViewer)
        {
            return;
        }

        var layout = new ScrollLayout
        {
            Offset = scrollViewer.Offset.Y,
            ExtentHeight = scrollViewer.Extent.Height,
            ContentHeight = scrollViewer.Presenter?.Child?.DesiredSize.Height ?? 0,
            ViewportHeight = scrollViewer.Viewport.Height
        };

        if (layout == GetCheckedLayout(control))
        {
            return;
        }

        SetCheckedLayout(control, layout);

        if (layout.ViewportHeight <= 0 || layout.RemainingHeight >= layout.ViewportHeight * LoadingThreshold)
        {
            return;
        }

        if (GetCommand(control) is { } command && command.CanExecute(parameter: null))
        {
            command.Execute(parameter: null);
        }
    }

    private static ScrollViewer? FindScrollViewer(TemplatedControl control)
    {
        return control as ScrollViewer ?? control.GetTemplateDescendants().OfType<ScrollViewer>().FirstOrDefault();
    }

    /// <summary>
    ///     Represents the vertical offset and the heights of a scroll viewer after a layout pass.
    /// </summary>
    private readonly record struct ScrollLayout
    {
        /// <summary>
        ///     Gets or initializes the vertical offset of the viewport.
        /// </summary>
        public required double Offset { get; init; }

        /// <summary>
        ///     Gets or initializes the height of the extent.
        /// </summary>
        public required double ExtentHeight { get; init; }

        /// <summary>
        ///     Gets or initializes the desired height of the content.
        /// </summary>
        /// <remarks>
        ///     Only the equality of two layouts reads the height.
        /// </remarks>
        // ReSharper disable once UnusedAutoPropertyAccessor.Local
        public required double ContentHeight { get; init; }

        /// <summary>
        ///     Gets or initializes the height of the viewport.
        /// </summary>
        public required double ViewportHeight { get; init; }

        /// <summary>
        ///     Gets the height of the extent below the viewport.
        /// </summary>
        public double RemainingHeight => ExtentHeight - ViewportHeight - Offset;
    }
}
