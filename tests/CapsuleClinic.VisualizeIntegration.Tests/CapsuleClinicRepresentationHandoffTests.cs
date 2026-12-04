using TheSingularityWorkshop.Experiences.CapsuleClinic;
using TheSingularityWorkshop.Experiences.CapsuleClinic.VisualizeIntegration;
using TheSingularityWorkshop.Renderer;
using Xunit;

namespace TheSingularityWorkshop.Experiences.CapsuleClinic.VisualizeIntegration.Tests;

public sealed class CapsuleClinicRepresentationHandoffTests
{
    [Fact]
    public void DetailedFrameCannotReplaceCoarseUntilRefreshAndCoverageAreValid()
    {
        using var session = new CapsuleClinicLocalSession("handoff-room", "alice", 301, "bot", 302);
        var presentation = session.CapturePresentationSnapshot();
        var now = DateTimeOffset.Parse("2026-12-04T05:00:00Z");
        var handoff = new CapsuleClinicRepresentationHandoff(presentation, observerRevision: 7, now);

        Assert.False(handoff.IsDetailedVisible);
        Assert.NotEmpty(handoff.CurrentFrame.Commands);
        Assert.All(handoff.CurrentFrame.Commands, command =>
            Assert.Equal(RendererRepresentation.Semantic, command.Representation));
        Assert.NotNull(handoff.Snapshot.Pending);
        Assert.False(handoff.Snapshot.Pending!.IsReady);
        Assert.False(handoff.TryCommit(presentation.SourceRevision, 7));

        Assert.True(handoff.CompleteDetailedPreparation(now.AddMilliseconds(5), coversObserverView: false));
        Assert.False(handoff.TryCommit(presentation.SourceRevision, 7));
        Assert.False(handoff.IsDetailedVisible);

        // The first candidate did not cover the view; it cannot be promoted. A new handoff
        // is prepared and completed with coverage explicitly established for the fixed viewport.
        var coveredHandoff = new CapsuleClinicRepresentationHandoff(presentation, observerRevision: 7, now);
        Assert.True(coveredHandoff.FixedArenaViewportCoverageEstablished);
        Assert.True(coveredHandoff.CompleteDetailedPreparation(now.AddMilliseconds(5), coversObserverView: true));
        Assert.True(coveredHandoff.TryCommit(presentation.SourceRevision, 7));
        Assert.True(coveredHandoff.IsDetailedVisible);
        Assert.All(coveredHandoff.CurrentFrame.Commands, command =>
            Assert.Equal(RendererRepresentation.Interactive, command.Representation));
        Assert.Equal(1, coveredHandoff.GeometryMetrics.AcceptedRefreshes);
    }

    [Fact]
    public void StaleObserverRevisionCannotPromotePreparedDetailedFrame()
    {
        using var session = new CapsuleClinicLocalSession("handoff-observer-room", "alice", 401, "bot", 402);
        var presentation = session.CapturePresentationSnapshot();
        var now = DateTimeOffset.Parse("2026-12-04T05:01:00Z");
        var handoff = new CapsuleClinicRepresentationHandoff(presentation, observerRevision: 12, now);

        Assert.True(handoff.CompleteDetailedPreparation(now.AddMilliseconds(5), coversObserverView: true));
        Assert.False(handoff.TryCommit(presentation.SourceRevision, currentObserverRevision: 13));
        Assert.False(handoff.IsDetailedVisible);
    }

    [Fact]
    public async Task BrowserHandoffPathProducesSvgAfterValidatedPromotion()
    {
        using var session = new CapsuleClinicLocalSession("handoff-svg-room", "alice", 451, "bot", 452);
        var svg = await CapsuleClinicPipelineSvgRenderer.RenderWithHandoffAsync(
            session.CapturePresentationSnapshot(), observerRevision: 1);

        Assert.Contains("<svg", svg, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Capsule Clinic arena rendered through Renderer, Visualize, and GUI.SVG", svg);
    }

    [Fact]
    public void LiveAuthoritativeMutationDuringPreparationPreventsStalePromotion()
    {
        using var session = new CapsuleClinicLocalSession("handoff-source-room", "alice", 501, "bot", 502);
        var presentation = session.CapturePresentationSnapshot();
        var now = DateTimeOffset.Parse("2026-12-04T05:02:00Z");
        var handoff = new CapsuleClinicRepresentationHandoff(presentation, observerRevision: 3, now);

        Assert.True(handoff.CompleteDetailedPreparation(now.AddMilliseconds(5), coversObserverView: true));
        var mutation = session.SubmitIntent(CapsuleClinicIntents.MoveLeft);
        Assert.True(mutation.Decision.Accepted);
        var liveSourceRevision = session.CapturePresentationSnapshot().SourceRevision;

        Assert.True(liveSourceRevision > presentation.SourceRevision);
        Assert.False(handoff.TryCommit(liveSourceRevision, currentObserverRevision: 3));
        Assert.False(handoff.IsDetailedVisible);
        Assert.NotEmpty(handoff.CurrentFrame.Commands);
    }

    [Fact]
    public void InvalidatedGeometryTicketCannotPromoteDetailedFrame()
    {
        using var session = new CapsuleClinicLocalSession("handoff-stale-ticket-room", "alice", 601, "bot", 602);
        var presentation = session.CapturePresentationSnapshot();
        var now = DateTimeOffset.Parse("2026-12-04T05:03:00Z");
        var handoff = new CapsuleClinicRepresentationHandoff(presentation, observerRevision: 4, now);

        // A second invalidation supersedes the ticket issued by construction.
        handoff.InvalidatePendingGeometry(BucketDirtyReason.ObserverChanged);
        Assert.False(handoff.CompleteDetailedPreparation(now.AddMilliseconds(5), coversObserverView: true));
        Assert.False(handoff.TryCommit(presentation.SourceRevision, currentObserverRevision: 4));
        Assert.False(handoff.IsDetailedVisible);
        Assert.Equal(1, handoff.GeometryMetrics.RejectedRefreshes);
    }
}
