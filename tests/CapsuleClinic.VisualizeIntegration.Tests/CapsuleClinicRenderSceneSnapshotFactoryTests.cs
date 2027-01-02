using System.Numerics;
using System.Text.Json;
using TheSingularityWorkshop.Experiences.CapsuleClinic;
using TheSingularityWorkshop.Experiences.CapsuleClinic.VisualizeIntegration;
using TheSingularityWorkshop.Renderer;
using TheSingularityWorkshop.Visualize;
using Xunit;

namespace TheSingularityWorkshop.Experiences.CapsuleClinic.VisualizeIntegration.Tests;

public sealed class CapsuleClinicRenderSceneSnapshotFactoryTests
{
    [Fact]
    public void ExportsAuthoritativeRevisionsWithStableCellIdentityAndExactHostObserverProvenance()
    {
        using var session = new CapsuleClinicLocalSession(
            "scene-snapshot-proof", "alice", 101, "bob", 202);
        var firstCapture = session.CapturePresentationSnapshot();

        var rejected = session.SubmitIntent("capsule.invalid-intent");
        Assert.False(rejected.IntentRecognized);
        Assert.False(rejected.Decision.Accepted);
        Assert.Equal(firstCapture.SourceRevision, rejected.SourceRevision);

        var rejectedCapture = new CapsuleClinicPresentationSnapshot(
            rejected.SourceRevision, rejected.Snapshot);
        var firstScene = CapsuleClinicRenderSceneSnapshotFactory.Create(firstCapture);
        var rejectedScene = CapsuleClinicRenderSceneSnapshotFactory.Create(rejectedCapture);

        Assert.Equal("scene-snapshot-proof", firstScene.Snapshot.SourceId);
        Assert.Equal(firstScene.Snapshot.SourceRevision, rejectedScene.Snapshot.SourceRevision);
        Assert.Equal(
            firstScene.Snapshot.Entities.Select(entity => entity.Entity),
            rejectedScene.Snapshot.Entities.Select(entity => entity.Entity));

        var accepted = session.SubmitIntent(CapsuleClinicIntents.SoftDrop);
        Assert.True(accepted.IntentRecognized);
        Assert.True(accepted.Decision.Accepted);
        Assert.True(accepted.SourceRevision > firstCapture.SourceRevision);

        var secondCapture = session.CapturePresentationSnapshot();
        var secondScene = CapsuleClinicRenderSceneSnapshotFactory.Create(secondCapture);
        var firstCellIds = firstScene.Snapshot.Entities
            .Where(entity => entity.SemanticRole == "board.cell")
            .Select(entity => entity.Entity)
            .ToArray();
        var secondCellIds = secondScene.Snapshot.Entities
            .Where(entity => entity.SemanticRole == "board.cell")
            .Select(entity => entity.Entity)
            .ToArray();

        Assert.Equal(firstCellIds, secondCellIds);
        Assert.Equal(firstCapture.SourceRevision, firstScene.Snapshot.SourceRevision);
        Assert.Equal(secondCapture.SourceRevision, secondScene.Snapshot.SourceRevision);
        Assert.NotEqual(firstScene.Snapshot.SourceRevision, secondScene.Snapshot.SourceRevision);
        Assert.Equal(10, firstScene.Snapshot.Resources.Count);
        Assert.Equal(10, secondScene.Snapshot.Resources.Count);

        AssertResourcesResolve(firstScene);
        AssertResourcesResolve(secondScene);
        Assert.Equal(firstScene.Snapshot.SourceId, firstScene.ResourceProvider.SourceId);
        Assert.Equal(firstScene.Snapshot.SourceRevision, firstScene.ResourceProvider.SourceRevision);
        Assert.Throws<ArgumentException>(() => secondScene.ResourceProvider.EnsureMatches(firstScene.Snapshot));

        var view = new RenderView(Vector3.Zero, Matrix4x4.Identity, Matrix4x4.Identity);
        AssertExportProvenance(
            CapsuleClinicRenderSceneSnapshotFactory.Export(firstCapture, view, "capsule-clinic/main", 17),
            firstScene.Snapshot,
            observerRevision: 17);
        AssertExportProvenance(
            CapsuleClinicRenderSceneSnapshotFactory.Export(secondCapture, view, "capsule-clinic/main", 18),
            secondScene.Snapshot,
            observerRevision: 18);
    }

    private static void AssertResourcesResolve(CapsuleClinicRenderSceneSnapshot scene)
    {
        foreach (var entity in scene.Snapshot.Entities)
        {
            Assert.True(scene.ResourceProvider.TryGetGeometry(
                new VisualizerResourceId(entity.Geometry.Value), out var geometry));
            Assert.NotNull(geometry);
            Assert.True(scene.ResourceProvider.TryGetMaterial(
                new VisualizerResourceId(entity.Material.Value), out var material));
            Assert.NotNull(material);
        }

        var geometryId = new VisualizerResourceId(scene.Snapshot.Resources
            .Where(resource => resource.Kind == RenderSceneResourceKind.Geometry)
            .Select(resource => resource.Id).Distinct().First().Value);
        var materialId = new VisualizerResourceId(scene.Snapshot.Resources
            .Where(resource => resource.Kind == RenderSceneResourceKind.Material)
            .Select(resource => resource.Id).Distinct().First().Value);
        Assert.False(scene.ResourceProvider.TryGetMaterial(geometryId, out _));
        Assert.False(scene.ResourceProvider.TryGetGeometry(materialId, out _));
        Assert.False(scene.ResourceProvider.TryGetInstances(geometryId, out _));
        Assert.False(scene.ResourceProvider.TryGetGeometry(new VisualizerResourceId(999), out _));
        Assert.False(scene.ResourceProvider.TryGetMaterial(new VisualizerResourceId(999), out _));
    }

    private static void AssertExportProvenance(
        string json,
        RenderSceneSnapshot snapshot,
        long observerRevision)
    {
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        var source = root.GetProperty("source");
        var observer = root.GetProperty("observer");

        Assert.Equal(snapshot.SourceId, source.GetProperty("sourceId").GetString());
        Assert.Equal(snapshot.SourceRevision, source.GetProperty("sourceRevision").GetInt64());
        Assert.Equal("capsule-clinic-arena", source.GetProperty("coordinateFrame").GetString());
        Assert.Equal("board-cell", source.GetProperty("spatialUnit").GetString());
        Assert.Equal("capsule-clinic/main", observer.GetProperty("observerId").GetString());
        Assert.Equal(observerRevision, observer.GetProperty("observerRevision").GetInt64());
        Assert.Equal(snapshot.Entities.Count, root.GetProperty("commands").GetArrayLength());
        Assert.Equal(snapshot.Entities.Select(entity => entity.Geometry).Distinct().Count(),
            root.GetProperty("geometries").GetArrayLength());
        Assert.Equal(snapshot.Entities.Select(entity => entity.Material).Distinct().Count(),
            root.GetProperty("materials").GetArrayLength());
    }
}
