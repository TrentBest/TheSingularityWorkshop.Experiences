namespace TheSingularityWorkshop.Experiences.HistoryMuseum;

/// <summary>
/// Authored, host-neutral spatial intent for the first History Museum room.
/// Coordinates are local metres; hosts map them into their own world coordinate frame.
/// This contract contains no scene graph, camera, locomotion, hit testing, GUI runtime, or renderer.
/// </summary>
public sealed record GrandHallDefinition(
    string RoomKey,
    double WidthMetres,
    double DepthMetres,
    double ClearHeightMetres,
    MuseumPoint2 Arrival,
    MuseumPoint2 OrientationLandmark,
    IReadOnlyList<MuseumPodiumDefinition> Podiums)
{
    public const string StableRoomKey = "history-museum.grand-hall";
    public const string CastleSiegeExperienceKey = "castle-siege";

    public static GrandHallDefinition CreateInitial()
    {
        var room = new GrandHallDefinition(
            StableRoomKey, 40, 28, 6,
            new MuseumPoint2(20, 1.5),
            new MuseumPoint2(20, 7),
            [
                Podium("welcome", MuseumPodiumKind.WelcomeGuide, null, 20, 10,
                    ("museum.destination.select", "museum.navigation", MuseumActionValueKind.ExperienceKey),
                    ("museum.orientation.show", "museum.orientation", MuseumActionValueKind.None),
                    ("museum.return-to-hall", "museum.navigation", MuseumActionValueKind.None)),
                Podium("castle-sieges", MuseumPodiumKind.Exhibit, CastleSiegeExperienceKey, 7, 19,
                    ("castle-siege.view.select", "castle-siege.views", MuseumActionValueKind.ViewKey),
                    ("castle-siege.evidence.filter", "castle-siege.provenance", MuseumActionValueKind.EvidenceClass),
                    ("castle-siege.source.inspect", "castle-siege.provenance", MuseumActionValueKind.SourceKey)),
                Podium("exhibit-view", MuseumPodiumKind.ExhibitView, null, 20, 19,
                    ("exhibit.viewpoint.select", "exhibit.observer", MuseumActionValueKind.ViewKey),
                    ("exhibit.layer.visibility.set", "exhibit.layers", MuseumActionValueKind.Boolean),
                    ("exhibit.view.reset", "exhibit.observer", MuseumActionValueKind.None)),
                Podium("curator-provenance", MuseumPodiumKind.CuratorProvenance, null, 33, 19,
                    ("museum.content-revision.inspect", "museum.provenance", MuseumActionValueKind.None),
                    ("museum.claim-source.inspect", "museum.provenance", MuseumActionValueKind.SourceKey),
                    ("museum.evidence-class.filter", "museum.provenance", MuseumActionValueKind.EvidenceClass))
            ]);
        room.Validate();
        return room;
    }

    public void Validate()
    {
        if (!string.Equals(RoomKey, StableRoomKey, StringComparison.Ordinal))
            throw new InvalidOperationException($"Grand Hall room key must remain '{StableRoomKey}'.");
        if (!double.IsFinite(WidthMetres) || WidthMetres < 40 ||
            !double.IsFinite(DepthMetres) || DepthMetres < 28 ||
            !double.IsFinite(ClearHeightMetres) || ClearHeightMetres < 6)
            throw new InvalidOperationException("The first Grand Hall must preserve at least a 40 m × 28 m × 6 m open envelope.");
        ValidatePoint(Arrival, nameof(Arrival));
        ValidatePoint(OrientationLandmark, nameof(OrientationLandmark));
        if (!IsInside(Arrival, 0, 0) || !IsInside(OrientationLandmark, 0, 0))
            throw new InvalidOperationException("Arrival and orientation anchors must lie inside the room envelope.");
        if (Podiums is null || Podiums.Count < 3)
            throw new InvalidOperationException("The Grand Hall requires at least three distinct podiums.");

        var identities = new HashSet<string>(StringComparer.Ordinal);
        var surfaceIdentities = new HashSet<string>(StringComparer.Ordinal);
        var actionIdentities = new HashSet<string>(StringComparer.Ordinal);
        foreach (var podium in Podiums)
        {
            if (podium is null)
                throw new InvalidOperationException("Podium definitions cannot contain null entries.");
            podium.Validate();
            if (!identities.Add(podium.PodiumKey))
                throw new InvalidOperationException($"Duplicate podium identity '{podium.PodiumKey}'.");
            if (!IsInside(podium.Anchor, podium.Footprint.WidthMetres / 2 + podium.ApproachClearanceMetres,
                    podium.Footprint.DepthMetres / 2 + podium.ApproachClearanceMetres))
                throw new InvalidOperationException($"Podium '{podium.PodiumKey}' and its approach clearance must fit inside the room.");
            foreach (var surface in podium.Surfaces)
                if (!surfaceIdentities.Add(surface.SurfaceKey))
                    throw new InvalidOperationException($"Duplicate GUI surface identity '{surface.SurfaceKey}'.");
            foreach (var action in podium.Actions)
                if (!actionIdentities.Add(action.ActionKey))
                    throw new InvalidOperationException($"Duplicate museum action identity '{action.ActionKey}'.");
        }
        if (!Podiums.Any(item => item.Kind == MuseumPodiumKind.WelcomeGuide) ||
            !Podiums.Any(item => item.Kind == MuseumPodiumKind.Exhibit && item.RelatedExperienceKey == CastleSiegeExperienceKey) ||
            !Podiums.Any(item => item.Kind == MuseumPodiumKind.ExhibitView))
            throw new InvalidOperationException("The first room requires Welcome, Castle Sieges, and Exhibit View podiums.");
    }

    private bool IsInside(MuseumPoint2 point, double marginX, double marginZ) =>
        point.XMetres >= marginX && point.XMetres <= WidthMetres - marginX &&
        point.ZMetres >= marginZ && point.ZMetres <= DepthMetres - marginZ;

    private static void ValidatePoint(MuseumPoint2 point, string name)
    {
        if (point is null || !double.IsFinite(point.XMetres) || !double.IsFinite(point.ZMetres))
            throw new InvalidOperationException($"{name} must contain finite local metre coordinates.");
    }

    private static MuseumPodiumDefinition Podium(
        string key, MuseumPodiumKind kind, string? relatedExperienceKey, double x, double z,
        params (string Key, string Capability, MuseumActionValueKind ValueKind)[] actions)
    {
        var target = $"museum.podium.{key}";
        return new MuseumPodiumDefinition(
            key, kind, relatedExperienceKey, new MuseumPoint2(x, z),
            new MuseumFootprint(1.6, 1.2), 1.2,
            [new MuseumGuiSurfaceDefinition($"museum.surface.{key}.primary", target, $"{key} podium controls")],
            actions.Select(item => new MuseumPodiumActionDefinition(
                item.Key, target, item.Capability, item.ValueKind,
                MuseumActionAvailability.DeclaredNotExecutable)).ToArray());
    }
}

/// <summary>Local horizontal room coordinates in metres; no host world transform is implied.</summary>
public sealed record MuseumPoint2(double XMetres, double ZMetres);
/// <summary>Physical footprint intent in metres.</summary>
public sealed record MuseumFootprint(double WidthMetres, double DepthMetres);

public enum MuseumPodiumKind { WelcomeGuide, Exhibit, ExhibitView, CuratorProvenance }
public enum MuseumActionValueKind { None, Boolean, ExperienceKey, ViewKey, EvidenceClass, SourceKey }
public enum MuseumActionAvailability { DeclaredNotExecutable, Implemented, Unavailable }

/// <summary>
/// A semantic world-surface identity. GUI owns the semantic tree and host owns physical targeting,
/// focus, capture, hit testing, authorization, and dispatch.
/// </summary>
public sealed record MuseumGuiSurfaceDefinition(string SurfaceKey, string TargetKey, string AccessibleLabel)
{
    public void Validate()
    {
        RequireIdentity(SurfaceKey, "GUI surface");
        RequireIdentity(TargetKey, "GUI surface target");
        if (string.IsNullOrWhiteSpace(AccessibleLabel))
            throw new InvalidOperationException("Every museum GUI surface requires an accessible label.");
    }

    internal static void RequireIdentity(string value, string description)
    {
        if (string.IsNullOrWhiteSpace(value) || value != value.Trim() || value.Any(char.IsControl))
            throw new InvalidOperationException($"{description} identity must be non-empty, trimmed, and contain no control characters.");
    }
}

/// <summary>
/// An Experience-owned action declaration, not an executable command or authorization grant.
/// A host/GUI adapter may expose it only after the capability is implemented and authorized.
/// </summary>
public sealed record MuseumPodiumActionDefinition(
    string ActionKey, string TargetKey, string CapabilityKey,
    MuseumActionValueKind ValueKind, MuseumActionAvailability Availability)
{
    public void Validate()
    {
        MuseumGuiSurfaceDefinition.RequireIdentity(ActionKey, "Museum action");
        MuseumGuiSurfaceDefinition.RequireIdentity(TargetKey, "Museum action target");
        MuseumGuiSurfaceDefinition.RequireIdentity(CapabilityKey, "Museum action capability");
        if (!Enum.IsDefined(ValueKind) || !Enum.IsDefined(Availability))
            throw new InvalidOperationException($"Museum action '{ActionKey}' has an unknown value kind or availability state.");
    }
}

public sealed record MuseumPodiumDefinition(
    string PodiumKey,
    MuseumPodiumKind Kind,
    string RelatedExperienceKey,
    MuseumPoint2 Anchor,
    MuseumFootprint Footprint,
    double ApproachClearanceMetres,
    IReadOnlyList<MuseumGuiSurfaceDefinition> Surfaces,
    IReadOnlyList<MuseumPodiumActionDefinition> Actions)
{
    public void Validate()
    {
        MuseumGuiSurfaceDefinition.RequireIdentity(PodiumKey, "Podium");
        if (Kind == MuseumPodiumKind.Exhibit)\n            MuseumGuiSurfaceDefinition.RequireIdentity(RelatedExperienceKey ?? string.Empty, "Podium Experience relationship");\n        else if (RelatedExperienceKey is not null)\n            MuseumGuiSurfaceDefinition.RequireIdentity(RelatedExperienceKey, "Optional podium Experience relationship");
        if (!Enum.IsDefined(Kind))
            throw new InvalidOperationException($"Podium '{PodiumKey}' has an unknown kind.");
        if (Anchor is null || !double.IsFinite(Anchor.XMetres) || !double.IsFinite(Anchor.ZMetres))
            throw new InvalidOperationException($"Podium '{PodiumKey}' requires finite local metre coordinates.");
        if (Footprint is null || !double.IsFinite(Footprint.WidthMetres) || Footprint.WidthMetres <= 0 ||
            !double.IsFinite(Footprint.DepthMetres) || Footprint.DepthMetres <= 0)
            throw new InvalidOperationException($"Podium '{PodiumKey}' requires a positive finite footprint.");
        if (!double.IsFinite(ApproachClearanceMetres) || ApproachClearanceMetres < 0)
            throw new InvalidOperationException($"Podium '{PodiumKey}' has invalid approach clearance.");
        if (Surfaces is null || Surfaces.Count == 0 || Surfaces.Any(item => item is null))
            throw new InvalidOperationException($"Podium '{PodiumKey}' requires at least one GUI surface.");
        foreach (var surface in Surfaces)
        {
            surface.Validate();
            if (!string.Equals(surface.TargetKey, $"museum.podium.{PodiumKey}", StringComparison.Ordinal))
                throw new InvalidOperationException($"GUI surface '{surface.SurfaceKey}' targets a different podium.");
        }
        if (Actions is null || Actions.Count == 0 || Actions.Any(item => item is null))
            throw new InvalidOperationException($"Podium '{PodiumKey}' requires explicit action declarations.");
        foreach (var action in Actions)
        {
            action.Validate();
            if (!string.Equals(action.TargetKey, $"museum.podium.{PodiumKey}", StringComparison.Ordinal))
                throw new InvalidOperationException($"Action '{action.ActionKey}' targets a different podium.");
        }
    }
}
