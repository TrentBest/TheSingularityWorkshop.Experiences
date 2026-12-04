using TheSingularityWorkshop.Experiences.CapsuleClinic;
using TheSingularityWorkshop.Renderer.VisualizeAdapter;
using TheSingularityWorkshop.Visualize;
using TheSingularityWorkshop.Visualize.GuiSvg;

namespace TheSingularityWorkshop.Experiences.CapsuleClinic.VisualizeIntegration;

/// <summary>Renders an authoritative Capsule Clinic snapshot through Renderer, Visualize, and GUI.SVG.</summary>
public static class CapsuleClinicPipelineSvgRenderer
{
    /// <summary>Produces one SVG document from the supplied authoritative snapshot.</summary>
    public static Task<string> RenderAsync(
        CapsuleArenaSnapshot snapshot,
        CancellationToken cancellationToken = default)
    {
        var presentation = CapsuleClinicRenderFrameFactory.Create(snapshot);
        return RenderCoreAsync(presentation.Frame, presentation.ResourceCatalog, presentation.CommandCount, cancellationToken);
    }

    /// <summary>Produces one SVG document from a session-issued revision and its exact snapshot.</summary>
    public static Task<string> RenderAsync(
        CapsuleClinicPresentationSnapshot presentationSnapshot,
        CancellationToken cancellationToken = default)
    {
        var presentation = CapsuleClinicRenderFrameFactory.Create(presentationSnapshot);
        return RenderCoreAsync(presentation.Frame, presentation.ResourceCatalog, presentation.CommandCount, cancellationToken);
    }

    /// <summary>
    /// Produces one SVG document through a revision-checked coarse-to-detailed handoff.
    /// Observer revision 1 denotes the browser's fixed, complete four-pane arena viewport.
    /// </summary>
    public static Task<string> RenderWithHandoffAsync(
        CapsuleClinicPresentationSnapshot presentationSnapshot,
        long observerRevision,
        CancellationToken cancellationToken = default)
    {
        var startedAt = DateTimeOffset.UtcNow;
        var handoff = new CapsuleClinicRepresentationHandoff(
            presentationSnapshot, observerRevision, startedAt);

        // Frame preparation is synchronous in this CPU/SVG integration. The current coarse
        // frame remains selected until the bucket accepts the detailed frame and the handoff
        // validates the exact source and fixed-view revisions.
        if (handoff.CompleteDetailedPreparation(
            DateTimeOffset.UtcNow,
            coversObserverView: handoff.FixedArenaViewportCoverageEstablished))
            handoff.TryCommit(presentationSnapshot.SourceRevision, observerRevision);

        return RenderHandoffAsync(handoff, cancellationToken);
    }

    /// <summary>Renders the representation currently selected by a completed or pending handoff.</summary>
    public static Task<string> RenderHandoffAsync(
        CapsuleClinicRepresentationHandoff handoff,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(handoff);
        return RenderCoreAsync(
            handoff.CurrentFrame,
            handoff.CurrentResourceCatalog,
            handoff.CurrentCommandCount,
            cancellationToken);
    }

    /// <summary>Produces one SVG document from the coarse semantic representation of a session snapshot.</summary>
    public static Task<string> RenderCoarseAsync(
        CapsuleClinicPresentationSnapshot presentationSnapshot,
        CancellationToken cancellationToken = default)
    {
        var presentation = CapsuleClinicCoarseFrameFactory.Create(presentationSnapshot);
        return RenderCoreAsync(presentation.Frame, presentation.ResourceCatalog, presentation.CommandCount, cancellationToken);
    }

    private static async Task<string> RenderCoreAsync(
        TheSingularityWorkshop.Renderer.RenderFrame frame,
        VisualizerResourceCatalog resourceCatalog,
        int expectedDrawCount,
        CancellationToken cancellationToken)
    {
        var adaptedFrame = new RendererFrameAdapter().Adapt(frame);
        string? svg = null;
        await using var visualizer = new Visualizer(
            new GuiSvgVisualizerBackend(document => svg = document,
                sceneLabel: "Capsule Clinic arena rendered through Renderer, Visualize, and GUI.SVG"),
            resourceCatalog);
        var result = await visualizer.RenderAsync(adaptedFrame, cancellationToken);
        if (result.SubmittedDrawCount != expectedDrawCount)
            throw new InvalidOperationException(
                $"Expected {expectedDrawCount} submitted draws; got {result.SubmittedDrawCount}.");
        return svg ?? throw new InvalidOperationException("GUI.SVG did not produce a document.");
    }
}
