using System.Runtime.InteropServices.JavaScript;
using System.Text.Json;
using TheSingularityWorkshop.Physics.Mechanics;

/// <summary>
/// Browser-callable boundary around the Physics-owned HO electric locomotive solver.
/// The browser supplies controller intent; this class never accepts a position or speed.
/// </summary>
public static class ModelRailwayPhysicsRuntime
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private static readonly HoElectricTrainStepper.LocomotiveDefinition Locomotive = new(
        "starter-diesel-01",
        0.35d,
        0.004d,
        12d,
        0.012d,
        0.012d,
        20d,
        0.72d,
        0.5d,
        0.2d,
        0.02d,
        0.000002d);

    private static readonly HoElectricTrainStepper.Consist Consist = new(new[]
    {
        new HoElectricTrainStepper.CarDefinition("starter-boxcar-01", 0.20d, 0.02d),
        new HoElectricTrainStepper.CarDefinition("starter-caboose-01", 0.15d, 0.02d)
    });

    private static HoElectricTrainStepper.TrainState _state = InitialState;

    private static HoElectricTrainStepper.TrainState InitialState =>
        new(0, 0d, 0d, 0d, 0d, 0d);

    /// <summary>Restores the deterministic initial locomotive and consist state.</summary>
    [JSExport]
    public static string Reset()
    {
        _state = InitialState;
        return GetState();
    }

    /// <summary>Returns the current Physics-owned longitudinal train state as JSON.</summary>
    [JSExport]
    public static string GetState() => JsonSerializer.Serialize(_state, JsonOptions);

    /// <summary>
    /// Advances one fixed Physics step from controller intent and authored track conditions.
    /// No speed, position, or route coordinate is accepted from the browser.
    /// </summary>
    [JSExport]
    public static string Advance(
        double throttle,
        double brakeForceNewtons,
        int direction,
        double gradeRadians,
        double deltaTimeSeconds)
    {
        var observation = HoElectricTrainStepper.Advance(
            Locomotive,
            Consist,
            _state,
            new HoElectricTrainStepper.ControllerCommand(throttle, brakeForceNewtons, direction),
            supplyVoltageVolts: 12d,
            supplyCurrentLimitAmperes: 0.5d,
            gradeRadians: gradeRadians,
            deltaTimeSeconds: deltaTimeSeconds);

        _state = observation.State;
        return JsonSerializer.Serialize(observation, JsonOptions);
    }
}

/// <summary>WebAssembly entry point; JavaScript starts the exported Physics API.</summary>
internal static class Program
{
    public static void Main()
    {
    }
}