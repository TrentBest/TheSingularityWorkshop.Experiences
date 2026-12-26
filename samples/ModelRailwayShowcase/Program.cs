using System.Numerics;
using System.Text.Json;
using TheSingularityWorkshop.Experiences.ModelRailway.VisualizeIntegration;
using TheSingularityWorkshop.Renderer;

if (args.Length < 2)
    throw new ArgumentException("Usage: ModelRailwayShowcase <render-input.json> <browser-submission.json> [physics-observations.json]");

var input = JsonSerializer.Deserialize<FrameInput>(
    await File.ReadAllTextAsync(args[0]),
    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
    ?? throw new InvalidDataException("The railway render input is empty.");
if (input.Schema != "singularity.model-railway-render-input.v1")
    throw new InvalidDataException("Unsupported railway render-input schema.");

// Orthographic overhead observer: table X maps to clip X and table Z maps to clip Y.
var observerPosition = new Vector3(1.2f, 2f, 0.6f);
var view = new Matrix4x4(
    1, 0, 0, 0,
    0, 0, -1, 0,
    0, 1, 0, 0,
    -1.2f, -0.6f, 2f, 1);
var projection = new Matrix4x4(
    0.95f, 0, 0, 0,
    0, 1.8f, 0, 0,
    0, 0, 0.05f, 0,
    0, 0, 0.4f, 1);

var selectedParts = new List<ModelRailwayVisualPart>();
var selectedTierCounts = new Dictionary<string, int>(StringComparer.Ordinal)
{
    ["near"] = 0, ["mid"] = 0, ["far"] = 0
};
var selectedVehicleTiers = new Dictionary<string, string>(StringComparer.Ordinal);
foreach (var part in input.Parts)
{
    if (part.MaterialColorLinear.Length != 4 || part.WorldTransform.Length != 16)
        throw new InvalidDataException($"Part '{part.PartKey}' has invalid color or transform dimensions.");
    if (part.DetailTiers is null || part.DetailTiers.Length == 0)
        throw new InvalidDataException($"Part '{part.PartKey}' has no authored detail-tier membership.");

    var transform = new Matrix4x4(
        part.WorldTransform[0], part.WorldTransform[1], part.WorldTransform[2], part.WorldTransform[3],
        part.WorldTransform[4], part.WorldTransform[5], part.WorldTransform[6], part.WorldTransform[7],
        part.WorldTransform[8], part.WorldTransform[9], part.WorldTransform[10], part.WorldTransform[11],
        part.WorldTransform[12], part.WorldTransform[13], part.WorldTransform[14], part.WorldTransform[15]);

    RendererRepresentation representation;
    if (part.EntityKey.StartsWith("main-line-", StringComparison.Ordinal))
    {
        // Rails and sleepers are structural scene geometry and remain resident at every tier.
        representation = RendererRepresentation.Near;
        selectedTierCounts["near"]++;
    }
    else
    {
        var subjectPosition = new Vector3(
            part.WorldTransform[12], part.WorldTransform[13], part.WorldTransform[14]);
        var selection = ModelRailwayObserverDetailSelector.Select(observerPosition, subjectPosition);
        selectedVehicleTiers[part.EntityKey] = selection.DetailTier;
        if (!part.DetailTiers.Contains(selection.DetailTier, StringComparer.Ordinal))
            continue;
        representation = selection.RendererRepresentation;
        selectedTierCounts[selection.DetailTier]++;
    }

    var color = new Vector4(
        part.MaterialColorLinear[0], part.MaterialColorLinear[1],
        part.MaterialColorLinear[2], part.MaterialColorLinear[3]);
    selectedParts.Add(new ModelRailwayVisualPart(
        part.EntityKey, part.PartKey, part.EntityIdentity, part.PartIdentity,
        part.SemanticRole, part.GeometryResourceIdentity, part.MaterialResourceIdentity,
        color, part.Positions, part.Indices, transform, representation));
}
if (selectedParts.Count == 0)
    throw new InvalidDataException("Renderer observer selection produced an empty railway frame.");

var scene = new ModelRailwayVisualScene(
    input.SourceId, input.SourceRevision, input.SourceRevisionId,
    input.CoordinateFrame, input.SpatialUnit,
    input.ObserverId, input.ObserverRevision,
    new RenderView(observerPosition, view, projection),
    selectedParts);
var frame = ModelRailwayVisualFrameFactory.Create(scene);
var outputDirectory = Path.GetDirectoryName(Path.GetFullPath(args[1]));
if (!string.IsNullOrEmpty(outputDirectory)) Directory.CreateDirectory(outputDirectory);
await File.WriteAllTextAsync(args[1], frame.BrowserSubmissionJson);
Console.WriteLine($"MODEL_RAILWAY_VISUALIZE_EXPORT={Path.GetFullPath(args[1])}");
Console.WriteLine($"SOURCE={frame.RendererFrame.SourceId}@{frame.RendererFrame.SourceRevision}");
Console.WriteLine($"OBSERVER={frame.RendererFrame.ObserverId}@{frame.RendererFrame.ObserverRevision}");
Console.WriteLine($"COMMANDS={frame.RendererFrame.Commands.Count}");
Console.WriteLine($"PARTS_BY_TIER={JsonSerializer.Serialize(selectedTierCounts)}");
Console.WriteLine($"VEHICLE_TIERS={JsonSerializer.Serialize(selectedVehicleTiers)}");
Console.WriteLine("BROWSER_SUBMISSION=visualize.browser-submission.v1");

// Exercise the Physics-owned HO motor/wheel solver from the same source build
// that exports the browser scene. This produces a deterministic evidence trace;
// it does not replace the browser's interactive controller.
var locomotive = new TheSingularityWorkshop.Physics.Mechanics.HoElectricTrainStepper.LocomotiveDefinition(
    "starter-ho-electric", 0.35d, 0.004d, 12d, 0.012d, 0.012d,
    20d, 0.72d, 0.5d, 0.2d, 0.02d, 0.000002d);
var consist = new TheSingularityWorkshop.Physics.Mechanics.HoElectricTrainStepper.Consist(new[]
{
    new TheSingularityWorkshop.Physics.Mechanics.HoElectricTrainStepper.CarDefinition("boxcar-01", 0.20d, 0.02d),
    new TheSingularityWorkshop.Physics.Mechanics.HoElectricTrainStepper.CarDefinition("caboose-01", 0.15d, 0.02d),
});
var physicsState = new TheSingularityWorkshop.Physics.Mechanics.HoElectricTrainStepper.TrainState(0, 0d, 0d, 0d, 0d, 0d);
var observations = new List<TheSingularityWorkshop.Physics.Mechanics.HoElectricTrainStepper.StepObservation>();
for (var step = 0; step < 120; step++)
{
    var observation = HoElectricTrainPhysicsAdapter.Advance(
        locomotive, consist, physicsState,
        new TheSingularityWorkshop.Physics.Mechanics.HoElectricTrainStepper.ControllerCommand(0.6d, 0d, 1),
        12d, 0.5d, 0d, 1d / 60d);
    observations.Add(observation);
    physicsState = observation.State;
}
if (observations.Count != 120 || observations[^1].State.DistanceMetres <= 0d)
    throw new InvalidOperationException("The Physics-owned HO train stepper did not produce forward route progress.");
if (args.Length >= 3)
{
    var physicsPath = Path.GetFullPath(args[2]);
    Directory.CreateDirectory(Path.GetDirectoryName(physicsPath)!);
    var physicsArtifact = new
    {
        schema = "singularity.model-railway-physics-observations.v1",
        solver = "TheSingularityWorkshop.Physics.Mechanics.HoElectricTrainStepper",
        parameterSetId = observations[0].ParameterSetId,
        parameterProvenance = observations[0].ParameterProvenance,
        parameterMaturity = observations[0].ParameterMaturity.ToString(),
        fixedDeltaSeconds = 1d / 60d,
        observations
    };
    await File.WriteAllTextAsync(physicsPath, JsonSerializer.Serialize(physicsArtifact, new JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
    Console.WriteLine($"MODEL_RAILWAY_PHYSICS_TRACE={physicsPath}");
}
Console.WriteLine($"PHYSICS_STEP_COUNT={observations.Count}");
Console.WriteLine($"PHYSICS_DISTANCE_METRES={physicsState.DistanceMetres:F6}");
Console.WriteLine($"PHYSICS_SPEED_METRES_PER_SECOND={physicsState.SpeedMetresPerSecond:F6}");

internal sealed record FrameInput(
    string Schema, string SourceId, long SourceRevision, string SourceRevisionId,
    string CoordinateFrame, string SpatialUnit, string ObserverId, long ObserverRevision,
    PartInput[] Parts);

internal sealed record PartInput(
    string EntityKey, string PartKey, ulong EntityIdentity, ulong PartIdentity,
    string SemanticRole, ulong GeometryResourceIdentity, ulong MaterialResourceIdentity,
    float[] MaterialColorLinear, float[] Positions, uint[] Indices, float[] WorldTransform,
    string[] DetailTiers);
