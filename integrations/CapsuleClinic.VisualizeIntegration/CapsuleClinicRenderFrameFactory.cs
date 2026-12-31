using System.Numerics;
using TheSingularityWorkshop.Experiences.CapsuleClinic;
using TheSingularityWorkshop.Renderer;
using TheSingularityWorkshop.Visualize;

namespace TheSingularityWorkshop.Experiences.CapsuleClinic.VisualizeIntegration;

/// <summary>Creates a deterministic Renderer frame and resource catalog from an authoritative Capsule Clinic snapshot.</summary>
/// <remarks>This is presentation mapping only. It does not advance game rules, mutate the snapshot, or authorize player intents.</remarks>
public static class CapsuleClinicRenderFrameFactory
{
    private const float CellSize = 0.035f;

    /// <summary>Maps the supplied immutable snapshot into ordered draw commands and a Visualize resource catalog.</summary>
    public static CapsuleClinicRenderFrame Create(CapsuleArenaSnapshot snapshot) =>
        CreateCore(snapshot, sourceRevision: null);

    /// <summary>Maps a session-issued revision and its exact immutable snapshot into a Renderer frame.</summary>
    public static CapsuleClinicRenderFrame Create(CapsuleClinicPresentationSnapshot presentationSnapshot)
    {
        ArgumentNullException.ThrowIfNull(presentationSnapshot);
        if (presentationSnapshot.SourceRevision <= 0)
            throw new ArgumentOutOfRangeException(nameof(presentationSnapshot), "Source revisions must be non-zero.");
        return CreateCore(presentationSnapshot.Snapshot, presentationSnapshot.SourceRevision);
    }

    private static CapsuleClinicRenderFrame CreateCore(CapsuleArenaSnapshot snapshot, long? sourceRevision)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        var emptyGeometryId = new RenderResourceId(1);
        var emptyMaterialId = new RenderResourceId(2);
        var redMaterialId = new RenderResourceId(3);
        var blueMaterialId = new RenderResourceId(4);
        var yellowMaterialId = new RenderResourceId(5);
        var purpleMaterialId = new RenderResourceId(6);
        var redGeometryId = new RenderResourceId(7);
        var blueGeometryId = new RenderResourceId(8);
        var yellowGeometryId = new RenderResourceId(9);
        var purpleGeometryId = new RenderResourceId(10);
        var catalog = new VisualizerResourceCatalog();

        var squareVertices = new[]
        {
            new VisualizerVertex(new Vector3(-0.5f, -0.5f, 0), Vector3.UnitZ, Vector2.Zero, Vector4.One),
            new VisualizerVertex(new Vector3(0.5f, -0.5f, 0), Vector3.UnitZ, Vector2.UnitX, Vector4.One),
            new VisualizerVertex(new Vector3(0.5f, 0.5f, 0), Vector3.UnitZ, Vector2.One, Vector4.One),
            new VisualizerVertex(new Vector3(-0.5f, 0.5f, 0), Vector3.UnitZ, Vector2.UnitY, Vector4.One)
        };
        catalog.SetGeometry(new VisualizerResourceId(emptyGeometryId.Value),
            new VisualizerGeometry(1, squareVertices, [0, 1, 2, 0, 2, 3]));

        // Capsule identity is encoded by silhouette as well as material color:
        // red = circle, blue = triangle, yellow = diamond, purple = hexagon.
        SetPolygon(catalog, redGeometryId, 12);
        SetPolygon(catalog, blueGeometryId, 3);
        SetPolygon(catalog, yellowGeometryId, 4);
        SetPolygon(catalog, purpleGeometryId, 6);

        catalog.SetMaterial(new VisualizerResourceId(emptyMaterialId.Value),
            new VisualizerMaterial(1, new Vector4(0.08f, 0.13f, 0.18f, 1)));
        catalog.SetMaterial(new VisualizerResourceId(redMaterialId.Value),
            new VisualizerMaterial(1, new Vector4(1f, 0.24f, 0.34f, 1)));
        catalog.SetMaterial(new VisualizerResourceId(blueMaterialId.Value),
            new VisualizerMaterial(1, new Vector4(0.22f, 0.65f, 1f, 1)));
        catalog.SetMaterial(new VisualizerResourceId(yellowMaterialId.Value),
            new VisualizerMaterial(1, new Vector4(1f, 0.78f, 0.2f, 1)));
        catalog.SetMaterial(new VisualizerResourceId(purpleMaterialId.Value),
            new VisualizerMaterial(1, new Vector4(0.72f, 0.48f, 1f, 1)));

        (RenderResourceId Geometry, int IndexCount) GeometryFor(CapsuleColor color) => color switch
        {
            CapsuleColor.Red => (redGeometryId, 36),
            CapsuleColor.Blue => (blueGeometryId, 9),
            CapsuleColor.Yellow => (yellowGeometryId, 12),
            CapsuleColor.Purple => (purpleGeometryId, 18),
            _ => throw new ArgumentOutOfRangeException(nameof(color))
        };

        RenderResourceId MaterialFor(CapsuleColor color) => color switch
        {
            CapsuleColor.Red => redMaterialId,
            CapsuleColor.Blue => blueMaterialId,
            CapsuleColor.Yellow => yellowMaterialId,
            CapsuleColor.Purple => purpleMaterialId,
            _ => throw new ArgumentOutOfRangeException(nameof(color))
        };

        var commands = new List<RenderDrawCommand>();
        var activeCommands = new List<RenderDrawCommand>();
        var occupiedCells = 0;
        var activeSegments = 0;
        for (var paneIndex = 0; paneIndex < snapshot.Panes.Count; paneIndex++)
        {
            var pane = snapshot.Panes[paneIndex];
            var (centerX, centerY) = pane.Pane switch
            {
                ArenaPane.LocalUpperLeft => (-0.48f, 0.30f),
                ArenaPane.ComparisonUpperRight => (0.48f, 0.30f),
                ArenaPane.ComparisonLowerLeft => (-0.48f, -0.30f),
                ArenaPane.ComparisonLowerRight => (0.48f, -0.30f),
                _ => throw new ArgumentOutOfRangeException(nameof(snapshot), "Unknown arena pane.")
            };

            for (var y = 0; y < snapshot.BoardHeight; y++)
            for (var x = 0; x < snapshot.BoardWidth; x++)
            {
                var cell = pane.Player?.Board[y * snapshot.BoardWidth + x];
                (RenderResourceId Geometry, int IndexCount) geometry = cell is { } settled
                    ? GeometryFor(settled.Color)
                    : (emptyGeometryId, 6);
                var materialId = cell is { } colored ? MaterialFor(colored.Color) : emptyMaterialId;
                if (cell.HasValue) occupiedCells++;
                var transform = Matrix4x4.CreateScale(CellSize)
                    * Matrix4x4.CreateTranslation(
                        centerX + (x - (snapshot.BoardWidth - 1) / 2f) * CellSize,
                        centerY + (y - (snapshot.BoardHeight - 1) / 2f) * CellSize,
                        0);
                commands.Add(new RenderDrawCommand(
                    geometry.Geometry, materialId, transform, geometry.IndexCount, 0, 0,
                    RendererRepresentation.Interactive,
                    entity: CreateEntityId(paneIndex, x, y, isActiveSegment: false),
                    semanticRole: "board.cell"));
            }

            if (pane.Player?.Active is not { } active)
                continue;

            var pivotX = active.PivotX;
            var pivotY = active.PivotY;
            var partnerX = pivotX + (active.Orientation == CapsuleOrientation.Horizontal ? 1 : 0);
            var partnerY = pivotY + (active.Orientation == CapsuleOrientation.Vertical ? 1 : 0);
            foreach (var segment in new[]
            {
                (X: pivotX, Y: pivotY, Color: active.Pair.PivotColor),
                (X: partnerX, Y: partnerY, Color: active.Pair.PartnerColor)
            })
            {
                if ((uint)segment.X >= (uint)snapshot.BoardWidth ||
                    (uint)segment.Y >= (uint)snapshot.BoardHeight)
                    continue;
                var geometry = GeometryFor(segment.Color);
                var transform = Matrix4x4.CreateScale(CellSize * 0.88f)
                    * Matrix4x4.CreateTranslation(
                        centerX + (segment.X - (snapshot.BoardWidth - 1) / 2f) * CellSize,
                        centerY + (segment.Y - (snapshot.BoardHeight - 1) / 2f) * CellSize,
                        0.001f);
                activeCommands.Add(new RenderDrawCommand(
                    geometry.Geometry, MaterialFor(segment.Color), transform, geometry.IndexCount, 0, 0,
                    RendererRepresentation.Interactive,
                    entity: CreateEntityId(paneIndex, segment.X, segment.Y, isActiveSegment: true),
                    semanticRole: "capsule.active-segment"));
                activeSegments++;
            }
        }

        commands.AddRange(activeCommands);
        var frame = new RenderFrame(
            new RenderView(Vector3.Zero, Matrix4x4.Identity, Matrix4x4.Identity),
            commands);
        return new CapsuleClinicRenderFrame(frame, catalog, snapshot.Panes.Count,
            snapshot.BoardWidth, snapshot.BoardHeight, occupiedCells, activeSegments, sourceRevision);
    }

    /// <summary>Creates a stable identity from pane, board coordinate, and semantic role.</summary>
    private static RenderEntityId CreateEntityId(int paneIndex, int x, int y, bool isActiveSegment)
    {
        if ((uint)paneIndex >= 4)
            throw new ArgumentOutOfRangeException(nameof(paneIndex));
        const uint coordinateLimit = 1u << 30;
        if ((uint)x >= coordinateLimit)
            throw new ArgumentOutOfRangeException(nameof(x));
        if ((uint)y >= coordinateLimit)
            throw new ArgumentOutOfRangeException(nameof(y));

        // Two pane bits, one role bit, and two 30-bit coordinates form a collision-free
        // identity independent of traversal order and board dimensions. Zero remains invalid.
        var value = ((ulong)paneIndex << 61)
            | ((isActiveSegment ? 1UL : 0UL) << 60)
            | ((ulong)(uint)y << 30)
            | (uint)x;
        return new RenderEntityId(checked(value + 1));
    }

    private static void SetPolygon(VisualizerResourceCatalog catalog, RenderResourceId id, int sides)
    {
        const float radius = 0.46f;
        var vertices = new List<VisualizerVertex>
        {
            new(new Vector3(0, 0, 0), Vector3.UnitZ, new Vector2(0.5f, 0.5f), Vector4.One)
        };
        for (var i = 0; i < sides; i++)
        {
            var angle = -MathF.PI / 2f + 2f * MathF.PI * i / sides;
            var x = MathF.Cos(angle) * radius;
            var y = MathF.Sin(angle) * radius;
            vertices.Add(new VisualizerVertex(new Vector3(x, y, 0), Vector3.UnitZ,
                new Vector2(x + 0.5f, y + 0.5f), Vector4.One));
        }

        var indices = new List<uint>(sides * 3);
        for (var i = 0; i < sides; i++)
        {
            indices.Add(0);
            indices.Add((uint)(i + 1));
            indices.Add((uint)((i + 1) % sides + 1));
        }

        catalog.SetGeometry(new VisualizerResourceId(id.Value),
            new VisualizerGeometry(1, vertices, indices.ToArray()));
    }
}

/// <summary>The frame and presentation evidence derived from one authoritative snapshot.</summary>
public sealed record CapsuleClinicRenderFrame(
    RenderFrame Frame,
    VisualizerResourceCatalog ResourceCatalog,
    int PaneCount,
    int BoardWidth,
    int BoardHeight,
    int OccupiedCells,
    int ActiveSegments,
    long? SourceRevision = null)
{
    /// <summary>Number of board-cell presentation commands before active capsule segments.</summary>
    public int BaseCellCommands => PaneCount * BoardWidth * BoardHeight;

    /// <summary>Total number of Renderer draw commands in the frame.</summary>
    public int CommandCount => Frame.Commands.Count;
}
