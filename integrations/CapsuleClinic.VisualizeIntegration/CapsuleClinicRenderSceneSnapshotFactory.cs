using System.Numerics;
using TheSingularityWorkshop.Experiences.CapsuleClinic;
using TheSingularityWorkshop.Renderer;
using TheSingularityWorkshop.Renderer.VisualizeAdapter;
using TheSingularityWorkshop.Visualize;

namespace TheSingularityWorkshop.Experiences.CapsuleClinic.VisualizeIntegration;

/// <summary>Builds a source-owned Renderer scene snapshot and matching Visualize resources from one captured session revision.</summary>
/// <remarks>This is a domain-to-scene projection. It does not evaluate gameplay, choose host observer state, or own browser lifecycle.</remarks>
public static class CapsuleClinicRenderSceneSnapshotFactory
{
    private static readonly RenderResourceId[] GeometryResources =
    [
        new(1), new(7), new(8), new(9), new(10)
    ];

    private static readonly RenderResourceId[] MaterialResources =
    [
        new(2), new(3), new(4), new(5), new(6)
    ];

    /// <summary>Creates the immutable Renderer snapshot and resource provider from the same session-issued presentation capture.</summary>
    public static CapsuleClinicRenderSceneSnapshot Create(CapsuleClinicPresentationSnapshot presentationSnapshot)
    {
        ArgumentNullException.ThrowIfNull(presentationSnapshot);
        if (presentationSnapshot.SourceRevision <= 0)
            throw new ArgumentOutOfRangeException(nameof(presentationSnapshot), "Source revisions must be non-zero.");

        var presentation = CapsuleClinicRenderFrameFactory.Create(presentationSnapshot);
        var entities = presentation.Frame.Commands.Select(command =>
        {
            if (!command.Entity.IsValid)
                throw new InvalidOperationException("Every Capsule Clinic scene command must have a stable semantic entity identity.");
            if (string.IsNullOrWhiteSpace(command.SemanticRole))
                throw new InvalidOperationException("Every Capsule Clinic scene command must declare its semantic role.");

            return new RenderSceneEntity(
                command.Entity,
                command.SemanticRole,
                command.WorldTransform,
                command.Geometry,
                command.Material,
                command.IndexCount,
                command.FirstIndex,
                command.BaseVertex,
                command.Representation,
                command.Instances,
                command.InstanceCount,
                command.FirstInstance,
                command.PartId);
        }).ToArray();

        var resources = GeometryResources
            .Select(id => new RenderSceneResource(id, RenderSceneResourceKind.Geometry, presentationSnapshot.SourceRevision))
            .Concat(MaterialResources.Select(id =>
                new RenderSceneResource(id, RenderSceneResourceKind.Material, presentationSnapshot.SourceRevision)))
            .ToArray();

        var source = presentationSnapshot.Snapshot;
        if (presentationSnapshot.SourceId is not null && string.IsNullOrWhiteSpace(presentationSnapshot.SourceId))
            throw new ArgumentException("A source identity cannot be empty or whitespace.", nameof(presentationSnapshot));
        var sourceId = presentationSnapshot.SourceId ?? $"capsule-clinic-local-session/{source.LocalPlayerId}";
        var sceneSnapshot = new RenderSceneSnapshot(
            sourceId,
            presentationSnapshot.SourceRevision,
            "capsule-clinic-arena",
            "board-cell",
            entities,
            resources);

        var resourceProvider = new CapsuleClinicRevisionBoundResourceProvider(
            sceneSnapshot,
            presentation.ResourceCatalog);
        return new CapsuleClinicRenderSceneSnapshot(sceneSnapshot, resourceProvider, presentation.Frame);
    }

    /// <summary>Exports the captured scene with observer identity/revision supplied by the host.</summary>
    public static string Export(
        CapsuleClinicPresentationSnapshot presentationSnapshot,
        RenderView view,
        string observerId,
        long observerRevision)
    {
        var scene = Create(presentationSnapshot);
        scene.ResourceProvider.EnsureMatches(scene.Snapshot);
        var capture = new RendererVisualizerSceneCapture(scene.Snapshot, scene.ResourceProvider);
        return RendererFrameSubmissionExporter.ExportPresentation(
            capture,
            view,
            observerId,
            observerRevision);
    }
}

/// <summary>A source-owned scene snapshot, its revision-bound resources, and its ordered Renderer frame.</summary>
public sealed record CapsuleClinicRenderSceneSnapshot(
    RenderSceneSnapshot Snapshot,
    CapsuleClinicRevisionBoundResourceProvider ResourceProvider,
    RenderFrame Frame);
