using System.Numerics;
using TheSingularityWorkshop.Renderer;

namespace TheSingularityWorkshop.Experiences.ModelRailway.VisualizeIntegration;

/// <summary>A source mesh part and the authored observer tiers in which it may appear.</summary>
public sealed record ModelRailwayVisualPartCandidate(
    ModelRailwayVisualPart Part,
    IReadOnlyList<string> DetailTiers);

/// <summary>One per-part observer decision, retained for diagnostics and deterministic tests.</summary>
public sealed record ModelRailwayObserverPartDecision(
    string EntityKey,
    string PartKey,
    string DetailTier,
    double DistanceMetres,
    string HorizonName,
    double UpdatesPerSecond,
    bool Included);

/// <summary>The immutable frame plus the exact authored-part selection that produced it.</summary>
public sealed record ModelRailwayObserverFrameResult(
    ModelRailwayVisualFrame Frame,
    IReadOnlyList<ModelRailwayObserverPartDecision> Decisions);

/// <summary>
/// Rebuilds a complete Renderer/Visualize frame from the full authored candidate set for
/// one observer revision. Renderer policy chooses tiers; Experiences only applies the
/// authored membership and keeps structural track geometry resident.
/// </summary>
public static class ModelRailwayObserverFrameProducer
{
    private const string StructuralEntityKey = "main-line";
    private static readonly HashSet<string> SupportedTiers = new(StringComparer.Ordinal)
        { "near", "mid", "far" };

    /// <summary>Applies Renderer-selected detail to a complete authored candidate set and rebuilds one revisioned frame.</summary>
    public static ModelRailwayObserverFrameResult Create(
        ModelRailwayVisualScene source,
        Vector3 observerPosition,
        Matrix4x4 view,
        Matrix4x4 projection,
        long observerRevision,
        IReadOnlyList<ModelRailwayVisualPartCandidate> candidates)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(candidates);
        ArgumentOutOfRangeException.ThrowIfNegative(observerRevision);
        if (observerRevision <= source.ObserverRevision)
            throw new ArgumentOutOfRangeException(nameof(observerRevision),
                "A rebuilt observer frame must advance the observer revision.");
        if (!IsFinite(observerPosition) || !IsFinite(view) || !IsFinite(projection))
            throw new ArgumentOutOfRangeException(nameof(observerPosition),
                "Observer position and view/projection matrices must be finite.");

        var selected = new List<ModelRailwayVisualPart>(candidates.Count);
        var decisions = new List<ModelRailwayObserverPartDecision>(candidates.Count);
        var partKeys = new HashSet<(string Entity, string Part)>();
        foreach (var candidate in candidates)
        {
            ArgumentNullException.ThrowIfNull(candidate);
            ArgumentNullException.ThrowIfNull(candidate.Part);
            ArgumentNullException.ThrowIfNull(candidate.DetailTiers);
            if (candidate.DetailTiers.Count == 0 ||
                candidate.DetailTiers.Any(tier => !SupportedTiers.Contains(tier)))
                throw new ArgumentException("Every candidate must declare supported authored detail tiers.", nameof(candidates));
            var part = candidate.Part;
            ArgumentException.ThrowIfNullOrWhiteSpace(part.EntityKey);
            ArgumentException.ThrowIfNullOrWhiteSpace(part.PartKey);
            if (!IsFinite(part.WorldTransform))
                throw new ArgumentOutOfRangeException(nameof(candidates), "Every candidate world transform must be finite.");
            if (!partKeys.Add((part.EntityKey, part.PartKey)))
                throw new ArgumentException("Candidate entity/part keys must be unique.", nameof(candidates));

            if (StringComparer.Ordinal.Equals(part.EntityKey, StructuralEntityKey))
            {
                selected.Add(part with { Representation = RendererRepresentation.Near });
                decisions.Add(new(part.EntityKey, part.PartKey, "resident", 0, "Structural", 0, true));
                continue;
            }

            var transform = part.WorldTransform;
            var subjectPosition = new Vector3(transform.M41, transform.M42, transform.M43);
            var choice = ModelRailwayObserverDetailSelector.Select(observerPosition, subjectPosition);
            var included = candidate.DetailTiers.Contains(choice.DetailTier, StringComparer.Ordinal);
            decisions.Add(new(part.EntityKey, part.PartKey, choice.DetailTier,
                choice.DistanceMetres, choice.HorizonName, choice.UpdatesPerSecond, included));
            if (included)
                selected.Add(part with { Representation = choice.RendererRepresentation });
        }

        if (selected.Count == 0)
            throw new InvalidOperationException("Observer selection cannot produce an empty railway frame.");

        var scene = source with
        {
            ObserverRevision = observerRevision,
            View = new RenderView(observerPosition, view, projection),
            Parts = selected
        };
        var frame = ModelRailwayVisualFrameFactory.Create(scene);
        return new ModelRailwayObserverFrameResult(frame, decisions);
    }

    private static bool IsFinite(Vector3 value) =>
        float.IsFinite(value.X) && float.IsFinite(value.Y) && float.IsFinite(value.Z);

    private static bool IsFinite(Matrix4x4 value) =>
        float.IsFinite(value.M11) && float.IsFinite(value.M12) && float.IsFinite(value.M13) && float.IsFinite(value.M14) &&
        float.IsFinite(value.M21) && float.IsFinite(value.M22) && float.IsFinite(value.M23) && float.IsFinite(value.M24) &&
        float.IsFinite(value.M31) && float.IsFinite(value.M32) && float.IsFinite(value.M33) && float.IsFinite(value.M34) &&
        float.IsFinite(value.M41) && float.IsFinite(value.M42) && float.IsFinite(value.M43) && float.IsFinite(value.M44);
}
