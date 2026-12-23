using System.Numerics;
using TheSingularityWorkshop.Renderer;
using TheSingularityWorkshop.Renderer.VisualizeAdapter;
using TheSingularityWorkshop.Visualize;
using TheSingularityWorkshop.Visualize.GPU;

namespace TheSingularityWorkshop.Experiences.ModelRailway.VisualizeIntegration;

/// <summary>
/// One explicit mesh/material/identity mapping supplied by the Model Railway host.
/// Numeric identities are assigned by the source/host; this adapter never hashes string IDs.
/// </summary>
public sealed record ModelRailwayVisualPart(
    string EntityKey,
    string PartKey,
    ulong EntityIdentity,
    ulong PartIdentity,
    string SemanticRole,
    ulong GeometryResourceIdentity,
    ulong MaterialResourceIdentity,
    Vector4 MaterialColorLinear,
    IReadOnlyList<float> Positions,
    IReadOnlyList<uint> Indices,
    Matrix4x4 WorldTransform,
    RendererRepresentation Representation);

/// <summary>
/// One immutable Model Railway scene revision paired with the host's current observer view.
/// </summary>
public sealed record ModelRailwayVisualScene(
    string SourceId,
    long SourceRevision,
    string SourceRevisionId,
    string CoordinateFrame,
    string SpatialUnit,
    string ObserverId,
    long ObserverRevision,
    RenderView View,
    IReadOnlyList<ModelRailwayVisualPart> Parts);

/// <summary>The validated Renderer and Visualize products created from one railway scene revision.</summary>
public sealed record ModelRailwayVisualFrame(
    RenderSceneSnapshot SceneSnapshot,
    RenderFrame RendererFrame,
    RendererVisualizerFrame VisualizerFrame,
    VisualizerResourceCatalog Resources,
    string BrowserSubmissionJson);

/// <summary>
/// Registers actual railway mesh data, creates a provenance-stamped Renderer frame,
/// resolves its Visualize resources, and exports the existing browser submission contract.
/// </summary>
/// <remarks>
/// Input resource/entity/part numeric identities are explicit host mappings. Positions and
/// indices are the current Visualize v1 geometry payload; normals and UVs are generated here
/// because the existing browser exporter transports position-only geometry. This is a bridge,
/// not a browser host or a claim that a scene has already been displayed.
/// </remarks>
public static class ModelRailwayVisualFrameFactory
{
    /// <summary>Creates and validates a complete CPU-side Visualize submission from one scene revision.</summary>
    public static ModelRailwayVisualFrame Create(ModelRailwayVisualScene scene)
    {
        ArgumentNullException.ThrowIfNull(scene);
        ArgumentException.ThrowIfNullOrWhiteSpace(scene.SourceId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(scene.SourceRevision);
        ArgumentException.ThrowIfNullOrWhiteSpace(scene.SourceRevisionId);
        ArgumentException.ThrowIfNullOrWhiteSpace(scene.CoordinateFrame);
        ArgumentException.ThrowIfNullOrWhiteSpace(scene.SpatialUnit);
        ArgumentException.ThrowIfNullOrWhiteSpace(scene.ObserverId);
        ArgumentOutOfRangeException.ThrowIfNegative(scene.ObserverRevision);
        ArgumentNullException.ThrowIfNull(scene.Parts);
        if (!scene.View.IsValid)
            throw new ArgumentException("An explicit host observer view is required.", nameof(scene));

        var resources = new VisualizerResourceCatalog();
        var rendererResources = new List<RenderSceneResource>();
        var entities = new List<RenderSceneEntity>();
        var geometryIds = new HashSet<ulong>();
        var materialColors = new Dictionary<ulong, Vector4>();
        var entityKeys = new Dictionary<ulong, string>();
        var partKeys = new HashSet<(ulong Entity, ulong Part)>();

        foreach (var part in scene.Parts)
        {
            ArgumentNullException.ThrowIfNull(part);
            ArgumentException.ThrowIfNullOrWhiteSpace(part.EntityKey);
            ArgumentException.ThrowIfNullOrWhiteSpace(part.PartKey);
            ArgumentException.ThrowIfNullOrWhiteSpace(part.SemanticRole);
            if (part.EntityIdentity == 0 || part.PartIdentity == 0 ||
                part.GeometryResourceIdentity == 0 || part.MaterialResourceIdentity == 0)
                throw new ArgumentException("Entity, part, geometry, and material identities must be explicitly assigned and non-zero.", nameof(scene));
            if (!entityKeys.TryAdd(part.EntityIdentity, part.EntityKey) &&
                !StringComparer.Ordinal.Equals(entityKeys[part.EntityIdentity], part.EntityKey))
                throw new ArgumentException("One semantic entity identity cannot name multiple source entities.", nameof(scene));
            if (!partKeys.Add((part.EntityIdentity, part.PartIdentity)))
                throw new ArgumentException("Part identities must be unique within each semantic entity.", nameof(scene));
            if (!geometryIds.Add(part.GeometryResourceIdentity))
                throw new ArgumentException("Geometry resource identities must be unique per submitted mesh part.", nameof(scene));
            ArgumentNullException.ThrowIfNull(part.Positions);
            ArgumentNullException.ThrowIfNull(part.Indices);
            var vertices = CreateVertices(part.Positions, part.Indices, part.MaterialColorLinear);
            var geometryId = new VisualizerResourceId(part.GeometryResourceIdentity);
            var materialId = new VisualizerResourceId(part.MaterialResourceIdentity);
            resources.SetGeometry(geometryId, new VisualizerGeometry(
                checked((ulong)scene.SourceRevision), vertices, part.Indices));
            rendererResources.Add(new RenderSceneResource(
                new RenderResourceId(part.GeometryResourceIdentity),
                RenderSceneResourceKind.Geometry, scene.SourceRevision));

            if (materialColors.TryGetValue(part.MaterialResourceIdentity, out var existingColor))
            {
                if (existingColor != part.MaterialColorLinear)
                    throw new ArgumentException("A shared material identity cannot carry conflicting colors in one frame.", nameof(scene));
            }
            else
            {
                materialColors.Add(part.MaterialResourceIdentity, part.MaterialColorLinear);
                resources.SetMaterial(materialId, new VisualizerMaterial(
                    checked((ulong)scene.SourceRevision), part.MaterialColorLinear));
                rendererResources.Add(new RenderSceneResource(
                    new RenderResourceId(part.MaterialResourceIdentity),
                    RenderSceneResourceKind.Material, scene.SourceRevision));
            }

            entities.Add(new RenderSceneEntity(
                new RenderEntityId(part.EntityIdentity),
                part.SemanticRole,
                part.WorldTransform,
                new RenderResourceId(part.GeometryResourceIdentity),
                new RenderResourceId(part.MaterialResourceIdentity),
                part.Indices.Count, 0, 0,
                part.Representation,
                partId: new RenderEntityPartId(part.PartIdentity)));
        }

        if (entities.Count == 0)
            throw new ArgumentException("A railway visual frame requires at least one mesh part.", nameof(scene));

        var snapshot = new RenderSceneSnapshot(
            scene.SourceId, scene.SourceRevision, scene.CoordinateFrame, scene.SpatialUnit,
            entities, rendererResources, scene.SourceRevisionId);
        var rendererFrame = snapshot.CreateFrame(scene.View, scene.ObserverId, scene.ObserverRevision);
        var adapter = new RendererFrameAdapter(new IdentityRendererResourceIdMapper());
        var visualizerFrame = adapter.AdaptWithProvenance(rendererFrame);

        // Resolve before export: a missing registration or invalid draw range fails closed.
        _ = VisualizerFrameResolver.Resolve(visualizerFrame.Frame, resources);
        var provenance = new VisualizerFrameProvenance(
            visualizerFrame.SourceId, visualizerFrame.SourceRevision, visualizerFrame.SourceRevisionId,
            visualizerFrame.ObserverId, visualizerFrame.ObserverRevision,
            visualizerFrame.CoordinateFrame, visualizerFrame.SpatialUnit);
        var submission = VisualizerFrameSubmissionExporter.Export(
            visualizerFrame.Frame, resources, provenance);

        return new ModelRailwayVisualFrame(snapshot, rendererFrame, visualizerFrame, resources, submission);
    }

    private static VisualizerVertex[] CreateVertices(
        IReadOnlyList<float> positions,
        IReadOnlyList<uint> indices,
        Vector4 color)
    {
        if (positions.Count == 0 || positions.Count % 3 != 0)
            throw new ArgumentException("Position data must contain one or more XYZ triples.", nameof(positions));
        if (indices.Count == 0 || indices.Count % 3 != 0)
            throw new ArgumentException("Index data must contain one or more triangles.", nameof(indices));
        if (!IsFinite(color))
            throw new ArgumentOutOfRangeException(nameof(color), "Material color must be finite.");

        var points = new Vector3[positions.Count / 3];
        for (var i = 0; i < points.Length; i++)
        {
            var point = new Vector3(positions[i * 3], positions[i * 3 + 1], positions[i * 3 + 2]);
            if (!IsFinite(point))
                throw new ArgumentOutOfRangeException(nameof(positions), $"Position vertex {i} is not finite.");
            points[i] = point;
        }

        var normals = new Vector3[points.Length];
        for (var i = 0; i < indices.Count; i += 3)
        {
            var a = indices[i];
            var b = indices[i + 1];
            var c = indices[i + 2];
            if (a >= points.Length || b >= points.Length || c >= points.Length)
                throw new ArgumentOutOfRangeException(nameof(indices), "Every index must reference an existing position vertex.");
            var normal = Vector3.Cross(points[(int)b] - points[(int)a], points[(int)c] - points[(int)a]);
            if (!IsFinite(normal) || normal.LengthSquared() <= 1e-20f)
                throw new ArgumentException("Degenerate triangles cannot produce a stable normal.", nameof(indices));
            normals[(int)a] += normal;
            normals[(int)b] += normal;
            normals[(int)c] += normal;
        }

        var vertices = new VisualizerVertex[points.Length];
        for (var i = 0; i < points.Length; i++)
        {
            if (normals[i].LengthSquared() <= 1e-20f)
                throw new ArgumentException($"Vertex {i} is not referenced by a non-degenerate triangle.", nameof(indices));
            vertices[i] = new VisualizerVertex(
                points[i], Vector3.Normalize(normals[i]), Vector2.Zero, Vector4.One);
        }
        return vertices;
    }

    private static bool IsFinite(Vector3 value) =>
        float.IsFinite(value.X) && float.IsFinite(value.Y) && float.IsFinite(value.Z);

    private static bool IsFinite(Vector4 value) =>
        float.IsFinite(value.X) && float.IsFinite(value.Y) &&
        float.IsFinite(value.Z) && float.IsFinite(value.W);
}
