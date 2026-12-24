using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Metadata;

namespace LookupFoundation.UI.Avalonia.Playground.Controls;

/// <summary>
///     Represents an example card of a page: a live control, the options that change it, the output of its events, and the code that reproduces it.
/// </summary>
/// <remarks>
///     <para>
///         The options pane is to the right of the control and moves under the control when the card is narrower than <see cref="NarrowWidth" /> pixels.
///         A narrow card has the <c>:narrow</c> pseudo-class.
///     </para>
///     <para>
///         The code block shows <see cref="XamlCode" />, or <see cref="CSharpCode" /> for an example without XAML, such as a call of a service.
///         A card with C# in the code block has the <c>:csharp</c> pseudo-class.
///         When both are set, a second code block under the XAML shows the C#, such as the call that shows a dialog declared in XAML.
///         The Copy button of the code block puts the code on the clipboard of the window.
///     </para>
/// </remarks>
[PseudoClasses(NarrowPseudoClass, CSharpPseudoClass)]
public sealed partial class ControlExample : TemplatedControl
{
    /// <summary>
    ///     The width in pixels below which the options pane moves under the control.
    /// </summary>
    public const double NarrowWidth = 720;

    /// <summary>
    ///     The pseudo-class of a card narrower than <see cref="NarrowWidth" />, whose options pane is under the control.
    /// </summary>
    private const string NarrowPseudoClass = ":narrow";

    /// <summary>
    ///     The pseudo-class of a card whose code block shows <see cref="CSharpCode" />.
    /// </summary>
    private const string CSharpPseudoClass = ":csharp";

    /// <summary>
    ///     Gets or sets the heading above the card.
    /// </summary>
    [GeneratedStyledProperty]
    public partial string? Header { get; set; }

    /// <summary>
    ///     Gets or sets the text under the heading that explains the example.
    /// </summary>
    /// <value><see langword="null" /> or an empty string hides the description.</value>
    [GeneratedStyledProperty]
    public partial string? Description { get; set; }

    /// <summary>
    ///     Gets or sets the live control the card demonstrates.
    /// </summary>
    [Content]
    [GeneratedStyledProperty]
    public partial object? ExampleContent { get; set; }

    /// <summary>
    ///     Gets or sets the controls that change the properties of the example.
    /// </summary>
    /// <value><see langword="null" /> hides the options pane.</value>
    [GeneratedStyledProperty]
    public partial object? Options { get; set; }

    /// <summary>
    ///     Gets or sets the line under the control that reports the events of the example.
    /// </summary>
    /// <value><see langword="null" /> hides the output line.</value>
    [GeneratedStyledProperty]
    public partial object? Output { get; set; }

    /// <summary>
    ///     Gets or sets the XAML that reproduces the example in its current state.
    /// </summary>
    /// <value><see langword="null" /> or an empty string shows <see cref="CSharpCode" /> in the code block, or hides the block without C#.</value>
    [GeneratedStyledProperty]
    public partial string? XamlCode { get; set; }

    /// <summary>
    ///     Gets or sets the C# that reproduces the example in its current state, for an example that a consumer writes in code.
    /// </summary>
    /// <value><see langword="null" /> or an empty string shows only <see cref="XamlCode" />.</value>
    /// <remarks>When <see cref="XamlCode" /> is set, a second code block under the XAML shows the C#.</remarks>
    [GeneratedStyledProperty]
    public partial string? CSharpCode { get; set; }

    /// <summary>
    ///     Gets the code that the code block shows: <see cref="XamlCode" />, or <see cref="CSharpCode" /> for an example without XAML.
    /// </summary>
    /// <value><see langword="null" /> or an empty string hides the code block.</value>
    [GeneratedDirectProperty]
    public partial string? Code { get; private set; }

    /// <summary>
    ///     Gets the language of <see cref="Code" />.
    /// </summary>
    [GeneratedDirectProperty]
    public partial CodeLanguage CodeLanguage { get; private set; }

    /// <summary>
    ///     Gets or sets a value indicating whether the code block shows the code under its header.
    /// </summary>
    /// <value>Defaults to <see langword="true" />.</value>
    [GeneratedStyledProperty(DefaultValue = true)]
    public partial bool IsXamlExpanded { get; set; }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == XamlCodeProperty || change.Property == CSharpCodeProperty)
        {
            var isCSharp = string.IsNullOrEmpty(XamlCode) && !string.IsNullOrEmpty(CSharpCode);
            Code = isCSharp ? CSharpCode : XamlCode;
            CodeLanguage = isCSharp ? CodeLanguage.CSharp : CodeLanguage.Xaml;
            PseudoClasses.Set(CSharpPseudoClass, isCSharp);
        }
    }

    /// <inheritdoc />
    protected override void OnSizeChanged(SizeChangedEventArgs eventArgs)
    {
        base.OnSizeChanged(eventArgs);

        PseudoClasses.Set(NarrowPseudoClass, eventArgs.NewSize.Width < NarrowWidth);
    }
}
