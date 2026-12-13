namespace TheSingularityWorkshop.Experiences.ElementalWeaving;

/// <summary>Elemental identities available to the Academy. A cast selects Spirit or Soul, never both.</summary>
public enum ElementalAspect { Fire, Water, Air, Earth, Spirit, Soul }

/// <summary>How an element must be materially evidenced in its emblem, not merely painted as a symbol.</summary>
public sealed record ElementalEmblemMaterial(string PrimaryMedium, string MotionOrStructure, string ReadabilityCue);

/// <summary>Semantic audio identity. These are cue descriptors, not audio assets or an audio engine.</summary>
public sealed record ElementalAudioIdentity(string QuietTexture, string SustainedBody, string PeakCharacter, string SpatialCharacter);

/// <summary>Immutable authored identity joining an element to its emblem and acoustic grammar.</summary>
public sealed record ElementalIdentity(ElementalAspect Aspect, string DisplayName, ElementalEmblemMaterial Emblem, ElementalAudioIdentity Audio);

/// <summary>A rune's stable identity and location on the normalized casting plane.</summary>
public sealed record RunePlacement(ElementalAspect Aspect, int VertexIndex, double X, double Y, double AngleRadians);

/// <summary>
/// Five active rune placements for one cast: Fire, Water, Air, Earth, and exactly one of Spirit or Soul.
/// Coordinates are normalized to a unit-radius regular pentagon; index zero is at the top.
/// </summary>
public sealed record CastingRuneLayout
{
    internal CastingRuneLayout(int seed, IReadOnlyList<RunePlacement> placements)
    {
        Seed = seed;
        Placements = placements;
    }

    public int Seed { get; }
    public IReadOnlyList<RunePlacement> Placements { get; }
}

/// <summary>
/// Deterministic, host-independent five-rune layout. A fixed PRNG and Fisher-Yates permutation keep
/// the same seed reproducible without depending on System.Random implementation details.
/// </summary>
public static class CastingRuneLayoutFactory
{
    private static readonly ElementalAspect[] CommonAspects =
        [ElementalAspect.Fire, ElementalAspect.Water, ElementalAspect.Air, ElementalAspect.Earth];

    public static CastingRuneLayout Create(int seed, ElementalAspect alignmentAspect)
    {
        if (alignmentAspect is not (ElementalAspect.Spirit or ElementalAspect.Soul))
            throw new ArgumentOutOfRangeException(nameof(alignmentAspect), "A cast must select exactly one of Spirit or Soul.");

        var aspects = new ElementalAspect[5];
        Array.Copy(CommonAspects, aspects, CommonAspects.Length);
        aspects[4] = alignmentAspect;

        var random = new StableRandom(unchecked((uint)seed));
        for (var i = aspects.Length - 1; i > 0; i--)
        {
            var j = (int)(random.NextUInt() % (uint)(i + 1));
            (aspects[i], aspects[j]) = (aspects[j], aspects[i]);
        }

        var placements = new RunePlacement[5];
        for (var i = 0; i < placements.Length; i++)
        {
            var angle = -Math.PI / 2 + (2 * Math.PI * i / 5);
            placements[i] = new RunePlacement(
                aspects[i], i, Math.Cos(angle), Math.Sin(angle), angle);
        }

        return new CastingRuneLayout(seed, Array.AsReadOnly(placements));
    }

    private struct StableRandom(uint state)
    {
        private uint _state = state == 0 ? 0x9E3779B9u : state;

        public uint NextUInt()
        {
            // xorshift32: deterministic across runtimes and platforms.
            _state ^= _state << 13;
            _state ^= _state >> 17;
            _state ^= _state << 5;
            return _state;
        }
    }
}

/// <summary>
/// A recipe-authorized casting sound event. Audibility is shared-world: visual magical perception
/// never suppresses the sound for an observer.
/// </summary>
public sealed record CastingAudioCue
{
    public CastingAudioCue(ElementalAspect aspect, string recipeId, double intensity, long sequence)
    {
        if (!Enum.IsDefined(aspect)) throw new ArgumentOutOfRangeException(nameof(aspect));
        ArgumentException.ThrowIfNullOrWhiteSpace(recipeId);
        if (!double.IsFinite(intensity) || intensity is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(intensity), "Intensity must be finite and normalized to [0, 1].");
        if (sequence < 0) throw new ArgumentOutOfRangeException(nameof(sequence));
        Aspect = aspect; RecipeId = recipeId; Intensity = intensity; Sequence = sequence;
    }
    public ElementalAspect Aspect { get; }
    public string RecipeId { get; }
    /// <summary>Recipe-authorized normalized intensity; the host maps this to safe output levels.</summary>
    public double Intensity { get; }
    public long Sequence { get; }
    /// <summary>Always true: visual magical perception is not an audio-muting policy.</summary>
    public bool AudibleToAllObservers => true;
}

/// <summary>
/// Canonical Academy elemental identities and semantic event factory. Rendering, asset lookup,
/// spatialization, mixing and hardware output belong to host adapters.
/// </summary>
public static class ElementalWeavingCatalog
{
    private static readonly IReadOnlyDictionary<ElementalAspect, ElementalIdentity> Identities =
        new Dictionary<ElementalAspect, ElementalIdentity>
        {
            [ElementalAspect.Fire] = new(ElementalAspect.Fire, "Fire",
                new("Living flame", "Licks, curls and turbulent tongues of fire", "Visible heat shimmer and ember falloff"),
                new("A quiet dry crackle", "Layered combustion, flame rush and ember pops", "A broad inferno-like roar at peak intensity", "Close, warm, turbulent and expanding")),
            [ElementalAspect.Water] = new(ElementalAspect.Water, "Water",
                new("Flowing water", "Streams, sheets, droplets and suspended currents", "Refraction, caustics and continuous fluid motion"),
                new("A delicate trickle", "Layered flowing, splashing and rushing water", "A powerful waterfall-like roar at peak intensity", "Fluid, enveloping and directionally flowing")),
            [ElementalAspect.Air] = new(ElementalAspect.Air, "Air",
                new("Moving air made visible by its effects", "Vortices, pressure ripples, dust and displaced matter", "Distortion, particulate motion and pressure gradients"),
                new("A faint passing breeze", "Wind through gaps, leaves and resonant surfaces", "A deep tornado-like rotational roar at peak intensity", "Diffuse, directional and rotational")),
            [ElementalAspect.Earth] = new(ElementalAspect.Earth, "Earth",
                new("Stone, soil and mineral matter", "Fractures, strata, grains and interlocking rock", "Geological weight, grain and structural continuity"),
                new("A low granular shift", "Grinding stone, settling grit and tectonic resonance", "A massive subterranean fracture and rockslide", "Grounded, low-frequency and physically weighty")),
            [ElementalAspect.Spirit] = new(ElementalAspect.Spirit, "Spirit",
                new("Luminous anima and coherent living essence", "Breathing filaments, pulses and resonant aetheric forms", "A distinct inner radiance and rhythmic coherence"),
                new("A delicate harmonic breath", "Layered chimes, voiced resonance and living harmonics", "A vast choir-like harmonic swell at peak intensity", "Intimate, spatially coherent and resonant")),
            [ElementalAspect.Soul] = new(ElementalAspect.Soul, "Soul",
                new("Embodied memory and animating presence", "Interwoven traces, echoes and coherent personal motifs", "A recognizable signature that remains distinct from Spirit"),
                new("A subtle remembered tone", "Layered breath, intimate resonance and returning motifs", "A powerful gathering of interwoven voices and memory", "Personal, enveloping and motif-driven"))
        };

    public static IReadOnlyCollection<ElementalIdentity> All => Identities.Values.OrderBy(x => x.Aspect).ToArray();
    public static ElementalIdentity Get(ElementalAspect aspect) =>
        Identities.TryGetValue(aspect, out var identity) ? identity : throw new ArgumentOutOfRangeException(nameof(aspect));

    /// <summary>Creates a shared-world cue from an already-authorized recipe event.</summary>
    public static CastingAudioCue CreateCastingCue(ElementalAspect aspect, string recipeId, double intensity, long sequence) =>
        new(aspect, recipeId, intensity, sequence);
}
