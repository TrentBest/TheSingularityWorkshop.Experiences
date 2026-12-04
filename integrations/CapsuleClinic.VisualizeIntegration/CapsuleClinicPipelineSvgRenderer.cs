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
        CancellationToken cancellationToken = default) =>
        RenderCoreAsync(
            CapsuleClinicRenderFrameFactory.Create(snapshot).Frame,
            CapsuleClinicRenderFrameFactory.Create(snapshot).ResourceCatalog,
            CapsuleClinicRenderFrameFactory.Create(snapshot).CommandCount,
            cancellationToken);

    /// <summary>Produces one SVG document from a session-issued revision and its exact snapshot.</summary>
    public static Task<string> RenderAsync(
        CapsuleClinicPresentationSnapshot presentationSnapshot,
        CancellationToken cancellationToken = default)
    {
        var presentation = CapsuleClinicRenderFrameFactory.Create(presentationSnapshot);
        return RenderCoreAsync(presentation.Frame, presentation.ResourceCatalog, presentation.CommandCount, cancellationToken);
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
