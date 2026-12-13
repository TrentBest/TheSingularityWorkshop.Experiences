using TheSingularityWorkshop.Experiences.ElementalWeaving;
using Xunit;

namespace TheSingularityWorkshop.Experiences.ElementalWeaving.Tests;

public sealed class ElementalWeavingCatalogTests
{
    [Fact]
    public void CatalogDefinesFiveDistinctMaterialAndAcousticIdentities()
    {
        var identities = ElementalWeavingCatalog.All;

        Assert.Equal(5, identities.Count);
        Assert.Equal(5, identities.Select(x => x.Aspect).Distinct().Count());
        Assert.All(identities, identity =>
        {
            Assert.False(string.IsNullOrWhiteSpace(identity.Emblem.PrimaryMedium));
            Assert.False(string.IsNullOrWhiteSpace(identity.Emblem.MotionOrStructure));
            Assert.False(string.IsNullOrWhiteSpace(identity.Audio.QuietTexture));
            Assert.False(string.IsNullOrWhiteSpace(identity.Audio.PeakCharacter));
        });
        Assert.NotEqual(
            ElementalWeavingCatalog.Get(ElementalAspect.Fire).Audio.PeakCharacter,
            ElementalWeavingCatalog.Get(ElementalAspect.Water).Audio.PeakCharacter);
        Assert.NotEqual(
            ElementalWeavingCatalog.Get(ElementalAspect.Earth).Audio.PeakCharacter,
            ElementalWeavingCatalog.Get(ElementalAspect.Spirit).Audio.PeakCharacter);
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