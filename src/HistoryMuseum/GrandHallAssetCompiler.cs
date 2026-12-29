using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace TheSingularityWorkshop.Experiences.HistoryMuseum;

/// <summary>
/// Explicit, Experience-owned material authoring input for a Grand Hall logical content key.
/// The current first-pass profiles are procedural blockout materials, not finished museum art.
/// </summary>
public sealed record GrandHallAssetMaterialProfile(
    string ContentKey,
    string MaterialIdentity,
    ulong Revision,
    uint BaseColorRgba,
    string ColorSpace,
    double Metallic,
    double Roughness)
{
    public void Validate()
    {
        MuseumGuiSurfaceDefinition.RequireIdentity(ContentKey, "Grand Hall material content key");
        MuseumGuiSurfaceDefinition.RequireIdentity(MaterialIdentity, "Grand Hall material identity");
        if (Revision == 0)
            throw new InvalidOperationException($"Material '{MaterialIdentity}' must have a positive revision.");
        if (!string.Equals(ColorSpace, "sRGB", StringComparison.Ordinal))
            throw new InvalidOperationException($"Material '{MaterialIdentity}' must declare the supported sRGB color space.");
        if (!double.IsFinite(Metallic) || Metallic is < 0 or > 1 ||
            !double.IsFinite(Roughness) || Roughness is < 0 or > 1)
            throw new InvalidOperationException($"Material '{MaterialIdentity}' has invalid metallic/roughness parameters.");
    }
}

/// <summary>
/// Immutable, backend-neutral material payload. It deliberately contains no Visualize or Renderer IDs.
/// </summary>
public sealed record GrandHallMaterialPayload(
    string Schema,
    string MaterialIdentity,
    ulong Revision,
    uint BaseColorRgba,
    string ColorSpace,
    double Metallic,
    double Roughness,
    string EvidenceClass);

/// <summary>A vertex in the object's local right-handed, Y-up metre frame.</summary>
public sealed record GrandHallMeshVertex(double XMetres, double YMetres, double ZMetres);

/// <summary>Immutable indexed triangle mesh in object-local metres.</summary>
public sealed record GrandHallMeshPayload(
    string Schema,
    string GeometryIdentity,
    string CoordinateFrame,
    string SpatialUnit,
    IReadOnlyList<GrandHallMeshVertex> Vertices,
    IReadOnlyList<int> Indices,
    string EvidenceClass);

/// <summary>
/// One source-authored object asset. The host applies the corresponding placement transform;
/// the payload itself is local geometry and contains no renderer resource or GPU handle.
/// </summary>
public sealed record GrandHallPublishedAsset(
    string ObjectKey,
    string ContentKey,
    ulong SourceRevision,
    string ContentDigest,
    GrandHallMeshPayload Geometry,
    GrandHallMaterialPayload Material);

/// <summary>
/// A deterministic, revisioned publication of the Grand Hall's procedural blockout assets.
/// This is Experience content, not a renderer scene graph or collision representation.
/// </summary>
public sealed record GrandHallAssetPublication(
    string Schema,
    string SceneIdentity,
    ulong SceneRevision,
    string CoordinateFrame,
    string SpatialUnit,
    string EvidenceClass,
    IReadOnlyList<GrandHallPublishedAsset> Assets);

/// <summary>
/// Compiles the authored placement schedule and an explicit material profile catalog into
/// real CPU-side unit-box mesh and material payloads. Placement dimensions remain in the
/// Experience schedule and are applied once by the host transform. All geometry is labelled
/// procedural-blockout; no renderer IDs or GPU handles are inferred downstream.
/// </summary>
public static class GrandHallAssetCompiler
{
    public const string PublicationSchema = "singularity.history-museum.grand-hall-assets.v1";
    public const string GeometrySchema = "singularity.history-museum.mesh.v1";
    public const string MaterialSchema = "singularity.history-museum.material.v1";
    public const string EvidenceClass = "procedural-blockout";

    /// <summary>
    /// Returns the first explicit material palette for every current Grand Hall ContentKey.
    /// Colors are authored blockout presentation values, not claims about historical materials.
    /// </summary>
    public static IReadOnlyDictionary<string, GrandHallAssetMaterialProfile> CreateBlockoutProfiles()
    {
        var profiles = new[]
        {
            Profile("history-museum.material.floor-stone", "history-museum.asset-material.floor-stone", 0x777D86FF, 0.05, 0.88),
            Profile("history-museum.material.ceiling", "history-museum.asset-material.ceiling", 0xB9B7B0FF, 0.02, 0.92),
            Profile("history-museum.material.limestone", "history-museum.asset-material.limestone", 0xC9BFAAFF, 0.02, 0.9),
            Profile("history-museum.material.structure", "history-museum.asset-material.structure", 0x77716AFF, 0.08, 0.82),
            Profile("history-museum.material.podium.welcome", "history-museum.asset-material.podium.welcome", 0x3C7188FF, 0.12, 0.58),
            Profile("history-museum.material.podium.castle-sieges", "history-museum.asset-material.podium.castle-sieges", 0x8A6547FF, 0.1, 0.66),
            Profile("history-museum.material.podium.exhibit-view", "history-museum.asset-material.podium.exhibit-view", 0x587A68FF, 0.08, 0.62),
            Profile("history-museum.material.podium.curator-provenance", "history-museum.asset-material.podium.curator-provenance", 0x77658AFF, 0.12, 0.56)
        };
        return new ReadOnlyDictionary<string, GrandHallAssetMaterialProfile>(
            profiles.ToDictionary(item => item.ContentKey, StringComparer.Ordinal));
    }

    public static GrandHallAssetPublication Compile(
        GrandHallSpatialLayout layout,
        IReadOnlyDictionary<string, GrandHallAssetMaterialProfile> materialProfiles)
    {
        ArgumentNullException.ThrowIfNull(layout);
        ArgumentNullException.ThrowIfNull(materialProfiles);
        layout.Validate();

        var requiredKeys = layout.Placements.Select(item => item.ContentKey)
            .ToHashSet(StringComparer.Ordinal);
        var suppliedKeys = materialProfiles.Keys.ToHashSet(StringComparer.Ordinal);
        var missing = requiredKeys.Except(suppliedKeys, StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        var unexpected = suppliedKeys.Except(requiredKeys, StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        if (missing.Length != 0 || unexpected.Length != 0)
            throw new InvalidOperationException(
                $"Grand Hall material profiles must exactly cover layout ContentKeys. Missing: [{string.Join(", ", missing)}]. " +
                $"Unexpected: [{string.Join(", ", unexpected)}].");

        var materialIdentities = new Dictionary<string, GrandHallAssetMaterialProfile>(StringComparer.Ordinal);
        foreach (var key in requiredKeys)
        {
            var profile = materialProfiles[key]
                ?? throw new InvalidOperationException($"Grand Hall ContentKey '{key}' has a null material profile.");
            profile.Validate();
            if (!string.Equals(profile.ContentKey, key, StringComparison.Ordinal))
                throw new InvalidOperationException($"Grand Hall material profile '{key}' declares a different ContentKey.");
            if (profile.Revision > layout.Revision)
                throw new InvalidOperationException(
                    $"Grand Hall material '{key}' revision {profile.Revision} is newer than scene revision {layout.Revision}.");

            if (materialIdentities.TryGetValue(profile.MaterialIdentity, out var existing) && existing != profile)
                throw new InvalidOperationException(
                    $"Grand Hall material identity '{profile.MaterialIdentity}' is assigned conflicting profiles.");
            materialIdentities[profile.MaterialIdentity] = profile;
        }

        var assets = layout.Placements.Select(placement =>
        {
            var profile = materialProfiles[placement.ContentKey];
            var geometry = CreateBoxMesh();
            var material = new GrandHallMaterialPayload(
                MaterialSchema, profile.MaterialIdentity, profile.Revision,
                profile.BaseColorRgba, "sRGB", profile.Metallic, profile.Roughness, EvidenceClass);
            var digest = ComputeDigest(geometry, material);
            return new GrandHallPublishedAsset(
                placement.ObjectKey, placement.ContentKey, layout.Revision, digest, geometry, material);
        }).ToArray();

        return new GrandHallAssetPublication(
            PublicationSchema,
            layout.SceneIdentity,
            layout.Revision,
            layout.CoordinateFrame,
            layout.SpatialUnit,
            EvidenceClass,
            Array.AsReadOnly(assets));
    }

    private static GrandHallAssetMaterialProfile Profile(
        string contentKey, string materialIdentity, uint color, double metallic, double roughness) =>
        new(contentKey, materialIdentity, Revision: 1, color, ColorSpace: "sRGB", metallic, roughness);

    private static GrandHallMeshPayload CreateBoxMesh()
    {
        // Renderer applies MuseumSpatialPlacement.Size as the entity scale. Keep this mesh
        // canonical so the source dimensions are applied exactly once in the host transform.
        GrandHallMeshVertex[] vertices =
        [
            new(-0.5, -0.5, -0.5), new(0.5, -0.5, -0.5), new(0.5, -0.5, 0.5), new(-0.5, -0.5, 0.5),
            new(-0.5, 0.5, -0.5), new(0.5, 0.5, -0.5), new(0.5, 0.5, 0.5), new(-0.5, 0.5, 0.5)
        ];
        // Counter-clockwise outward winding for the six faces in the right-handed frame.
        int[] indices =
        [
            0, 1, 2, 0, 2, 3,
            4, 7, 6, 4, 6, 5,
            3, 2, 6, 3, 6, 7,
            0, 4, 5, 0, 5, 1,
            1, 5, 6, 1, 6, 2,
            0, 3, 7, 0, 7, 4
        ];
        return new GrandHallMeshPayload(
            GeometrySchema,
            $"{GrandHallSpatialLayout.StableSceneIdentity}/geometry/unit-box.v1",
            GrandHallSpatialLayout.StableCoordinateFrame,
            GrandHallSpatialLayout.StableSpatialUnit,
            Array.AsReadOnly(vertices),
            Array.AsReadOnly(indices),
            EvidenceClass);
    }

    private static string ComputeDigest(
        GrandHallMeshPayload geometry,
        GrandHallMaterialPayload material)
    {
        var builder = new StringBuilder();
        builder.Append(geometry.Schema).Append('|').Append(geometry.GeometryIdentity).Append('|')
            .Append(geometry.CoordinateFrame).Append('|').Append(geometry.SpatialUnit).Append('|')
            .Append(geometry.EvidenceClass).Append('|')
            .Append(material.Schema).Append('|').Append(material.MaterialIdentity).Append('|')
            .Append(material.Revision).Append('|')
            .Append(material.BaseColorRgba.ToString("X8", CultureInfo.InvariantCulture)).Append('|')
            .Append(material.ColorSpace).Append('|')
            .Append(material.Metallic.ToString("R", CultureInfo.InvariantCulture)).Append('|')
            .Append(material.Roughness.ToString("R", CultureInfo.InvariantCulture)).Append('|')
            .Append(material.EvidenceClass);
        foreach (var vertex in geometry.Vertices)
            builder.Append('|').Append(vertex.XMetres.ToString("R", CultureInfo.InvariantCulture))
                .Append(',').Append(vertex.YMetres.ToString("R", CultureInfo.InvariantCulture))
                .Append(',').Append(vertex.ZMetres.ToString("R", CultureInfo.InvariantCulture));
        foreach (var index in geometry.Indices)
            builder.Append('|').Append(index.ToString(CultureInfo.InvariantCulture));
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(builder.ToString())));
    }
}
