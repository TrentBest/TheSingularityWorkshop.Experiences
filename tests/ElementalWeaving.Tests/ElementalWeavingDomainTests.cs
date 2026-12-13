using TheSingularityWorkshop.Experiences.ElementalWeaving;
using Xunit;
namespace TheSingularityWorkshop.Experiences.ElementalWeaving.Tests;
public sealed class RuneLayoutGeneratorTests
{
    [Theory]
    [InlineData(ElementalAspect.Spirit, 1d)]
    [InlineData(ElementalAspect.Soul, -1d)]
    public void Layout_has_four_common_aspects_and_one_alignment_aspect(ElementalAspect alignment, double verticalSign)
    {
        var layout = RuneLayoutGenerator.Create(42UL, alignment, "viewer-forward");
        Assert.Equal(1, layout.SchemaVersion); Assert.Equal(5, layout.Placements.Count);
        Assert.Equal(5, layout.Placements.Select(x => x.Aspect).Distinct().Count());
        Assert.Equal(alignment, layout.AlignmentAspect); Assert.Equal(alignment, layout.Placements[0].Aspect);
        Assert.Equal(4, layout.Placements.Count(x => x.Aspect is ElementalAspect.Earth or ElementalAspect.Water or ElementalAspect.Air or ElementalAspect.Fire));
        foreach (var placement in layout.Placements.Skip(1))
            Assert.True(verticalSign > 0d ? placement.Position.Y < layout.Placements[0].Position.Y : placement.Position.Y > layout.Placements[0].Position.Y);
    }
    [Fact]
    public void Layout_is_regular_and_all_vertices_have_equal_radius()
    {
        const double radius = 0.42d;
        var layout = RuneLayoutGenerator.Create(0UL, ElementalAspect.Spirit, "viewer-forward", radius);
        foreach (var p in layout.Placements)
        {
            var distance = Math.Sqrt(p.Position.X * p.Position.X + p.Position.Y * p.Position.Y + p.Position.Z * p.Position.Z);
            Assert.InRange(Math.Abs(distance - radius), 0d, 1e-9d); Assert.Equal(0d, p.Position.Z);
        }
        var expectedEdge = 2d * radius * Math.Sin(Math.PI / 5d);
        for (var i = 0; i < 5; i++)
        {
            var a = layout.Placements[i].Position; var b = layout.Placements[(i + 1) % 5].Position;
            var edge = Math.Sqrt(Math.Pow(b.X - a.X, 2d) + Math.Pow(b.Y - a.Y, 2d));
            Assert.InRange(Math.Abs(edge - expectedEdge), 0d, 1e-9d);
        }
    }
    [Fact]
    public void Seed_zero_matches_shared_golden_vector()
    {
        var first = RuneLayoutGenerator.Create(0UL, ElementalAspect.Spirit, "viewer-forward");
        var second = RuneLayoutGenerator.Create(0UL, ElementalAspect.Spirit, "viewer-forward");
        Assert.Equal(first.Placements, second.Placements);
        Assert.Equal(new[] { ElementalAspect.Spirit, ElementalAspect.Air, ElementalAspect.Water, ElementalAspect.Earth, ElementalAspect.Fire }, first.Placements.Select(x => x.Aspect));
    }
    [Fact]
    public void Layout_rejects_invalid_alignment_frame_and_radius()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => RuneLayoutGenerator.Create(1UL, ElementalAspect.Fire, "viewer-forward"));
        Assert.Throws<ArgumentException>(() => RuneLayoutGenerator.Create(1UL, ElementalAspect.Spirit, " "));
        Assert.Throws<ArgumentOutOfRangeException>(() => RuneLayoutGenerator.Create(1UL, ElementalAspect.Spirit, "viewer-forward", 0d));
        Assert.Throws<ArgumentOutOfRangeException>(() => RuneLayoutGenerator.Create(1UL, ElementalAspect.Spirit, "viewer-forward", double.NaN));
    }
}
public sealed class CastingAdmissionEvaluatorTests
{
    [Fact]
    public void Both_triggers_are_required_for_admission()
    {
        var result = CastingAdmissionEvaluator.Evaluate(new CastingAdmissionObservation(123L, true, true));
        Assert.True(result.IsAdmitted); Assert.Equal(CastingAdmissionStatus.Admitted, result.Status); Assert.Equal(123L, result.TimestampNanoseconds);
    }
    [Theory]
    [InlineData(false, false, CastingAdmissionStatus.BothTriggersMissing)]
    [InlineData(false, true, CastingAdmissionStatus.LeftTriggerMissing)]
    [InlineData(true, false, CastingAdmissionStatus.RightTriggerMissing)]
    public void Partial_trigger_state_is_rejected(bool left, bool right, CastingAdmissionStatus expected)
    {
        var result = CastingAdmissionEvaluator.Evaluate(new CastingAdmissionObservation(1L, left, right));
        Assert.False(result.IsAdmitted); Assert.Equal(expected, result.Status);
    }
    [Fact]
    public void Negative_monotonic_time_is_rejected() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new CastingAdmissionObservation(-1L, true, true));
}
public sealed class AlignmentInteractionPolicyTests
{
    [Theory]
    [InlineData(AlignmentInteractionKind.Required)]
    [InlineData(AlignmentInteractionKind.Reinforcing)]
    [InlineData(AlignmentInteractionKind.Reductive)]
    public void Non_neutral_interactions_require_opaque_SURPS_reference(AlignmentInteractionKind kind)
    {
        var reference = new SurpsRuleReference("fixture.rule", "fixture-version");
        var policy = new AlignmentInteractionPolicy(kind, reference);
        Assert.Equal(kind, policy.Kind); Assert.Same(reference, policy.RuleReference); Assert.Equal("SURPS", reference.Authority);
    }
    [Fact]
    public void Neutral_policy_has_no_reference() => Assert.Null(new AlignmentInteractionPolicy(AlignmentInteractionKind.None).RuleReference);
    [Theory]
    [InlineData(AlignmentInteractionKind.Required)]
    [InlineData(AlignmentInteractionKind.Reinforcing)]
    [InlineData(AlignmentInteractionKind.Reductive)]
    public void Non_neutral_policy_cannot_omit_SURPS_reference(AlignmentInteractionKind kind) =>
        Assert.Throws<ArgumentException>(() => new AlignmentInteractionPolicy(kind));
}
