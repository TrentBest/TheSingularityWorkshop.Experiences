namespace TheSingularityWorkshop.Experiences.HistoryMuseum;

/// <summary>
/// The authored 3D placement schedule for the Grand Hall blockout.
/// It records stable content identities and local-metre placements, not a scene graph,
/// camera, renderer command stream, GUI runtime, or host interaction policy.
/// </summary>
public sealed record GrandHallSpatialLayout(
    string SceneIdentity,
    ulong Revision,
    string CoordinateFrame,
    string SpatialUnit,
    IReadOnlyList<MuseumSpatialPlacement> Placements)
{
    public const string StableSceneIdentity = "history-museum.grand-hall";
    public const string StableCoordinateFrame = "history-museum.grand-hall.local-right-handed-y-up";
    public const string StableSpatialUnit = "meters";
    public const double PodiumHeightMetres = 1.2d;

    /// <summary>
    /// Creates the first monumental architectural blockout from the canonical Grand Hall
    /// room and podium definitions. Coordinates are local, right-handed, Y-up metres.
    /// </summary>
    public static GrandHallSpatialLayout CreateInitial(GrandHallDefinition? definition = null)
    {
        var room = definition ?? GrandHallDefinition.CreateInitial();
        room.Validate();

        var width = room.WidthMetres;
        var depth = room.DepthMetres;
        var height = room.ClearHeightMetres;
        var centerX = width / 2d;
        var centerZ = depth / 2d;
        var placements = new List<MuseumSpatialPlacement>
        {
            Placement("architecture.floor", MuseumSpatialElementKind.Floor,
                centerX, -0.1, centerZ, width, 0.2, depth, "history-museum.material.floor-stone"),
            Placement("architecture.ceiling", MuseumSpatialElementKind.Ceiling,
                centerX, height + 0.1, centerZ, width, 0.2, depth, "history-museum.material.ceiling"),
            Placement("architecture.wall.south", MuseumSpatialElementKind.Wall,
                centerX, height / 2d, -0.1, width, height, 0.2, "history-museum.material.limestone"),
            Placement("architecture.wall.north", MuseumSpatialElementKind.Wall,
                centerX, height / 2d, depth + 0.1, width, height, 0.2, "history-museum.material.limestone"),
            Placement("architecture.wall.west", MuseumSpatialElementKind.Wall,
                -0.1, height / 2d, centerZ, 0.2, height, depth, "history-museum.material.limestone"),
            Placement("architecture.wall.east", MuseumSpatialElementKind.Wall,
                width + 0.1, height / 2d, centerZ, 0.2, height, depth, "history-museum.material.limestone"),
            Placement("architecture.column.south-west", MuseumSpatialElementKind.Column,
                2, height / 2d, 2, 0.6, height, 0.6, "history-museum.material.structure"),
            Placement("architecture.column.south-east", MuseumSpatialElementKind.Column,
                width - 2, height / 2d, 2, 0.6, height, 0.6, "history-museum.material.structure"),
            Placement("architecture.column.north-west", MuseumSpatialElementKind.Column,
                2, height / 2d, depth - 2, 0.6, height, 0.6, "history-museum.material.structure"),
            Placement("architecture.column.north-east", MuseumSpatialElementKind.Column,
                width - 2, height / 2d, depth - 2, 0.6, height, 0.6, "history-museum.material.structure")
        };

        placements.AddRange(room.Podiums.Select(podium => Placement(
            $"podium.{podium.PodiumKey}",
            MuseumSpatialElementKind.Podium,
            podium.Anchor.XMetres,
            PodiumHeightMetres / 2d,
            podium.Anchor.ZMetres,
            podium.Footprint.WidthMetres,
            PodiumHeightMetres,
            podium.Footprint.DepthMetres,
            $"history-museum.material.podium.{podium.PodiumKey}",
            podium.PodiumKey)));

        var layout = new GrandHallSpatialLayout(
            StableSceneIdentity,
            revision: 1,
            StableCoordinateFrame,
            StableSpatialUnit,
            Array.AsReadOnly(placements.ToArray()));
        layout.Validate(room);
        return layout;
    }

    /// <summary>Validates stable source metadata and complete room/podium placement coverage.</summary>
    public void Validate(GrandHallDefinition? definition = null)
    {
        var room = definition ?? GrandHallDefinition.CreateInitial();
        room.Validate();

        if (!string.Equals(SceneIdentity, StableSceneIdentity, StringComparison.Ordinal))
            throw new InvalidOperationException($"Grand Hall scene identity must remain '{StableSceneIdentity}'.");
        if (Revision == 0)
            throw new InvalidOperationException("Grand Hall scene revisions start at one.");
        if (!string.Equals(CoordinateFrame, StableCoordinateFrame, StringComparison.Ordinal))
            throw new InvalidOperationException($"Grand Hall coordinates must use '{StableCoordinateFrame}'.");
        if (!string.Equals(SpatialUnit, StableSpatialUnit, StringComparison.Ordinal))
            throw new InvalidOperationException($"Grand Hall spatial units must remain '{StableSpatialUnit}'.");
        if (Placements is null || Placements.Count == 0 || Placements.Any(item => item is null))
            throw new InvalidOperationException("Grand Hall placements must be a non-empty collection without null entries.");

        var identities = new HashSet<string>(StringComparer.Ordinal);
        foreach (var placement in Placements)
        {
            placement.Validate();
            if (!identities.Add(placement.ObjectKey))
                throw new InvalidOperationException($"Duplicate Grand Hall object identity '{placement.ObjectKey}'.");
        }

        foreach (var required in RequiredArchitectureKeys)
            if (!identities.Contains(required))
                throw new InvalidOperationException($"Grand Hall is missing required architectural placement '{required}'.");

        var podiumPlacements = Placements.Where(item => item.Kind == MuseumSpatialElementKind.Podium).ToArray();
        if (podiumPlacements.Length != room.Podiums.Count)
            throw new InvalidOperationException("Every authored Grand Hall podium must have exactly one spatial placement.");

        foreach (var podium in room.Podiums)
        {
            var matches = podiumPlacements.Where(item =>
                string.Equals(item.PodiumKey, podium.PodiumKey, StringComparison.Ordinal)).ToArray();
            var placement = matches.Length == 1
                ? matches[0]
                : throw new InvalidOperationException($"Podium '{podium.PodiumKey}' must have exactly one spatial placement.");

            if (placement.Center.XMetres != podium.Anchor.XMetres ||
                placement.Center.ZMetres != podium.Anchor.ZMetres ||
                placement.Size.WidthMetres != podium.Footprint.WidthMetres ||
                placement.Size.DepthMetres != podium.Footprint.DepthMetres ||
                placement.Size.HeightMetres != PodiumHeightMetres)
                throw new InvalidOperationException($"Podium '{podium.PodiumKey}' spatial placement must preserve its authored anchor and footprint.");
        }
    }

    private static readonly string[] RequiredArchitectureKeys =
    [
        "architecture.floor",
        "architecture.ceiling",
        "architecture.wall.south",
        "architecture.wall.north",
        "architecture.wall.west",
        "architecture.wall.east",
        "architecture.column.south-west",
        "architecture.column.south-east",
        "architecture.column.north-west",
        "architecture.column.north-east"
    ];

    private static MuseumSpatialPlacement Placement(
        string objectKey,
        MuseumSpatialElementKind kind,
        double x, double y, double z,
        double width, double height, double depth,
        string contentKey,
        string? podiumKey = null) =>
        new(objectKey, kind, new MuseumPoint3(x, y, z),
            new MuseumSize3(width, height, depth), 0, contentKey, podiumKey);
}

/// <summary>Semantic architectural role for one authored spatial placement.</summary>
public enum MuseumSpatialElementKind
{
    Floor,
    Ceiling,
    Wall,
    Column,
    Podium
}

/// <summary>
/// One authored object placement. ContentKey is a stable logical content reference;
/// it is not a Visualize resource ID or a promise that a mesh/material asset is published.
/// </summary>
public sealed record MuseumSpatialPlacement(
    string ObjectKey,
    MuseumSpatialElementKind Kind,
    MuseumPoint3 Center,
    MuseumSize3 Size,
    double YawDegrees,
    string ContentKey,
    string? PodiumKey = null)
{
    public void Validate()
    {
        MuseumGuiSurfaceDefinition.RequireIdentity(ObjectKey, "Museum spatial object");
        MuseumGuiSurfaceDefinition.RequireIdentity(ContentKey, "Museum spatial content reference");
        if (!Enum.IsDefined(Kind))
            throw new InvalidOperationException($"Spatial object '{ObjectKey}' has an unknown element kind.");
        if (Center is null || !double.IsFinite(Center.XMetres) ||
            !double.IsFinite(Center.YMetres) || !double.IsFinite(Center.ZMetres))
            throw new InvalidOperationException($"Spatial object '{ObjectKey}' requires finite local coordinates.");
        if (Size is null || !double.IsFinite(Size.WidthMetres) || Size.WidthMetres <= 0 ||
            !double.IsFinite(Size.HeightMetres) || Size.HeightMetres <= 0 ||
            !double.IsFinite(Size.DepthMetres) || Size.DepthMetres <= 0)
            throw new InvalidOperationException($"Spatial object '{ObjectKey}' requires positive finite dimensions.");
        if (!double.IsFinite(YawDegrees) || YawDegrees is < -180 or >= 180)
            throw new InvalidOperationException($"Spatial object '{ObjectKey}' yaw must be finite and normalized.");
        if (Kind == MuseumSpatialElementKind.Podium)
            MuseumGuiSurfaceDefinition.RequireIdentity(PodiumKey ?? string.Empty, "Spatial podium relationship");
        else if (PodiumKey is not null)
            throw new InvalidOperationException($"Non-podium spatial object '{ObjectKey}' cannot declare a podium relationship.");
    }
}

/// <summary>Local right-handed, Y-up point in metres.</summary>
public sealed record MuseumPoint3(double XMetres, double YMetres, double ZMetres);

/// <summary>Positive width, height, and depth dimensions in metres.</summary>
public sealed record MuseumSize3(double WidthMetres, double HeightMetres, double DepthMetres);
