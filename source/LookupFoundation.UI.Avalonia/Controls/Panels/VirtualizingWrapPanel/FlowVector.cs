// Portions of this file derive from WPF (https://github.com/dotnet/wpf), copyright .NET Foundation and Contributors, licensed under the MIT license.
// See THIRD-PARTY-NOTICES.md in the repository root.

using Avalonia.Layout;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents a position or a size of a wrapping panel along its main axis and its cross axis.
/// </summary>
/// <remarks>
///     The items flow along the main axis until a line is full.
///     The lines stack and scroll along the cross axis.
/// </remarks>
internal struct FlowVector
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="FlowVector" /> struct from a width and a height.
    /// </summary>
    /// <param name="orientation">The orientation of the main axis.</param>
    /// <param name="width">The horizontal length.</param>
    /// <param name="height">The vertical length.</param>
    internal FlowVector(Orientation orientation, double width, double height)
    {
        Main = Cross = 0d;
        Orientation = orientation;
        Width = width;
        Height = height;
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="FlowVector" /> struct with both lengths at 0.
    /// </summary>
    /// <param name="orientation">The orientation of the main axis.</param>
    internal FlowVector(Orientation orientation)
    {
        Main = Cross = 0d;
        Orientation = orientation;
    }

    /// <summary>
    ///     The length along the axis along which the items flow before they wrap.
    /// </summary>
    internal double Main;

    /// <summary>
    ///     The length along the axis along which the lines stack and scroll.
    /// </summary>
    internal double Cross;

    /// <summary>
    ///     The orientation that maps <see cref="Main" /> and <see cref="Cross" /> to the width and the height.
    /// </summary>
    internal Orientation Orientation;

    /// <summary>
    ///     Gets a value indicating whether either length is not a number.
    /// </summary>
    /// <remarks>A length that is not a number marks an element that is not measured.</remarks>
    internal bool IsNaN => double.IsNaN(Main) || double.IsNaN(Cross);

    /// <summary>
    ///     Gets a value indicating whether both lengths are measured and greater than 0.
    /// </summary>
    internal bool HasPositiveLengths => !IsNaN && Main > 0 && Cross > 0;

    /// <summary>
    ///     Gets or sets the horizontal length.
    /// </summary>
    internal double Width
    {
        get => Orientation == Orientation.Horizontal ? Main : Cross;
        set
        {
            if (Orientation == Orientation.Horizontal)
            {
                Main = value;
            }
            else
            {
                Cross = value;
            }
        }
    }

    /// <summary>
    ///     Gets or sets the vertical length.
    /// </summary>
    internal double Height
    {
        get => Orientation == Orientation.Horizontal ? Cross : Main;
        set
        {
            if (Orientation == Orientation.Horizontal)
            {
                Cross = value;
            }
            else
            {
                Main = value;
            }
        }
    }
}
