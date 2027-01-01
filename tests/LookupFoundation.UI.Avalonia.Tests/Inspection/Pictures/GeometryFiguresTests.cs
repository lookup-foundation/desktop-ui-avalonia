using Avalonia;
using LookupFoundation.UI.Avalonia.Inspection;
using TUnit.Assertions.Enums;

namespace LookupFoundation.UI.Avalonia.Tests.Inspection;

internal sealed class GeometryFiguresTests
{
    private const double Tolerance = 0.001;

    private static readonly MeshGeometry3D Square = new([new Vector3D(0, 0, 0), new Vector3D(300, 0, 0), new Vector3D(300, 300, 0), new Vector3D(0, 300, 0)], [0, 1, 2, 0, 2, 3]);

    [Test]
    public async Task Create_ClosedMesh_HasNoNormal()
    {
        // Arrange
        var mesh = new MeshGeometry3D([new Vector3D(0, 0, 0), new Vector3D(1, 0, 0), new Vector3D(0, 1, 0), new Vector3D(0, 0, 1)], [0, 2, 1, 0, 1, 3, 0, 3, 2, 1, 2, 3]);

        // Act
        var figures = GeometryFigures.Create(mesh);

        // Assert
        await Assert.That(figures.OfType<SurfaceFigure>()).HasSingleItem();
        await Assert.That(figures.OfType<NormalFigure>()).IsEmpty();
    }

    [Test]
    public async Task Create_OpenMesh_HasNormalInCenter()
    {
        // Act
        var normal = GeometryFigures.Create(Square).OfType<NormalFigure>().Single();

        // Assert
        await Assert.That(normal.Origin).IsEqualTo(new Vector3D(150, 150, 0));
        await Assert.That(normal.Direction).IsEqualTo(new Vector3D(0, 0, 1));
    }

    [Test]
    public async Task Create_Extrusion_MovesSurfaceAndConnectsBorder()
    {
        // Act
        var figures = GeometryFigures.Create(Square with { Extrusion = 50 });

        // Assert
        var lines = figures.OfType<EdgesFigure>().Single().Lines;

        using (Assert.Multiple())
        {
            await Assert.That(figures.OfType<SurfaceFigure>().Single().Corners).All(static corner => corner.Z is 50);
            await Assert.That(figures.OfType<NormalFigure>().Single().Origin.Z).IsEqualTo(50);
            await Assert.That(lines.Count(static line => line is [{ Z: 0 }, { Z: 0 }])).IsEqualTo(4);
            await Assert.That(lines.Count(static line => line is [{ Z: 0 }, { Z: 50 }])).IsEqualTo(4);
        }
    }

    [Test]
    public async Task Create_NoExtrusion_HasNoConnection()
    {
        // Act
        var figures = GeometryFigures.Create(Square);

        // Assert
        await Assert.That(figures.OfType<EdgesFigure>()).IsEmpty();
    }

    [Test]
    [Arguments(-1)]
    [Arguments(4)]
    public async Task Create_IndexOutsidePositions_SkipsOnlyItsTriangle(int index)
    {
        // Act
        var figures = GeometryFigures.Create(Square with { TriangleIndices = [0, 1, index, 0, 2, 3, 0, 1] });

        // Assert
        await Assert.That(figures.OfType<SurfaceFigure>().Single().Corners).IsEquivalentTo([Square.Positions[0], Square.Positions[2], Square.Positions[3]]);
    }

    [Test]
    public async Task Create_Scale_PreservesCenter()
    {
        // Arrange
        var solid = new SolidGeometry3D(Square.Positions, Square.TriangleIndices, [[new Vector3D(0, 0, 0), new Vector3D(300, 0, 0)]]) { Scale = 2 };

        // Act
        var figures = GeometryFigures.Create(solid);

        // Assert
        var corners = figures.OfType<SurfaceFigure>().Single().Corners;

        using (Assert.Multiple())
        {
            await Assert.That(corners[0]).IsEqualTo(new Vector3D(-150, -150, 0));
            await Assert.That(corners[2]).IsEqualTo(new Vector3D(450, 450, 0));
            await Assert.That(figures.OfType<EdgesFigure>().Single().Lines[0]).IsEquivalentTo([new Vector3D(-150, -150, 0), new Vector3D(450, -150, 0)]);
        }
    }

    [Test]
    public async Task Create_AxisLength_ChangesPlanesAndAxes()
    {
        // Act
        var figures = GeometryFigures.Create(new PointGeometry3D { AxisLength = 180 });

        // Assert
        var plane = figures.OfType<SurfaceFigure>().First().Corners[0];

        await Assert.That(figures.OfType<AxisFigure>().First().End).IsEqualTo(new Vector3D(180, 0, 0));
        await Assert.That(plane.X).IsEqualTo(100).Within(Tolerance);
        await Assert.That(plane.Y).IsEqualTo(100).Within(Tolerance);
    }

    [Test]
    public async Task Create_OpenChain_HasOneTubeAndEachDirection()
    {
        // Arrange
        var chain = new CurveGeometry3D([[new Vector3D(0, 0, 0), new Vector3D(900, 0, 0)], [new Vector3D(900, 0, 0), new Vector3D(900, 600, 0)], [new Vector3D(900, 600, 0), new Vector3D(0, 600, 0)]]);

        // Act
        var figures = GeometryFigures.Create(chain);

        // Assert
        var lines = figures.OfType<TubeFigure>().Single().Lines;

        await Assert.That(lines).HasSingleItem();
        await Assert.That(lines[0]).IsEquivalentTo([new Vector3D(0, 0, 0), new Vector3D(900, 0, 0), new Vector3D(900, 600, 0), new Vector3D(0, 600, 0)], CollectionOrdering.Matching);
        await Assert.That(figures.OfType<DirectionsFigure>().Single().Lines).Count().IsEqualTo(3);
    }

    [Test]
    public async Task Create_ClosedChainWithRoundingError_EndsAtItsStart()
    {
        // Arrange
        const double error = 1e-10;
        var chain = new CurveGeometry3D([[new Vector3D(0, 0, 0), new Vector3D(900, 0, 0)], [new Vector3D(900, error, 0), new Vector3D(900, 600, 0)], [new Vector3D(900, 600, error), new Vector3D(error, 0, 0)]]);

        // Act
        var figures = GeometryFigures.Create(chain);

        // Assert
        var lines = figures.OfType<TubeFigure>().Single().Lines;

        await Assert.That(lines).HasSingleItem();
        await Assert.That(lines[0]).IsEquivalentTo([new Vector3D(0, 0, 0), new Vector3D(900, 0, 0), new Vector3D(900, 600, 0), new Vector3D(0, 0, 0)], CollectionOrdering.Matching);
    }

    [Test]
    public async Task Create_SeparateCurves_HasSeparateTubes()
    {
        // Arrange
        var curves = new CurveGeometry3D([[new Vector3D(0, 0, 0), new Vector3D(900, 0, 0)], [new Vector3D(900, 1, 0), new Vector3D(900, 600, 0)]]);

        // Act
        var figures = GeometryFigures.Create(curves);

        // Assert
        await Assert.That(figures.OfType<TubeFigure>().Single().Lines).IsEquivalentTo(curves.Lines, CollectionOrdering.Matching);
    }

    [Test]
    public async Task Create_CurveAtStartOfClosedContour_HasSeparateTube()
    {
        // Arrange
        Vector3D[] contour = [new(0, 0, 0), new(900, 0, 0), new(900, 600, 0), new(0, 0, 0)];
        var curves = new CurveGeometry3D([contour, [new Vector3D(0, 0, 0), new Vector3D(0, 600, 0)]]);

        // Act
        var figures = GeometryFigures.Create(curves);

        // Assert
        await Assert.That(figures.OfType<TubeFigure>().Single().Lines).Count().IsEqualTo(2);
    }

    [Test]
    [MethodDataSource(nameof(GetEmptyGeometries))]
    public async Task Create_NoPoints_ReturnsNoFigures(Geometry3D? geometry)
    {
        // Act
        var figures = GeometryFigures.Create(geometry);

        // Assert
        await Assert.That(figures).IsEmpty();
    }

    public static IEnumerable<Func<Geometry3D?>> GetEmptyGeometries()
    {
        yield return static () => null;
        yield return static () => new MeshGeometry3D([], []);
        yield return static () => new SolidGeometry3D([], [], []);
        yield return static () => new CurveGeometry3D([]);
        yield return static () => new CurveGeometry3D([[], [new Vector3D(1, 1, 1)]]);
    }
}
