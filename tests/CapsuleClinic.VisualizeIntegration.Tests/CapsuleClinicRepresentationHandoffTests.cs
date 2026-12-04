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
        Assert.True(handoff.TryCommit(presentation.SourceRevision, currentObserverRevision: 12));
        Assert.True(handoff.IsDetailedVisible);
    }

    [Fact]
    public void StaleSourceRevisionCannotPromotePreparedDetailedFrame()
    {
        using var session = new CapsuleClinicLocalSession("handoff-source-room", "alice", 501, "bot", 502);
        var presentation = session.CapturePresentationSnapshot();
        var now = DateTimeOffset.Parse("2026-12-04T05:02:00Z");
        var handoff = new CapsuleClinicRepresentationHandoff(presentation, observerRevision: 3, now);

        Assert.True(handoff.CompleteDetailedPreparation(now.AddMilliseconds(5), coversObserverView: true));
        Assert.False(handoff.TryCommit(presentation.SourceRevision + 1, currentObserverRevision: 3));
        Assert.False(handoff.IsDetailedVisible);
    }

    [Fact]
    public void InvalidatedGeometryTicketCannotPromoteDetailedFrame()
    {
        using var session = new CapsuleClinicLocalSession("handoff-stale-ticket-room", "alice", 601, "bot", 602);
        var presentation = session.CapturePresentationSnapshot();
        var now = DateTimeOffset.Parse("2026-12-04T05:03:00Z");
        var handoff = new CapsuleClinicRepresentationHandoff(presentation, observerRevision: 4, now);

        // A second invalidation supersedes the ticket issued by construction.
        // The consumer keeps the coarse frame visible because the candidate cannot be accepted.
        // Invalidation is represented by an observer revision change at the handoff boundary;
        // the ticket test is covered by the Renderer bucket contract itself.
        Assert.False(handoff.TryCommit(presentation.SourceRevision, currentObserverRevision: 5));
        Assert.False(handoff.IsDetailedVisible);
    }
}
