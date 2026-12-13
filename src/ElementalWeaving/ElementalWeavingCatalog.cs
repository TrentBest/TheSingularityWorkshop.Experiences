namespace TheSingularityWorkshop.Experiences.ElementalWeaving;

/// <summary>Elemental identities available to the Academy. A cast selects Spirit or Soul, never both.</summary>
public enum ElementalAspect
{
    /// <summary>Combustion, flame and heat.</summary>
    Fire,
    /// <summary>Flowing liquid and fluid force.</summary>
    Water,
    /// <summary>Moving air, pressure and vortices.</summary>
    Air,
    /// <summary>Stone, soil and mineral matter.</summary>
    Earth,
    /// <summary>The upper alignment emblem.</summary>
    Spirit,
    /// <summary>The lower alignment emblem.</summary>
    Soul
}

/// <summary>How an element must be materially evidenced in its emblem, not merely painted as a symbol.</summary>
/// <param name="PrimaryMedium">The material or medium that composes the emblem.</param>
/// <param name="MotionOrStructure">The element-specific motion or internal structure.</param>
/// <param name="ReadabilityCue">The cue that makes the element recognizable.</param>
public sealed record ElementalEmblemMaterial(string PrimaryMedium, string MotionOrStructure, string ReadabilityCue);

/// <summary>Semantic audio identity. These are cue descriptors, not audio assets or an audio engine.</summary>
/// <param name="QuietTexture">The element's quiet or initial acoustic texture.</param>
/// <param name="SustainedBody">The element's sustained acoustic body.</param>
/// <param name="PeakCharacter">The element's peak-intensity acoustic character.</param>
/// <param name="SpatialCharacter">The intended spatial character of the sound.</param>
public sealed record ElementalAudioIdentity(string QuietTexture, string SustainedBody, string PeakCharacter, string SpatialCharacter);

/// <summary>Immutable authored identity joining an element to its emblem and acoustic grammar.</summary>
/// <param name="Aspect">The stable elemental identity.</param>
/// <param name="DisplayName">The learner-facing display name.</param>
/// <param name="Emblem">The element-authored material grammar.</param>
/// <param name="Audio">The element-authored acoustic grammar.</param>
public sealed record ElementalIdentity(ElementalAspect Aspect, string DisplayName, ElementalEmblemMaterial Emblem, ElementalAudioIdentity Audio);

/// <summary>A rune's stable identity and location on the casting plane.</summary>
/// <param name="Aspect">The element assigned to this vertex.</param>
/// <param name="VertexIndex">The stable vertex index in the pentagon.</param>
/// <param name="X">Horizontal coordinate in the declared frame.</param>
/// <param name="Y">Vertical coordinate in the declared frame.</param>
/// <param name="Z">Depth coordinate in the declared frame.</param>
public sealed record RunePlacement(ElementalAspect Aspect, int VertexIndex, double X, double Y, double Z);

/// <summary>
/// Five active rune placements for one cast: Fire, Water, Air, Earth, and exactly one of Spirit or Soul.
/// The alignment emblem anchors the top vertex for Spirit or bottom vertex for Soul.
/// </summary>
public sealed record CastingRuneLayout
{
    internal CastingRuneLayout(ulong seed, string coordinateFrameId, double radiusMeters, IReadOnlyList<RunePlacement> placements)
    {
        Seed = seed;
        CoordinateFrameId = coordinateFrameId;
        RadiusMeters = radiusMeters;
        Placements = placements;
    }

    public ulong Seed { get; }
    public string CoordinateFrameId { get; }
    public double RadiusMeters { get; }
    public IReadOnlyList<RunePlacement> Placements { get; }
}

/// <summary>
/// Deterministic, host-independent five-rune layout. The Spirit/Soul emblem anchors the upper/lower
/// vertex respectively; the four common elements are permuted with SplitMix64 and Fisher-Yates.
/// </summary>
public static class CastingRuneLayoutFactory
{
    private static readonly ElementalAspect[] CommonAspects =
        [ElementalAspect.Earth, ElementalAspect.Water, ElementalAspect.Air, ElementalAspect.Fire];

    private static readonly (double X, double Y)[] CommonVertices =
    [
        (0d, 1d),
        (-0.5877852522924731d, 0.8090169943749475d),
        (-0.9510565162951535d, -0.3090169943749474d),
        (0.9510565162951535d, -0.3090169943749474d),
        (0.5877852522924735d, 0.8090169943749475d)
    ];

    public static CastingRuneLayout Create(
        ulong seed,
        ElementalAspect alignmentAspect,
        string coordinateFrameId = "viewer-forward",
        double radiusMeters = 0.35d)
    {
        if (alignmentAspect is not (ElementalAspect.Spirit or ElementalAspect.Soul))
            throw new ArgumentOutOfRangeException(nameof(alignmentAspect), "A cast must select exactly one of Spirit or Soul.");
        ArgumentException.ThrowIfNullOrWhiteSpace(coordinateFrameId);
        if (!double.IsFinite(radiusMeters) || radiusMeters <= 0d)
            throw new ArgumentOutOfRangeException(nameof(radiusMeters), "Radius must be finite and positive.");

        var common = (ElementalAspect[])CommonAspects.Clone();
        var random = new StableRandom(seed);
        for (var i = common.Length - 1; i > 0; i--)
        {
            var j = (int)(random.NextUInt64() % (ulong)(i + 1));
            (common[i], common[j]) = (common[j], common[i]);
        }

        var sign = alignmentAspect == ElementalAspect.Spirit ? 1d : -1d;
        var placements = new RunePlacement[5];
        for (var i = 0; i < placements.Length; i++)
        {
            var aspect = i == 0 ? alignmentAspect : common[i - 1];
            var vertex = CommonVertices[i];
            placements[i] = new RunePlacement(aspect, i, vertex.X * radiusMeters * sign, vertex.Y * radiusMeters * sign, 0d);
        }

        return new CastingRuneLayout(seed, coordinateFrameId.Trim(), radiusMeters, Array.AsReadOnly(placements));
    }

    private struct StableRandom(ulong state)
    {
        private ulong _state = state;

        public ulong NextUInt64()
        {
            // SplitMix64: deterministic across runtimes and platforms.
            _state = unchecked(_state + 0x9E3779B97F4A7C15UL);
            var value = _state;
            value = unchecked((value ^ (value >> 30)) * 0xBF58476D1CE4E5B9UL);
            value = unchecked((value ^ (value >> 27)) * 0x94D049BB133111EBUL);
            return value ^ (value >> 31);
        }
    }
}

/// <summary>
/// A recipe-authorized casting sound event. Audibility is shared-world: visual magical perception
/// never suppresses the sound for an observer.
/// </summary>
public sealed record CastingAudioCue
{
    /// <summary>Creates a validated shared-world casting cue.</summary>
    /// <param name="aspect">The elemental identity.</param>
    /// <param name="recipeId">The authorizing recipe identifier.</param>
    /// <param name="intensity">Finite normalized intensity from zero through one.</param>
    /// <param name="sequence">Non-negative producer sequence number.</param>
    public CastingAudioCue(ElementalAspect aspect, string recipeId, double intensity, long sequence)
    {
        if (!Enum.IsDefined(aspect)) throw new ArgumentOutOfRangeException(nameof(aspect));
        ArgumentException.ThrowIfNullOrWhiteSpace(recipeId);
        if (!double.IsFinite(intensity) || intensity is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(intensity), "Intensity must be finite and normalized to [0, 1].");
        if (sequence < 0) throw new ArgumentOutOfRangeException(nameof(sequence));
        Aspect = aspect; RecipeId = recipeId; Intensity = intensity; Sequence = sequence;
    }
    /// <summary>The elemental identity producing the cue.</summary>
    public ElementalAspect Aspect { get; }
    /// <summary>The stable recipe identifier that authorized the cue.</summary>
    public string RecipeId { get; }
    /// <summary>Recipe-authorized normalized intensity; the host maps this to safe output levels.</summary>
    public double Intensity { get; }
    /// <summary>Monotonic event sequence within the producer's stream.</summary>
    public long Sequence { get; }
    /// <summary>Always true: visual magical perception is not an audio-muting policy.</summary>
    public bool AudibleToAllObservers => true;
}

/// <summary>
/// Canonical Academy elemental identities and semantic event factory. Rendering, asset lookup,
/// spatialization, mixing and hardware output belong to host adapters.
/// </summary>
/// <summary>Canonical elemental identity catalog and shared-world cue factory.</summary>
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

    /// <summary>All six authored identities in stable enum order.</summary>
    public static IReadOnlyCollection<ElementalIdentity> All => Identities.Values.OrderBy(x => x.Aspect).ToArray();

    /// <summary>Gets one authored identity.</summary>
    /// <param name="aspect">The requested elemental aspect.</param>
    /// <returns>The immutable elemental identity.</returns>
    public static ElementalIdentity Get(ElementalAspect aspect) =>
        Identities.TryGetValue(aspect, out var identity) ? identity : throw new ArgumentOutOfRangeException(nameof(aspect));

    /// <summary>Creates a shared-world cue from an already-authorized recipe event.</summary>
    /// <param name="aspect">The elemental source of the sound event.</param>
    /// <param name="recipeId">The recipe that authorized the event.</param>
    /// <param name="intensity">Finite normalized recipe-authorized intensity.</param>
    /// <param name="sequence">Non-negative producer sequence number.</param>
    /// <returns>A validated semantic cue for host playback adapters.</returns>
    public static CastingAudioCue CreateCastingCue(ElementalAspect aspect, string recipeId, double intensity, long sequence) =>
        new(aspect, recipeId, intensity, sequence);
}
