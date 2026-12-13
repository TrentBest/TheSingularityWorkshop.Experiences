using TheSingularityWorkshop.Experiences.ElementalWeaving;
using Xunit;
namespace TheSingularityWorkshop.Experiences.ElementalWeaving.Tests;
public sealed class ElementalWeavingCatalogTests
{
    [Fact]
    public void Catalog_defines_six_distinct_material_and_acoustic_identities()
    {
        var identities = ElementalWeavingCatalog.All;
        Assert.Equal(6, identities.Count);
        Assert.Equal(6, identities.Select(x => x.Aspect).Distinct().Count());
        Assert.Equal(6, identities.Select(x => x.Audio.AssetId).Distinct(StringComparer.Ordinal).Count());
        Assert.All(identities, identity =>
        {
            Assert.False(string.IsNullOrWhiteSpace(identity.Emblem.PrimaryMedium));
            Assert.False(string.IsNullOrWhiteSpace(identity.Emblem.MotionOrStructure));
            Assert.False(string.IsNullOrWhiteSpace(identity.Emblem.ReadabilityCue));
            Assert.False(string.IsNullOrWhiteSpace(identity.Audio.QuietTexture));
            Assert.False(string.IsNullOrWhiteSpace(identity.Audio.SustainedBody));
            Assert.False(string.IsNullOrWhiteSpace(identity.Audio.PeakCharacter));
            Assert.False(string.IsNullOrWhiteSpace(identity.Audio.SpatialCharacter));
        });
        Assert.NotEqual(ElementalWeavingCatalog.Get(ElementalAspect.Spirit).Emblem.PrimaryMedium, ElementalWeavingCatalog.Get(ElementalAspect.Soul).Emblem.PrimaryMedium);
        Assert.NotEqual(ElementalWeavingCatalog.Get(ElementalAspect.Spirit).Audio.PeakCharacter, ElementalWeavingCatalog.Get(ElementalAspect.Soul).Audio.PeakCharacter);
    }
    [Fact]
    public void Casting_cue_is_audible_regardless_of_visual_magical_perception()
    {
        var cue = ElementalWeavingCatalog.CreateCastingCue(ElementalAspect.Fire, "academy.fire.seed", 0.12, 42);
        Assert.True(cue.AudibleToAllObservers);
        Assert.Equal(0.12, cue.Intensity);
        Assert.Equal(ElementalWeavingCatalog.Get(ElementalAspect.Fire).Audio.AssetId, cue.AudioAssetId);
        Assert.Equal(42, cue.Sequence);
    }
    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(-0.01)]
    [InlineData(1.01)]
    public void Rejects_invalid_recipe_intensity(double intensity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ElementalWeavingCatalog.CreateCastingCue(ElementalAspect.Water, "academy.water.seed", intensity, 1));
    }
    [Fact]
    public void Rejects_missing_recipe_and_negative_sequence()
    {
        Assert.Throws<ArgumentException>(() => ElementalWeavingCatalog.CreateCastingCue(ElementalAspect.Air, " ", 0.5, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => ElementalWeavingCatalog.CreateCastingCue(ElementalAspect.Air, "academy.air.seed", 0.5, -1));
    }
}
