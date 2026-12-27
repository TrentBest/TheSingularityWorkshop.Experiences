using TheSingularityWorkshop.Experiences.HistoryMuseum;
using Xunit;

namespace TheSingularityWorkshop.Experiences.HistoryMuseum.Tests;

public sealed class GrandHallSpatialLayoutTests
{
    [Fact]
    public void InitialLayoutDescribesTheMonumentalRoomAndFourAuthoredPodiums()
    {
        var room = GrandHallDefinition.CreateInitial();
        var layout = GrandHallSpatialLayout.CreateInitial(room);

        Assert.Equal(GrandHallSpatialLayout.StableSceneIdentity, layout.SceneIdentity);
        Assert.Equal(1UL, layout.Revision);
        Assert.Equal(GrandHallSpatialLayout.StableCoordinateFrame, layout.CoordinateFrame);
        Assert.Equal("meters", layout.SpatialUnit);
        Assert.Equal(10, layout.Placements.Count(item => item.Kind != MuseumSpatialElementKind.Podium));
        Assert.Equal(room.Podiums.Count, layout.Placements.Count(item => item.Kind == MuseumSpatialElementKind.Podium));
        Assert.Equal(layout.Placements.Count, layout.Placements.Select(item => item.ObjectKey).Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void ArchitecturalEnvelopePreservesFortyByTwentyEightBySixMetreInterior()
    {
        var layout = GrandHallSpatialLayout.CreateInitial();

        var floor = Assert.Single(layout.Placements.Where(item => item.ObjectKey == "architecture.floor"));
        var ceiling = Assert.Single(layout.Placements.Where(item => item.ObjectKey == "architecture.ceiling"));
        Assert.Equal(40, floor.Size.WidthMetres);
        Assert.Equal(28, floor.Size.DepthMetres);
        Assert.Equal(0, floor.Center.YMetres + floor.Size.HeightMetres / 2d);
        Assert.Equal(6, ceiling.Center.YMetres - ceiling.Size.HeightMetres / 2d);
        Assert.Equal(6, GrandHallDefinition.CreateInitial().ClearHeightMetres);
    }

    [Fact]
    public void PodiumPlacementsPreserveAuthoredIdentityAnchorAndFootprint()
    {
        var room = GrandHallDefinition.CreateInitial();
        var layout = GrandHallSpatialLayout.CreateInitial(room);

        foreach (var podium in room.Podiums)
        {
            var placement = Assert.Single(layout.Placements.Where(item => item.PodiumKey == podium.PodiumKey));
            Assert.Equal($"podium.{podium.PodiumKey}", placement.ObjectKey);
            Assert.Equal(podium.Anchor.XMetres, placement.Center.XMetres);
            Assert.Equal(podium.Anchor.ZMetres, placement.Center.ZMetres);
            Assert.Equal(podium.Footprint.WidthMetres, placement.Size.WidthMetres);
            Assert.Equal(podium.Footprint.DepthMetres, placement.Size.DepthMetres);
        }
    }


    [Fact]
    public void InitialLayoutDerivesArchitecturalEnvelopeFromExpandedAuthoredRoom()
    {
        var room = GrandHallDefinition.CreateInitial() with
        {
            WidthMetres = 44,
            DepthMetres = 30,
            ClearHeightMetres = 7
        };
        var layout = GrandHallSpatialLayout.CreateInitial(room);

        var floor = Assert.Single(layout.Placements.Where(item => item.ObjectKey == "architecture.floor"));
        var ceiling = Assert.Single(layout.Placements.Where(item => item.ObjectKey == "architecture.ceiling"));
        Assert.Equal(44, floor.Size.WidthMetres);
        Assert.Equal(30, floor.Size.DepthMetres);
        Assert.Equal(7, ceiling.Center.YMetres - ceiling.Size.HeightMetres / 2d);
        Assert.Equal(42, Assert.Single(layout.Placements.Where(item => item.ObjectKey == "architecture.column.south-east")).Center.XMetres);
        Assert.Equal(28, Assert.Single(layout.Placements.Where(item => item.ObjectKey == "architecture.column.north-east")).Center.ZMetres);
    }

    [Fact]
    public void ValidationRejectsMissingArchitectureDuplicateObjectsAndMissingPodiums()
    {
        var layout = GrandHallSpatialLayout.CreateInitial();
        Assert.Throws<InvalidOperationException>(() =>
            (layout with { Placements = layout.Placements.Where(item => item.ObjectKey != "architecture.ceiling").ToArray() }).Validate());

        var first = layout.Placements[0];
        Assert.Throws<InvalidOperationException>(() =>
            (layout with { Placements = [.. layout.Placements, first] }).Validate());

        Assert.Throws<InvalidOperationException>(() =>
            (layout with { Placements = layout.Placements.Where(item => item.PodiumKey != "welcome").ToArray() }).Validate());
    }

    [Fact]
    public void ValidationRejectsInvalidCoordinatesDimensionsAndContentReferences()
    {
        var layout = GrandHallSpatialLayout.CreateInitial();
        var floor = layout.Placements.Single(item => item.ObjectKey == "architecture.floor");

        Assert.Throws<InvalidOperationException>(() =>
            (layout with { CoordinateFrame = "different.frame" }).Validate());
        Assert.Throws<InvalidOperationException>(() =>
            (layout with { Placements = [floor with { Center = floor.Center with { XMetres = double.NaN } }, .. layout.Placements.Skip(1)] }).Validate());
        Assert.Throws<InvalidOperationException>(() =>
            (layout with { Placements = [floor with { Size = floor.Size with { HeightMetres = 0 } }, .. layout.Placements.Skip(1)] }).Validate());
        Assert.Throws<InvalidOperationException>(() =>
            (layout with { Placements = [floor with { ContentKey = " " }, .. layout.Placements.Skip(1)] }).Validate());
    }
}
