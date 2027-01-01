using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using LookupFoundation.UI.Avalonia.Inspection;

namespace LookupFoundation.UI.Avalonia.NativeAot.Views;

/// <summary>
///     Represents the view that shows the icons, the thumbnail, and the drawings of values and shapes.
/// </summary>
public sealed partial class MediaView : UserControl
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="MediaView" /> class.
    /// </summary>
    public MediaView()
    {
        InitializeComponent();

        Vector3D[] corners = [new(0, 0, 0), new(4000, 0, 0), new(4000, 3000, 0), new(0, 0, 2000)];
        int[] triangleIndices = [0, 2, 1, 0, 1, 3, 1, 2, 3, 2, 0, 3];
        Vector3D[] border = [corners[0], corners[1], corners[2], corners[0]];

        Outline.Loops = [new OutlineLoop([[corners[0], corners[1]], [corners[1], corners[2]], [corners[2], corners[0]]])];
        Sheet.Viewports = [new Rect(20, 20, 380, 554), new Rect(420, 20, 401, 554)];
        MaterialLayers.Layers = [new MaterialLayer(100, Colors.Moccasin), new MaterialLayer(120, Colors.Firebrick), new MaterialLayer(1, null), new MaterialLayer(200, Colors.Silver)];
        Geometries.ItemsSource = new Geometry3D[]
        {
            new BoxGeometry3D { Minimum = corners[0], Maximum = new Vector3D(4000, 3000, 2000) },
            new MeshGeometry3D(corners, triangleIndices),
            new SolidGeometry3D(corners, triangleIndices, [border, [corners[0], corners[3]], [corners[1], corners[3]], [corners[2], corners[3]]]),
            new CurveGeometry3D([border]),
            new PointGeometry3D()
        };
    }
}
