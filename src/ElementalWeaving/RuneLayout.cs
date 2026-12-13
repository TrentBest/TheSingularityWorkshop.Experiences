namespace TheSingularityWorkshop.Experiences.ElementalWeaving;
/// <summary>A point on the casting plane, expressed in metres in the declared local frame.</summary>
public readonly record struct RunePositionMeters(double X, double Y, double Z);
/// <summary>One aspect assigned to a regular-pentagon vertex.</summary>
public readonly record struct RunePlacement(int VertexIndex, ElementalAspect Aspect, RunePositionMeters Position);
/// <summary>Immutable five-emblem layout with exactly four common aspects and one alignment aspect.</summary>
public sealed class RuneLayout
{
    private readonly IReadOnlyList<RunePlacement> _placements;
    internal RuneLayout(int schemaVersion, ulong seed, string coordinateFrameId, double radiusMeters, ElementalAspect alignmentAspect, IEnumerable<RunePlacement> placements)
    {
        SchemaVersion = schemaVersion; Seed = seed; CoordinateFrameId = coordinateFrameId; RadiusMeters = radiusMeters; AlignmentAspect = alignmentAspect;
        _placements = Array.AsReadOnly(placements.ToArray());
    }
    /// <summary>Provides the schema version value for the Academy domain.</summary>
    public int SchemaVersion { get; }
    /// <summary>Provides the seed value for the Academy domain.</summary>
    public ulong Seed { get; }
    /// <summary>Provides the coordinate frame id value for the Academy domain.</summary>
    public string CoordinateFrameId { get; }
    /// <summary>Provides the radius meters value for the Academy domain.</summary>
    public double RadiusMeters { get; }
    /// <summary>Provides the alignment aspect value for the Academy domain.</summary>
    public ElementalAspect AlignmentAspect { get; }
    /// <summary>Provides the placements value for the Academy domain.</summary>
    public IReadOnlyList<RunePlacement> Placements => _placements;
}
