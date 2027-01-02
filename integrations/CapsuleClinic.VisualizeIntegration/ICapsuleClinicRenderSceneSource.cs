using TheSingularityWorkshop.Renderer;

namespace TheSingularityWorkshop.Experiences.CapsuleClinic.VisualizeIntegration;

/// <summary>
/// Exposes a Capsule Clinic session capture as one immutable Renderer scene snapshot
/// paired with the exact Visualize resources required to render that snapshot.
/// </summary>
/// <remarks>
/// The inherited snapshot-only method remains available to generic Renderer hosts.
/// Capsule Clinic-aware hosts should use <see cref="CaptureScene"/> so the scene
/// and its revision-bound resource provider are obtained from the same capture.
/// </remarks>
public interface ICapsuleClinicRenderSceneSource : IRenderSceneSnapshotSource
{
    /// <summary>Captures a Renderer scene and its matching resources from one source revision.</summary>
    CapsuleClinicRenderSceneSnapshot CaptureScene();
}
