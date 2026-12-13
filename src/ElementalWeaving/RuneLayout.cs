namespace TheSingularityWorkshop.Experiences.ElementalWeaving;
/// <summary>A point on the casting plane, expressed in metres in the declared local frame.</summary>
public readonly record struct RunePositionMeters(double X, double Y, double Z);
/// <summary>One aspect assigned to a regular-pentagon vertex.</summary>
public readonly record struct RunePlacement(int VertexIndex, ElementalAspect Aspect, RunePositionMeters Position);
/// <summary>Immutable five-emblem layout. The current canon-bound aspect is Spirit at the upper vertex.</summary>
public sealed class RuneLayout
{
    private readonly IReadOnlyList<RunePlacement> _placements;
    internal RuneLayout(int schemaVersion, ulong seed, string coordinateFrameId, double radiusMeters, IEnumerable<RunePlacement> placements)
    {
        SchemaVersion = schemaVersion; Seed = seed; CoordinateFrameId = coordinateFrameId; RadiusMeters = radiusMeters;
        _placements = Array.AsReadOnly(placements.ToArray());
    }
    public int SchemaVersion { get; }
    public ulong Seed { get; }
    public string CoordinateFrameId { get; }
    public double RadiusMeters { get; }
    public ElementalAspect AlignmentAspect => ElementalAspect.Spirit;
    public IReadOnlyList<RunePlacement> Placements => _placements;
}
