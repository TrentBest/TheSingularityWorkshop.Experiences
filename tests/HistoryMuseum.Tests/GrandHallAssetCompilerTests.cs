using TheSingularityWorkshop.Experiences.HistoryMuseum;
using Xunit;

namespace TheSingularityWorkshop.Experiences.HistoryMuseum.Tests;

public sealed class GrandHallAssetCompilerTests
{
    [Fact]
    public void InitialBlockoutPublicationContainsRealLocalMeshesAndExplicitMaterials()
    {
        var layout = GrandHallSpatialLayout.CreateInitial();
        var publication = GrandHallAssetCompiler.Compile(layout, GrandHallAssetCompiler.CreateBlockoutProfiles());

        Assert.Equal(GrandHallAssetCompiler.PublicationSchema, publication.Schema);
        Assert.Equal(layout.SceneIdentity, publication.SceneIdentity);
        Assert.Equal(layout.Revision, publication.SceneRevision);
        Assert.Equal(layout.CoordinateFrame, publication.CoordinateFrame);
        Assert.Equal("meters", publication.SpatialUnit);
        Assert.Equal("procedural-blockout", publication.EvidenceClass);
        Assert.Equal(layout.Placements.Count, publication.Assets.Count);

        foreach (var placement in layout.Placements)
        {
            var asset = Assert.Single(publication.Assets.Where(item => item.ObjectKey == placement.ObjectKey));
            Assert.Equal(placement.ContentKey, asset.ContentKey);
            Assert.Equal(layout.Revision, asset.SourceRevision);
            Assert.Equal(GrandHallAssetCompiler.GeometrySchema, asset.Geometry.Schema);
            Assert.Equal(GrandHallSpatialLayout.StableCoordinateFrame, asset.Geometry.CoordinateFrame);
            Assert.Equal("meters", asset.Geometry.SpatialUnit);
            Assert.Equal("procedural-blockout", asset.Geometry.EvidenceClass);
            Assert.Equal(8, asset.Geometry.Vertices.Count);
            Assert.Equal(36, asset.Geometry.Indices.Count);
            Assert.Equal(-0.5, asset.Geometry.Vertices.Min(vertex => vertex.XMetres));
            Assert.Equal(0.5, asset.Geometry.Vertices.Max(vertex => vertex.XMetres));
            Assert.Equal(-0.5, asset.Geometry.Vertices.Min(vertex => vertex.YMetres));
            Assert.Equal(0.5, asset.Geometry.Vertices.Max(vertex => vertex.YMetres));
            Assert.Equal(GrandHallAssetCompiler.MaterialSchema, asset.Material.Schema);
            Assert.Equal("sRGB", asset.Material.ColorSpace);
            Assert.Equal("procedural-blockout", asset.Material.EvidenceClass);
            Assert.Equal(64, asset.ContentDigest.Length);
        }
    }

    [Fact]
    public void UnitBoxTrianglesHaveOutwardWindingInTheAuthoredRightHandedFrame()
    {
        var asset = GrandHallAssetCompiler.Compile(
            GrandHallSpatialLayout.CreateInitial(),
            GrandHallAssetCompiler.CreateBlockoutProfiles()).Assets[0];
        var vertices = asset.Geometry.Vertices;
        var indices = asset.Geometry.Indices;

        for (var index = 0; index < indices.Count; index += 3)
        {
            var a = vertices[indices[index]];
            var b = vertices[indices[index + 1]];
            var c = vertices[indices[index + 2]];
            var abx = b.XMetres - a.XMetres;
            var aby = b.YMetres - a.YMetres;
            var abz = b.ZMetres - a.ZMetres;
            var acx = c.XMetres - a.XMetres;
            var acy = c.YMetres - a.YMetres;
            var acz = c.ZMetres - a.ZMetres;
            var nx = aby * acz - abz * acy;
            var ny = abz * acx - abx * acz;
            var nz = abx * acy - aby * acx;
            var centerX = (a.XMetres + b.XMetres + c.XMetres) / 3d;
            var centerY = (a.YMetres + b.YMetres + c.YMetres) / 3d;
            var centerZ = (a.ZMetres + b.ZMetres + c.ZMetres) / 3d;

            Assert.True(nx * centerX + ny * centerY + nz * centerZ > 0,
                $"Triangle {index / 3} must face away from the unit-box center.");
        }
    }

    [Fact]
    public void CompilationIsDeterministicAndDoesNotChangeAuthoredPlacementIdentities()
    {
        var layout = GrandHallSpatialLayout.CreateInitial();
        var profiles = GrandHallAssetCompiler.CreateBlockoutProfiles();

        var first = GrandHallAssetCompiler.Compile(layout, profiles);
        var second = GrandHallAssetCompiler.Compile(layout, profiles);

        Assert.Equal(
            first.Assets.Select(item => (item.ObjectKey, item.ContentDigest)),
            second.Assets.Select(item => (item.ObjectKey, item.ContentDigest)));
        Assert.Equal(
            layout.Placements.Select(item => item.ObjectKey),
            first.Assets.Select(item => item.ObjectKey));
        Assert.All(first.Assets, item => Assert.StartsWith(
            GrandHallSpatialLayout.StableSceneIdentity + "/geometry/", item.Geometry.GeometryIdentity));
    }

    [Fact]
    public void CompilationRejectsMissingAndUnexpectedContentProfiles()
    {
        var layout = GrandHallSpatialLayout.CreateInitial();
        var profiles = GrandHallAssetCompiler.CreateBlockoutProfiles().ToDictionary(
            pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);

        profiles.Remove("history-museum.material.floor-stone");
        Assert.Throws<InvalidOperationException>(() => GrandHallAssetCompiler.Compile(layout, profiles));

        profiles = GrandHallAssetCompiler.CreateBlockoutProfiles().ToDictionary(
            pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
        profiles.Add("history-museum.material.unused", new GrandHallAssetMaterialProfile(
            "history-museum.material.unused", "history-museum.asset-material.unused", 1, 0xFFFFFFFF, "sRGB", 0, 1));
        Assert.Throws<InvalidOperationException>(() => GrandHallAssetCompiler.Compile(layout, profiles));
    }

    [Fact]
    public void CompilationRejectsFutureRevisionsInvalidMaterialValuesAndConflictingIdentity()
    {
        var layout = GrandHallSpatialLayout.CreateInitial();
        var profiles = GrandHallAssetCompiler.CreateBlockoutProfiles().ToDictionary(
            pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
        const string floorKey = "history-museum.material.floor-stone";
        profiles[floorKey] = profiles[floorKey] with { Revision = layout.Revision + 1 };
        Assert.Throws<InvalidOperationException>(() => GrandHallAssetCompiler.Compile(layout, profiles));

        profiles = GrandHallAssetCompiler.CreateBlockoutProfiles().ToDictionary(
            pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
        profiles[floorKey] = profiles[floorKey] with { Roughness = double.NaN };
        Assert.Throws<InvalidOperationException>(() => GrandHallAssetCompiler.Compile(layout, profiles));

        profiles = GrandHallAssetCompiler.CreateBlockoutProfiles().ToDictionary(
            pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
        const string ceilingKey = "history-museum.material.ceiling";
        profiles[ceilingKey] = profiles[ceilingKey] with
        {
            MaterialIdentity = profiles[floorKey].MaterialIdentity,
            BaseColorRgba = 0xFFFFFFFF
        };
        Assert.Throws<InvalidOperationException>(() => GrandHallAssetCompiler.Compile(layout, profiles));
    }

    [Fact]
    public void PublishedMeshCollectionsAreReadOnly()
    {
        var publication = GrandHallAssetCompiler.Compile(
            GrandHallSpatialLayout.CreateInitial(),
            GrandHallAssetCompiler.CreateBlockoutProfiles());
        var asset = publication.Assets[0];

        Assert.IsAssignableFrom<IList<GrandHallPublishedAsset>>(publication.Assets);
        Assert.IsAssignableFrom<IList<GrandHallMeshVertex>>(asset.Geometry.Vertices);
        Assert.Throws<NotSupportedException>(() =>
            ((IList<GrandHallMeshVertex>)asset.Geometry.Vertices)[0] = new GrandHallMeshVertex(0, 0, 0));
    }
}
