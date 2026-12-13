using TheSingularityWorkshop.Experiences.ElementalWeaving;
using Xunit;

namespace TheSingularityWorkshop.Experiences.ElementalWeaving.Tests;

public sealed class RuneLayoutGeneratorTests
{
    [Theory]
    [InlineData(ElementalIdentity.Spirit, 1d)]
    [InlineData(ElementalIdentity.Soul, -1d)]
    public void Layout_has_four_common_elements_and_one_alignment_emblem(ElementalIdentity alignment, double sign)
    {
        var layout = RuneLayoutGenerator.Create(42UL, alignment, "viewer-forward");
        Assert.Equal(1, layout.SchemaVersion);
        Assert.Equal(5, layout.Placements.Count);
        Assert.Equal(5, layout.Placements.Select(x => x.Element).Distinct().Count());
        Assert.Equal(alignment, layout.Placements[0].Element);
        Assert.Single(layout.Placements.Where(x => ElementalIdentityRules.IsAlignmentEmblem(x.Element)));
        Assert.Equal(4, layout.Placements.Count(x => ElementalIdentityRules.IsCommonElement(x.Element)));
        foreach (var placement in layout.Placements.Skip(1))
            Assert.True(sign > 0d ? placement.Position.Y < layout.Placements[0].Position.Y : placement.Position.Y > layout.Placements[0].Position.Y);
    }

    [Fact]
    public void Layout_is_regular_and_all_vertices_have_equal_radius()
    {
        const double radius = 0.42d;
        var layout = RuneLayoutGenerator.Create(0UL, ElementalIdentity.Spirit, "viewer-forward", radius);
        foreach (var p in layout.Placements)
        {
            var distance = Math.Sqrt(p.Position.X * p.Position.X + p.Position.Y * p.Position.Y + p.Position.Z * p.Position.Z);
            Assert.InRange(Math.Abs(distance - radius), 0d, 1e-9d);
            Assert.Equal(0d, p.Position.Z);
        }
        var expectedEdge = 2d * radius * Math.Sin(Math.PI / 5d);
        for (var i = 0; i < 5; i++)
        {
            var a = layout.Placements[i].Position;
            var b = layout.Placements[(i + 1) % 5].Position;
            var edge = Math.Sqrt(Math.Pow(b.X - a.X, 2d) + Math.Pow(b.Y - a.Y, 2d));
            Assert.InRange(Math.Abs(edge - expectedEdge), 0d, 1e-9d);
        }
    }

    [Fact]
    public void Seed_zero_matches_the_shared_golden_vector()
    {
        var a = RuneLayoutGenerator.Create(0UL, ElementalIdentity.Spirit, "viewer-forward");
        var b = RuneLayoutGenerator.Create(0UL, ElementalIdentity.Spirit, "viewer-forward");
        Assert.Equal(a.Placements, b.Placements);
        Assert.Equal(new[] { ElementalIdentity.Spirit, ElementalIdentity.Air, ElementalIdentity.Water, ElementalIdentity.Earth, ElementalIdentity.Fire }, a.Placements.Select(x => x.Element));
    }

    [Fact]
    public void Layout_rejects_invalid_alignment_frame_and_radius()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => RuneLayoutGenerator.Create(1UL, ElementalIdentity.Fire, "viewer-forward"));
        Assert.Throws<ArgumentException>(() => RuneLayoutGenerator.Create(1UL, ElementalIdentity.Spirit, " "));
        Assert.Throws<ArgumentOutOfRangeException>(() => RuneLayoutGenerator.Create(1UL, ElementalIdentity.Spirit, "viewer-forward", 0d));
        Assert.Throws<ArgumentOutOfRangeException>(() => RuneLayoutGenerator.Create(1UL, ElementalIdentity.Spirit, "viewer-forward", double.NaN));
    }
}

public sealed class CastingAdmissionEvaluatorTests
{
    [Fact]
    public void Both_triggers_are_required_for_admission()
    {
        var result = CastingAdmissionEvaluator.Evaluate(new CastingAdmissionObservation(123L, true, true));
        Assert.True(result.IsAdmitted);
        Assert.Equal(CastingAdmissionStatus.Admitted, result.Status);
        Assert.Equal(123L, result.TimestampNanoseconds);
    }

    [Theory]
    [InlineData(false, false, CastingAdmissionStatus.BothTriggersMissing)]
    [InlineData(false, true, CastingAdmissionStatus.LeftTriggerMissing)]
    [InlineData(true, false, CastingAdmissionStatus.RightTriggerMissing)]
    public void Partial_trigger_state_is_rejected(bool left, bool right, CastingAdmissionStatus expected)
    {
        var result = CastingAdmissionEvaluator.Evaluate(new CastingAdmissionObservation(1L, left, right));
        Assert.False(result.IsAdmitted);
        Assert.Equal(expected, result.Status);
    }

    [Fact]
    public void Negative_monotonic_time_is_rejected() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new CastingAdmissionObservation(-1L, true, true));
}

public sealed class ElementalEmblemCatalogTests
{
    [Fact]
    public void Six_emblems_have_unique_authored_profiles()
    {
        Assert.Equal(6, ElementalEmblemCatalog.All.Count);
        Assert.Equal(6, ElementalEmblemCatalog.All.Select(x => x.SemanticId).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(6, ElementalEmblemCatalog.All.Select(x => x.GlyphProfileId).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(6, ElementalEmblemCatalog.All.Select(x => x.MaterialProfileId).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(6, ElementalEmblemCatalog.All.Select(x => x.ParticleProfileId).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(6, ElementalEmblemCatalog.All.Select(x => x.AudioProfileId).Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void Sound_intent_selects_profile_without_owning_playback()
    {
        var intent = new ElementalSoundIntent("cast-01", ElementalIdentity.Fire, 0.75d, 900L);
        Assert.Equal("audio.element.fire", intent.AudioProfileId);
        Assert.Equal(0.75d, intent.NormalizedIntensity);
        Assert.Equal(900L, intent.TimestampNanoseconds);
    }

    [Fact]
    public void Sound_intent_rejects_invalid_intensity_and_time()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ElementalSoundIntent("cast-01", ElementalIdentity.Fire, 1.1d, 0L));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ElementalSoundIntent("cast-01", ElementalIdentity.Fire, 0.5d, -1L));
    }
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
        Assert.Equal(kind, policy.Kind);
        Assert.Same(reference, policy.RuleReference);
        Assert.Equal("SURPS", reference.Authority);
    }

    [Fact]
    public void Neutral_policy_has_no_reference() =>
        Assert.Null(new AlignmentInteractionPolicy(AlignmentInteractionKind.None).RuleReference);

    [Theory]
    [InlineData(AlignmentInteractionKind.Required)]
    [InlineData(AlignmentInteractionKind.Reinforcing)]
    [InlineData(AlignmentInteractionKind.Reductive)]
    public void Non_neutral_policy_cannot_omit_SURPS_reference(AlignmentInteractionKind kind) =>
        Assert.Throws<ArgumentException>(() => new AlignmentInteractionPolicy(kind));
}
