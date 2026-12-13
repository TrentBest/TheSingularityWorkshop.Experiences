using TheSingularityWorkshop.Experiences.ElementalWeaving;
using Xunit;

namespace TheSingularityWorkshop.Experiences.ElementalWeaving.Tests;

public sealed class ElementalWeavingCatalogTests
{
    [Fact]
    public void CatalogDefinesSixDistinctMaterialAndAcousticIdentities()
    {
        var identities = ElementalWeavingCatalog.All;
        Assert.Equal(6, identities.Count);
        Assert.Equal(6, identities.Select(x => x.Aspect).Distinct().Count());
        Assert.All(identities, identity =>
        {
            Assert.False(string.IsNullOrWhiteSpace(identity.Emblem.PrimaryMedium));
            Assert.False(string.IsNullOrWhiteSpace(identity.Emblem.MotionOrStructure));
            Assert.False(string.IsNullOrWhiteSpace(identity.Audio.QuietTexture));
            Assert.False(string.IsNullOrWhiteSpace(identity.Audio.PeakCharacter));
        });
        Assert.NotEqual(ElementalWeavingCatalog.Get(ElementalAspect.Spirit).Audio.PeakCharacter,
            ElementalWeavingCatalog.Get(ElementalAspect.Soul).Audio.PeakCharacter);
    }

    [Theory]
    [InlineData(ElementalAspect.Spirit)]
    [InlineData(ElementalAspect.Soul)]
    public void LayoutContainsFourCommonRunesAndExactlyOneAlignmentRune(ElementalAspect alignment)
    {
        var layout = CastingRuneLayoutFactory.Create(12345, alignment);
        Assert.Equal(5, layout.Placements.Count);
        Assert.Equal(5, layout.Placements.Select(x => x.VertexIndex).Distinct().Count());
        Assert.Equal(5, layout.Placements.Select(x => x.Aspect).Distinct().Count());
        Assert.Contains(layout.Placements, x => x.Aspect == ElementalAspect.Fire);
        Assert.Contains(layout.Placements, x => x.Aspect == ElementalAspect.Water);
        Assert.Contains(layout.Placements, x => x.Aspect == ElementalAspect.Air);
        Assert.Contains(layout.Placements, x => x.Aspect == ElementalAspect.Earth);
        Assert.Contains(layout.Placements, x => x.Aspect == alignment);
        Assert.DoesNotContain(layout.Placements, x => x.Aspect == (alignment == ElementalAspect.Spirit ? ElementalAspect.Soul : ElementalAspect.Spirit));
    }

    [Fact]
    public void LayoutIsDeterministicAndUsesRegularPentagonVertices()
    {
        var first = CastingRuneLayoutFactory.Create(8675309, ElementalAspect.Spirit);
        var second = CastingRuneLayoutFactory.Create(8675309, ElementalAspect.Spirit);
        Assert.Equal(first.Placements, second.Placements);
        Assert.All(first.Placements, p => Assert.Equal(1d, Math.Sqrt(p.X * p.X + p.Y * p.Y), 10));
        var distances = (from a in first.Placements from b in first.Placements
                         where a.VertexIndex < b.VertexIndex
                         select Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2))).ToArray();
        Assert.Equal(10, distances.Length);
        Assert.Equal(2, distances.DistinctBy(x => Math.Round(x, 10)).Count());
    }

    [Fact]
    public void SeedZeroMatchesTheAcademyPreviewGoldenVector()
    {
        var layout = CastingRuneLayoutFactory.Create(0UL, ElementalAspect.Spirit);
        Assert.Equal(new[] { ElementalAspect.Spirit, ElementalAspect.Air, ElementalAspect.Water, ElementalAspect.Earth, ElementalAspect.Fire },
            layout.Placements.Select(x => x.Aspect));
    }

    [Fact]
    public void SpiritAndSoulAnchorOppositeVerticalVertices()
    {
        var spirit = CastingRuneLayoutFactory.Create(42UL, ElementalAspect.Spirit);
        var soul = CastingRuneLayoutFactory.Create(42UL, ElementalAspect.Soul);
        Assert.True(spirit.Placements[0].Y > 0d);
        Assert.True(soul.Placements[0].Y < 0d);
        Assert.All(spirit.Placements.Skip(1), p => Assert.True(p.Y < spirit.Placements[0].Y));
        Assert.All(soul.Placements.Skip(1), p => Assert.True(p.Y > soul.Placements[0].Y));
    }

    [Fact]
    public void DifferentSeedsCanChangeRunePermutation()
    {
        var first = CastingRuneLayoutFactory.Create(1, ElementalAspect.Spirit);
        var second = CastingRuneLayoutFactory.Create(2, ElementalAspect.Spirit);
        Assert.False(first.Placements.Select(x => x.Aspect).SequenceEqual(second.Placements.Select(x => x.Aspect)));
    }

    [Theory]
    [InlineData(ElementalAspect.Fire)]
    [InlineData(ElementalAspect.Water)]
    [InlineData(ElementalAspect.Air)]
    [InlineData(ElementalAspect.Earth)]
    public void LayoutRejectsNonAlignmentFifthAspect(ElementalAspect aspect)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CastingRuneLayoutFactory.Create(1, aspect));
    }

    [Fact]
    public void CastingCueIsAudibleRegardlessOfVisualMagicalPerception()
    {
        var cue = ElementalWeavingCatalog.CreateCastingCue(ElementalAspect.Fire, "academy.fire.seed", 0.12, 42);
        Assert.True(cue.AudibleToAllObservers);
        Assert.Equal(0.12, cue.Intensity);
        Assert.Equal(42, cue.Sequence);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(-0.01)]
    [InlineData(1.01)]
    public void RejectsInvalidRecipeIntensity(double intensity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ElementalWeavingCatalog.CreateCastingCue(ElementalAspect.Water, "academy.water.seed", intensity, 1));
    }

    [Fact]
    public void RejectsMissingRecipeAndNegativeSequence()
    {
        Assert.Throws<ArgumentException>(() =>
            ElementalWeavingCatalog.CreateCastingCue(ElementalAspect.Air, " ", 0.5, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ElementalWeavingCatalog.CreateCastingCue(ElementalAspect.Air, "academy.air.seed", 0.5, -1));
    }
}
