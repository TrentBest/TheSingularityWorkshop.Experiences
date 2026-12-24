using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.InteropServices.JavaScript;
using System.Text.Json;
using System.Runtime.Versioning;
using TheSingularityWorkshop.Experiences.ModelRailway.VisualizeIntegration;
using TheSingularityWorkshop.Renderer;

/// <summary>
/// Browser-callable bridge from the complete authored railway scene to the real
/// Renderer observer policy and Visualize submission factory.
/// </summary>
[SupportedOSPlatform("browser")]
public static partial class ModelRailwayRendererRuntime
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    [JSExport]
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The browser-WASM host publishes without trimming; the authored input DTO graph is retained by the host.")]
    public static string RebuildFrame(string authoredSceneJson, string observerJson)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(authoredSceneJson);
        ArgumentException.ThrowIfNullOrWhiteSpace(observerJson);

        var input = JsonSerializer.Deserialize<FrameInput>(authoredSceneJson, JsonOptions)
            ?? throw new InvalidDataException("The authored railway scene is empty.");
        if (input.Schema != "singularity.model-railway-render-input.v1")
            throw new InvalidDataException("Unsupported railway render-input schema.");

        var observer = JsonSerializer.Deserialize<ObserverInput>(observerJson, JsonOptions)
            ?? throw new InvalidDataException("The observer sample is empty.");
        if (observer.Position.Length != 3 || observer.View.Length != 16 || observer.Projection.Length != 16)
            throw new InvalidDataException("Observer position and matrices have invalid dimensions.");

        var position = new Vector3(observer.Position[0], observer.Position[1], observer.Position[2]);
        var view = Matrix(observer.View);
        var projection = Matrix(observer.Projection);
        var candidates = input.Parts.Select(part =>
        {
            if (part.MaterialColorLinear.Length != 4 || part.WorldTransform.Length != 16 ||
                part.DetailTiers is null || part.DetailTiers.Length == 0)
                throw new InvalidDataException($"Part '{part.PartKey}' has invalid color, transform, or detail tiers.");

            var visualPart = new ModelRailwayVisualPart(
                part.EntityKey, part.PartKey, part.EntityIdentity, part.PartIdentity,
                part.SemanticRole, part.GeometryResourceIdentity, part.MaterialResourceIdentity,
                new Vector4(part.MaterialColorLinear[0], part.MaterialColorLinear[1],
                    part.MaterialColorLinear[2], part.MaterialColorLinear[3]),
                part.Positions, part.Indices, Matrix(part.WorldTransform), RendererRepresentation.Near);
            return new ModelRailwayVisualPartCandidate(visualPart, part.DetailTiers);
        }).ToArray();

        var source = new ModelRailwayVisualScene(
            input.SourceId, input.SourceRevision, input.SourceRevisionId,
            input.CoordinateFrame, input.SpatialUnit, input.ObserverId, input.ObserverRevision,
            new RenderView(position, view, projection), candidates.Select(item => item.Part).ToArray());

        var result = ModelRailwayObserverFrameProducer.Create(
            source, position, view, projection, observer.ObserverRevision, candidates);

        return JsonSerializer.Serialize(new
        {
            schema = "singularity.model-railway-observer-frame.v1",
            browserSubmissionJson = result.Frame.BrowserSubmissionJson,
            sourceId = result.Frame.RendererFrame.SourceId,
            sourceRevision = result.Frame.RendererFrame.SourceRevision,
            observerId = result.Frame.RendererFrame.ObserverId,
            observerRevision = result.Frame.RendererFrame.ObserverRevision,
            decisions = result.Decisions
        }, JsonOptions);
    }

    private static Matrix4x4 Matrix(float[] values)
    {
        if (values.Length != 16 || values.Any(value => !float.IsFinite(value)))
            throw new InvalidDataException("A matrix must contain sixteen finite values.");
        return new Matrix4x4(
            values[0], values[1], values[2], values[3],
            values[4], values[5], values[6], values[7],
            values[8], values[9], values[10], values[11],
            values[12], values[13], values[14], values[15]);
    }

    private sealed record FrameInput(
        string Schema, string SourceId, long SourceRevision, string SourceRevisionId,
        string CoordinateFrame, string SpatialUnit, string ObserverId, long ObserverRevision,
        PartInput[] Parts);

    private sealed record PartInput(
        string EntityKey, string PartKey, ulong EntityIdentity, ulong PartIdentity,
        string SemanticRole, ulong GeometryResourceIdentity, ulong MaterialResourceIdentity,
        float[] MaterialColorLinear, float[] Positions, uint[] Indices, float[] WorldTransform,
        string[] DetailTiers);

    private sealed record ObserverInput(
        long ObserverRevision, float[] Position, float[] View, float[] Projection);
}
