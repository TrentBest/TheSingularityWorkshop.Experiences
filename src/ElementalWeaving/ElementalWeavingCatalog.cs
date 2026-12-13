namespace TheSingularityWorkshop.Experiences.ElementalWeaving;
/// <summary>The six elemental identities available to a cast: four common aspects and two mutually exclusive alignment aspects.</summary>
public enum ElementalAspect
{
    /// <summary>Represents the fire aspect in the Academy contract.</summary>
    Fire,
    /// <summary>Represents the water aspect in the Academy contract.</summary>
    Water,
    /// <summary>Represents the air aspect in the Academy contract.</summary>
    Air,
    /// <summary>Represents the earth aspect in the Academy contract.</summary>
    Earth,
    /// <summary>Represents the spirit aspect in the Academy contract.</summary>
    Spirit,
    /// <summary>Represents the soul aspect in the Academy contract.</summary>
    Soul
}
/// <summary>How an element is materially evidenced in its emblem, not merely painted as a symbol.</summary>
public sealed record ElementalEmblemMaterial(string PrimaryMedium, string MotionOrStructure, string ReadabilityCue);
/// <summary>Authored acoustic descriptors and the stable identity of the corresponding Experience-owned source asset; hosts still own playback.</summary>
public sealed record ElementalAudioIdentity(string AssetId, string QuietTexture, string SustainedBody, string PeakCharacter, string SpatialCharacter);
/// <summary>Immutable authored identity joining an element to its emblem and acoustic grammar.</summary>
public sealed record ElementalIdentity(ElementalAspect Aspect, string DisplayName, ElementalEmblemMaterial Emblem, ElementalAudioIdentity Audio);
/// <summary>A recipe-authorized casting sound event. Shared-world audibility is independent of visual magical perception.</summary>
public sealed record CastingAudioCue
{
    internal CastingAudioCue(ElementalAspect aspect, string recipeId, double intensity, long sequence, string audioAssetId)
    {
        if (!Enum.IsDefined(aspect)) throw new ArgumentOutOfRangeException(nameof(aspect));
        ArgumentException.ThrowIfNullOrWhiteSpace(recipeId);
        ArgumentException.ThrowIfNullOrWhiteSpace(audioAssetId);
        if (!double.IsFinite(intensity) || intensity is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(intensity), "Intensity must be finite and normalized to [0, 1].");
        if (sequence < 0) throw new ArgumentOutOfRangeException(nameof(sequence));
        Aspect = aspect; RecipeId = recipeId.Trim(); AudioAssetId = audioAssetId.Trim(); Intensity = intensity; Sequence = sequence;
    }
    /// <summary>Provides the aspect value for the Academy domain.</summary>
    public ElementalAspect Aspect { get; }
    /// <summary>Provides the recipe id value for the Academy domain.</summary>
    public string RecipeId { get; }
    /// <summary>Provides the audio asset id value for the Academy domain.</summary>
    public string AudioAssetId { get; }
    /// <summary>Provides the intensity value for the Academy domain.</summary>
    public double Intensity { get; }
    /// <summary>Provides the sequence value for the Academy domain.</summary>
    public long Sequence { get; }
    /// <summary>Provides the audible to all observers value for the Academy domain.</summary>
    public bool AudibleToAllObservers => true;
}
/// <summary>Canonical Academy identities and semantic casting-audio event factory. Hosts own rendering and playback.</summary>
public static class ElementalWeavingCatalog
{
    private static readonly IReadOnlyDictionary<ElementalAspect, ElementalIdentity> Identities =
        new Dictionary<ElementalAspect, ElementalIdentity>
        {
            [ElementalAspect.Fire] = new(ElementalAspect.Fire, "Fire",
                new("Living flame", "Licks, curls and turbulent tongues of fire", "Heat shimmer and ember falloff"),
                new("academy.element.fire.v1", "A quiet dry crackle", "Layered combustion, flame rush and ember pops", "A broad inferno-like roar at peak intensity", "Close, warm, turbulent and expanding")),
            [ElementalAspect.Water] = new(ElementalAspect.Water, "Water",
                new("Flowing water", "Streams, sheets, droplets and suspended currents", "Refraction, caustics and continuous fluid motion"),
                new("academy.element.water.v1", "A delicate trickle", "Layered flowing, splashing and rushing water", "A powerful waterfall-like roar at peak intensity", "Fluid, enveloping and directionally flowing")),
            [ElementalAspect.Air] = new(ElementalAspect.Air, "Air",
                new("Moving air made visible by its effects", "Vortices, pressure ripples, dust and displaced matter", "Distortion, particulate motion and pressure gradients"),
                new("academy.element.air.v1", "A faint passing breeze", "Wind through gaps, leaves and resonant surfaces", "A deep tornado-like rotational roar at peak intensity", "Diffuse, directional and rotational")),
            [ElementalAspect.Earth] = new(ElementalAspect.Earth, "Earth",
                new("Stone, soil and mineral matter", "Fractures, strata, grains and interlocking rock", "Geological weight, grain and structural continuity"),
                new("academy.element.earth.v1", "A low granular shift", "Grinding stone, settling grit and tectonic resonance", "A massive subterranean fracture and rockslide", "Grounded, low-frequency and physically weighty")),
            [ElementalAspect.Spirit] = new(ElementalAspect.Spirit, "Spirit",
                new("Luminous anima and coherent living essence", "Breathing filaments, pulses and resonant aetheric forms", "A distinct inner radiance and rhythmic coherence"),
                new("academy.alignment.spirit.v1", "A delicate harmonic breath", "Layered chimes, voiced resonance and living harmonics", "A vast choir-like harmonic swell at peak intensity", "Intimate, spatially coherent and resonant")),
            [ElementalAspect.Soul] = new(ElementalAspect.Soul, "Soul",
                new("Anima, memory and vital essence", "Layered soul filaments, memory echoes and inward-pulsing forms", "Distinct inner-depth shimmer and echoing patterns"),
                new("academy.alignment.soul.v1", "A low, intimate soul-hum", "Layered memory echoes and resonant undertones", "A vast, enveloping soul-chorus at peak intensity", "Deep, enveloping and inward-resonant"))
        };
    /// <summary>Provides the all value for the Academy domain.</summary>
    public static IReadOnlyCollection<ElementalIdentity> All => Identities.Values.OrderBy(x => x.Aspect).ToArray();
    /// <summary>Executes get for the declared Academy contract.</summary>
    public static ElementalIdentity Get(ElementalAspect aspect) =>
        Identities.TryGetValue(aspect, out var identity) ? identity : throw new ArgumentOutOfRangeException(nameof(aspect));
    /// <summary>Creates a shared-world cue from an already-authorized recipe event.</summary>
    public static CastingAudioCue CreateCastingCue(ElementalAspect aspect, string recipeId, double intensity, long sequence) =>
        new(aspect, recipeId, intensity, sequence, Get(aspect).Audio.AssetId);
}
