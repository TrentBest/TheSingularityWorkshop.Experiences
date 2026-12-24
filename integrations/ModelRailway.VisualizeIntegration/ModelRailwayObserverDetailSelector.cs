using System.Numerics;
using TheSingularityWorkshop.Renderer;

namespace TheSingularityWorkshop.Experiences.ModelRailway.VisualizeIntegration;

/// <summary>One observer-distance decision made by the Workshop Renderer policy.</summary>
public sealed record ModelRailwayObserverDetailSelection(
    double DistanceMetres,
    string DetailTier,
    RepresentationTarget Representation,
    RendererRepresentation RendererRepresentation,
    string HorizonName,
    double UpdatesPerSecond);

/// <summary>
/// Selects actual authored Model Railway mesh tiers using Renderer Event Horizon policy.
/// The selector does not mutate the source assets; the host filters candidate parts using
/// the returned tier before constructing a revisioned RenderSceneSnapshot.
/// </summary>
public static class ModelRailwayObserverDetailSelector
{
    private static readonly ObserverRepresentationPolicy Policy = new(
    [
        new RepresentationHorizonRule(
            new EventHorizon("Near", 2.15, 10),
            RepresentationTarget.Near),
        new RepresentationHorizonRule(
            new EventHorizon("Mid", 2.75, 4),
            RepresentationTarget.Distant),
        new RepresentationHorizonRule(
            new EventHorizon("Far", 10_000, 1),
            RepresentationTarget.Aggregate)
    ]);

    /// <summary>Selects the authored geometry tier for one subject relative to the observer.</summary>
    public static ModelRailwayObserverDetailSelection Select(Vector3 observerPosition, Vector3 subjectPosition)
    {
        if (!IsFinite(observerPosition))
            throw new ArgumentOutOfRangeException(nameof(observerPosition), "Observer position must be finite.");
        if (!IsFinite(subjectPosition))
            throw new ArgumentOutOfRangeException(nameof(subjectPosition), "Subject position must be finite.");

        var distance = Vector3.Distance(observerPosition, subjectPosition);
        if (!float.IsFinite(distance))
            throw new ArgumentOutOfRangeException(nameof(subjectPosition), "Observer distance must be finite.");

        var decision = Policy.Select(distance);
        var tier = decision.Representation switch
        {
            RepresentationTarget.Near => "near",
            RepresentationTarget.Distant => "mid",
            RepresentationTarget.Aggregate => "far",
            _ => throw new InvalidOperationException("The railway policy selected an unsupported representation.")
        };
        var rendererRepresentation = decision.Representation switch
        {
            RepresentationTarget.Near => RendererRepresentation.Near,
            RepresentationTarget.Distant => RendererRepresentation.Distant,
            RepresentationTarget.Aggregate => RendererRepresentation.Aggregate,
            _ => throw new InvalidOperationException("The railway policy selected an unsupported Renderer representation.")
        };

        return new ModelRailwayObserverDetailSelection(
            distance, tier, decision.Representation, rendererRepresentation,
            decision.HorizonName, decision.UpdatesPerSecond);
    }

    private static bool IsFinite(Vector3 value) =>
        float.IsFinite(value.X) && float.IsFinite(value.Y) && float.IsFinite(value.Z);
}
