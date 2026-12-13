namespace TheSingularityWorkshop.Experiences.ElementalWeaving;
public readonly record struct RunePositionMeters(double X, double Y, double Z);
public readonly record struct RunePlacement(int VertexIndex, ElementalIdentity Element, RunePositionMeters Position);
/// <summary>Immutable five-emblem layout. Vertex zero is the active alignment emblem.</summary>
public sealed class RuneLayout
{
    private readonly IReadOnlyList<RunePlacement> _placements;
    internal RuneLayout(int schemaVersion, ulong seed, string coordinateFrameId, double radiusMeters, ElementalIdentity alignmentEmblem, IEnumerable<RunePlacement> placements)
    {
        SchemaVersion = schemaVersion; Seed = seed; CoordinateFrameId = coordinateFrameId; RadiusMeters = radiusMeters; AlignmentEmblem = alignmentEmblem;
        _placements = Array.AsReadOnly(placements.ToArray());
    }
    public int SchemaVersion { get; }
    public ulong Seed { get; }
    public string CoordinateFrameId { get; }
    public double RadiusMeters { get; }
    public ElementalIdentity AlignmentEmblem { get; }
    public IReadOnlyList<RunePlacement> Placements => _placements;
}
