namespace TheSingularityWorkshop.Experiences.ElementalWeaving;
/// <summary>Host-neutral semantic and presentation identities; these are profile identifiers, not renderer assets or playback implementations.</summary>
public sealed record ElementalEmblemDefinition
{
    internal ElementalEmblemDefinition(ElementalIdentity identity, string semanticId, string glyphProfileId, string materialProfileId, string particleProfileId, string audioProfileId)
    {
        Identity = identity;
        SemanticId = Require(semanticId, nameof(semanticId));
        GlyphProfileId = Require(glyphProfileId, nameof(glyphProfileId));
        MaterialProfileId = Require(materialProfileId, nameof(materialProfileId));
        ParticleProfileId = Require(particleProfileId, nameof(particleProfileId));
        AudioProfileId = Require(audioProfileId, nameof(audioProfileId));
    }
    public ElementalIdentity Identity { get; }
    public string SemanticId { get; }
    public string GlyphProfileId { get; }
    public string MaterialProfileId { get; }
    public string ParticleProfileId { get; }
    public string AudioProfileId { get; }
    private static string Require(string value, string parameterName) { ArgumentException.ThrowIfNullOrWhiteSpace(value); return value.Trim(); }
}
