namespace TheSingularityWorkshop.Experiences.ElementalWeaving;
public static class RuneLayoutGenerator
{
    public const int CurrentSchemaVersion = 1;
    private static readonly (double X, double Y)[] UnitVertices =
    [
        (0d, 1d), (-0.5877852522924731d, 0.8090169943749475d),
        (-0.9510565162951535d, -0.3090169943749474d),
        (0.9510565162951535d, -0.3090169943749474d),
        (0.5877852522924731d, 0.8090169943749475d)
    ];
    /// <summary>Creates a regular pentagon. Spirit is uppermost; Soul is lowermost; four common elements are seeded.</summary>
    public static RuneLayout Create(ulong seed, ElementalIdentity alignmentEmblem, string coordinateFrameId, double radiusMeters = 0.35d)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(coordinateFrameId);
        if (!ElementalIdentityRules.IsAlignmentEmblem(alignmentEmblem))
            throw new ArgumentOutOfRangeException(nameof(alignmentEmblem), alignmentEmblem, "A layout requires exactly one alignment emblem: Spirit or Soul.");
        if (!double.IsFinite(radiusMeters) || radiusMeters <= 0d)
            throw new ArgumentOutOfRangeException(nameof(radiusMeters), "Radius must be finite and greater than zero.");
        var common = new[] { ElementalIdentity.Earth, ElementalIdentity.Water, ElementalIdentity.Air, ElementalIdentity.Fire };
        Shuffle(common, seed);
        var orientation = alignmentEmblem == ElementalIdentity.Spirit ? 1d : -1d;
        var placements = new RunePlacement[5];
        for (var i = 0; i < placements.Length; i++)
        {
            var element = i == 0 ? alignmentEmblem : common[i - 1];
            var vertex = UnitVertices[i];
            placements[i] = new RunePlacement(i, element, new RunePositionMeters(vertex.X * radiusMeters * orientation, vertex.Y * radiusMeters * orientation, 0d));
        }
        return new RuneLayout(CurrentSchemaVersion, seed, coordinateFrameId.Trim(), radiusMeters, alignmentEmblem, placements);
    }
    private static void Shuffle(ElementalIdentity[] values, ulong seed)
    {
        var state = seed;
        for (var i = values.Length - 1; i > 0; i--)
        {
            var selected = (int)(NextSplitMix64(ref state) % (ulong)(i + 1));
            (values[i], values[selected]) = (values[selected], values[i]);
        }
    }
    private static ulong NextSplitMix64(ref ulong state)
    {
        unchecked
        {
            state += 0x9E3779B97F4A7C15UL;
            var value = state;
            value = (value ^ (value >> 30)) * 0xBF58476D1CE4E5B9UL;
            value = (value ^ (value >> 27)) * 0x94D049BB133111EBUL;
            return value ^ (value >> 31);
        }
    }
}
