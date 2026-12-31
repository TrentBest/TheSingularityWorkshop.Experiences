using TheSingularityWorkshop.Renderer;
using TheSingularityWorkshop.Visualize;

namespace TheSingularityWorkshop.Experiences.CapsuleClinic.VisualizeIntegration;

/// <summary>
/// Restricts resource resolution to the exact resource identities, kinds, and source revision
/// declared by one immutable Renderer scene snapshot.
/// </summary>
/// <remarks>
/// The wrapped provider is deliberately not exposed. Callers receive only this read-only
/// boundary, so later catalog replacement/removal cannot be performed through the scene result.
/// </remarks>
internal sealed class CapsuleClinicRevisionBoundResourceProvider : IVisualizerResourceProvider
{
    private readonly IVisualizerResourceProvider _inner;
    private readonly Dictionary<VisualizerResourceId, RenderSceneResourceKind> _resources;

    public CapsuleClinicRevisionBoundResourceProvider(
        RenderSceneSnapshot snapshot,
        IVisualizerResourceProvider inner)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(inner);

        _inner = inner;
        _resources = new Dictionary<VisualizerResourceId, RenderSceneResourceKind>();
        foreach (var resource in snapshot.Resources)
        {
            if (resource.SourceRevision != snapshot.SourceRevision)
                throw new ArgumentException(
                    $"Resource {resource.Id.Value} belongs to source revision {resource.SourceRevision}, not snapshot revision {snapshot.SourceRevision}.",
                    nameof(snapshot));

            var id = new VisualizerResourceId(resource.Id.Value);
            if (!_resources.TryAdd(id, resource.Kind))
                throw new ArgumentException($"Resource {resource.Id.Value} is declared more than once.", nameof(snapshot));
        }

        foreach (var entity in snapshot.Entities)
        {
            Require(entity.Geometry, RenderSceneResourceKind.Geometry, nameof(snapshot));
            Require(entity.Material, RenderSceneResourceKind.Material, nameof(snapshot));
            if (entity.Instances.IsValid)
                Require(entity.Instances, RenderSceneResourceKind.InstanceData, nameof(snapshot));
        }
    }

    public bool TryGetGeometry(VisualizerResourceId id, out VisualizerGeometry? geometry)
    {
        geometry = null;
        return IsDeclared(id, RenderSceneResourceKind.Geometry) &&
            _inner.TryGetGeometry(id, out geometry) && geometry is not null;
    }

    public bool TryGetMaterial(VisualizerResourceId id, out VisualizerMaterial? material)
    {
        material = null;
        return IsDeclared(id, RenderSceneResourceKind.Material) &&
            _inner.TryGetMaterial(id, out material) && material is not null;
    }

    public bool TryGetInstances(VisualizerResourceId id, out VisualizerInstanceBuffer? instances)
    {
        instances = null;
        return IsDeclared(id, RenderSceneResourceKind.InstanceData) &&
            _inner.TryGetInstances(id, out instances) && instances is not null;
    }

    private bool IsDeclared(VisualizerResourceId id, RenderSceneResourceKind kind) =>
        id.IsValid && _resources.TryGetValue(id, out var declaredKind) && declaredKind == kind;

    private void Require(RenderResourceId id, RenderSceneResourceKind kind, string parameterName)
    {
        var visualizerId = new VisualizerResourceId(id.Value);
        if (!IsDeclared(visualizerId, kind))
            throw new ArgumentException(
                $"Scene entity resource {id.Value} is not declared as {kind} at this snapshot revision.",
                parameterName);
    }
}
