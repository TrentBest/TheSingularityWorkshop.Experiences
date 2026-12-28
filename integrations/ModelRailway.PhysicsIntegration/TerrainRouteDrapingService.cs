using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using TheSingularityWorkshop.Physics.Geology;

namespace TheSingularityWorkshop.Experiences.ModelRailway.PhysicsIntegration;

/// <summary>Serializable result of sampling a projected route trace against a terrain height field.</summary>
/// <param name="Schema">Stable result schema identifier.</param>
/// <param name="TerrainTileId">Identity of the sampled terrain tile.</param>
/// <param name="RouteId">Source geographic route identity.</param>
/// <param name="SourceRouteMeasureStartKm">Start measure on the full source route.</param>
/// <param name="SourceRouteMeasureEndKm">End measure on the full source route.</param>
/// <param name="CoordinateReferenceSystem">Horizontal coordinate reference system of the returned points.</param>
/// <param name="VerticalDatum">Source vertical datum label.</param>
/// <param name="VerticalDatumVerified">Whether the source vertical datum is verified.</param>
/// <param name="LinearUnit">Horizontal coordinate unit.</param>
/// <param name="VerticalUnit">Vertical elevation unit, which may be explicitly unknown.</param>
/// <param name="PositiveVerticalDirection">Direction represented by increasing elevation.</param>
/// <param name="SurfaceOffset">Display-only offset applied to sampled terrain elevation.</param>
/// <param name="SourceVertexCount">Number of unique source route vertices before densification.</param>
/// <param name="SampledVertexCount">Number of terrain samples after densification.</param>
/// <param name="MaximumHorizontalStep">Maximum requested spacing between terrain samples.</param>
/// <param name="HorizontalLength">Horizontal length of the clipped route trace.</param>
/// <param name="MinimumTerrainElevation">Minimum sampled terrain elevation.</param>
/// <param name="MaximumTerrainElevation">Maximum sampled terrain elevation.</param>
/// <param name="SourceFraArcIds">Source FRA NARN edge identifiers.</param>
/// <param name="Points">Terrain-sampled route points.</param>
public sealed record TerrainRouteDrapingResult(
    string Schema,
    string TerrainTileId,
    string RouteId,
    double SourceRouteMeasureStartKm,
    double SourceRouteMeasureEndKm,
    string CoordinateReferenceSystem,
    string VerticalDatum,
    bool VerticalDatumVerified,
    string LinearUnit,
    string VerticalUnit,
    string PositiveVerticalDirection,
    double SurfaceOffset,
    int SourceVertexCount,
    int SampledVertexCount,
    double MaximumHorizontalStep,
    double HorizontalLength,
    double MinimumTerrainElevation,
    double MaximumTerrainElevation,
    IReadOnlyList<int> SourceFraArcIds,
    IReadOnlyList<TerrainDrapedPolylineVertex> Points);

/// <summary>
/// Loads the source-derived Donner heightfield and projected FRA route trace, then delegates
/// elevation sampling to the Physics-owned TerrainPolylineDraper.
/// </summary>
public static class TerrainRouteDrapingService
{
    /// <summary>Validates, loads and terrain-samples a projected route segment.</summary>
    /// <param name="heightFieldJson">Serialized Physics-owned terrain heightfield fixture.</param>
    /// <param name="routeSegmentJson">Serialized projected route segment in the same horizontal frame.</param>
    /// <param name="surfaceOffset">Optional display offset along the positive vertical direction.</param>
    /// <returns>Terrain-draped route points with source coordinate and vertical-datum provenance.</returns>
    public static TerrainRouteDrapingResult Drape(
        string heightFieldJson,
        string routeSegmentJson,
        double surfaceOffset)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(heightFieldJson);
        ArgumentException.ThrowIfNullOrWhiteSpace(routeSegmentJson);
        if (!double.IsFinite(surfaceOffset))
            throw new ArgumentOutOfRangeException(nameof(surfaceOffset));

        using var heightDocument = JsonDocument.Parse(heightFieldJson);
        using var routeDocument = JsonDocument.Parse(routeSegmentJson);
        var heightRoot = heightDocument.RootElement;
        var routeRoot = routeDocument.RootElement;
        var heightSchema = heightRoot.GetProperty("schema").GetString();
        if (heightSchema is not ("physics.terrain-heightfield-source-sample.v1" or "physics.terrain-heightfield-source-sample.v2"))
            throw new InvalidDataException("Unsupported Physics terrain heightfield fixture schema.");
        if (routeRoot.GetProperty("schema").GetString() != "fsm-rest.model-railway-projected-route-segment.v1")
            throw new InvalidDataException("Unsupported projected route segment schema.");

        var grid = heightRoot.GetProperty("heightField");
        var width = grid.GetProperty("width").GetInt32();
        var height = grid.GetProperty("height").GetInt32();
        var compressed = Convert.FromBase64String(grid.GetProperty("dataBase64").GetString()!);
        var expectedHash = grid.GetProperty("dataSha256").GetString();
        var actualHash = Convert.ToHexString(SHA256.HashData(compressed)).ToLowerInvariant();
        if (!string.Equals(actualHash, expectedHash, StringComparison.Ordinal))
            throw new InvalidDataException("Physics terrain heightfield payload SHA-256 does not match its manifest.");

        byte[] raw;
        using (var compressedStream = new MemoryStream(compressed))
        using (var zlib = new ZLibStream(compressedStream, CompressionMode.Decompress))
        using (var decodedStream = new MemoryStream())
        {
            zlib.CopyTo(decodedStream);
            raw = decodedStream.ToArray();
        }

        var sampleCount = checked(width * height);
        var elevations = new double[sampleCount];
        var encoding = grid.GetProperty("encoding").GetString();
        if (encoding == "zlib-base64-u16le" && heightSchema == "physics.terrain-heightfield-source-sample.v1")
        {
            if (raw.Length != checked(sampleCount * sizeof(ushort)))
                throw new InvalidDataException("Decoded Physics UInt16 heightfield byte count does not match its dimensions.");
            var baseElevation = grid.GetProperty("baseElevationMetres").GetDouble();
            var quantization = grid.GetProperty("quantizationMetres").GetDouble();
            for (var index = 0; index < elevations.Length; index++)
            {
                var quantized = BinaryPrimitives.ReadUInt16LittleEndian(
                    raw.AsSpan(index * sizeof(ushort), sizeof(ushort)));
                elevations[index] = baseElevation + (quantized * quantization);
            }
        }
        else if (encoding == "zlib-base64-f32le" && heightSchema == "physics.terrain-heightfield-source-sample.v2")
        {
            if (raw.Length != checked(sampleCount * sizeof(float)))
                throw new InvalidDataException("Decoded Physics Float32 heightfield byte count does not match its dimensions.");
            for (var index = 0; index < elevations.Length; index++)
            {
                var bits = BinaryPrimitives.ReadInt32LittleEndian(
                    raw.AsSpan(index * sizeof(float), sizeof(float)));
                var value = BitConverter.Int32BitsToSingle(bits);
                if (!float.IsFinite(value))
                    throw new InvalidDataException($"Physics Float32 heightfield sample {index} is non-finite.");
                elevations[index] = value;
            }
        }
        else
        {
            throw new InvalidDataException($"Heightfield schema '{heightSchema}' does not support encoding '{encoding}'.");
        }

        var linearUnit = grid.GetProperty("linearUnit").GetString()!;
        var verticalUnit = grid.TryGetProperty("verticalUnit", out var verticalUnitElement)
            ? verticalUnitElement.GetString()
            : linearUnit;
        if (string.IsNullOrWhiteSpace(verticalUnit))
            throw new InvalidDataException("Physics terrain heightfield vertical unit must be explicit; use 'unknown' when metadata is absent.");

        var field = new TerrainHeightField2D(
            width,
            height,
            grid.GetProperty("cellWidth").GetDouble(),
            grid.GetProperty("cellHeight").GetDouble(),
            grid.GetProperty("originX").GetDouble(),
            grid.GetProperty("originY").GetDouble(),
            grid.GetProperty("coordinateFrameId").GetString()!,
            grid.GetProperty("verticalDatum").GetString()!,
            linearUnit,
            grid.GetProperty("positiveVerticalDirection").GetString()!,
            elevations,
            verticalUnit);

        var tileId = heightRoot.GetProperty("tileId").GetString()!;
        var routeTileId = routeRoot.GetProperty("terrainTileId").GetString()!;
        var routeFrame = routeRoot.GetProperty("coordinateReferenceSystem").GetString()!;
        var routeBounds = routeRoot.GetProperty("terrainBounds");
        var sampleBounds = grid.GetProperty("sampleBounds");
        static bool Near(double left, double right) => Math.Abs(left - right) <= 1e-6;
        var fieldMaxX = field.OriginX + ((field.Width - 1) * field.CellWidth);
        var fieldMaxY = field.OriginY + ((field.Height - 1) * field.CellHeight);
        if (routeTileId != tileId
            || routeFrame != field.CoordinateFrameId
            || routeRoot.GetProperty("terrainBoundsKind").GetString() != "heightfield-sample-centre-domain"
            || !Near(sampleBounds.GetProperty("minX").GetDouble(), field.OriginX)
            || !Near(sampleBounds.GetProperty("minY").GetDouble(), field.OriginY)
            || !Near(sampleBounds.GetProperty("maxX").GetDouble(), fieldMaxX)
            || !Near(sampleBounds.GetProperty("maxY").GetDouble(), fieldMaxY)
            || routeBounds.GetProperty("minX").GetDouble() < field.OriginX - 1e-6
            || routeBounds.GetProperty("minY").GetDouble() < field.OriginY - 1e-6
            || routeBounds.GetProperty("maxX").GetDouble() > fieldMaxX + 1e-6
            || routeBounds.GetProperty("maxY").GetDouble() > fieldMaxY + 1e-6)
        {
            throw new InvalidDataException("Projected route frame/bounds do not match the Physics heightfield sample-centre domain.");
        }

        var trackEdges = routeRoot.GetProperty("trackEdges");
        var trackEdgeCount = routeRoot.GetProperty("trackEdgeCount").GetInt32();
        if (trackEdges.GetArrayLength() != trackEdgeCount)
            throw new InvalidDataException("Projected route edge count does not match its source edge records.");
        var arcIds = new List<int>(trackEdgeCount);
        foreach (var edge in trackEdges.EnumerateArray())
        {
            if (edge.GetProperty("rightOfWayOwner1").GetString() != "UP"
                || edge.GetProperty("candidateEligibility").GetString() != "primary-owner-up")
                throw new InvalidDataException("Projected freight route overlay contains a non-UP primary-owner edge.");
            arcIds.Add(edge.GetProperty("fraArcId").GetInt32());
        }

        var coordinates = routeRoot.GetProperty("geometry").GetProperty("coordinates");
        var routePoints = new List<TerrainPolylineVertex2D>();
        foreach (var line in coordinates.EnumerateArray())
        {
            if (line.GetArrayLength() < 2)
                throw new InvalidDataException("Projected route contains a line with fewer than two vertices.");
            var isFirstPoint = true;
            foreach (var point in line.EnumerateArray())
            {
                if (point.ValueKind != JsonValueKind.Array || point.GetArrayLength() != 2)
                    throw new InvalidDataException("Projected route contains an invalid 2D point.");
                var vertex = new TerrainPolylineVertex2D(point[0].GetDouble(), point[1].GetDouble());
                if (routePoints.Count == 0)
                {
                    routePoints.Add(vertex);
                    isFirstPoint = false;
                    continue;
                }

                var previous = routePoints[^1];
                var dx = vertex.X - previous.X;
                var dy = vertex.Y - previous.Y;
                var distance = Math.Sqrt((dx * dx) + (dy * dy));
                if (isFirstPoint && distance > 0.05)
                    throw new InvalidDataException("Projected route MultiLineString parts are not connected in route order.");
                if (distance > 1e-6)
                    routePoints.Add(vertex);
                isFirstPoint = false;
            }
        }
        if (routePoints.Count < 2)
            throw new InvalidDataException("Projected Donner route overlay contains fewer than two unique points.");

        var maximumHorizontalStep = Math.Min(field.CellWidth, field.CellHeight) / 2d;
        var draped = TerrainPolylineDraper.Drape(
            field,
            routePoints,
            coordinateFrameId: routeFrame,
            surfaceOffset: surfaceOffset,
            requireVerifiedVerticalDatum: false,
            maximumHorizontalStep: maximumHorizontalStep);

        return new TerrainRouteDrapingResult(
            "experiences.model-railway-terrain-draped-route.v1",
            tileId,
            routeRoot.GetProperty("routeId").GetString()!,
            routeRoot.GetProperty("routeMeasureStartKm").GetDouble(),
            routeRoot.GetProperty("routeMeasureEndKm").GetDouble(),
            draped.CoordinateFrameId,
            draped.VerticalDatum,
            draped.IsVerticalDatumVerified,
            draped.LinearUnit,
            draped.VerticalUnit,
            draped.PositiveVerticalDirection,
            draped.SurfaceOffset,
            draped.SourceVertexCount,
            draped.Vertices.Count,
            draped.MaximumHorizontalStep,
            draped.HorizontalLength,
            draped.MinimumTerrainElevation,
            draped.MaximumTerrainElevation,
            Array.AsReadOnly(arcIds.ToArray()),
            draped.Vertices);
    }
}
