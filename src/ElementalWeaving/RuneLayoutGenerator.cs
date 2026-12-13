namespace TheSingularityWorkshop.Experiences.ElementalWeaving;
/// <summary>Creates reproducible five-emblem casting layouts with the Spirit anchor uppermost.</summary>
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
    /// <summary>Creates a regular pentagon with Spirit at vertex zero and the four common aspects seeded across the remaining vertices.</summary>
    public static RuneLayout Create(ulong seed, string coordinateFrameId, double radiusMeters = 0.35d)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(coordinateFrameId);
        if (!double.IsFinite(radiusMeters) || radiusMeters <= 0d)
            throw new ArgumentOutOfRangeException(nameof(radiusMeters), "Radius must be finite and greater than zero.");
        var common = new[] { ElementalAspect.Earth, ElementalAspect.Water, ElementalAspect.Air, ElementalAspect.Fire };
        Shuffle(common, seed);
        var placements = new RunePlacement[5];
        for (var i = 0; i < placements.Length; i++)
        {
            var aspect = i == 0 ? ElementalAspect.Spirit : common[i - 1];
            var vertex = UnitVertices[i];
            placements[i] = new RunePlacement(i, aspect, new RunePositionMeters(vertex.X * radiusMeters, vertex.Y * radiusMeters, 0d));
        }
        return new RuneLayout(CurrentSchemaVersion, seed, coordinateFrameId.Trim(), radiusMeters, placements);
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
