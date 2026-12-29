namespace LookupFoundation.UI.Avalonia.Playground.ViewModels.Pages.Media;

/// <summary>
///     Contains the sizes of the pictures in the examples.
/// </summary>
[PublicAPI]
public static class PictureOptions
{
    /// <summary>
    ///     The smallest width of a picture in pixels.
    /// </summary>
    /// <remarks>At this width, the labels of a point with coordinates of up to 100 m have their space.</remarks>
    public const double MinimumWidth = 136;

    /// <summary>
    ///     The smallest width of a picture with one arrow or one shape in pixels.
    /// </summary>
    /// <remarks>In a narrower picture, the arrows cover the shape.</remarks>
    public const double MinimumShapeWidth = 90;

    /// <summary>
    ///     The height of a picture with the axes of a coordinate system or with layers in pixels.
    /// </summary>
    public const double LowHeight = 160;

    /// <summary>
    ///     The height of a picture of a shape in pixels.
    /// </summary>
    public const double ShapeHeight = 208;
}
