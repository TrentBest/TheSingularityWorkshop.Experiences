using TheSingularityWorkshop.Experiences.CapsuleClinic;
using TheSingularityWorkshop.MicroBundleDomain;
using TheSingularityWorkshop.Renderer;
using TheSingularityWorkshop.Renderer.VisualizeAdapter;

namespace TheSingularityWorkshop.Experiences.CapsuleClinic.VisualizeIntegration;

/// <summary>
/// Experience-owned MicroBundle capability that exposes one authoritative Capsule Clinic session
/// as a Renderer scene source discoverable by a host's composed RuntimeAssembly.
/// </summary>
/// <remarks>
/// The caller owns the supplied session lifetime. This bundle neither fabricates scene identity
/// nor advances gameplay; each capture delegates to the session's immutable presentation snapshot.
/// Hosts that need Visualize payloads should use <see cref="CaptureScene"/> to keep the resource
/// provider and Renderer snapshot tied to the exact same source revision.
/// </remarks>
public sealed class CapsuleClinicRenderSceneMicroBundle : IMicroBundle, ICapsuleClinicRenderSceneSource
{
    /// <summary>Stable MicroBundle identifier reserved for the Capsule Clinic Renderer source.</summary>
    public const ulong BundleId = 3420;

    /// <summary>Stable capability provider identifier.</summary>
    public const string ProviderId = "workshop-experiences.capsule-clinic.render-scene";

    /// <summary>Version of the immutable Renderer scene-source capability supplied by this bundle.</summary>
    public const string ProviderContractVersion = "1.0";

    private readonly CapsuleClinicLocalSession _session;

    /// <summary>Creates a provider over an already-authoritative Capsule Clinic local session.</summary>
    public CapsuleClinicRenderSceneMicroBundle(CapsuleClinicLocalSession session)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));
        Descriptor = new MicroBundleDescriptor(
            BundleId,
            "0.1.0-alpha.1",
            providers: [new MicroBundleProvider(ProviderId, ProviderContractVersion)]);
    }

    /// <summary>Gets the immutable MicroBundle descriptor.</summary>
    public MicroBundleDescriptor Descriptor { get; }

    /// <summary>Gets the stable numeric MicroBundle identifier.</summary>
    public ulong Id => Descriptor.Id;

    /// <summary>Gets the declared MicroBundle dependencies.</summary>
    public IReadOnlyList<MicroBundleDependencyRequest> Dependencies => [];

    /// <summary>Validates the host load context; the session is supplied by the Experience host.</summary>
    public void Load(IMicroBundleLoadContext context) => ArgumentNullException.ThrowIfNull(context);

    /// <summary>This source has no host arbitration behavior and therefore declines arbitration.</summary>
    public bool Arbitrate(IMicroBundleArbitrationContext context, int roundIndex)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentOutOfRangeException.ThrowIfNegative(roundIndex);
        return false;
    }

    /// <summary>Captures one session-issued immutable presentation snapshot as a Renderer scene snapshot.</summary>
    public RenderSceneSnapshot CaptureSnapshot() => CaptureScene().Snapshot;

    /// <summary>Captures one shared-contract scene and resource publication from one session revision.</summary>
    public RendererVisualizerSceneCapture CapturePresentation()
    {
        var scene = CaptureScene();
        scene.ResourceProvider.EnsureMatches(scene.Snapshot);
        return new RendererVisualizerSceneCapture(scene.Snapshot, scene.ResourceProvider);
    }

    /// <summary>Captures the Renderer scene and matching Visualize resources in one source revision.</summary>
    public CapsuleClinicRenderSceneSnapshot CaptureScene()
    {
        var presentation = _session.CapturePresentationSnapshot();
        return CapsuleClinicRenderSceneSnapshotFactory.Create(presentation);
    }
}
