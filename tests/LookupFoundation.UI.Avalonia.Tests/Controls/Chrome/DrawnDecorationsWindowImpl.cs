using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Avalonia.Controls;
using Avalonia.Controls.Platform;
using Avalonia.Platform;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

/// <summary>
///     Represents a headless window implementation that asks the window to draw its title bar and caption buttons, as a platform without a native title bar does.
/// </summary>
/// <remarks>
///     <para>
///         The headless platform draws no decorations.
///         The proxy forwards every member to a headless window implementation, except the members that request the drawn title bar.
///     </para>
///     <para>
///         The proxy extends the client area when the window requests it, as a platform with a drawn title bar does.
///         The window then draws the caption buttons in the decoration layers beside its content.
///     </para>
/// </remarks>
[SuppressMessage("ReSharper", "ClassCanBeSealed.Global", Justification = "DispatchProxy creates the proxy as a type derived from this class.")]
internal class DrawnDecorationsWindowImpl : DispatchProxy
{
    /// <summary>
    ///     The value of <c>PlatformRequestedDrawnDecoration.TitleBar</c>.
    /// </summary>
    private const int TitleBarDecoration = 8;

    private IWindowImpl _headlessImpl = null!;
    private Action<bool>? _extendClientAreaToDecorationsChanged;
    private bool _isClientAreaExtended;

    /// <summary>
    ///     Creates a window that draws its own title bar and caption buttons on the headless platform.
    /// </summary>
    /// <returns>The window, not shown yet.</returns>
    public static Window CreateWindow()
    {
        var impl = Create(typeof(IWindowImpl), typeof(DrawnDecorationsWindowImpl));

        // The headless platform creates a window implementation only through the unstable PlatformManager.
#pragma warning disable CS0618
        ((DrawnDecorationsWindowImpl)impl)._headlessImpl = PlatformManager.CreateWindow();
#pragma warning restore CS0618

        return new Window((IWindowImpl)impl);
    }

    /// <inheritdoc />
    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        ArgumentNullException.ThrowIfNull(targetMethod);

        switch (targetMethod.Name)
        {
            case "get_NeedsManagedDecorations":
                return true;
            case "get_RequestedDrawnDecorations":
                return Enum.ToObject(targetMethod.ReturnType, TitleBarDecoration);
            case "get_IsClientAreaExtendedToDecorations":
                return _isClientAreaExtended;
            case "set_ExtendClientAreaToDecorationsChanged":
                _extendClientAreaToDecorationsChanged = (Action<bool>?)args![0];
                break;
            case "SetExtendClientAreaToDecorationsHint":
                _isClientAreaExtended = (bool)args![0]!;
                _extendClientAreaToDecorationsChanged?.Invoke(_isClientAreaExtended);
                return null;
        }

        try
        {
            return targetMethod.Invoke(_headlessImpl, args);
        }
        catch (TargetInvocationException exception) when (exception.InnerException is not null)
        {
            throw exception.InnerException;
        }
    }
}
