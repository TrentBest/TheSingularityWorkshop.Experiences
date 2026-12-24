using System.Numerics;
using TheSingularityWorkshop.Experiences.ModelRailway.VisualizeIntegration;
using TheSingularityWorkshop.Renderer;
using Xunit;

namespace TheSingularityWorkshop.Experiences.ModelRailway.VisualizeIntegration.Tests;

public sealed class ModelRailwayObserverFrameProducerTests
{
    private static readonly Matrix4x4 Identity = Matrix4x4.Identity;

    private static ModelRailwayVisualPart Part(
        string entity, string key, ulong identity, Vector3 position) =>
        new(entity, key, identity, identity,
            "railway.mesh." + key, identity + 100, identity + 200,
            new Vector4(0.4f, 0.5f, 0.6f, 1f),
            new float[] { 0, 0, 0, 1, 0, 0, 0, 0, 1 },
            new uint[] { 0, 1, 2 },
            Matrix4x4.CreateTranslation(position),
            RendererRepresentation.Near);

    private static ModelRailwayVisualScene Source() =>
        new("model-railway", 1, "layout:1", "model-railway-local", "metres",
            "player-camera", 0, new RenderView(Vector3.Zero, Identity, Identity),
            Array.Empty<ModelRailwayVisualPart>());

    [Fact]
    public void Create_RebuildsFrameFromFullCandidateSetAndKeepsRailsResident()
    {
        var candidates = new[]
        {
            new ModelRailwayVisualPartCandidate(
                Part("main-line", "rail-left", 1, new Vector3(50, 0, 0)), new[] { "near" }),
            new ModelRailwayVisualPartCandidate(
                Part("locomotive", "cab", 2, new Vector3(1, 0, 0)), new[] { "near", "mid", "far" }),
            new ModelRailwayVisualPartCandidate(
                Part("locomotive", "roof", 3, new Vector3(2.4f, 0, 0)), new[] { "mid", "far" }),
            new ModelRailwayVisualPartCandidate(
                Part("locomotive", "door", 4, new Vector3(2.4f, 0, 0)), new[] { "near" })
        };

        var result = ModelRailwayObserverFrameProducer.Create(
            Source(), Vector3.Zero, Identity, Identity, 1, candidates);

        Assert.Equal(1, result.Frame.RendererFrame.ObserverRevision);
        Assert.Equal(3, result.Frame.RendererFrame.Commands.Count);
        Assert.Equal(
            new[] { "rail-left", "cab", "roof" },
            result.Decisions.Where(decision => decision.Included)
                .Select(decision => decision.PartKey).ToArray());
        Assert.Equal("near", result.Decisions.Single(d => d.PartKey == "cab").DetailTier);
        Assert.Equal("mid", result.Decisions.Single(d => d.PartKey == "roof").DetailTier);
        Assert.Contains(result.Decisions, decision =>
            decision.PartKey == "door" && decision.DetailTier == "near" && !decision.Included);
    }

    [Fact]
    public void Create_RejectsStaleObserverRevision()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ModelRailwayObserverFrameProducer.Create(
                Source(), Vector3.Zero, Identity, Identity, 0,
                new[] { new ModelRailwayVisualPartCandidate(
                    Part("main-line", "rail", 1, Vector3.Zero), new[] { "near" }) }));
    }

    [Fact]
    public void Create_RejectsNonFiniteStructuralCandidateTransform()
    {
        var invalidRail = Part("main-line", "rail", 1, Vector3.Zero) with
        {
            WorldTransform = Matrix4x4.CreateTranslation(float.NaN, 0, 0)
        };

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ModelRailwayObserverFrameProducer.Create(
                Source(), Vector3.Zero, Identity, Identity, 1,
                new[] { new ModelRailwayVisualPartCandidate(invalidRail, new[] { "near" }) }));
    }

    [Fact]
    public void Create_RejectsNonFiniteObserver()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ModelRailwayObserverFrameProducer.Create(
                Source(), new Vector3(float.NaN, 0, 0), Identity, Identity, 1,
                new[] { new ModelRailwayVisualPartCandidate(
                    Part("main-line", "rail", 1, Vector3.Zero), new[] { "near" }) }));
    }
}
