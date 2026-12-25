using TheSingularityWorkshop.Experiences.HistoryMuseum;
using TheSingularityWorkshop.Experiences.HistoryMuseum.GuiIntegration;
using TheSingularityWorkshop.Workshop.Gui;
using Xunit;

namespace TheSingularityWorkshop.Experiences.HistoryMuseum.GuiIntegration.Tests;

public sealed class MuseumGuiWorldSurfaceBindingTests
{
    private const string ContentRootId = "museum.grand-hall.podium-tree";
    private static readonly GuiSpatialPoint Position =
        new("history-museum.grand-hall.host-world", 20d, 1.4d, 7d);

    private static MuseumGuiSurfaceDefinition Surface() =>
        GrandHallDefinition.CreateInitial().Podiums
            .Single(item => item.PodiumKey == "castle-sieges")
            .Surfaces.Single();

    private static GuiNode Tree(params GuiNode[] targets) =>
        new("Column", ContentRootId, children: targets);

    [Fact]
    public void TryCreate_PreservesMuseumAndGuiIdentitiesAndHostPlacement()
    {
        var museumSurface = Surface();
        var tree = Tree(new GuiNode("Button", museumSurface.TargetKey));

        var created = MuseumGuiWorldSurfaceBinding.TryCreate(
            museumSurface, ContentRootId, Position, GuiOrientation.Identity,
            1.8d, 0.9d, tree, out var binding, out var rejection);

        Assert.True(created);
        Assert.Equal(MuseumGuiWorldSurfaceBindingRejection.None, rejection);
        Assert.NotNull(binding);
        Assert.Equal(museumSurface.SurfaceKey, binding.Surface.SurfaceId);
        Assert.Equal(ContentRootId, binding.Surface.ContentRootId);
        Assert.Equal(museumSurface.TargetKey, binding.TargetBinding.TargetId);
        Assert.Equal(Position, binding.Surface.Position);
        Assert.Equal(1.8d, binding.Surface.Width);
        Assert.Equal(0.9d, binding.Surface.Height);
    }

    [Fact]
    public void TryCreate_RejectsContentRootMismatch()
    {
        var museumSurface = Surface();
        var tree = Tree(new GuiNode("Button", museumSurface.TargetKey));

        var created = MuseumGuiWorldSurfaceBinding.TryCreate(
            museumSurface, "different.root", Position, GuiOrientation.Identity,
            1.8d, 0.9d, tree, out var binding, out var rejection);

        Assert.False(created);
        Assert.Null(binding);
        Assert.Equal(MuseumGuiWorldSurfaceBindingRejection.ContentRootMismatch, rejection);
    }

    [Fact]
    public void TryCreate_RejectsMissingMuseumTarget()
    {
        var created = MuseumGuiWorldSurfaceBinding.TryCreate(
            Surface(), ContentRootId, Position, GuiOrientation.Identity,
            1.8d, 0.9d, Tree(), out var binding, out var rejection);

        Assert.False(created);
        Assert.Null(binding);
        Assert.Equal(MuseumGuiWorldSurfaceBindingRejection.TargetNotFound, rejection);
    }

    [Fact]
    public void TryCreate_RejectsAmbiguousMuseumTarget()
    {
        var museumSurface = Surface();
        var tree = Tree(
            new GuiNode("Button", museumSurface.TargetKey),
            new GuiNode("Button", museumSurface.TargetKey));

        var created = MuseumGuiWorldSurfaceBinding.TryCreate(
            museumSurface, ContentRootId, Position, GuiOrientation.Identity,
            1.8d, 0.9d, tree, out var binding, out var rejection);

        Assert.False(created);
        Assert.Null(binding);
        Assert.Equal(MuseumGuiWorldSurfaceBindingRejection.AmbiguousTargetIdentity, rejection);
    }

    [Fact]
    public void TryCreate_RequiresHostToSupplyValidPhysicalSurfaceDimensions()
    {
        var museumSurface = Surface();
        var tree = Tree(new GuiNode("Button", museumSurface.TargetKey));

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            MuseumGuiWorldSurfaceBinding.TryCreate(
                museumSurface, ContentRootId, Position, GuiOrientation.Identity,
                0d, 0.9d, tree, out _, out _));
    }

    [Fact]
    public void CreateIntent_UsesOnlyTheValidatedMuseumTargetAndSurfaceIdentities()
    {
        var museumSurface = Surface();
        var tree = Tree(new GuiNode("Button", museumSurface.TargetKey));
        Assert.True(MuseumGuiWorldSurfaceBinding.TryCreate(
            museumSurface, ContentRootId, Position, GuiOrientation.Identity,
            1.8d, 0.9d, tree, out var binding, out _));

        var intent = binding!.CreateIntent(
            "museum-interaction-1",
            GuiInteractionKind.Activate,
            GuiInteractionPhase.Begin,
            1);

        Assert.Equal(museumSurface.TargetKey, intent.TargetId);
        Assert.Equal(museumSurface.SurfaceKey, intent.SurfaceId);
    }
}