using System.Numerics;
using Xunit;
using TheSingularityWorkshop.Experiences.ModelRailway.VisualizeIntegration;
using TheSingularityWorkshop.Renderer;
using TheSingularityWorkshop.Renderer.VisualizeAdapter;
using TheSingularityWorkshop.Visualize;
using TheSingularityWorkshop.Visualize.GPU;

namespace TheSingularityWorkshop.Experiences.ModelRailway.VisualizeIntegration.Tests;

public sealed class ModelRailwayVisualFrameFactoryTests
{
    [Fact]
    public void CreateRegistersResourcesAndExportsRevisionedBrowserSubmission()
    {
        var result = ModelRailwayVisualFrameFactory.Create(Scene());

        Assert.Equal("experiences.model-railway.layout", result.RendererFrame.SourceId);
        Assert.Equal(7, result.RendererFrame.SourceRevision);
        Assert.Equal("model-railway-layout:7", result.RendererFrame.SourceRevisionId);
        Assert.Equal("railway-observer", result.RendererFrame.ObserverId);
        Assert.Equal(12, result.RendererFrame.ObserverRevision);
        Assert.Equal("model-railway-table-local", result.RendererFrame.CoordinateFrame);
        Assert.Equal("metres", result.RendererFrame.SpatialUnit);
        Assert.Single(result.RendererFrame.Commands);
        Assert.Contains("visualize.browser-submission.v1", result.BrowserSubmissionJson);
        Assert.Contains("model-railway-layout:7", result.BrowserSubmissionJson);
        Assert.Contains("railway-observer", result.BrowserSubmissionJson);
        Assert.Single(VisualizerFrameResolver.Resolve(result.VisualizerFrame.Frame, result.Resources));
    }

    [Fact]
    public void CreatePreservesExplicitSemanticEntityAndPartIdentity()
    {
        var result = ModelRailwayVisualFrameFactory.Create(Scene(
            Part(entity: 501, part: 11, geometry: 101, material: 201),
            Part(entity: 501, part: 12, geometry: 102, material: 201)));

        Assert.Equal(2, result.RendererFrame.Commands.Count);
        Assert.All(result.RendererFrame.Commands, command => Assert.Equal(new RenderEntityId(501), command.Entity));
        Assert.Equal(new RenderEntityPartId(11), result.RendererFrame.Commands[0].PartId);
        Assert.Equal(new RenderEntityPartId(12), result.RendererFrame.Commands[1].PartId);
        Assert.Equal(2, VisualizerFrameResolver.Resolve(result.VisualizerFrame.Frame, result.Resources).Count);
    }

    [Fact]
    public void CreateRejectsUnassignedResourceIdentity()
    {
        var part = Part() with { GeometryResourceIdentity = 0 };
        Assert.Throws<ArgumentException>(() => ModelRailwayVisualFrameFactory.Create(Scene(part)));
    }

    [Fact]
    public void CreateRejectsOutOfRangeMeshIndices()
    {
        var part = Part() with { Indices = [0, 1, 3] };
        Assert.Throws<ArgumentOutOfRangeException>(() => ModelRailwayVisualFrameFactory.Create(Scene(part)));
    }

    [Fact]
    public void CreateRejectsConflictingColorsForOneMaterialIdentity()
    {
        var first = Part(entity: 501, part: 11, geometry: 101, material: 201);
        var second = Part(entity: 501, part: 12, geometry: 102, material: 201) with
        {
            MaterialColorLinear = new Vector4(0, 0, 1, 1)
        };
        Assert.Throws<ArgumentException>(() => ModelRailwayVisualFrameFactory.Create(Scene(first, second)));
    }

    private static ModelRailwayVisualScene Scene(params ModelRailwayVisualPart[] parts) =>
        new(
            "experiences.model-railway.layout",
            7,
            "model-railway-layout:7",
            "model-railway-table-local",
            "metres",
            "railway-observer",
            12,
            new RenderView(new Vector3(0, 0.4f, 0.8f), Matrix4x4.Identity, Matrix4x4.Identity),
            parts.Length == 0 ? [Part()] : parts);

    private static ModelRailwayVisualPart Part(
        ulong entity = 501,
        ulong part = 11,
        ulong geometry = 101,
        ulong material = 201) =>
        new(
            $"car-{entity}",
            $"body-{part}",
            entity,
            part,
            "rolling-stock-body",
            geometry,
            material,
            new Vector4(0.65f, 0.12f, 0.08f, 1),
            [0, 0, 0, 1, 0, 0, 0, 0, 1],
            [0, 1, 2],
            Matrix4x4.Identity,
            RendererRepresentation.Near);
}
