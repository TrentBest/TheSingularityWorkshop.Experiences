using TheSingularityWorkshop.Renderer.VisualizeAdapter;

namespace TheSingularityWorkshop.Experiences.CapsuleClinic.VisualizeIntegration;

/// <summary>
/// Capsule Clinic's coherent scene-capture capability, preserving the Renderer snapshot and
/// its exact revision-bound Visualize resource provider as one immutable publication result.
/// </summary>
/// <remarks>
/// Hosts that render through Visualize should consume this composite capture rather than call
/// <see cref="IRenderSceneSnapshotSource.CaptureSnapshot"/> and independently recapture resources.
/// The inherited Renderer-only method remains available to hosts that need only the neutral snapshot.
/// </remarks>
public interface ICapsuleClinicRenderSceneSource : IRendererVisualizerSceneSource
{
    /// <summary>Captures the Renderer scene and its matching Visualize resources from one session revision.</summary>
    CapsuleClinicRenderSceneSnapshot CaptureScene();
}
