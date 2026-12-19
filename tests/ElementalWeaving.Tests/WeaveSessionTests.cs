using TheSingularityWorkshop.Experiences.ElementalWeaving;
using Xunit;
namespace TheSingularityWorkshop.Experiences.ElementalWeaving.Tests;
public sealed class WeaveSessionTests
{
    private static StrainPolicy SafeStrain() => new(0.8d, 0.98d, 0.05d, 0.2d);
    private static WeaveRecipe TwoPhaseRecipe(long maxGap = 300_000_000L) => new(
        "academy.two-element.lesson", 1, "academy-forward", ElementalAspect.Spirit, 0UL,
        [
            WeavePhase.SustainedHold("ignite-pair", ElementalAspect.Fire, ElementalAspect.Water, 100_000_000L),
            WeavePhase.SustainedHold("earth-air-switch", ElementalAspect.Earth, ElementalAspect.Air, 100_000_000L)
        ],
        maxGap,
        SafeStrain());
    private static WeaveContactObservation Contact(ElementalAspect aspect, bool press = false) =>
        new(aspect, affordanceAccepted: true, isHeld: true, secondaryButtonPressed: press);
    private static WeaveObservation Sample(long timestamp, ElementalAspect? left, ElementalAspect? right,
        bool leftTrigger = true, bool rightTrigger = true, bool tracking = true, bool frameValid = true,
        string frame = "academy-forward", bool leftPress = false, bool rightPress = false) =>
        new(timestamp, frame, frameValid, tracking, leftTrigger, rightTrigger,
            left.HasValue ? Contact(left.Value, leftPress) : null,
            right.HasValue ? Contact(right.Value, rightPress) : null);
    private static WeaveSession Start(WeaveRecipe recipe, long start = 0) =>
        WeaveSession.Start(recipe, "cast-fixture-01", new CastingAdmissionObservation(start, true, true));

    [Fact]
    public void Two_hand_hold_grows_arm_threads_and_sphere_then_completes_ordered_phases()
    {
        var session = Start(TwoPhaseRecipe());
        // Establish the accepted contact first; the evaluator cannot credit a hold interval before it observes the contact.
        session.Apply(Sample(1L, ElementalAspect.Fire, ElementalAspect.Water));
        var firstHalf = session.Apply(Sample(50_000_001L, ElementalAspect.Fire, ElementalAspect.Water));
        Assert.Equal(WeaveSessionState.InProgress, firstHalf.State);
        Assert.Equal(0.5d, firstHalf.PhaseProgress, 3);
        Assert.Equal(0.25d, firstHalf.SphereProgress, 3);
        Assert.Equal(2, firstHalf.Threads.Count);
        Assert.All(firstHalf.Threads, thread =>
        {
            Assert.Equal(0.5d, thread.HandToElbowProgress, 3);
            Assert.Equal(0.5d, thread.ElbowToSphereProgress, 3);
            Assert.Equal(0.5d, thread.Thickness, 3);
        });

        var firstComplete = session.Apply(Sample(100_000_001L, ElementalAspect.Fire, ElementalAspect.Water));
        Assert.Equal(1, firstComplete.CompletedPhaseCount);
        Assert.Equal(0.5d, firstComplete.SphereProgress, 3);
        Assert.Equal(2, firstComplete.AudioCues.Count);
        Assert.All(firstComplete.AudioCues, cue => Assert.True(cue.AudibleToAllObservers));

        // The next phase also needs an observed contact before its hold interval can accrue.
        session.Apply(Sample(100_000_002L, ElementalAspect.Earth, ElementalAspect.Air));
        var secondHalf = session.Apply(Sample(150_000_002L, ElementalAspect.Earth, ElementalAspect.Air));
        Assert.Equal(0.75d, secondHalf.SphereProgress, 3);
        var completed = session.Apply(Sample(200_000_002L, ElementalAspect.Earth, ElementalAspect.Air));
        Assert.Equal(WeaveSessionState.Completed, completed.State);
        Assert.Equal(1d, completed.SphereProgress);
        Assert.Equal(2, completed.CompletedPhaseCount);
        Assert.Equal(4, completed.Threads.Count);
        Assert.Equal(4, completed.AudioCues.Count);
        Assert.Equal(Enumerable.Range(0, 4), completed.AudioCues.Select(cue => (int)cue.Sequence));
    }

    [Fact]
    public void Switching_to_the_next_pair_does_not_skip_or_complete_the_current_phase()
    {
        var session = Start(TwoPhaseRecipe());
        session.Apply(Sample(50_000_000L, ElementalAspect.Fire, ElementalAspect.Water));
        var wrongPair = session.Apply(Sample(75_000_000L, ElementalAspect.Earth, ElementalAspect.Air));
        Assert.Equal(WeaveSessionState.InProgress, wrongPair.State);
        Assert.Equal(0d, wrongPair.PhaseProgress);
        Assert.Equal(0, wrongPair.CompletedPhaseCount);
        Assert.DoesNotContain(wrongPair.Threads, thread => thread.PhaseId == "ignite-pair");
    }

    [Fact]
    public void Recipe_can_declare_a_single_hand_phase()
    {
        var recipe = new WeaveRecipe("academy.single-hand", 1, "academy-forward", ElementalAspect.Spirit, 1UL,
            [WeavePhase.SustainedHold("left-only", ElementalAspect.Fire, null, 50_000_000L)],
            200_000_000L, SafeStrain());
        var session = Start(recipe);
        var firstContact = session.Apply(Sample(50_000_000L, ElementalAspect.Fire, null));
        Assert.Equal(0d, firstContact.PhaseProgress);
        var result = session.Apply(Sample(100_000_000L, ElementalAspect.Fire, null));
        Assert.Equal(WeaveSessionState.Completed, result.State);
        Assert.Single(result.Threads);
        Assert.Single(result.AudioCues);
        Assert.Equal(WeaveHand.Left, result.Threads[0].Hand);
    }

    [Fact]
    public void Alternating_press_recipe_rewards_faster_valid_alternation_and_emits_asset_bound_cues()
    {
        var recipe = new WeaveRecipe("academy.rhythm.lesson", 1, "academy-forward", ElementalAspect.Spirit, 2UL,
            [WeavePhase.AlternatingPresses("alternating-pair", ElementalAspect.Fire, ElementalAspect.Water, 3, 50_000_000L, 250_000_000L)],
            300_000_000L, SafeStrain());
        var session = Start(recipe);
        session.Apply(Sample(10_000_000L, ElementalAspect.Fire, ElementalAspect.Water, leftPress: true));
        session.Apply(Sample(110_000_000L, ElementalAspect.Fire, ElementalAspect.Water, rightPress: true));
        var completed = session.Apply(Sample(210_000_000L, ElementalAspect.Fire, ElementalAspect.Water, leftPress: true));

        Assert.Equal(WeaveSessionState.Completed, completed.State);
        Assert.Equal(0.75d, completed.RhythmPowerContribution, 3);
        Assert.Equal(2, completed.AudioCues.Count);
        Assert.All(completed.AudioCues, cue =>
        {
            Assert.Equal(0.75d, cue.Intensity, 3);
            Assert.False(string.IsNullOrWhiteSpace(cue.AudioAssetId));
            Assert.True(cue.AudibleToAllObservers);
        });
    }

    [Fact]
    public void Rejected_spatial_affordance_does_not_accumulate_weave_progress()
    {
        var session = Start(TwoPhaseRecipe());
        var result = session.Apply(new WeaveObservation(50_000_000L, "academy-forward", true, true, true, true,
            new WeaveContactObservation(ElementalAspect.Fire, affordanceAccepted: false, isHeld: true, secondaryButtonPressed: false),
            Contact(ElementalAspect.Water)));
        Assert.Equal(WeaveSessionState.InProgress, result.State);
        Assert.Equal(0d, result.PhaseProgress);
        Assert.Equal(0d, result.SphereProgress);
        Assert.Empty(result.Threads);
        Assert.Empty(result.AudioCues);
    }

    [Fact]
    public void Soul_recipe_uses_the_lower_anchor_and_only_its_selected_alignment_aspect()
    {
        var recipe = new WeaveRecipe("academy.soul.fixture", 1, "academy-forward", ElementalAspect.Soul, 3UL,
            [WeavePhase.SustainedHold("soul-fire", ElementalAspect.Soul, ElementalAspect.Fire, 50_000_000L)],
            200_000_000L, SafeStrain());
        var session = Start(recipe);
        Assert.Equal(ElementalAspect.Soul, session.RuneLayout.AlignmentAspect);
        Assert.True(session.RuneLayout.Placements.Skip(1).All(p => p.Position.Y > session.RuneLayout.Placements[0].Position.Y));
    }

    [Fact]
    public void Burnout_is_recipe_configured_and_prevents_completion()
    {
        var recipe = new WeaveRecipe("academy.strain.fixture", 1, "academy-forward", ElementalAspect.Spirit, 4UL,
            [WeavePhase.SustainedHold("long-hold", ElementalAspect.Fire, ElementalAspect.Water, 2_000_000_000L)],
            2_000_000_000L, new StrainPolicy(0.5d, 0.75d, 0.5d, 0d));
        var session = Start(recipe);
        session.Apply(Sample(1_000_000_000L, ElementalAspect.Fire, ElementalAspect.Water));
        session.Apply(Sample(2_000_000_000L, ElementalAspect.Fire, ElementalAspect.Water));
        var result = session.Apply(Sample(3_000_000_000L, ElementalAspect.Fire, ElementalAspect.Water));
        Assert.Equal(WeaveSessionState.BurnedOut, result.State);
        Assert.Equal(WeaveInterruptionReason.Burnout, result.InterruptionReason);
        Assert.Equal(0, result.CompletedPhaseCount);
        Assert.True(result.StrainWarning);
        Assert.Empty(result.AudioCues);
    }

    [Theory]
    [InlineData(false, true, true, true, "academy-forward", WeaveInterruptionReason.TrackingLost)]
    [InlineData(true, false, true, true, "academy-forward", WeaveInterruptionReason.InvalidFrame)]
    [InlineData(true, true, false, true, "academy-forward", WeaveInterruptionReason.TriggerReleased)]
    [InlineData(true, true, true, true, "other-frame", WeaveInterruptionReason.InvalidFrame)]
    public void Unsafe_tracking_frame_or_trigger_state_interrupts(bool tracking, bool frameValid, bool leftTrigger, bool rightTrigger, string frame, WeaveInterruptionReason expected)
    {
        var session = Start(TwoPhaseRecipe());
        var result = session.Apply(Sample(10_000_000L, ElementalAspect.Fire, ElementalAspect.Water,
            leftTrigger, rightTrigger, tracking, frameValid, frame));
        Assert.Equal(WeaveSessionState.Interrupted, result.State);
        Assert.Equal(expected, result.InterruptionReason);
    }

    [Fact]
    public void Stale_and_out_of_order_observations_interrupt_without_progress()
    {
        var stale = Start(TwoPhaseRecipe(50_000_000L)).Apply(Sample(60_000_000L, ElementalAspect.Fire, ElementalAspect.Water));
        Assert.Equal(WeaveInterruptionReason.StaleObservation, stale.InterruptionReason);
        var session = Start(TwoPhaseRecipe());
        var outOfOrder = session.Apply(Sample(0L, ElementalAspect.Fire, ElementalAspect.Water));
        Assert.Equal(WeaveInterruptionReason.NonMonotonicTimestamp, outOfOrder.InterruptionReason);
    }

    [Fact]
    public void Cancellation_is_explicit_and_terminal()
    {
        var session = Start(TwoPhaseRecipe());
        var result = session.Cancel();
        Assert.Equal(WeaveSessionState.Interrupted, result.State);
        Assert.Equal(WeaveInterruptionReason.Cancelled, result.InterruptionReason);
        Assert.Throws<InvalidOperationException>(() => session.Apply(Sample(10_000_000L, ElementalAspect.Fire, ElementalAspect.Water)));
    }

    [Fact]
    public void Recipe_rejects_the_non_selected_alignment_aspect()
    {
        Assert.Throws<ArgumentException>(() => new WeaveRecipe("bad", 1, "academy-forward", ElementalAspect.Spirit, 0UL,
            [WeavePhase.SustainedHold("wrong-alignment", ElementalAspect.Soul, ElementalAspect.Fire, 10L)],
            100L, SafeStrain()));
    }

    [Fact]
    public void Recipe_seed_keeps_rune_identity_stable_across_casts()
    {
        var recipe = TwoPhaseRecipe();
        var first = Start(recipe);
        var second = WeaveSession.Start(recipe, "cast-fixture-02", new CastingAdmissionObservation(0L, true, true));
        Assert.Equal(first.RuneLayout.Seed, second.RuneLayout.Seed);
        Assert.Equal(first.RuneLayout.Placements, second.RuneLayout.Placements);
    }

    [Fact]
    public void Session_start_requires_both_triggers()
    {
        Assert.Throws<InvalidOperationException>(() => WeaveSession.Start(
            TwoPhaseRecipe(), "cast-fixture-02", new CastingAdmissionObservation(0L, true, false)));
    }
}
