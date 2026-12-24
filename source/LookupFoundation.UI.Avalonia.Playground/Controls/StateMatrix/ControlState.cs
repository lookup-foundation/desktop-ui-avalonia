namespace LookupFoundation.UI.Avalonia.Playground.Controls;

/// <summary>
///     Determines the interaction state a column of a <see cref="StateMatrix" /> shows.
/// </summary>
public enum ControlState
{
    /// <summary>
    ///     Shows the control without interaction.
    /// </summary>
    Rest,

    /// <summary>
    ///     Shows the control under the pointer, with the <c>:pointerover</c> pseudo-class.
    /// </summary>
    PointerOver,

    /// <summary>
    ///     Shows the control pressed, with the <c>:pointerover</c> and <c>:pressed</c> pseudo-classes.
    /// </summary>
    Pressed,

    /// <summary>
    ///     Shows the control focused from the keyboard, with the <c>:focus</c> and <c>:focus-visible</c> pseudo-classes and the focus visual of the theme.
    /// </summary>
    Focused,

    /// <summary>
    ///     Shows the control disabled.
    /// </summary>
    Disabled
}
