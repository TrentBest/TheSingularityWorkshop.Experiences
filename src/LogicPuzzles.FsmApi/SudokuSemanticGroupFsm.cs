using TheSingularityWorkshop.FSM_API;
using TheSingularityWorkshop.FSM_API.IntegerBacked;
using IntegerFsmApi = TheSingularityWorkshop.FSM_API.IntegerBacked.FsmApi;

namespace TheSingularityWorkshop.Experiences.LogicPuzzles.FsmApi;

/// <summary>
/// Adapts the pure semantic-group frame contract to FSM_API's integer-backed state machine.
/// The host remains responsible for ticking the selected processing group.
/// </summary>
/// <remarks>
/// The adapter registers one nine-state cycle using caller-supplied FSM and processing-group IDs.
/// Every state entry projects a fresh board snapshot into the next monotonic semantic-group frame.
/// This class does not create a timer, call Update, or own the host's processing loop.
/// </remarks>
public sealed class SudokuSemanticGroupFsm : IDisposable
{
    private const int StateCount = 9;
    private readonly int _fsmId;
    private readonly int _processingGroupId;
    private readonly FSM _definition;
    private readonly SemanticGroupContext _context;
    private bool _disposed;

    /// <summary>Creates and registers a nine-state semantic-group cycle.</summary>
    public SudokuSemanticGroupFsm(int fsmId, int processingGroupId, SudokuGame game, TimeSpan? frameDuration = null)
    {
        if (fsmId < 0) throw new ArgumentOutOfRangeException(nameof(fsmId));
        if (processingGroupId < 0) throw new ArgumentOutOfRangeException(nameof(processingGroupId));
        ArgumentNullException.ThrowIfNull(game);
        var duration = frameDuration ?? SemanticGroupUpdateContract.DefaultDuration;
        if (duration <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(frameDuration));
        if (IntegerFsmApi.Runtime.Contains(fsmId))
            throw new InvalidOperationException($"FSM_API integer identity {fsmId} is already registered.");

        _fsmId = fsmId;
        _processingGroupId = processingGroupId;
        _context = new SemanticGroupContext(game, duration);

        var builder = IntegerFsmApi.Create.CreateFiniteStateMachine(
            fsmId, processRate: -1, processingGroupID: processingGroupId)
            .WithInitialState(0);

        for (var state = 0; state < StateCount; state++)
            builder.State(state, onEnter: EnterNextSemanticGroup);

        for (var state = 0; state < StateCount; state++)
            builder.Transition(state, (state + 1) % StateCount, _ => true);

        _definition = builder.BuildDefinition();
        IntegerFsmApi.Create.RegisterDefinition(_definition);
        try
        {
            _ = IntegerFsmApi.Create.CreateInstance(fsmId, _context);
        }
        catch
        {
            IntegerFsmApi.Interaction.Unregister(fsmId);
            throw;
        }
    }

    /// <summary>Gets the caller-reserved integer FSM identity.</summary>
    public int FsmId => _fsmId;

    /// <summary>Gets the host-selected integer processing-group identity.</summary>
    public int ProcessingGroupId => _processingGroupId;

    /// <summary>Gets the latest frame projected by the most recent FSM state entry.</summary>
    public SemanticGroupFrame? CurrentFrame => _context.CurrentFrame;

    /// <summary>Gets whether this adapter has been disposed.</summary>
    public bool IsDisposed => _disposed;

    /// <summary>
    /// Unregisters this adapter's definition if it is still the exact definition it registered.
    /// A replacement definition under the same ID is never removed by stale cleanup.
    /// </summary>
    public void Dispose()
    {
        if (_disposed) return;
        _context.IsValid = false;
        if (ReferenceEquals(IntegerFsmApi.Runtime.GetDefinition(_fsmId), _definition))
            IntegerFsmApi.Interaction.Unregister(_fsmId);
        _disposed = true;
    }

    private static void EnterNextSemanticGroup(IStateContext stateContext)
    {
        var context = (SemanticGroupContext)stateContext;
        var sequenceIndex = context.NextSequenceIndex;
        var frame = SemanticGroupUpdateContract.At(
            context.Game.Snapshot(), sequenceIndex, context.FrameDuration);
        context.CurrentFrame = frame;
        context.NextSequenceIndex = checked(sequenceIndex + 1);
    }

    private sealed class SemanticGroupContext : IStateContext
    {
        public SemanticGroupContext(SudokuGame game, TimeSpan frameDuration)
        {
            Game = game;
            FrameDuration = frameDuration;
        }

        public SudokuGame Game { get; }
        public TimeSpan FrameDuration { get; }
        public long NextSequenceIndex { get; set; }
        public SemanticGroupFrame? CurrentFrame { get; set; }
        public bool IsValid { get; set; } = true;
        public string Name { get; set; } = "Sudoku semantic-group cycle";
    }
}