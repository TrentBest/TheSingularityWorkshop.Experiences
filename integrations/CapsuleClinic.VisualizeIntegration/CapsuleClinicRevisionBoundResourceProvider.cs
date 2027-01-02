using TheSingularityWorkshop.Renderer;
using TheSingularityWorkshop.Renderer.VisualizeAdapter;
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
public sealed class CapsuleClinicRevisionBoundResourceProvider : IVisualizerResourceProvider, IRendererVisualizerSceneResourceRevision
{
    private readonly RenderSceneSnapshot _snapshot;
    private readonly IVisualizerResourceProvider _inner;
    private readonly Dictionary<VisualizerResourceId, RenderSceneResourceKind> _resources;

    /// <summary>Creates a provider restricted to the supplied snapshot's declared resources.</summary>
    /// <param name="snapshot">The immutable scene snapshot defining allowed resources.</param>
    /// <param name="inner">The backing resource provider, retained behind this boundary.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    /// <exception cref="ArgumentException">A resource declaration is duplicated, has a different source revision, or is referenced with the wrong kind.</exception>
    public CapsuleClinicRevisionBoundResourceProvider(
        RenderSceneSnapshot snapshot,
        IVisualizerResourceProvider inner)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(inner);

        _snapshot = snapshot;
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

    /// <summary>The source identity for this provider's exact scene snapshot.</summary>
    public string SourceId => _snapshot.SourceId;

    /// <summary>The source revision for this provider's exact scene snapshot.</summary>
    public long SourceRevision => _snapshot.SourceRevision;

    /// <summary>Rejects any scene other than the exact immutable snapshot paired with this provider.</summary>
    public void EnsureMatches(RenderSceneSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (!ReferenceEquals(snapshot, _snapshot))
            throw new ArgumentException(
                "The resource provider is bound to a different Capsule Clinic scene snapshot.",
                nameof(snapshot));
    }

    /// <inheritdoc />
    public bool TryGetGeometry(VisualizerResourceId id, out VisualizerGeometry? geometry)
    {
        geometry = null;
        return IsDeclared(id, RenderSceneResourceKind.Geometry) &&
            _inner.TryGetGeometry(id, out geometry) && geometry is not null;
    }

    /// <summary>Resolves a declared material resource from the backing provider.</summary>
    /// <param name="id">The resource identity declared by this snapshot.</param>
    /// <param name="material">Receives the material when the identity and resource kind are valid.</param>
    /// <returns><see langword="true"/> when the declared material resolves; otherwise <see langword="false"/>.</returns>
    public bool TryGetMaterial(VisualizerResourceId id, out VisualizerMaterial? material)
    {
        material = null;
        return IsDeclared(id, RenderSceneResourceKind.Material) &&
            _inner.TryGetMaterial(id, out material) && material is not null;
    }

    /// <summary>Resolves a declared instance-data resource from the backing provider.</summary>
    /// <param name="id">The resource identity declared by this snapshot.</param>
    /// <param name="instances">Receives the instance buffer when the identity and resource kind are valid.</param>
    /// <returns><see langword="true"/> when the declared instance data resolves; otherwise <see langword="false"/>.</returns>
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
