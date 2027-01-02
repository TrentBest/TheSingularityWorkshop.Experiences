using TheSingularityWorkshop.Experiences.CapsuleClinic;
using TheSingularityWorkshop.Experiences.CapsuleClinic.VisualizeIntegration;
using TheSingularityWorkshop.MicroBundleDomain;
using TheSingularityWorkshop.Renderer;
using TheSingularityWorkshop.Renderer.VisualizeAdapter;
using TheSingularityWorkshop.Visualize;
using Xunit;

namespace TheSingularityWorkshop.Experiences.CapsuleClinic.VisualizeIntegration.Tests;

public sealed class CapsuleClinicRenderSceneMicroBundleTests
{
    [Fact]
    public void ComposedBundleExposesSessionOwnedRendererSnapshotCapability()
    {
        using var session = new CapsuleClinicLocalSession(
            "runtime-discovery-room", "local-player", 301, "opponent", 302);
        IMicroBundle composedBundle = new CapsuleClinicRenderSceneMicroBundle(session);

        var providers = new[] { composedBundle }.OfType<IRenderSceneSnapshotSource>().ToArray();

        var source = Assert.Single(providers);
        var visualSource = Assert.IsAssignableFrom<ICapsuleClinicRenderSceneSource>(source);
        Assert.Equal(CapsuleClinicRenderSceneMicroBundle.BundleId, composedBundle.Id);
        Assert.Equal(CapsuleClinicRenderSceneMicroBundle.ProviderId,
            Assert.Single(composedBundle.Descriptor.Providers).Id);
        Assert.Equal(CapsuleClinicRenderSceneMicroBundle.ProviderContractVersion,
            Assert.Single(composedBundle.Descriptor.Providers).ContractVersion);

        var initialCapture = visualSource.CaptureScene();
        var initial = initialCapture.Snapshot;
        Assert.Equal("runtime-discovery-room", initial.SourceId);
        Assert.Equal(1, initial.SourceRevision);
        Assert.NotEmpty(initial.Entities);
        Assert.NotEmpty(initial.Resources);
        AssertResourcesResolve(initialCapture);

        var accepted = session.SubmitIntent(CapsuleClinicIntents.SoftDrop);
        Assert.True(accepted.Decision.Accepted);

        var updatedCapture = visualSource.CaptureScene();
        var updated = updatedCapture.Snapshot;
        Assert.Equal(initial.SourceId, updated.SourceId);
        Assert.True(updated.SourceRevision > initial.SourceRevision);
        // Board-cell identity is stable across turns; active-piece entities are expected to
        // enter and leave the scene as gameplay advances, so the complete entity set is not.
        var initialCellIds = initial.Entities
            .Where(entity => entity.SemanticRole == "board.cell")
            .Select(entity => entity.Entity)
            .OrderBy(entity => entity.Value)
            .ToArray();
        var updatedCellIds = updated.Entities
            .Where(entity => entity.SemanticRole == "board.cell")
            .Select(entity => entity.Entity)
            .OrderBy(entity => entity.Value)
            .ToArray();

        Assert.NotEmpty(initialCellIds);
        Assert.Equal(initialCellIds, updatedCellIds);
        AssertResourcesResolve(updatedCapture);
    }

    [Fact]
    public void RendererOnlyCaptureMatchesTheCompositeCaptureAtAnUnchangedSessionRevision()
    {
        using var session = new CapsuleClinicLocalSession(
            "capture-parity-room", "local-player", 351, "opponent", 352);
        var provider = new CapsuleClinicRenderSceneMicroBundle(session);

        var composite = provider.CaptureScene();
        var rendererOnly = provider.CaptureSnapshot();

        Assert.Equal(composite.Snapshot.SourceId, rendererOnly.SourceId);
        Assert.Equal(composite.Snapshot.SourceRevision, rendererOnly.SourceRevision);
        Assert.Equal(
            composite.Snapshot.Entities.Select(entity => entity.Entity).OrderBy(entity => entity.Value),
            rendererOnly.Entities.Select(entity => entity.Entity).OrderBy(entity => entity.Value));
        Assert.Equal(
            composite.Snapshot.Entities.Select(entity => entity.Geometry).OrderBy(id => id.Value),
            rendererOnly.Entities.Select(entity => entity.Geometry).OrderBy(id => id.Value));
        Assert.Equal(
            composite.Snapshot.Entities.Select(entity => entity.Material).OrderBy(id => id.Value),
            rendererOnly.Entities.Select(entity => entity.Material).OrderBy(id => id.Value));
    }

    [Fact]
    public void ProviderDoesNotInventIdentityWhenSessionRoomIsAuthoritative()
    {
        using var session = new CapsuleClinicLocalSession(
            "exact-room-identity", "player-a", 401, "player-b", 402);
        var provider = new CapsuleClinicRenderSceneMicroBundle(session);

        var snapshot = provider.CaptureSnapshot();

        Assert.Equal("exact-room-identity", snapshot.SourceId);
        Assert.DoesNotContain("player-a", snapshot.SourceId, StringComparison.Ordinal);
    }

    [Fact]
    public void SharedPresentationCaptureCarriesResourcesBoundToItsExactSnapshot()
    {
        using var session = new CapsuleClinicLocalSession(
            "shared-capture-room", "local-player", 501, "opponent", 502);
        var provider = new CapsuleClinicRenderSceneMicroBundle(session);
        var source = Assert.IsAssignableFrom<IRendererVisualizerSceneSource>(provider);

        var capture = source.CapturePresentation();
        var resources = Assert.IsAssignableFrom<CapsuleClinicRevisionBoundResourceProvider>(capture.Resources);

        Assert.Same(capture.Snapshot, GetBoundSnapshot(resources, capture.Snapshot));
        Assert.Equal(capture.Snapshot.SourceId, resources.SourceId);
        Assert.Equal(capture.Snapshot.SourceRevision, resources.SourceRevision);
        Assert.True(capture.HasVisualizerResources);

        var mismatchedSnapshot = new RenderSceneSnapshot(
            capture.Snapshot.SourceId,
            capture.Snapshot.SourceRevision + 1,
            "capsule-clinic-arena",
            "board-cell",
            capture.Snapshot.Entities,
            capture.Snapshot.Resources);
        Assert.Throws<ArgumentException>(() =>
            new RendererVisualizerSceneCapture(mismatchedSnapshot, resources));
    }

    private static RenderSceneSnapshot GetBoundSnapshot(
        CapsuleClinicRevisionBoundResourceProvider resources,
        RenderSceneSnapshot snapshot)
    {
        resources.EnsureMatches(snapshot);
        return snapshot;
    }

    private static void AssertResourcesResolve(CapsuleClinicRenderSceneSnapshot capture)
    {
        foreach (var entity in capture.Snapshot.Entities)
        {
            Assert.True(capture.ResourceProvider.TryGetGeometry(
                new VisualizerResourceId(entity.Geometry.Value), out var geometry));
            Assert.NotNull(geometry);
            Assert.True(capture.ResourceProvider.TryGetMaterial(
                new VisualizerResourceId(entity.Material.Value), out var material));
            Assert.NotNull(material);
        }
    }
}
