using System.Numerics;
using TheSingularityWorkshop.Experiences.CapsuleClinic;
using TheSingularityWorkshop.Renderer;
using TheSingularityWorkshop.Visualize;

namespace TheSingularityWorkshop.Experiences.CapsuleClinic.VisualizeIntegration;

/// <summary>A reduced board representation prepared from the same authoritative presentation snapshot.</summary>
/// <remarks>
/// This is a deliberately coarse semantic view: each 2x2 board region becomes one tile. Occupied
/// regions retain one representative capsule color/silhouette; active capsule motion is omitted.
/// It is not a pixel-equivalent substitute for the detailed interactive representation.
/// </remarks>
public sealed record CapsuleClinicCoarseRenderFrame(
    RenderFrame Frame,
    VisualizerResourceCatalog ResourceCatalog,
    int PaneCount,
    int SourceCellCount,
    int CoarseCellCount,
    long SourceRevision)
{
    /// <summary>Number of Renderer commands in the coarse frame.</summary>
    public int CommandCount => Frame.Commands.Count;
}

/// <summary>Builds a lower-detail semantic board frame without changing authoritative game state.</summary>
public static class CapsuleClinicCoarseFrameFactory
{
    private const float CellSize = 0.035f;
    private const ulong EmptyMaterialId = 2;

    /// <summary>Aggregates each 2x2 board region into one semantic tile.</summary>
    public static CapsuleClinicCoarseRenderFrame Create(CapsuleClinicPresentationSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (snapshot.SourceRevision <= 0)
            throw new ArgumentOutOfRangeException(nameof(snapshot), "Source revisions must be non-zero.");

        var detailed = CapsuleClinicRenderFrameFactory.Create(snapshot);
        var commands = new List<RenderDrawCommand>();
        var nextEntityId = 1UL;

        for (var paneIndex = 0; paneIndex < detailed.PaneCount; paneIndex++)
        {
            var paneStart = paneIndex * detailed.BoardWidth * detailed.BoardHeight;
            for (var y = 0; y < detailed.BoardHeight; y += 2)
            for (var x = 0; x < detailed.BoardWidth; x += 2)
            {
                var cells = new List<RenderDrawCommand>(4);
                for (var offsetY = 0; offsetY < 2 && y + offsetY < detailed.BoardHeight; offsetY++)
                for (var offsetX = 0; offsetX < 2 && x + offsetX < detailed.BoardWidth; offsetX++)
                {
                    var index = paneStart + (y + offsetY) * detailed.BoardWidth + x + offsetX;
                    cells.Add(detailed.Frame.Commands[index]);
                }

                var representative = cells.FirstOrDefault(command => command.Material.Value != EmptyMaterialId);
                if (representative.Geometry.Value == 0)
                    representative = cells[0];

                var centerX = cells.Average(command => command.WorldTransform.M41);
                var centerY = cells.Average(command => command.WorldTransform.M42);
                var regionWidth = Math.Min(2, detailed.BoardWidth - x);
                var regionHeight = Math.Min(2, detailed.BoardHeight - y);
                var transform = Matrix4x4.CreateScale(CellSize * regionWidth, CellSize * regionHeight, 1)
                    * Matrix4x4.CreateTranslation(centerX, centerY, 0);

                commands.Add(new RenderDrawCommand(
                    representative.Geometry,
                    representative.Material,
                    transform,
                    representative.IndexCount,
                    representative.FirstIndex,
                    representative.BaseVertex,
                    RendererRepresentation.Semantic,
                    entity: new RenderEntityId(nextEntityId++)));
            }
        }

        if (commands.Count == 0)
            throw new InvalidOperationException("A coarse Capsule Clinic frame must contain visible board commands.");

        return new CapsuleClinicCoarseRenderFrame(
            new RenderFrame(detailed.Frame.View, commands),
            detailed.ResourceCatalog,
            detailed.PaneCount,
            detailed.BaseCellCommands,
            commands.Count,
            snapshot.SourceRevision);
    }
}
