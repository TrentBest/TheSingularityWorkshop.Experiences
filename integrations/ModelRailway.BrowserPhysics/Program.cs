using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices.JavaScript;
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


    /// <summary>Samples the projected Donner route against the Physics-owned heightfield.</summary>
    [JSExport]
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The browser-WASM host publishes without trimming; the runtime DTO graph is retained by the host.")]
    public static string DrapeTerrainRoute(string heightFieldJson, string routeSegmentJson, double surfaceOffset)
    {
        var result = TerrainRouteDrapingService.Drape(heightFieldJson, routeSegmentJson, surfaceOffset);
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
        double supplyVoltageVolts,
        double supplyCurrentLimitAmperes,
        double gradeRadians,
        double deltaTimeSeconds)
    {
        var observedAtUtc = NextTimestamp();
        var observation = ModelRailwayPhysicsObservationFactory.Advance(
            LayoutRevisionId, LayoutRevision, _sessionId, _observationRevision + 1,
            observedAtUtc, WorkshopPhysicsBuildProvenance.SourceRevision,
            Locomotive, Consist, _state,
            new HoElectricTrainStepper.ControllerCommand(throttle, brakeForceNewtons, direction),
            supplyVoltageVolts: supplyVoltageVolts,
            supplyCurrentLimitAmperes: supplyCurrentLimitAmperes,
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
