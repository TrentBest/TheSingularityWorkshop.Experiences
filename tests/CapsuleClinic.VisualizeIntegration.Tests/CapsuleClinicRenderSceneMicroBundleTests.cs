using TheSingularityWorkshop.Experiences.CapsuleClinic;
using TheSingularityWorkshop.Experiences.CapsuleClinic.VisualizeIntegration;
using TheSingularityWorkshop.MicroBundleDomain;
using TheSingularityWorkshop.Renderer;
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
        Assert.Equal(CapsuleClinicRenderSceneMicroBundle.BundleId, composedBundle.Id);
        Assert.Equal(CapsuleClinicRenderSceneMicroBundle.ProviderId,
            Assert.Single(composedBundle.Descriptor.Providers).Id);
        Assert.Equal(CapsuleClinicRenderSceneMicroBundle.ProviderContractVersion,
            Assert.Single(composedBundle.Descriptor.Providers).ContractVersion);

        var initial = source.CaptureSnapshot();
        Assert.Equal("runtime-discovery-room", initial.SourceId);
        Assert.Equal(1, initial.SourceRevision);
        Assert.NotEmpty(initial.Entities);
        Assert.NotEmpty(initial.Resources);

        var accepted = session.SubmitIntent(CapsuleClinicIntents.SoftDrop);
        Assert.True(accepted.Decision.Accepted);

        var updated = source.CaptureSnapshot();
        Assert.Equal(initial.SourceId, updated.SourceId);
        Assert.True(updated.SourceRevision > initial.SourceRevision);
        Assert.Equal(initial.Entities.Select(entity => entity.Entity),
            updated.Entities.Select(entity => entity.Entity));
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
}
