using TheSingularityWorkshop.Experiences.CapsuleClinic;
using Xunit;

namespace TheSingularityWorkshop.Experiences.CapsuleClinic.Tests;

public sealed class CapsuleClinicPresentationRevisionTests
{
    [Fact]
    public void InitialPresentationSnapshotHasNonZeroRevisionAndStableSnapshot()
    {
        using var session = new CapsuleClinicLocalSession("revision-room", "alice", 101, "bot", 202);

        var first = session.CapturePresentationSnapshot();
        var second = session.CapturePresentationSnapshot();

        Assert.Equal(1L, first.SourceRevision);
        Assert.Equal(first.SourceRevision, second.SourceRevision);
        AssertRevisionSnapshotsEquivalent(first.Snapshot, second.Snapshot);
    }

    [Fact]
    public void AcceptedIntentAdvancesRevisionWithReturnedSnapshot()
    {
        using var session = new CapsuleClinicLocalSession("revision-room", "alice", 101, "bot", 202);

        var before = session.CapturePresentationSnapshot();
        var result = session.SubmitIntent(CapsuleClinicIntents.MoveLeft);
        var after = session.CapturePresentationSnapshot();

        Assert.True(result.Decision.Accepted);
        Assert.Equal(before.SourceRevision + 1, result.SourceRevision);
        Assert.Equal(result.SourceRevision, after.SourceRevision);
        AssertRevisionSnapshotsEquivalent(result.Snapshot, after.Snapshot);
    }

    [Fact]
    public void RejectedIntentDoesNotAdvanceSourceRevision()
    {
        using var session = new CapsuleClinicLocalSession("revision-room", "alice", 101, "bot", 202);

        var before = session.CapturePresentationSnapshot();
        var result = session.SubmitIntent("capsule.not-a-real-intent");
        var after = session.CapturePresentationSnapshot();

        Assert.False(result.Decision.Accepted);
        Assert.Equal(before.SourceRevision, result.SourceRevision);
        Assert.Equal(before.SourceRevision, after.SourceRevision);
        AssertRevisionSnapshotsEquivalent(before.Snapshot, result.Snapshot);
    }

    private static void AssertRevisionSnapshotsEquivalent(CapsuleArenaSnapshot expected, CapsuleArenaSnapshot actual)
    {
        Assert.Equal(expected.LocalPlayerId, actual.LocalPlayerId);
        Assert.Equal(expected.BoardWidth, actual.BoardWidth);
        Assert.Equal(expected.BoardHeight, actual.BoardHeight);
        Assert.Equal(expected.Panes.Select(pane => pane.Pane), actual.Panes.Select(pane => pane.Pane));
        for (var index = 0; index < expected.Panes.Count; index++)
        {
            var expectedPane = expected.Panes[index];
            var actualPane = actual.Panes[index];
            Assert.Equal(expectedPane.Standing, actualPane.Standing);
            Assert.Equal(expectedPane.Player?.PlayerId, actualPane.Player?.PlayerId);
            Assert.Equal(expectedPane.Player?.Board, actualPane.Player?.Board);
            Assert.Equal(expectedPane.Player?.Active, actualPane.Player?.Active);
            Assert.Equal(expectedPane.Player?.GameOver, actualPane.Player?.GameOver);
            Assert.Equal(expectedPane.Player?.LastAcceptedSequence, actualPane.Player?.LastAcceptedSequence);
        }
    }
    [Fact]
    public void AcceptedBlockedMovementStillAdvancesSourceRevision()
    {
        using var session = new CapsuleClinicLocalSession("blocked-revision-room", "alice", 101, "bot", 202);
        var presentation = session.CapturePresentationSnapshot();
        var local = Assert.IsType<PuzzlePlayerView>(presentation.Snapshot.Panes[0].Player);
        var active = Assert.IsType<ActiveCapsule>(local.Active);

        while (active.PivotX > 0)
        {
            var move = session.SubmitIntent(CapsuleClinicIntents.MoveLeft);
            Assert.True(move.Decision.Accepted);
            presentation = session.CapturePresentationSnapshot();
            local = Assert.IsType<PuzzlePlayerView>(presentation.Snapshot.Panes[0].Player);
            active = Assert.IsType<ActiveCapsule>(local.Active);
        }

        var atBoundary = presentation;
        var blocked = session.SubmitIntent(CapsuleClinicIntents.MoveLeft);
        var afterBlocked = session.CapturePresentationSnapshot();

        Assert.True(blocked.Decision.Accepted);
        Assert.Equal(atBoundary.SourceRevision + 1, blocked.SourceRevision);
        Assert.Equal(blocked.SourceRevision, afterBlocked.SourceRevision);
        Assert.Equal(
            Assert.IsType<ActiveCapsule>(atBoundary.Snapshot.Panes[0].Player!.Active).PivotX,
            Assert.IsType<ActiveCapsule>(blocked.Snapshot.Panes[0].Player!.Active).PivotX);
    }

}
