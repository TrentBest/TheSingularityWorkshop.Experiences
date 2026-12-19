namespace TheSingularityWorkshop.Experiences.ElementalWeaving;
/// <summary>Creates reproducible five-emblem casting layouts; Spirit is uppermost and Soul lowermost.</summary>
public static class RuneLayoutGenerator
{
    /// <summary>Provides the current schema version value for the Academy domain.</summary>
    public const int CurrentSchemaVersion = 1;
    private static readonly (double X, double Y)[] UnitVertices =
    [
        // Five consecutive vertices at 72-degree intervals, starting at the upper anchor.
        (0d, 1d), (-0.9510565162951535d, 0.3090169943749475d),
        (-0.5877852522924731d, -0.8090169943749475d),
        (0.5877852522924731d, -0.8090169943749475d),
        (0.9510565162951535d, 0.3090169943749475d)
    ];
    /// <summary>Creates a regular pentagon with exactly one Spirit/Soul alignment aspect and four seeded common aspects.</summary>
    public static RuneLayout Create(ulong seed, ElementalAspect alignmentAspect, string coordinateFrameId, double radiusMeters = 0.35d)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(coordinateFrameId);
        if (alignmentAspect is not (ElementalAspect.Spirit or ElementalAspect.Soul))
            throw new ArgumentOutOfRangeException(nameof(alignmentAspect), alignmentAspect, "Alignment aspect must be Spirit or Soul.");
        if (!double.IsFinite(radiusMeters) || radiusMeters <= 0d)
            throw new ArgumentOutOfRangeException(nameof(radiusMeters), "Radius must be finite and greater than zero.");
        var common = new[] { ElementalAspect.Earth, ElementalAspect.Water, ElementalAspect.Air, ElementalAspect.Fire };
        Shuffle(common, seed);
        var orientation = alignmentAspect == ElementalAspect.Spirit ? 1d : -1d;
        var placements = new RunePlacement[5];
        for (var i = 0; i < placements.Length; i++)
        {
            var aspect = i == 0 ? alignmentAspect : common[i - 1];
            var vertex = UnitVertices[i];
            placements[i] = new RunePlacement(i, aspect, new RunePositionMeters(vertex.X * radiusMeters * orientation, vertex.Y * radiusMeters * orientation, 0d));
        }
        return new RuneLayout(CurrentSchemaVersion, seed, coordinateFrameId.Trim(), radiusMeters, alignmentAspect, placements);
    }
    private static void Shuffle(ElementalAspect[] values, ulong seed)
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
