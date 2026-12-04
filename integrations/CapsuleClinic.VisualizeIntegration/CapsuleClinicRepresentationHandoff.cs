using TheSingularityWorkshop.Experiences.CapsuleClinic;
using TheSingularityWorkshop.Renderer;
using TheSingularityWorkshop.Visualize;

namespace TheSingularityWorkshop.Experiences.CapsuleClinic.VisualizeIntegration;

/// <summary>
/// Owns a two-phase, gap-free transition from the coarse arena view to detailed interactive output.
/// </summary>
/// <remarks>
/// The coarse representation is initially visible. Detailed output is staged separately and can
/// replace it only after the bucket accepts the matching source-revision refresh and the handoff
/// confirms readiness, full fixed-arena viewport coverage, and the same observer revision.
/// This coordinator does not animate a fade or claim pixel-equivalence.
/// </remarks>
public sealed class CapsuleClinicRepresentationHandoff
{
    private const string SourceId = "capsule-clinic-arena";
    private readonly CapsuleClinicCoarseRenderFrame _coarse;
    private readonly CapsuleClinicRenderFrame _detailed;
    private readonly HorizonRepresentationHandoff _handoff;
    private readonly EventHorizonBucket _geometryBucket;
    private readonly BucketRefreshTicket _refreshTicket;
    private readonly string _detailedRepresentationId;
    private bool _detailedPrepared;

    /// <summary>Creates a visible coarse frame and stages a detailed frame for one fixed observer view.</summary>
    public CapsuleClinicRepresentationHandoff(
        CapsuleClinicPresentationSnapshot presentationSnapshot,
        long observerRevision,
        DateTimeOffset startedAt)
    {
        ArgumentNullException.ThrowIfNull(presentationSnapshot);
        if (presentationSnapshot.SourceRevision <= 0)
            throw new ArgumentOutOfRangeException(nameof(presentationSnapshot), "Source revisions must be non-zero.");
        if (observerRevision <= 0)
            throw new ArgumentOutOfRangeException(nameof(observerRevision));

        SourceRevision = presentationSnapshot.SourceRevision;
        ObserverRevision = observerRevision;
        _coarse = CapsuleClinicCoarseFrameFactory.Create(presentationSnapshot);
        _detailed = CapsuleClinicRenderFrameFactory.Create(presentationSnapshot);
        var panes = presentationSnapshot.Snapshot.Panes.Select(pane => pane.Pane).ToHashSet();
        FixedArenaViewportCoverageEstablished =
            panes.SetEquals(new[]
            {
                ArenaPane.LocalUpperLeft,
                ArenaPane.ComparisonUpperRight,
                ArenaPane.ComparisonLowerLeft,
                ArenaPane.ComparisonLowerRight
            }) &&
            _detailed.BaseCellCommands == _detailed.PaneCount * _detailed.BoardWidth * _detailed.BoardHeight &&
            _coarse.SourceCellCount == _detailed.BaseCellCommands &&
            _coarse.CommandCount > 0 &&
            _detailed.CommandCount >= _detailed.BaseCellCommands;

        var current = new HorizonRepresentation(
            $"coarse:{SourceRevision}:{ObserverRevision}",
            "Far",
            SourceRevision,
            ObserverRevision,
            IsReady: true,
            CoversObserverView: true)
        {
            SourceId = SourceId
        };
        _handoff = new HorizonRepresentationHandoff(current);

        _detailedRepresentationId = $"detailed:{SourceRevision}:{ObserverRevision}";
        _handoff.Stage(new HorizonRepresentation(
            _detailedRepresentationId,
            "Near",
            SourceRevision,
            ObserverRevision,
            IsReady: false,
            CoversObserverView: false)
        {
            SourceId = SourceId
        });

        var nearHorizon = new EventHorizon("Near", maximumDistance: 10, updatesPerSecond: 60);
        _geometryBucket = new EventHorizonBucket("Geometry", nearHorizon, updatesPerSecond: 60);
        _geometryBucket.SetSourceRevision(SourceRevision);
        if (!_geometryBucket.TryBeginRefresh(startedAt, out var refreshTicket))
            throw new InvalidOperationException("The initial detailed geometry refresh should be due.");
        _refreshTicket = refreshTicket;
    }

    /// <summary>Authoritative source revision captured with both representations.</summary>
    public long SourceRevision { get; }

    /// <summary>Observer/view revision for the fixed four-pane arena viewport.</summary>
    public long ObserverRevision { get; }

    /// <summary>
    /// Whether both generated frames structurally include all four expected panes and the complete
    /// board-cell domain for the fixed browser viewport.
    /// </summary>
    public bool FixedArenaViewportCoverageEstablished { get; }

    /// <summary>Atomic current/pending selection state from Renderer.</summary>
    public HorizonHandoffSnapshot Snapshot => _handoff.Snapshot;

    /// <summary>Refresh diagnostics for the detailed geometry bucket.</summary>
    public EventHorizonBucketMetrics GeometryMetrics => _geometryBucket.Metrics;

    /// <summary>Whether the selected representation is the detailed interactive frame.</summary>
    public bool IsDetailedVisible =>
        string.Equals(Snapshot.Current.Id, _detailedRepresentationId, StringComparison.Ordinal);

    /// <summary>The frame that must be displayed now; remains coarse until detailed output commits.</summary>
    public RenderFrame CurrentFrame => IsDetailedVisible ? _detailed.Frame : _coarse.Frame;

    /// <summary>The matching resource catalog for the currently selected frame.</summary>
    public VisualizerResourceCatalog CurrentResourceCatalog =>
        IsDetailedVisible ? _detailed.ResourceCatalog : _coarse.ResourceCatalog;

    /// <summary>Number of draw commands in the currently selected frame.</summary>
    public int CurrentCommandCount => CurrentFrame.Commands.Count;

    /// <summary>
    /// Publishes completion of detailed geometry preparation. The caller must only set coverage
    /// true when the prepared frame covers the complete fixed four-pane arena viewport.
    /// </summary>
    public bool CompleteDetailedPreparation(DateTimeOffset completedAt, bool coversObserverView)
    {
        if (_detailedPrepared)
            return false;
        if (!_geometryBucket.TryCompleteRefresh(_refreshTicket, completedAt))
            return false;

        if (!_handoff.UpdatePending(
            _detailedRepresentationId,
            isReady: true,
            coversObserverView: coversObserverView && FixedArenaViewportCoverageEstablished,
            observerRevision: ObserverRevision))
        {
            return false;
        }

        _detailedPrepared = true;
        return true;
    }

    /// <summary>Invalidates the pending geometry refresh without disturbing the visible coarse frame.</summary>
    public void InvalidatePendingGeometry(BucketDirtyReason reason) =>
        _geometryBucket.MarkDirty(reason);

    /// <summary>
    /// Commits detailed output only if the source and observer revisions still match the prepared frame.
    /// </summary>
    public bool TryCommit(long currentSourceRevision, long currentObserverRevision)
    {
        if (!_detailedPrepared ||
            !_geometryBucket.HasValidRepresentation ||
            _geometryBucket.CachedSourceRevision != currentSourceRevision)
        {
            return false;
        }

        return _handoff.TryCommit(currentSourceRevision, currentObserverRevision);
    }
}
