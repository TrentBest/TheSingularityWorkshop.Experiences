using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;
using System.IO.Compression;
using System.Runtime.InteropServices.JavaScript;
using System.Security.Cryptography;
using System.Runtime.Versioning;
using System.Text.Json;
using TheSingularityWorkshop.Experiences.ModelRailway.PhysicsIntegration;
using TheSingularityWorkshop.Experiences.ModelRailway.BrowserPhysics;
using TheSingularityWorkshop.Physics.Mechanics;
using TheSingularityWorkshop.Physics.Geology;


/// <summary>
/// Browser-callable boundary around the Experience-owned immutable observation factory.
/// The browser supplies controller intent; Physics owns integrated motion and state.
/// </summary>
[SupportedOSPlatform("browser")]
public static partial class ModelRailwayPhysicsRuntime
{
    private const string LayoutRevisionId = "starter-ho-oval:1";
    private const long LayoutRevision = 1;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private static readonly HoElectricTrainStepper.LocomotiveDefinition Locomotive = new(
        "starter-diesel-01", 0.35d, 0.004d, 12d, 0.012d, 0.012d,
        20d, 0.72d, 0.5d, 0.2d, 0.02d, 0.000002d);

    private static readonly HoElectricTrainStepper.Consist Consist = new(new[]
    {
        new HoElectricTrainStepper.CarDefinition("starter-boxcar-01", 0.20d, 0.02d),
        new HoElectricTrainStepper.CarDefinition("starter-caboose-01", 0.15d, 0.02d)
    });

    private static HoElectricTrainStepper.TrainState _state = InitialState;
    private static ModelRailwayPhysicsObservation? _previousObservation;
    private static string _sessionId = Guid.NewGuid().ToString("N");
    private static long _observationRevision;
    private static DateTimeOffset _lastObservedAtUtc = DateTimeOffset.MinValue;

    private static HoElectricTrainStepper.TrainState InitialState =>
        new(0, 0d, 0d, 0d, 0d, 0d);

    private static object StateView(HoElectricTrainStepper.TrainState state) => new
    {
        stepIndex = state.StepIndex,
        elapsedTimeSeconds = state.ElapsedTimeSeconds,
        distanceMetres = state.DistanceMetres,
        speedMetresPerSecond = state.SpeedMetresPerSecond,
        motorAngularVelocityRadiansPerSecond = state.MotorAngularVelocityRadiansPerSecond,
        electricalEnergyConsumedJoules = state.ElectricalEnergyConsumedJoules
    };

    private static DateTimeOffset NextTimestamp()
    {
        var now = DateTimeOffset.UtcNow;
        return now > _lastObservedAtUtc ? now : _lastObservedAtUtc.AddTicks(1);
    }

    private static object Envelope(ModelRailwayPhysicsObservation observation) => new
    {
        schema = "singularity.model-railway-browser-physics-envelope.v1",
        state = StateView(_state),
        observation
    };

    /// <summary>Starts a new provenance lineage and restores the deterministic initial state.</summary>
    [JSExport]
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The browser-WASM host publishes without trimming; the runtime DTO graph is retained by the host.")]
    public static string Reset()
    {
        _state = InitialState;
        _previousObservation = null;
        _sessionId = Guid.NewGuid().ToString("N");
        _observationRevision = 0;
        _lastObservedAtUtc = DateTimeOffset.MinValue;
        return GetState();
    }

    /// <summary>Returns the current Physics-owned longitudinal train state as JSON.</summary>
    [JSExport]
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The browser-WASM host publishes without trimming; the runtime DTO graph is retained by the host.")]
    public static string GetState() => JsonSerializer.Serialize(StateView(_state), JsonOptions);

    /// <summary>Returns the current immutable Experience observation, or null before the first step.</summary>
    [JSExport]
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The browser-WASM host publishes without trimming; the runtime DTO graph is retained by the host.")]
    public static string GetObservation() => JsonSerializer.Serialize(_previousObservation, JsonOptions);


    /// <summary>
    /// Samples the projected Donner infrastructure trace against the Physics-owned heightfield.
    /// The returned Z/elevation is terrain surface elevation, not surveyed rail elevation.
    /// </summary>
    [JSExport]
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The browser-WASM host publishes without trimming; the runtime DTO graph is retained by the host.")]
    public static string DrapeTerrainRoute(
        string heightFieldJson,
        string routeSegmentJson,
        double surfaceOffset)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(heightFieldJson);
        ArgumentException.ThrowIfNullOrWhiteSpace(routeSegmentJson);

        using var heightDocument = JsonDocument.Parse(heightFieldJson);
        using var routeDocument = JsonDocument.Parse(routeSegmentJson);
        var heightRoot = heightDocument.RootElement;
        var routeRoot = routeDocument.RootElement;
        if (heightRoot.GetProperty("schema").GetString() != "physics.terrain-heightfield-source-sample.v1")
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
        var expectedBytes = checked(width * height * sizeof(ushort));
        if (raw.Length != expectedBytes)
            throw new InvalidDataException("Decoded Physics terrain heightfield byte count does not match its dimensions.");

        var baseElevation = grid.GetProperty("baseElevationMetres").GetDouble();
        var quantization = grid.GetProperty("quantizationMetres").GetDouble();
        var elevations = new double[checked(width * height)];
        for (var index = 0; index < elevations.Length; index++)
        {
            var quantized = BinaryPrimitives.ReadUInt16LittleEndian(
                raw.AsSpan(index * sizeof(ushort), sizeof(ushort)));
            elevations[index] = baseElevation + (quantized * quantization);
        }

        var field = new TerrainHeightField2D(
            width,
            height,
            grid.GetProperty("cellWidth").GetDouble(),
            grid.GetProperty("cellHeight").GetDouble(),
            grid.GetProperty("originX").GetDouble(),
            grid.GetProperty("originY").GetDouble(),
            grid.GetProperty("coordinateFrameId").GetString()!,
            grid.GetProperty("verticalDatum").GetString()!,
            grid.GetProperty("linearUnit").GetString()!,
            grid.GetProperty("positiveVerticalDirection").GetString()!,
            elevations);

        var routeFrame = routeRoot.GetProperty("coordinateReferenceSystem").GetString();
        var routeBounds = routeRoot.GetProperty("terrainBounds");
        var sampleBounds = grid.GetProperty("sampleBounds");
        static bool Near(double left, double right) => Math.Abs(left - right) <= 1e-6;
        if (!string.Equals(routeFrame, field.CoordinateFrameId, StringComparison.Ordinal)
            || routeRoot.GetProperty("terrainBoundsKind").GetString() != "heightfield-sample-centre-domain"
            || !Near(routeBounds.GetProperty("minX").GetDouble(), sampleBounds.GetProperty("minX").GetDouble())
            || !Near(routeBounds.GetProperty("minY").GetDouble(), sampleBounds.GetProperty("minY").GetDouble())
            || !Near(routeBounds.GetProperty("maxX").GetDouble(), sampleBounds.GetProperty("maxX").GetDouble())
            || !Near(routeBounds.GetProperty("maxY").GetDouble(), sampleBounds.GetProperty("maxY").GetDouble()))
        {
            throw new InvalidDataException("Projected route frame/bounds do not match the Physics heightfield sample domain.");
        }

        var coordinates = routeRoot.GetProperty("geometry").GetProperty("coordinates");
        var routePoints = new List<TerrainPolylineVertex2D>();
        foreach (var line in coordinates.EnumerateArray())
        {
            TerrainPolylineVertex2D? first = null;
            foreach (var point in line.EnumerateArray())
            {
                if (point.ValueKind != JsonValueKind.Array || point.GetArrayLength() != 2)
                    throw new InvalidDataException("Projected route contains an invalid 2D point.");
                var vertex = new TerrainPolylineVertex2D(
                    point[0].GetDouble(),
                    point[1].GetDouble());
                first ??= vertex;
                if (routePoints.Count == 0)
                {
                    routePoints.Add(vertex);
                    continue;
                }
                var previous = routePoints[^1];
                var distance = Math.Sqrt(
                    ((vertex.X - previous.X) * (vertex.X - previous.X))
                    + ((vertex.Y - previous.Y) * (vertex.Y - previous.Y)));
                if (distance <= 1e-6)
                    continue;
                if (first == vertex && distance > 0.05)
                    throw new InvalidDataException("Projected route MultiLineString parts are not connected in route order.");
                routePoints.Add(vertex);
            }
        }
        if (routePoints.Count < 2)
            throw new InvalidDataException("Projected Donner route overlay contains fewer than two unique points.");

        var maximumHorizontalStep = Math.Min(field.CellWidth, field.CellHeight) / 2d;
        var draped = TerrainPolylineDraper.Drape(
            field,
            routePoints,
            coordinateFrameId: routeFrame!,
            surfaceOffset: surfaceOffset,
            requireVerifiedVerticalDatum: false,
            maximumHorizontalStep: maximumHorizontalStep);

        var result = new
        {
            schema = "experiences.model-railway-terrain-draped-route.v1",
            terrainTileId = routeRoot.GetProperty("terrainTileId").GetString(),
            routeId = routeRoot.GetProperty("routeId").GetString(),
            sourceRouteMeasureStartKm = routeRoot.GetProperty("routeMeasureStartKm").GetDouble(),
            sourceRouteMeasureEndKm = routeRoot.GetProperty("routeMeasureEndKm").GetDouble(),
            coordinateReferenceSystem = draped.CoordinateFrameId,
            verticalDatum = draped.VerticalDatum,
            verticalDatumVerified = draped.IsVerticalDatumVerified,
            linearUnit = draped.LinearUnit,
            positiveVerticalDirection = draped.PositiveVerticalDirection,
            surfaceOffset = draped.SurfaceOffset,
            sourceVertexCount = draped.SourceVertexCount,
            sampledVertexCount = draped.Vertices.Count,
            maximumHorizontalStep = draped.MaximumHorizontalStep,
            horizontalLength = draped.HorizontalLength,
            minimumTerrainElevation = draped.MinimumTerrainElevation,
            maximumTerrainElevation = draped.MaximumTerrainElevation,
            sourceFraArcIds = routeRoot.GetProperty("trackEdges").EnumerateArray()
                .Select(edge => edge.GetProperty("fraArcId").GetInt32()).ToArray(),
            points = draped.Vertices.Select(point => new
            {
                x = point.X,
                y = point.Y,
                horizontalMeasure = point.HorizontalMeasure,
                terrainElevation = point.TerrainElevation,
                surfaceElevation = point.OffsetSurfaceElevation
            }).ToArray()
        };
        return JsonSerializer.Serialize(result, JsonOptions);
    }

    /// <summary>
    /// Advances exactly one Physics step through the immutable Experience observation factory.
    /// No speed, position, or route coordinate is accepted from the browser.
    /// </summary>
    [JSExport]
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The browser-WASM host publishes without trimming; the runtime DTO graph is retained by the host.")]
    public static string Advance(
        double throttle,
        double brakeForceNewtons,
        int direction,
        double gradeRadians,
        double deltaTimeSeconds)
    {
        var observedAtUtc = NextTimestamp();
        var observation = ModelRailwayPhysicsObservationFactory.Advance(
            LayoutRevisionId, LayoutRevision, _sessionId, _observationRevision + 1,
            observedAtUtc, WorkshopPhysicsBuildProvenance.SourceRevision,
            Locomotive, Consist, _state,
            new HoElectricTrainStepper.ControllerCommand(throttle, brakeForceNewtons, direction),
            supplyVoltageVolts: 12d,
            supplyCurrentLimitAmperes: 0.5d,
            localGradeRadians: gradeRadians,
            deltaTimeSeconds: deltaTimeSeconds,
            previousObservation: _previousObservation);

        _state = new HoElectricTrainStepper.TrainState(
            observation.StepIndex,
            observation.ElapsedTimeSeconds,
            observation.IntegratedRouteDistanceMetres,
            observation.SignedSpeedMetresPerSecond,
            observation.MotorAngularVelocityRadiansPerSecond,
            observation.ElectricalEnergyConsumedJoules);
        _previousObservation = observation;
        _observationRevision = observation.ObservationRevision;
        _lastObservedAtUtc = observation.ObservedAtUtc;
        return JsonSerializer.Serialize(Envelope(observation), JsonOptions);
    }
}

/// <summary>WebAssembly entry point; JavaScript starts the exported Physics API.</summary>
internal static class Program
{
    public static void Main()
    {
    }
}
