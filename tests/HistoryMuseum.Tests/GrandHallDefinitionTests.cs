using TheSingularityWorkshop.Experiences.HistoryMuseum;
using Xunit;

namespace TheSingularityWorkshop.Experiences.HistoryMuseum.Tests;

public sealed class GrandHallDefinitionTests
{
    [Fact]
    public void InitialDefinitionPreservesMonumentalRoomAndFourDistinctPodiums()
    {
        var room = GrandHallDefinition.CreateInitial();
        Assert.Equal(40, room.WidthMetres);
        Assert.Equal(28, room.DepthMetres);
        Assert.Equal(6, room.ClearHeightMetres);
        Assert.Equal(4, room.Podiums.Count);
        Assert.Equal(4, room.Podiums.Select(item => item.PodiumKey).Distinct(StringComparer.Ordinal).Count());
        Assert.Contains(room.Podiums, item => item.Kind == MuseumPodiumKind.WelcomeGuide);
        Assert.Contains(room.Podiums, item => item.RelatedExperienceKey == GrandHallDefinition.CastleSiegeExperienceKey);
        Assert.Contains(room.Podiums, item => item.Kind == MuseumPodiumKind.ExhibitView);
        Assert.All(room.Podiums.Where(item => item.Kind != MuseumPodiumKind.Exhibit),
            item => Assert.Null(item.RelatedExperienceKey));
    }

    [Fact]
    public void InitialActionsAreHonestDeclarationsNotFakeExecutableControls()
    {
        var room = GrandHallDefinition.CreateInitial();
        Assert.All(room.Podiums.SelectMany(item => item.Actions),
            action => Assert.Equal(MuseumActionAvailability.DeclaredNotExecutable, action.Availability));
    }

    [Fact]
    public void EverySurfaceAndActionTargetsItsOwningStablePodiumIdentity()
    {
        var room = GrandHallDefinition.CreateInitial();
        foreach (var podium in room.Podiums)
        {
            var target = $"museum.podium.{podium.PodiumKey}";
            Assert.All(podium.Surfaces, surface => Assert.Equal(target, surface.TargetKey));
            Assert.All(podium.Actions, action => Assert.Equal(target, action.TargetKey));
            Assert.All(podium.Surfaces, surface => Assert.False(string.IsNullOrWhiteSpace(surface.AccessibleLabel)));
        }
    }

    [Fact]
    public void RejectsPodiumWhoseApproachClearanceLeavesTheRoomEnvelope()
    {
        var room = GrandHallDefinition.CreateInitial();
        var outside = room.Podiums[0] with { Anchor = new MuseumPoint2(0.2, 0.2) };
        var invalid = room with { Podiums = [outside, .. room.Podiums.Skip(1)] };
        Assert.Throws<InvalidOperationException>(invalid.Validate);
    }

    [Fact]
    public void RejectsDuplicateGuiSurfaceIdentities()
    {
        var room = GrandHallDefinition.CreateInitial();
        var first = room.Podiums[0];
        var second = room.Podiums[1] with { Surfaces = first.Surfaces };
        var invalid = room with { Podiums = [first, second, .. room.Podiums.Skip(2)] };
        Assert.Throws<InvalidOperationException>(invalid.Validate);
    }

    [Fact]
    public void RejectsActionsThatTargetAnotherPodium()
    {
        var room = GrandHallDefinition.CreateInitial();
        var first = room.Podiums[0];
        var invalidAction = first.Actions[0] with { TargetKey = "museum.podium.castle-sieges" };
        var invalidPodium = first with { Actions = [invalidAction, .. first.Actions.Skip(1)] };
        var invalid = room with { Podiums = [invalidPodium, .. room.Podiums.Skip(1)] };
        Assert.Throws<InvalidOperationException>(invalid.Validate);
    }

    [Fact]
    public void RejectsUndersizedOrNonFiniteRoomEnvelope()
    {
        var room = GrandHallDefinition.CreateInitial();
        Assert.Throws<InvalidOperationException>(() => (room with { WidthMetres = 39.9 }).Validate());
        Assert.Throws<InvalidOperationException>(() => (room with { ClearHeightMetres = double.NaN }).Validate());
    }

    [Fact]
    public void RejectsDuplicateActionIdentitiesAcrossPodiums()
    {
        var room = GrandHallDefinition.CreateInitial();
        var first = room.Podiums[0];
        var second = room.Podiums[1] with
        {
            Actions = [first.Actions[0], .. room.Podiums[1].Actions.Skip(1)]
        };
        var invalid = room with { Podiums = [first, second, .. room.Podiums.Skip(2)] };
        Assert.Throws<InvalidOperationException>(invalid.Validate);
    }
}
