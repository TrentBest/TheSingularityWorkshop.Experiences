using TheSingularityWorkshop.Experiences.CapsuleClinic;
using TheSingularityWorkshop.Experiences.CapsuleClinic.VisualizeIntegration;
using Xunit;

namespace TheSingularityWorkshop.Experiences.CapsuleClinic.VisualizeIntegration.Tests;

public sealed class CapsuleClinicPresentationRevisionTests
{
    [Fact]
    public void RenderFrameCarriesTheSessionIssuedRevisionUnchanged()
    {
        using var session = new CapsuleClinicLocalSession("frame-revision-room", "alice", 101, "bot", 202);
        var captured = session.CapturePresentationSnapshot();

        var frame = CapsuleClinicRenderFrameFactory.Create(captured);

        Assert.Equal(captured.SourceRevision, frame.SourceRevision);
        Assert.Equal(captured.Snapshot.Panes.Count, frame.PaneCount);
        Assert.Equal(frame.BaseCellCommands + frame.ActiveSegments, frame.CommandCount);
    }

    [Fact]
    public void SnapshotOnlyCompatibilityPathDoesNotInventARevision()
    {
        using var session = new CapsuleClinicLocalSession("frame-no-revision-room", "alice", 101, "bot", 202);
        var frame = CapsuleClinicRenderFrameFactory.Create(session.CaptureSnapshot());

        Assert.Null(frame.SourceRevision);
    }
}
