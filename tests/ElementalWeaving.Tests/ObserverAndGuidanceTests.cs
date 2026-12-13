using TheSingularityWorkshop.Experiences.ElementalWeaving;
using Xunit;
namespace TheSingularityWorkshop.Experiences.ElementalWeaving.Tests;
public sealed class MagicPerceptionPolicyTests
{
    private static WeaveThreadContribution Thread(ElementalAspect aspect) => new("fixture-phase", WeaveHand.Left, aspect, 0.5d, 0.5d, 0.5d);
    [Fact]
    public void Spirit_aligned_magic_user_cannot_see_Soul_but_sees_common_threads_and_hears_all_cues()
    {
        var observer = MagicObserverProfile.MagicUser(ElementalAspect.Spirit);
        Assert.True(MagicPerceptionPolicy.CanSeeInProgressAspect(observer, ElementalAspect.Spirit));
        Assert.True(MagicPerceptionPolicy.CanSeeInProgressAspect(observer, ElementalAspect.Fire));
        Assert.False(MagicPerceptionPolicy.CanSeeInProgressAspect(observer, ElementalAspect.Soul));
        Assert.True(MagicPerceptionPolicy.CanSeeHandPositions(observer));
        Assert.True(MagicPerceptionPolicy.CanSeePostElbowContribution(observer, Thread(ElementalAspect.Fire)));
        Assert.False(MagicPerceptionPolicy.CanSeePostElbowContribution(observer, Thread(ElementalAspect.Soul)));
        Assert.True(MagicPerceptionPolicy.CanSeeInProgressSphere(observer, [Thread(ElementalAspect.Fire)]));
        Assert.False(MagicPerceptionPolicy.CanSeeInProgressSphere(observer, [Thread(ElementalAspect.Soul)]));
        var cue = ElementalWeavingCatalog.CreateCastingCue(ElementalAspect.Soul, "fixture.recipe", 0.5d, 0L);
        Assert.True(MagicPerceptionPolicy.CanHearCastingAudio(observer, cue));
    }
    [Fact]
    public void Soul_aligned_magic_user_cannot_see_Spirit_but_sees_Soul_and_common_aspects()
    {
        var observer = MagicObserverProfile.MagicUser(ElementalAspect.Soul);
        Assert.True(MagicPerceptionPolicy.CanSeeInProgressAspect(observer, ElementalAspect.Soul));
        Assert.False(MagicPerceptionPolicy.CanSeeInProgressAspect(observer, ElementalAspect.Spirit));
        Assert.True(MagicPerceptionPolicy.CanSeeInProgressAspect(observer, ElementalAspect.Water));
        Assert.True(MagicPerceptionPolicy.CanSeeInProgressSphere(observer, [Thread(ElementalAspect.Soul)]));
    }
    [Fact]
    public void Caster_sees_own_in_progress_magic_sphere_and_hand_positions()
    {
        var observer = MagicObserverProfile.Caster(ElementalAspect.Spirit);
        Assert.True(MagicPerceptionPolicy.CanSeeInProgressAspect(observer, ElementalAspect.Soul));
        Assert.True(MagicPerceptionPolicy.CanSeeHandPositions(observer));
        Assert.True(MagicPerceptionPolicy.CanSeeInProgressSphere(observer, []));
    }
    [Fact]
    public void Non_magic_user_sees_no_in_progress_magic_but_hears_cues_and_sees_completion()
    {
        var observer = MagicObserverProfile.NonMagicUser();
        Assert.False(MagicPerceptionPolicy.CanSeeInProgressAspect(observer, ElementalAspect.Fire));
        Assert.False(MagicPerceptionPolicy.CanSeeHandPositions(observer));
        Assert.False(MagicPerceptionPolicy.CanSeePostElbowContribution(observer, Thread(ElementalAspect.Fire)));
        Assert.False(MagicPerceptionPolicy.CanSeeInProgressSphere(observer, [Thread(ElementalAspect.Fire)]));
        var cue = ElementalWeavingCatalog.CreateCastingCue(ElementalAspect.Fire, "fixture.recipe", 0.5d, 0L);
        Assert.True(MagicPerceptionPolicy.CanHearCastingAudio(observer, cue));
        Assert.True(MagicPerceptionPolicy.CanSeeCompletedManifestation(observer));
    }
}
public sealed class AcademyGuidancePolicyTests
{
    [Fact]
    public void Campus_exposes_the_complete_instructional_affordance_set()
    {
        var guidance = AcademyGuidancePolicy.Resolve(AcademyGuidanceContext.OnCampus);
        Assert.True(guidance.GhostedHandPositions);
        Assert.True(guidance.EmblemConnectionOrder);
        Assert.True(guidance.ParticipatingHandCues);
        Assert.True(guidance.SimultaneousConnectionCues);
        Assert.True(guidance.RhythmAlternationCues);
        Assert.True(guidance.SustainedHoldCues);
        Assert.True(guidance.IdealGestureReplay);
        Assert.True(guidance.AccessibleStrainWarnings);
    }
    [Fact]
    public void Beyond_campus_removes_instruction_without_changing_the_spell_system()
    {
        var guidance = AcademyGuidancePolicy.Resolve(AcademyGuidanceContext.BeyondCampus);
        Assert.False(guidance.GhostedHandPositions);
        Assert.False(guidance.EmblemConnectionOrder);
        Assert.False(guidance.ParticipatingHandCues);
        Assert.False(guidance.SimultaneousConnectionCues);
        Assert.False(guidance.RhythmAlternationCues);
        Assert.False(guidance.SustainedHoldCues);
        Assert.False(guidance.IdealGestureReplay);
        Assert.False(guidance.AccessibleStrainWarnings);
    }
    [Fact]
    public void Unknown_guidance_context_is_rejected() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => AcademyGuidancePolicy.Resolve((AcademyGuidanceContext)99));
}
