using System.Numerics;
using System.Text.Json;
using TheSingularityWorkshop.Experiences.ModelRailway.VisualizeIntegration;
using TheSingularityWorkshop.Renderer;

if (args.Length < 2)
    throw new ArgumentException("Usage: ModelRailwayShowcase <render-input.json> <browser-submission.json>");

var input = JsonSerializer.Deserialize<FrameInput>(
    await File.ReadAllTextAsync(args[0]),
    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
    ?? throw new InvalidDataException("The railway render input is empty.");
if (input.Schema != "singularity.model-railway-render-input.v1")
    throw new InvalidDataException("Unsupported railway render-input schema.");

var parts = input.Parts.Select(part =>
{
    if (part.MaterialColorLinear.Length != 4 || part.WorldTransform.Length != 16)
        throw new InvalidDataException($"Part '{part.PartKey}' has invalid color or transform dimensions.");
    var color = new Vector4(
        part.MaterialColorLinear[0], part.MaterialColorLinear[1],
        part.MaterialColorLinear[2], part.MaterialColorLinear[3]);
    var transform = new Matrix4x4(
        part.WorldTransform[0], part.WorldTransform[1], part.WorldTransform[2], part.WorldTransform[3],
        part.WorldTransform[4], part.WorldTransform[5], part.WorldTransform[6], part.WorldTransform[7],
        part.WorldTransform[8], part.WorldTransform[9], part.WorldTransform[10], part.WorldTransform[11],
        part.WorldTransform[12], part.WorldTransform[13], part.WorldTransform[14], part.WorldTransform[15]);
    return new ModelRailwayVisualPart(
        part.EntityKey, part.PartKey, part.EntityIdentity, part.PartIdentity,
        part.SemanticRole, part.GeometryResourceIdentity, part.MaterialResourceIdentity,
        color, part.Positions, part.Indices, transform, RendererRepresentation.Near);
}).ToArray();

// Orthographic overhead projection: table X maps to clip X and table Z maps to clip Y.
// The browser host retains the same view while the train's source-owned poses change.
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
var scene = new ModelRailwayVisualScene(
    input.SourceId, input.SourceRevision, input.SourceRevisionId,
    input.CoordinateFrame, input.SpatialUnit,
    input.ObserverId, input.ObserverRevision,
    new RenderView(new Vector3(1.2f, 2f, 0.6f), view, projection),
    parts);
var frame = ModelRailwayVisualFrameFactory.Create(scene);
var outputDirectory = Path.GetDirectoryName(Path.GetFullPath(args[1]));
if (!string.IsNullOrEmpty(outputDirectory)) Directory.CreateDirectory(outputDirectory);
await File.WriteAllTextAsync(args[1], frame.BrowserSubmissionJson);
Console.WriteLine($"MODEL_RAILWAY_VISUALIZE_EXPORT={Path.GetFullPath(args[1])}");
Console.WriteLine($"SOURCE={frame.RendererFrame.SourceId}@{frame.RendererFrame.SourceRevision}");
Console.WriteLine($"COMMANDS={frame.RendererFrame.Commands.Count}");
Console.WriteLine("BROWSER_SUBMISSION=visualize.browser-submission.v1");

internal sealed record FrameInput(
    string Schema, string SourceId, long SourceRevision, string SourceRevisionId,
    string CoordinateFrame, string SpatialUnit, string ObserverId, long ObserverRevision,
    PartInput[] Parts);

internal sealed record PartInput(
    string EntityKey, string PartKey, ulong EntityIdentity, ulong PartIdentity,
    string SemanticRole, ulong GeometryResourceIdentity, ulong MaterialResourceIdentity,
    float[] MaterialColorLinear, float[] Positions, uint[] Indices, float[] WorldTransform);
