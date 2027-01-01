using Avalonia;

namespace LookupFoundation.UI.Avalonia.Inspection;

/// <summary>
///     Creates the figures of a geometry.
/// </summary>
internal static class GeometryFigures
{
    /// <summary>
    ///     The half side of a plane through a point in relation to the length of an axis.
    /// </summary>
    /// <remarks>With this relation, the head of an axis is outside the planes.</remarks>
    private const double PlaneRatio = 1 / 1.8;

    /// <summary>
    ///     The largest distance between two points with one position in relation to the size of the geometry.
    /// </summary>
    /// <remarks>The rounding error of a coordinate is smaller, and this distance is invisible in a picture.</remarks>
    private const double ConnectionTolerance = 1e-9;

    /// <summary>
    ///     Creates the figures with the sizes of a geometry.
    /// </summary>
    /// <param name="geometry">The geometry.</param>
    /// <returns>The figures, or an empty list if the geometry contains nothing to draw.</returns>
    public static IReadOnlyList<GeometryFigure> Create(Geometry3D? geometry)
    {
        return geometry switch
        {
            BoxGeometry3D box => CreateBox(box.Minimum, box.Maximum),
            MeshGeometry3D mesh => [.. CreateMesh(SelectCorners(mesh.Positions, mesh.TriangleIndices), mesh.Extrusion)],
            SolidGeometry3D solid => CreateSolid(SelectCorners(solid.Positions, solid.TriangleIndices), SelectLines(solid.Edges), solid.Scale),
            CurveGeometry3D curve => CreateCurve(SelectLines(curve.Lines), curve.Diameter),
            PointGeometry3D point => CreatePoint(point.AxisLength),
            null => []
        };
    }

    private static Vector3D[] SelectCorners(IReadOnlyList<Vector3D> positions, IReadOnlyList<int> triangleIndices)
    {
        return [.. triangleIndices.Chunk(3).Where(triangle => triangle.Length == 3 && triangle.All(index => index >= 0 && index < positions.Count)).SelectMany(static triangle => triangle).Select(index => positions[index])];
    }

    private static Vector3D[][] SelectLines(IReadOnlyList<IReadOnlyList<Vector3D>> lines)
    {
        return [.. lines.Where(static line => line.Count > 1).Select(static line => line.ToArray())];
    }

    private static GeometryFigure[] CreateBox(Vector3D minimum, Vector3D maximum)
    {
        Vector3D[] corners =
        [
            new(minimum.X, minimum.Y, minimum.Z),
            new(maximum.X, minimum.Y, minimum.Z),
            new(maximum.X, maximum.Y, minimum.Z),
            new(minimum.X, maximum.Y, minimum.Z),
            new(minimum.X, minimum.Y, maximum.Z),
            new(maximum.X, minimum.Y, maximum.Z),
            new(maximum.X, maximum.Y, maximum.Z),
            new(minimum.X, maximum.Y, maximum.Z)
        ];

        int[] triangles =
        [
            0, 3, 2, 0, 2, 1,
            4, 5, 6, 4, 6, 7,
            0, 1, 5, 0, 5, 4,
            1, 2, 6, 1, 6, 5,
            2, 3, 7, 2, 7, 6,
            3, 0, 4, 3, 4, 7
        ];

        int[][] edges =
        [
            [0, 1, 2, 3, 0],
            [4, 5, 6, 7, 4],
            [0, 4],
            [1, 5],
            [2, 6],
            [3, 7]
        ];

        return
        [
            CreateSurface(GeometryPart.Surface, Select(triangles)),
            new EdgesFigure(GeometryPart.Edges, Array.ConvertAll(edges, Select)),
            new CornerAxesFigure(minimum, Sign: 1),
            new CornerAxesFigure(maximum, Sign: -1)
        ];

        Vector3D[] Select(int[] indices)
        {
            return Array.ConvertAll(indices, index => corners[index]);
        }
    }

    private static IEnumerable<GeometryFigure> CreateMesh(Vector3D[] corners, double extrusion)
    {
        if (corners.Length == 0)
        {
            yield break;
        }

        var normals = extrusion == 0 ? null : GetNormals(corners);
        var movedCorners = Array.ConvertAll(corners, Move);

        yield return CreateSurface(GeometryPart.Surface, movedCorners);
        yield return new TrianglesFigure(movedCorners);

        if (FindCommonNormal(corners) is { } normal)
        {
            yield return normal with { Origin = normal.Origin + normal.Direction * extrusion };
        }

        if (normals is not null)
        {
            // Lines connect the border of the moved surface with the border of the mesh
            var border = GetBorder(corners);

            yield return new EdgesFigure(GeometryPart.Mesh, [.. border, .. border.Select(edge => new[] { edge[0], Move(edge[0]) })]);
        }

        Vector3D Move(Vector3D corner)
        {
            return normals is null ? corner : corner + normals[corner] * extrusion;
        }
    }

    // The length of the cross product is proportional to the area of its triangle. A closed mesh has no common normal.
    private static NormalFigure? FindCommonNormal(Vector3D[] corners)
    {
        var normal = default(Vector3D);
        var center = default(Vector3D);
        var area = 0d;

        for (var index = 0; index < corners.Length; index += 3)
        {
            var (first, second, third) = (corners[index], corners[index + 1], corners[index + 2]);
            var product = (second - first).Cross(third - first);
            var length = product.Length;

            normal += product;
            center += (first + second + third) * (length / 3);
            area += length;
        }

        return normal.Length > area / 2 ? new NormalFigure { Origin = center * (1 / area), Direction = Vector3D.Normalize(normal) } : null;
    }

    private static Dictionary<Vector3D, Vector3D> GetNormals(Vector3D[] corners)
    {
        var normals = new Dictionary<Vector3D, Vector3D>();

        for (var index = 0; index < corners.Length; index += 3)
        {
            var normal = (corners[index + 1] - corners[index]).Cross(corners[index + 2] - corners[index]);

            foreach (var corner in corners.AsSpan(index, 3))
            {
                normals[corner] = normals.GetValueOrDefault(corner) + normal;
            }
        }

        return normals.ToDictionary(static pair => pair.Key, static pair => Vector3D.Normalize(pair.Value));
    }

    // Two triangles have a common edge in opposite directions, and an edge of the border is in one triangle
    private static Vector3D[][] GetBorder(Vector3D[] corners)
    {
        var edges = new HashSet<(Vector3D Start, Vector3D End)>();

        for (var index = 0; index < corners.Length; index++)
        {
            edges.Add((corners[index], corners[index % 3 == 2 ? index - 2 : index + 1]));
        }

        return [.. edges.Where(edge => !edges.Contains((edge.End, edge.Start))).Select(static edge => new[] { edge.Start, edge.End })];
    }

    private static GeometryFigure[] CreateSolid(Vector3D[] corners, Vector3D[][] edges, double scale)
    {
        var points = corners.Length > 0 ? corners : [.. edges.SelectMany(static edge => edge)];
        if (points.Length == 0)
        {
            return [];
        }

        var minimum = points.Aggregate(Vector3D.Min);
        var maximum = points.Aggregate(Vector3D.Max);
        var center = (minimum + maximum) * 0.5;
        var surface = new SolidSurface(corners, edges, GetTolerance(minimum, maximum));

        return
        [
            new SurfaceFigure(GeometryPart.Surface, Array.ConvertAll(corners, Move), NormalizeTones(surface.GetTones())),
            new SilhouetteFigure(Array.ConvertAll(surface.FindSilhouette(), side => Array.ConvertAll(side, Move))),
            new EdgesFigure(GeometryPart.Edges, Array.ConvertAll(edges, edge => Array.ConvertAll(edge, Move)))
        ];

        Vector3D Move(Vector3D corner)
        {
            return center + (corner - center) * scale;
        }
    }

    private static SurfaceFigure CreateSurface(GeometryPart part, Vector3D[] corners)
    {
        var tones = corners.Chunk(3).SelectMany(static triangle => Enumerable.Repeat(SurfaceLight.GetTone(triangle[0], triangle[1], triangle[2]), triangle.Length));

        return new SurfaceFigure(part, corners, NormalizeTones([.. tones]));
    }

    private static double[] NormalizeTones(double[] tones)
    {
        var lightestTone = tones.DefaultIfEmpty(1).Max();

        return Array.ConvertAll(tones, tone => tone / lightestTone);
    }

    private static GeometryFigure[] CreateCurve(Vector3D[][] lines, double? diameter)
    {
        return lines.Length == 0 ? [] : [new TubeFigure(ConnectLines(lines), diameter), new CurvesFigure(lines), new DirectionsFigure(lines)];
    }

    // A tube of separate lines has a gap on the outer side of each bend
    private static Vector3D[][] ConnectLines(Vector3D[][] lines)
    {
        var points = lines.SelectMany(static line => line).ToArray();
        var tolerance = GetTolerance(points.Aggregate(Vector3D.Min), points.Aggregate(Vector3D.Max));
        var chains = new List<List<Vector3D>>();

        foreach (var line in lines)
        {
            if (chains is [.., var chain] && !IsClosed(chain) && AreConnected(chain[^1], line[0]))
            {
                chain.AddRange(line.Skip(1));
            }
            else
            {
                chains.Add([.. line]);
            }
        }

        foreach (var chain in chains.Where(IsClosed))
        {
            chain[^1] = chain[0];
        }

        return [.. chains.Select(static chain => chain.ToArray())];

        bool IsClosed(List<Vector3D> chain)
        {
            return AreConnected(chain[^1], chain[0]);
        }

        bool AreConnected(Vector3D end, Vector3D start)
        {
            return Vector3D.Distance(end, start) <= tolerance;
        }
    }

    private static double GetTolerance(Vector3D minimum, Vector3D maximum)
    {
        return Vector3D.Distance(minimum, maximum) * ConnectionTolerance;
    }

    private static GeometryFigure[] CreatePoint(double axisLength)
    {
        var (x, y, z) = (new Vector3D(axisLength, 0, 0), new Vector3D(0, axisLength, 0), new Vector3D(0, 0, axisLength));

        return
        [
            CreatePlane(GeometryPart.XAxis, x * PlaneRatio, y * PlaneRatio),
            CreatePlane(GeometryPart.YAxis, y * PlaneRatio, z * PlaneRatio),
            CreatePlane(GeometryPart.ZAxis, z * PlaneRatio, x * PlaneRatio),
            new AxisFigure(GeometryPart.XAxis, x),
            new AxisFigure(GeometryPart.YAxis, y),
            new AxisFigure(GeometryPart.ZAxis, z)
        ];

        static SurfaceFigure CreatePlane(GeometryPart axis, Vector3D direction, Vector3D side)
        {
            var (first, second, third, fourth) = (direction + side, side - direction, -direction - side, direction - side);

            return CreateSurface(axis, [first, second, third, first, third, fourth]) with { IsPlane = true };
        }
    }
}
