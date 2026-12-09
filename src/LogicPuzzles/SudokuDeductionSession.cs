namespace TheSingularityWorkshop.Experiences.LogicPuzzles;

/// <summary>
/// One explicitly applied, explainable deduction and the immutable board states around it.
/// SequenceNumber is one-based within the current session.
/// </summary>
public sealed record SudokuDeductionStep(
    int SequenceNumber,
    SudokuDeduction Deduction,
    SudokuBoardSnapshot BoardBefore,
    SudokuBoardSnapshot BoardAfter);

/// <summary>
/// Applies supported single-step deductions only when explicitly requested and records a
/// deterministic, inspectable history. It does not auto-run, guess, or claim to be a complete solver.
/// </summary>
public sealed class SudokuDeductionSession
{
    private readonly SudokuGame _game;
    private readonly List<SudokuDeductionStep> _history = [];

    public SudokuDeductionSession(SudokuPuzzleDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        _game = new SudokuGame(definition);
    }

    /// <summary>The current immutable board view.</summary>
    public SudokuBoardSnapshot Snapshot() => _game.Snapshot();

    /// <summary>Whether every cell is filled with a valid Sudoku solution.</summary>
    public bool IsComplete => _game.IsComplete;

    /// <summary>A read-only snapshot of deductions explicitly applied in this session.</summary>
    public IReadOnlyList<SudokuDeductionStep> History => _history.ToArray();

    /// <summary>Finds the next supported deduction without changing the board or history.</summary>
    public SudokuDeduction? FindNextDeduction() =>
        SudokuDeductionEngine.FindNextDeduction(_game.Snapshot());

    /// <summary>
    /// Applies one currently supported naked or hidden single. Returns null when no supported
    /// single exists. The engine's candidate proof is checked against the live game before entry.
    /// </summary>
    public SudokuDeductionStep? ApplyNextDeduction()
    {
        var before = _game.Snapshot();
        var deduction = SudokuDeductionEngine.FindNextDeduction(before);
        if (deduction is null) return null;

        if (!_game.CandidatesAt(deduction.Cell).Contains(deduction.Symbol))
            throw new InvalidOperationException("The deduction is no longer a legal candidate for its target cell.");

        var result = _game.Enter(deduction.Cell, deduction.Symbol);
        if (result != SudokuEntryResult.Accepted)
            throw new InvalidOperationException($"The deduction could not be applied safely: {result}.");

        var step = new SudokuDeductionStep(
            _history.Count + 1,
            deduction,
            before,
            _game.Snapshot());
        _history.Add(step);
        return step;
    }

    /// <summary>Restores the puzzle givens and clears this session's deduction history.</summary>
    public void Reset()
    {
        _game.Reset();
        _history.Clear();
    }
}
