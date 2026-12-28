using System.Text.Json;
using System.Text.Json.Nodes;
using TheSingularityWorkshop.Experiences.ModelRailway.PhysicsIntegration;
using Xunit;

namespace TheSingularityWorkshop.Experiences.ModelRailway.PhysicsIntegration.Tests;

public sealed class TerrainRouteDrapingServiceTests
{
    private static string ReadFixture(string fileName)
        => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", fileName));

    [Fact]
    public void RealDonnerRouteIsSampledAgainstThePhysicsHeightField()
    {
        var heightFieldJson = ReadFixture("donner-summit-heightfield.v1.json");
        var routeSegmentJson = ReadFixture("donner-summit-route-segment.v1.json");

        var result = TerrainRouteDrapingService.Drape(
            heightFieldJson,
            routeSegmentJson,
            surfaceOffset: 0.5d);

        Assert.Equal("experiences.model-railway-terrain-draped-route.v1", result.Schema);
        Assert.Equal("donner-summit-3dep-dem", result.TerrainTileId);
        Assert.Equal("sacramento-ogden-up-freight-candidate", result.RouteId);
        Assert.Equal("EPSG:26910", result.CoordinateReferenceSystem);
        Assert.StartsWith("UNVERIFIED:", result.VerticalDatum);
        Assert.False(result.VerticalDatumVerified);
        Assert.Equal("metre", result.LinearUnit);
        Assert.Equal("up", result.PositiveVerticalDirection);
        Assert.Equal(0.5d, result.SurfaceOffset);
        Assert.Equal(75, result.SourceVertexCount);
        Assert.Equal(182, result.SampledVertexCount);
        Assert.InRange(Math.Abs(result.MaximumHorizontalStep - 42.27832194393042d), 0d, 1e-9);
        Assert.InRange(Math.Abs(result.HorizontalLength - 5680.552043452497d), 0d, 0.01d);
        Assert.Equal(new[] { 335515, 337941, 328707, 344850 }, result.SourceFraArcIds);

        using var heightDocument = JsonDocument.Parse(heightFieldJson);
        var grid = heightDocument.RootElement.GetProperty("heightField");
        var bounds = grid.GetProperty("sampleBounds");
        var minX = bounds.GetProperty("minX").GetDouble();
        var minY = bounds.GetProperty("minY").GetDouble();
        var maxX = bounds.GetProperty("maxX").GetDouble();
        var maxY = bounds.GetProperty("maxY").GetDouble();
        var minElevation = grid.GetProperty("minElevationMetres").GetDouble();
        var maxElevation = grid.GetProperty("maxElevationMetres").GetDouble();

        Assert.All(result.Points, point =>
        {
            Assert.InRange(point.X, minX, maxX);
            Assert.InRange(point.Y, minY, maxY);
            Assert.InRange(point.TerrainElevation, minElevation, maxElevation);
            Assert.InRange(
                Math.Abs(point.OffsetSurfaceElevation - point.TerrainElevation - 0.5d),
                0d,
                1e-9);
        });
    }

    [Fact]
    public void RealFloat32DonnerRasterDrapesRouteAtNativeExportPixelSpacing()
    {
        var heightFieldJson = ReadFixture("donner-summit-heightfield.v2.json");
        var routeSegmentJson = ReadFixture("donner-summit-route-segment.v1.json");

        var result = TerrainRouteDrapingService.Drape(
            heightFieldJson,
            routeSegmentJson,
            surfaceOffset: 0d);

        Assert.Equal("experiences.model-railway-terrain-draped-route.v1", result.Schema);
        Assert.Equal("donner-summit-3dep-dem", result.TerrainTileId);
        Assert.Equal("sacramento-ogden-up-freight-candidate", result.RouteId);
        Assert.Equal("EPSG:26910", result.CoordinateReferenceSystem);
        Assert.StartsWith("UNVERIFIED:", result.VerticalDatum);
        Assert.False(result.VerticalDatumVerified);
        Assert.Equal("metre", result.LinearUnit);
        Assert.Equal("unknown", result.VerticalUnit);
        Assert.Equal("unverified-up", result.PositiveVerticalDirection);
        Assert.Equal(75, result.SourceVertexCount);
        Assert.Equal(1125, result.SampledVertexCount);
        Assert.InRange(Math.Abs(result.MaximumHorizontalStep - 5.212395856101011d), 0d, 1e-9);
        Assert.InRange(Math.Abs(result.HorizontalLength - 5680.552043452497d), 0d, 0.01d);
        Assert.InRange(result.MinimumTerrainElevation, 1814d, 2520d);
        Assert.InRange(result.MaximumTerrainElevation, 1814d, 2521d);
        Assert.All(result.Points, point =>
        {
            Assert.True(double.IsFinite(point.TerrainElevation));
            Assert.Equal(point.TerrainElevation, point.OffsetSurfaceElevation);
        });
    }

    [Fact]
    public void RejectsRouteWhenProjectedCoordinateFrameDoesNotMatchPhysicsHeightField()
    {
        var heightFieldJson = ReadFixture("donner-summit-heightfield.v1.json");
        using var routeDocument = JsonDocument.Parse(ReadFixture("donner-summit-route-segment.v1.json"));
        var route = JsonNode.Parse(routeDocument.RootElement.GetRawText())!.AsObject();
        route["coordinateReferenceSystem"] = "EPSG:4326";

        Assert.Throws<InvalidDataException>(() =>
            TerrainRouteDrapingService.Drape(
                heightFieldJson,
                route.ToJsonString(),
                surfaceOffset: 0d));
    }
}
