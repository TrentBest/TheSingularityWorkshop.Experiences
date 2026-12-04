using TheSingularityWorkshop.Experiences.CapsuleClinic;
using TheSingularityWorkshop.Experiences.CapsuleClinic.VisualizeIntegration;
using TheSingularityWorkshop.Renderer;
using Xunit;

namespace TheSingularityWorkshop.Experiences.CapsuleClinic.VisualizeIntegration.Tests;

public sealed class CapsuleClinicCoarseFrameFactoryTests
{
    [Fact]
    public void CoarseFrameUsesSameSourceRevisionAndFewerSemanticCommands()
    {
        using var session = new CapsuleClinicLocalSession("coarse-frame-room", "alice", 101, "bot", 202);
        var snapshot = session.CapturePresentationSnapshot();

        var detailed = CapsuleClinicRenderFrameFactory.Create(snapshot);
        var coarse = CapsuleClinicCoarseFrameFactory.Create(snapshot);

        Assert.Equal(snapshot.SourceRevision, coarse.SourceRevision);
        Assert.Equal(detailed.PaneCount, coarse.PaneCount);
        Assert.Equal(detailed.BaseCellCommands, coarse.SourceCellCount);
        Assert.True(coarse.CommandCount > 0);
        Assert.Equal(coarse.CommandCount, coarse.CoarseCellCount);
        Assert.True(coarse.CommandCount < detailed.CommandCount);
        Assert.All(coarse.Frame.Commands, command =>
            Assert.Equal(RendererRepresentation.Semantic, command.Representation));
        Assert.All(detailed.Frame.Commands, command =>
            Assert.Equal(RendererRepresentation.Interactive, command.Representation));
    }

    [Fact]
    public async Task CoarseFrameRendersThroughRendererVisualizeAndGuiSvg()
    {
        using var session = new CapsuleClinicLocalSession("coarse-svg-room", "alice", 101, "bot", 202);
        var svg = await CapsuleClinicPipelineSvgRenderer.RenderCoarseAsync(session.CapturePresentationSnapshot());

        Assert.Contains("<svg", svg, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Capsule Clinic arena rendered through Renderer, Visualize, and GUI.SVG", svg);
    }

    [Fact]
    public void CoarseFrameRejectsMissingPresentationSnapshot()
    {
        Assert.Throws<ArgumentNullException>(() => CapsuleClinicCoarseFrameFactory.Create(null!));
    }
}
