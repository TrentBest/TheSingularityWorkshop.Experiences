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
    public int SchemaVersion { get; }
    public ulong Seed { get; }
    public string CoordinateFrameId { get; }
    public double RadiusMeters { get; }
    public ElementalAspect AlignmentAspect { get; }
    public IReadOnlyList<RunePlacement> Placements => _placements;
}
