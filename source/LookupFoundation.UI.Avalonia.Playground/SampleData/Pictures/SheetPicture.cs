using Avalonia;

namespace LookupFoundation.UI.Avalonia.Playground.SampleData;

/// <summary>
///     Represents a sheet with the text below its picture.
/// </summary>
/// <param name="Name">The text below the picture.</param>
/// <param name="SheetSize">The size of the sheet in millimeters.</param>
/// <param name="Viewports">The positions and the sizes of the viewports in millimeters.</param>
[PublicAPI]
public sealed record SheetPicture(string Name, Size SheetSize, IReadOnlyList<Rect> Viewports);
