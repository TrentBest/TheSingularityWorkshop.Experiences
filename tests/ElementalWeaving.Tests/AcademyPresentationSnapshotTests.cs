using TheSingularityWorkshop.Experiences.ElementalWeaving;
using Xunit;

namespace TheSingularityWorkshop.Experiences.ElementalWeaving.Tests;

public sealed class AcademyPresentationSnapshotTests
{
    private static StrainPolicy SafeStrain() => new(0.8d, 0.98d, 0.05d, 0.2d);

    private static WeaveSessionSnapshot ActiveCast()
    {
        var recipe = new WeaveRecipe(
            "academy.presentation.fixture", 1, "academy-forward", ElementalAspect.Spirit, 0UL,
            [WeavePhase.SustainedHold("ignite-pair", ElementalAspect.Fire, ElementalAspect.Soul, 100_000_000L)],
            300_000_000L, SafeStrain());
        var session = WeaveSession.Start(
            recipe, "cast-presentation-01",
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

    [Fact]
    public void Snapshot_preserves_authority_identity_revisions_and_deterministic_rune_ids()
    {
        var domain = ActiveCast();
        var observer = MagicObserverProfile.Caster(ElementalAspect.Spirit);
        var first = AcademyPresentationSnapshot.Create(
            domain, observer, "observer-01", 7, 12, "session-rev-12", AcademyGuidanceContext.OnCampus);
        var second = AcademyPresentationSnapshot.Create(
            domain, observer, "observer-01", 7, 12, "session-rev-12", AcademyGuidanceContext.OnCampus);

        Assert.Equal(AcademyPresentationSnapshot.CurrentSchemaVersion, first.SchemaVersion);
        Assert.Equal(domain.CastId, first.CastId);
        Assert.Equal(domain.RecipeId, first.RecipeId);
        Assert.Equal(12L, first.SourceRevision);
        Assert.Equal("session-rev-12", first.SourceRevisionId);
        Assert.Equal(7L, first.ObserverRevision);
        Assert.Equal(domain.RuneLayout.CoordinateFrameId, first.CoordinateFrameId);
        Assert.Equal(5, first.Runes.Count);
        Assert.Equal(first.Runes, second.Runes);
        Assert.Equal(first.Threads, second.Threads);
        Assert.Equal(first.Runes.Select(r => r.SemanticId), first.Runes.Select(r => r.SemanticId).Distinct());
        Assert.All(first.Runes, rune => Assert.True(rune.Visible));
        Assert.Equal(2, first.Threads.Count);
        Assert.All(first.Threads, thread => Assert.True(thread.Visible));
        Assert.True(first.SphereVisible);
        Assert.True(first.HandPositionsVisible);
    }

    [Fact]
    public void Observer_filtering_changes_only_presentation_visibility_not_domain_progress()
    {
        var domain = ActiveCast();
        var before = domain.SphereProgress;
        var observer = MagicObserverProfile.MagicUser(ElementalAspect.Spirit);
        var projected = AcademyPresentationSnapshot.Create(
            domain, observer, "observer-spirit", 3, 12, "session-rev-12", AcademyGuidanceContext.OnCampus);

        Assert.Contains(projected.Runes, rune => rune.Aspect == ElementalAspect.Soul && !rune.Visible);
        Assert.Contains(projected.Runes, rune => rune.Aspect == ElementalAspect.Fire && rune.Visible);
        Assert.Contains(projected.Threads, thread => thread.Aspect == ElementalAspect.Soul && !thread.Visible);
        Assert.Contains(projected.Threads, thread => thread.Aspect == ElementalAspect.Fire && thread.Visible);
        Assert.True(projected.SphereVisible);
        Assert.Equal(before, domain.SphereProgress);
        Assert.Equal(domain.Threads.Count, projected.Threads.Count);
    }

    [Fact]
    public void Non_magic_observer_gets_no_in_progress_visuals_but_guidance_policy_is_independent()
    {
        var domain = ActiveCast();
        var projected = AcademyPresentationSnapshot.Create(
            domain, MagicObserverProfile.NonMagicUser(), "observer-public", 1, 12, "session-rev-12",
            AcademyGuidanceContext.BeyondCampus);

        Assert.All(projected.Runes, rune => Assert.False(rune.Visible));
        Assert.All(projected.Threads, thread => Assert.False(thread.Visible));
        Assert.False(projected.HandPositionsVisible);
        Assert.False(projected.SphereVisible);
        Assert.False(projected.Guidance.GhostedHandPositions);
        Assert.True(projected.Guidance.Context == AcademyGuidanceContext.BeyondCampus);
    }

    [Fact]
    public void Missing_provenance_and_negative_revisions_are_rejected()
    {
        var domain = ActiveCast();
        var observer = MagicObserverProfile.Caster(ElementalAspect.Spirit);
        Assert.Throws<ArgumentException>(() => AcademyPresentationSnapshot.Create(
            domain, observer, "observer", 0, 0, " ", AcademyGuidanceContext.OnCampus));
        Assert.Throws<ArgumentOutOfRangeException>(() => AcademyPresentationSnapshot.Create(
            domain, observer, "observer", -1, 0, "revision", AcademyGuidanceContext.OnCampus));
        Assert.Throws<ArgumentOutOfRangeException>(() => AcademyPresentationSnapshot.Create(
            domain, observer, "observer", 0, -1, "revision", AcademyGuidanceContext.OnCampus));
    }
}
