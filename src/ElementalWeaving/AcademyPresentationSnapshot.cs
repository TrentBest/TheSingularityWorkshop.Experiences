namespace TheSingularityWorkshop.Experiences.ElementalWeaving;

/// <summary>
/// Immutable, observer-filtered projection of an evaluated cast for Renderer/Visualize consumers.
/// It contains semantic scene facts, never pixels, graphics resources, device poses, or spell authority.
/// </summary>
public sealed class AcademyPresentationSnapshot
{
    private AcademyPresentationSnapshot(
        int schemaVersion,
        string castId,
        string recipeId,
        long sourceRevision,
        string sourceRevisionId,
        string observerId,
        long observerRevision,
        string coordinateFrameId,
        WeaveSessionState sessionState,
        WeaveInterruptionReason interruptionReason,
        long timestampNanoseconds,
        double sphereProgress,
        double strain,
        bool strainWarning,
        bool handPositionsVisible,
        bool sphereVisible,
        AcademyGuidanceAvailability guidance,
        IReadOnlyList<AcademyRuneMarker> runes,
        IReadOnlyList<AcademyThreadSegment> threads)
    {
        SchemaVersion = schemaVersion;
        CastId = castId;
        RecipeId = recipeId;
        SourceRevision = sourceRevision;
        SourceRevisionId = sourceRevisionId;
        ObserverId = observerId;
        ObserverRevision = observerRevision;
        CoordinateFrameId = coordinateFrameId;
        SessionState = sessionState;
        InterruptionReason = interruptionReason;
        TimestampNanoseconds = timestampNanoseconds;
        SphereProgress = sphereProgress;
        Strain = strain;
        StrainWarning = strainWarning;
        HandPositionsVisible = handPositionsVisible;
        SphereVisible = sphereVisible;
        Guidance = guidance;
        Runes = runes;
        Threads = threads;
    }

    /// <summary>Current immutable scene-projection schema.</summary>
    public const int CurrentSchemaVersion = 1;
    public int SchemaVersion { get; }
    public string CastId { get; }
    public string RecipeId { get; }
    public long SourceRevision { get; }
    public string SourceRevisionId { get; }
    public string ObserverId { get; }
    public long ObserverRevision { get; }
    public string CoordinateFrameId { get; }
    public WeaveSessionState SessionState { get; }
    public WeaveInterruptionReason InterruptionReason { get; }
    public long TimestampNanoseconds { get; }
    public double SphereProgress { get; }
    public double Strain { get; }
    public bool StrainWarning { get; }
    public bool HandPositionsVisible { get; }
    public bool SphereVisible { get; }
    public AcademyGuidanceAvailability Guidance { get; }
    public IReadOnlyList<AcademyRuneMarker> Runes { get; }
    public IReadOnlyList<AcademyThreadSegment> Threads { get; }

    /// <summary>
    /// Projects an authoritative evaluator snapshot for one observer. Revisions are supplied by the
    /// owning session/host; this method never fabricates source or observer revision numbers.
    /// </summary>
    public static AcademyPresentationSnapshot Create(
        WeaveSessionSnapshot session,
        MagicObserverProfile observer,
        string observerId,
        long observerRevision,
        long sourceRevision,
        string sourceRevisionId,
        AcademyGuidanceContext guidanceContext)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(observer);
        ArgumentException.ThrowIfNullOrWhiteSpace(observerId);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceRevisionId);
        ArgumentOutOfRangeException.ThrowIfNegative(observerRevision);
        ArgumentOutOfRangeException.ThrowIfNegative(sourceRevision);
        ArgumentException.ThrowIfNullOrWhiteSpace(session.CastId);
        ArgumentException.ThrowIfNullOrWhiteSpace(session.RecipeId);
        ArgumentException.ThrowIfNullOrWhiteSpace(session.RuneLayout.CoordinateFrameId);

        var completed = session.State == WeaveSessionState.Completed;
        var runes = session.RuneLayout.Placements
            .Select(placement => new AcademyRuneMarker(
                $"academy:{session.CastId}:rune:{placement.VertexIndex}",
                placement.VertexIndex,
                placement.Aspect,
                placement.Position,
                MagicPerceptionPolicy.CanSeeInProgressAspect(observer, placement.Aspect)))
            .ToArray();

        var threads = session.Threads
            .Select(thread => new AcademyThreadSegment(
                $"academy:{session.CastId}:thread:{thread.PhaseId}:{thread.Hand}",
                thread.PhaseId,
                thread.Hand,
                thread.Aspect,
                thread.HandToElbowProgress,
                thread.ElbowToSphereProgress,
                thread.Thickness,
                completed || MagicPerceptionPolicy.CanSeePostElbowContribution(observer, thread)))
            .ToArray();

        var sphereVisible = completed
            ? MagicPerceptionPolicy.CanSeeCompletedManifestation(observer)
            : MagicPerceptionPolicy.CanSeeInProgressSphere(observer, session.Threads);

        return new AcademyPresentationSnapshot(
            CurrentSchemaVersion,
            session.CastId,
            session.RecipeId,
            sourceRevision,
            sourceRevisionId.Trim(),
            observerId.Trim(),
            observerRevision,
            session.RuneLayout.CoordinateFrameId,
            session.State,
            session.InterruptionReason,
            session.LastTimestampNanoseconds,
            session.SphereProgress,
            session.Strain,
            session.StrainWarning,
            MagicPerceptionPolicy.CanSeeHandPositions(observer),
            sphereVisible,
            AcademyGuidancePolicy.Resolve(guidanceContext),
            Array.AsReadOnly(runes),
            Array.AsReadOnly(threads));
    }
}

/// <summary>Stable semantic rune anchor in the Academy casting plane.</summary>
public sealed record AcademyRuneMarker(
    string SemanticId,
    int VertexIndex,
    ElementalAspect Aspect,
    RunePositionMeters Position,
    bool Visible);

/// <summary>Observer-filtered thread progress projected from an evaluated domain contribution.</summary>
public sealed record AcademyThreadSegment(
    string SemanticId,
    string PhaseId,
    WeaveHand Hand,
    ElementalAspect Aspect,
    double HandToElbowProgress,
    double ElbowToSphereProgress,
    double Thickness,
    bool Visible);
