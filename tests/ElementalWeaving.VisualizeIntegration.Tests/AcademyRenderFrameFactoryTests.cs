using System.Numerics;
using TheSingularityWorkshop.Experiences.ElementalWeaving;
using TheSingularityWorkshop.Experiences.ElementalWeaving.VisualizeIntegration;
using TheSingularityWorkshop.Renderer;
using TheSingularityWorkshop.Visualize;
using Xunit;

namespace TheSingularityWorkshop.Experiences.ElementalWeaving.VisualizeIntegration.Tests;

public sealed class AcademyRenderFrameFactoryTests
{
    private static StrainPolicy SafeStrain() => new(0.8d, 0.98d, 0.05d, 0.2d);

    private static WeaveSessionSnapshot ActiveCast()
    {
        var recipe = new WeaveRecipe(
            "academy.presentation.fixture", 1, "academy-forward", ElementalAspect.Soul, 0UL,
            [WeavePhase.SustainedHold("ignite-pair", ElementalAspect.Fire, ElementalAspect.Soul, 100_000_000L)],
            300_000_000L, SafeStrain());
        var session = WeaveSession.Start(recipe, "cast-render-frame-01",
            new CastingAdmissionObservation(0L, true, true));
        session.Apply(new WeaveObservation(
            1L, "academy-forward", true, true, true, true,
            new WeaveContactObservation(ElementalAspect.Fire, true, true, false),
            new WeaveContactObservation(ElementalAspect.Soul, true, true, false)));
        return session.Apply(new WeaveObservation(
            50_000_001L, "academy-forward", true, true, true, true,
            new WeaveContactObservation(ElementalAspect.Fire, true, true, false),
            new WeaveContactObservation(ElementalAspect.Soul, true, true, false)));
    }

    private static RenderView HostView() =>
        new(Vector3.Zero, Matrix4x4.Identity, Matrix4x4.Identity);

    [Fact]
    public void Caster_snapshot_maps_to_stable_observer_and_source_provenanced_renderer_frame()
    {
        var domain = ActiveCast();
        var snapshot = AcademyPresentationSnapshot.Create(
            domain, MagicObserverProfile.Caster(ElementalAspect.Spirit),
            "academy-observer", 9, 42, "academy-session-revision-42",
            AcademyGuidanceContext.OnCampus);

        var first = AcademyRenderFrameFactory.Create(snapshot, HostView());
        var second = AcademyRenderFrameFactory.Create(snapshot, HostView());

        Assert.Equal("academy:elemental-weaving:cast-render-frame-01", first.Frame.SourceId);
        Assert.Equal(42L, first.Frame.SourceRevision);
        Assert.Equal("academy-session-revision-42", first.Frame.SourceRevisionId);
        Assert.Equal("academy-observer", first.Frame.ObserverId);
        Assert.Equal(9L, first.Frame.ObserverRevision);
        Assert.Equal(snapshot.CoordinateFrameId, first.Frame.CoordinateFrame);
        Assert.Equal("meters", first.Frame.SpatialUnit);
        Assert.True(first.Frame.HasSourceProvenance);
        Assert.True(first.Frame.HasObserverProvenance);
        Assert.True(first.Frame.HasSpatialProvenance);
        Assert.Equal(first.Frame.Commands, second.Frame.Commands);
        Assert.Equal(5, first.VisibleRuneCount);
        Assert.Equal(2, first.VisibleThreadCount);
        Assert.True(first.SphereVisible);
        Assert.Equal(11, first.CommandCount);
        Assert.All(first.Frame.Commands, command => Assert.True(command.IsValid));
        Assert.All(first.Frame.Commands, command => Assert.True(command.Entity.IsValid));
        Assert.All(first.Frame.Commands, command => Assert.True(command.PartId.IsValid));

        var threadDraws = first.Frame.Commands
            .Where(command => command.Geometry.Value == 4)
            .GroupBy(command => command.Entity.Value)
            .ToArray();
        Assert.Equal(2, threadDraws.Length);
        Assert.All(threadDraws, group =>
        {
            Assert.Equal(2, group.Count());
            Assert.Equal(2, group.Select(command => command.PartId.Value).Distinct().Count());
        });

        Assert.True(first.ResourceCatalog.TryGetGeometry(new VisualizerResourceId(3), out var runeGeometry));
        Assert.NotNull(runeGeometry);
        Assert.Equal(25, runeGeometry.Vertices.Count);
        Assert.Equal(72, runeGeometry.Indices.Count);
        Assert.All(first.Frame.Commands.Where(command => command.Geometry.Value == 3),
            command => Assert.Equal(72, command.IndexCount));
        for (var index = 0; index < runeGeometry.Indices.Count; index += 3)
        {
            var a = runeGeometry.Vertices[(int)runeGeometry.Indices[index]].Position;
            var b = runeGeometry.Vertices[(int)runeGeometry.Indices[index + 1]].Position;
            var c = runeGeometry.Vertices[(int)runeGeometry.Indices[index + 2]].Position;
            Assert.True(Vector3.Cross(b - a, c - a).LengthSquared() > 0f);
        }

        Assert.True(first.ResourceCatalog.TryGetGeometry(new VisualizerResourceId(5), out var sphere));
        Assert.NotNull(sphere);
    }

    [Fact]
    public void Observer_filtering_removes_hidden_visual_commands_without_mutating_domain_state()
    {
        var domain = ActiveCast();
        var progressBefore = domain.SphereProgress;
        var snapshot = AcademyPresentationSnapshot.Create(
            domain, MagicObserverProfile.NonMagicUser(),
            "public-observer", 2, 43, "academy-session-revision-43",
            AcademyGuidanceContext.BeyondCampus);

        var result = AcademyRenderFrameFactory.Create(snapshot, HostView());

        Assert.Equal(0, result.VisibleRuneCount);
        Assert.Equal(0, result.VisibleThreadCount);
        Assert.False(result.SphereVisible);
        Assert.Single(result.Frame.Commands); // casting plane only
        Assert.Equal(progressBefore, domain.SphereProgress);
        Assert.Equal("public-observer", result.Frame.ObserverId);
    }

    [Fact]
    public void Magic_user_alignment_changes_projected_draws_without_mutating_spell_truth()
    {
        var domain = ActiveCast();
        var progressBefore = domain.SphereProgress;

        var goodMage = AcademyPresentationSnapshot.Create(
            domain, MagicObserverProfile.MagicUser(ElementalAspect.Spirit),
            "good-mage-observer", 10, 44, "academy-session-revision-44",
            AcademyGuidanceContext.BeyondCampus);
        var evilMage = AcademyPresentationSnapshot.Create(
            domain, MagicObserverProfile.MagicUser(ElementalAspect.Soul),
            "evil-mage-observer", 11, 44, "academy-session-revision-44",
            AcademyGuidanceContext.BeyondCampus);

        var goodFrame = AcademyRenderFrameFactory.Create(goodMage, HostView());
        var evilFrame = AcademyRenderFrameFactory.Create(evilMage, HostView());

        // The cast uses Soul. A Spirit-aligned observer cannot perceive that rune or its
        // contribution, while a Soul-aligned observer can. Both still see the Fire contribution.
        Assert.Equal(4, goodFrame.VisibleRuneCount);
        Assert.Equal(1, goodFrame.VisibleThreadCount);
        Assert.True(goodFrame.SphereVisible);
        Assert.Equal(8, goodFrame.CommandCount);

        Assert.Equal(5, evilFrame.VisibleRuneCount);
        Assert.Equal(2, evilFrame.VisibleThreadCount);
        Assert.True(evilFrame.SphereVisible);
        Assert.Equal(11, evilFrame.CommandCount);

        Assert.Equal("good-mage-observer", goodFrame.Frame.ObserverId);
        Assert.Equal(10L, goodFrame.Frame.ObserverRevision);
        Assert.Equal("evil-mage-observer", evilFrame.Frame.ObserverId);
        Assert.Equal(11L, evilFrame.Frame.ObserverRevision);
        Assert.Equal(progressBefore, domain.SphereProgress);
    }

    [Fact]
    public void Missing_host_view_is_not_synthesized_by_the_experience_adapter()
    {
        var domain = ActiveCast();
        var snapshot = AcademyPresentationSnapshot.Create(
            domain, MagicObserverProfile.Caster(ElementalAspect.Spirit),
            "academy-observer", 1, 1, "rev-1", AcademyGuidanceContext.OnCampus);

        Assert.Throws<ArgumentException>(() =>
            AcademyRenderFrameFactory.Create(snapshot, default));
    }
}