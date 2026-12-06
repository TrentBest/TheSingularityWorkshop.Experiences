namespace TheSingularityWorkshop.Experiences.LogicPuzzles;

/// <summary>Stable identity for one of the nine Sudoku symbols (1 through 9).</summary>
public readonly record struct SudokuSymbolId
{
    public SudokuSymbolId(int value)
    {
        if (value is < 1 or > 9) throw new ArgumentOutOfRangeException(nameof(value));
        Value = value;
    }
    public int Value { get; }
}

/// <summary>Zero-based row and column identity for a Sudoku cell.</summary>
public readonly record struct SudokuCellId(int Row, int Column)
{
    public bool IsInside => (uint)Row < 9 && (uint)Column < 9;
}

/// <summary>Immutable row-major view of the current board; zero means empty.</summary>
public sealed class SudokuBoardSnapshot
{
    private readonly int[] _values;
    public SudokuBoardSnapshot(IEnumerable<int> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        _values = values.ToArray();
        if (_values.Length != 81 || _values.Any(value => value is < 0 or > 9))
            throw new ArgumentException("A Sudoku snapshot contains exactly 81 values in the range 0 through 9.", nameof(values));
    }
    public int this[SudokuCellId cell] => _values[Validate(cell)];
    public IReadOnlyList<int> Values => Array.AsReadOnly((int[])_values.Clone());
    public int FilledCount => _values.Count(value => value != 0);
    public int[] CopyValues() => (int[])_values.Clone();
    private static int Validate(SudokuCellId cell)
    {
        if (!cell.IsInside) throw new ArgumentOutOfRangeException(nameof(cell));
        return cell.Row * 9 + cell.Column;
    }
}

/// <summary>
/// A Sudoku definition whose givens are a subset of a verified solution.
/// Variants use only Sudoku-preserving row, column, and symbol permutations.
/// </summary>
public sealed class SudokuPuzzleDefinition
{
    private static readonly int[,] BasePuzzle =
    {
        {0,0,0,2,6,0,7,0,1}, {6,8,0,0,7,0,0,9,0}, {1,9,0,0,0,4,5,0,0},
        {8,2,0,1,0,0,0,4,0}, {0,0,4,6,0,2,9,0,0}, {0,5,0,0,0,3,0,2,8},
        {0,0,9,3,0,0,0,7,4}, {0,4,0,0,5,0,0,3,6}, {7,0,3,0,1,8,0,0,0}
    };
    private static readonly int[,] BaseSolution =
    {
        {4,3,5,2,6,9,7,8,1}, {6,8,2,5,7,1,4,9,3}, {1,9,7,8,3,4,5,6,2},
        {8,2,6,1,9,5,3,4,7}, {3,7,4,6,8,2,9,1,5}, {9,5,1,7,4,3,6,2,8},
        {5,1,9,3,2,6,8,7,4}, {2,4,8,9,5,7,1,3,6}, {7,6,3,4,1,8,2,5,9}
    };
    private readonly int[] _givens;
    private readonly int[] _solution;

    public SudokuPuzzleDefinition(IEnumerable<int> givens, IEnumerable<int> solution)
    {
        ArgumentNullException.ThrowIfNull(givens);
        ArgumentNullException.ThrowIfNull(solution);
        _givens = givens.ToArray();
        _solution = solution.ToArray();
        ValidateGrid(_givens, nameof(givens));
        ValidateGrid(_solution, nameof(solution));
        if (_solution.Any(value => value == 0) || !IsSolvedGrid(_solution))
            throw new ArgumentException("The solution must be a complete valid Sudoku grid.", nameof(solution));
        for (var i = 0; i < 81; i++)
            if (_givens[i] != 0 && _givens[i] != _solution[i])
                throw new ArgumentException("Every given must agree with the supplied solution.", nameof(givens));
    }

    public IReadOnlyList<int> Givens => Array.AsReadOnly((int[])_givens.Clone());
    public IReadOnlyList<int> Solution => Array.AsReadOnly((int[])_solution.Clone());
    public SudokuBoardSnapshot CreateInitialBoard() => new(_givens);
    public int GivenCount => _givens.Count(value => value != 0);

    /// <summary>Creates a deterministic, uniquely solvable variant of the verified template.</summary>
    public static SudokuPuzzleDefinition CreateVariant(int seed)
    {
        var random = new Random(seed);
        var rows = PermuteGroups(random);
        var columns = PermuteGroups(random);
        var digits = Shuffle(random, Enumerable.Range(1, 9).ToArray());
        var givens = new int[81];
        var solution = new int[81];
        for (var row = 0; row < 9; row++)
        for (var column = 0; column < 9; column++)
        {
            var sourceRow = rows[row];
            var sourceColumn = columns[column];
            var index = row * 9 + column;
            solution[index] = digits[BaseSolution[sourceRow, sourceColumn] - 1];
            var given = BasePuzzle[sourceRow, sourceColumn];
            givens[index] = given == 0 ? 0 : digits[given - 1];
        }
        return new SudokuPuzzleDefinition(givens, solution);
    }

    /// <summary>Counts solutions up to the supplied limit; one proves uniqueness.</summary>
    public int CountSolutions(int limit = 2)
    {
        if (limit <= 0) throw new ArgumentOutOfRangeException(nameof(limit));
        return CountSolutions((int[])_givens.Clone(), limit);
    }
    public bool HasUniqueSolution() => CountSolutions(2) == 1;

    public static bool IsSolvedGrid(IReadOnlyList<int> values)
    {
        if (values.Count != 81 || values.Any(value => value is < 1 or > 9)) return false;
        for (var i = 0; i < 9; i++)
        {
            var row = new bool[10];
            var column = new bool[10];
            for (var j = 0; j < 9; j++)
            {
                var rv = values[i * 9 + j];
                var cv = values[j * 9 + i];
                if (row[rv] || column[cv]) return false;
                row[rv] = true;
                column[cv] = true;
            }
        }
        for (var br = 0; br < 3; br++)
        for (var bc = 0; bc < 3; bc++)
        {
            var seen = new bool[10];
            for (var r = br * 3; r < br * 3 + 3; r++)
            for (var c = bc * 3; c < bc * 3 + 3; c++)
            {
                var value = values[r * 9 + c];
                if (seen[value]) return false;
                seen[value] = true;
            }
        }
        return true;
    }

    private static int CountSolutions(int[] board, int limit)
    {
        var bestIndex = -1;
        List<int>? best = null;
        for (var index = 0; index < 81; index++)
        {
            if (board[index] != 0) continue;
            var candidates = Candidates(board, index);
            if (candidates.Count == 0) return 0;
            if (best is null || candidates.Count < best.Count)
            {
                bestIndex = index;
                best = candidates;
                if (best.Count == 1) break;
            }
        }
        if (bestIndex < 0) return 1;
        var count = 0;
        foreach (var candidate in best!)
        {
            board[bestIndex] = candidate;
            count += CountSolutions(board, limit - count);
            board[bestIndex] = 0;
            if (count >= limit) break;
        }
        return count;
    }

    private static List<int> Candidates(int[] board, int index)
    {
        var row = index / 9;
        var column = index % 9;
        var used = new bool[10];
        for (var i = 0; i < 9; i++)
        {
            var rowValue = board[row * 9 + i];
            var columnValue = board[i * 9 + column];
            if (rowValue != 0) used[rowValue] = true;
            if (columnValue != 0) used[columnValue] = true;
        }
        var startRow = row / 3 * 3;
        var startColumn = column / 3 * 3;
        for (var r = startRow; r < startRow + 3; r++)
        for (var c = startColumn; c < startColumn + 3; c++)
        {
            var value = board[r * 9 + c];
            if (value != 0) used[value] = true;
        }
        return Enumerable.Range(1, 9).Where(value => !used[value]).ToList();
    }

    private static void ValidateGrid(int[] values, string name)
    {
        if (values.Length != 81 || values.Any(value => value is < 0 or > 9))
            throw new ArgumentException("A Sudoku grid contains exactly 81 values in the range 0 through 9.", name);
    }
    private static int[] PermuteGroups(Random random)
    {
        var groups = Shuffle(random, new[] { 0, 1, 2 });
        return groups.SelectMany(group => Shuffle(random, new[] { 0, 1, 2 }).Select(offset => group * 3 + offset)).ToArray();
    }
    private static int[] Shuffle(Random random, int[] values)
    {
        for (var i = values.Length - 1; i > 0; i--)
        {
            var j = random.Next(i + 1);
            (values[i], values[j]) = (values[j], values[i]);
        }
        return values;
    }
}

/// <summary>Authoritative, renderer-independent Sudoku entry and conflict rules.</summary>
public sealed class SudokuGame
{
    private readonly SudokuPuzzleDefinition _definition;
    private readonly int[] _values;
    private readonly bool[] _isGiven;

    public SudokuGame(SudokuPuzzleDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        _definition = definition;
        _values = definition.Givens.ToArray();
        _isGiven = _values.Select(value => value != 0).ToArray();
    }
    public SudokuBoardSnapshot Snapshot() => new(_values);
    /// <summary>
    /// Returns the legal symbols for an empty cell from the current board state.
    /// Candidate membership is derived; it is not persisted as player pencil-mark state.
    /// </summary>
    public IReadOnlyList<SudokuSymbolId> CandidatesAt(SudokuCellId cell)
    {
        ValidateCell(cell);
        var index = cell.Row * 9 + cell.Column;
        if (_values[index] != 0) return Array.Empty<SudokuSymbolId>();

        var used = new bool[10];
        for (var i = 0; i < 9; i++)
        {
            var rowValue = _values[cell.Row * 9 + i];
            var columnValue = _values[i * 9 + cell.Column];
            if (rowValue != 0) used[rowValue] = true;
            if (columnValue != 0) used[columnValue] = true;
        }

        var firstRow = cell.Row / 3 * 3;
        var firstColumn = cell.Column / 3 * 3;
        for (var row = firstRow; row < firstRow + 3; row++)
        for (var column = firstColumn; column < firstColumn + 3; column++)
        {
            var value = _values[row * 9 + column];
            if (value != 0) used[value] = true;
        }

        return Enumerable.Range(1, 9)
            .Where(value => !used[value])
            .Select(value => new SudokuSymbolId(value))
            .ToArray();
    }
    public int RemainingCount => _values.Count(value => value == 0);
    public bool IsComplete => RemainingCount == 0 && SudokuPuzzleDefinition.IsSolvedGrid(_values);
    public int SolutionAt(SudokuCellId cell)
    {
        ValidateCell(cell);
        return _definition.Solution[cell.Row * 9 + cell.Column];
    }
    public SudokuEntryResult Enter(SudokuCellId cell, SudokuSymbolId symbol)
    {
        if (!cell.IsInside) return SudokuEntryResult.RejectedOutOfBounds;
        if (symbol.Value is < 1 or > 9) throw new ArgumentOutOfRangeException(nameof(symbol));
        var index = cell.Row * 9 + cell.Column;
        if (_isGiven[index]) return SudokuEntryResult.RejectedGivenCell;
        _values[index] = symbol.Value;
        return HasConflict(cell) ? SudokuEntryResult.AcceptedWithConflict : SudokuEntryResult.Accepted;
    }
    public SudokuEntryResult Clear(SudokuCellId cell)
    {
        if (!cell.IsInside) return SudokuEntryResult.RejectedOutOfBounds;
        var index = cell.Row * 9 + cell.Column;
        if (_isGiven[index]) return SudokuEntryResult.RejectedGivenCell;
        _values[index] = 0;
        return SudokuEntryResult.Accepted;
    }
    public bool HasConflict(SudokuCellId cell)
    {
        ValidateCell(cell);
        var value = _values[cell.Row * 9 + cell.Column];
        if (value == 0) return false;
        for (var i = 0; i < 9; i++)
        {
            if (i != cell.Column && _values[cell.Row * 9 + i] == value) return true;
            if (i != cell.Row && _values[i * 9 + cell.Column] == value) return true;
        }
        var startRow = cell.Row / 3 * 3;
        var startColumn = cell.Column / 3 * 3;
        for (var row = startRow; row < startRow + 3; row++)
        for (var column = startColumn; column < startColumn + 3; column++)
            if ((row != cell.Row || column != cell.Column) && _values[row * 9 + column] == value) return true;
        return false;
    }
    public IReadOnlyList<SudokuCellId> Conflicts()
    {
        var conflicts = new List<SudokuCellId>();
        for (var row = 0; row < 9; row++)
        for (var column = 0; column < 9; column++)
        {
            var cell = new SudokuCellId(row, column);
            if (HasConflict(cell)) conflicts.Add(cell);
        }
        return conflicts.AsReadOnly();
    }
    public void Reset() => Array.Copy(_definition.Givens.ToArray(), _values, 81);
    private static void ValidateCell(SudokuCellId cell)
    {
        if (!cell.IsInside) throw new ArgumentOutOfRangeException(nameof(cell));
    }
}

public enum SudokuEntryResult
{
    Accepted,
    AcceptedWithConflict,
    RejectedGivenCell,
    RejectedOutOfBounds
}

/// <summary>
/// A deterministic presentation instruction for one semantic symbol group.
/// It identifies membership and timing; it does not animate, mutate, or schedule work.
/// </summary>
public sealed record SemanticGroupFrame(
    long SequenceIndex,
    SudokuSymbolId Symbol,
    TimeSpan StartOffset,
    TimeSpan Duration,
    IReadOnlyList<SudokuCellId> Members);

/// <summary>
/// Projects snapshots into discrete synchronized symbol-group updates.
/// Sequence n selects symbol (n mod 9) + 1 and occupies [n·duration, (n+1)·duration).
/// </summary>
public static class SemanticGroupUpdateContract
{
    public static readonly TimeSpan DefaultDuration = TimeSpan.FromMilliseconds(1500);

    public static SemanticGroupFrame At(SudokuBoardSnapshot board, long sequenceIndex, TimeSpan? duration = null)
    {
        ArgumentNullException.ThrowIfNull(board);
        if (sequenceIndex < 0) throw new ArgumentOutOfRangeException(nameof(sequenceIndex));
        var frameDuration = duration ?? DefaultDuration;
        if (frameDuration <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(duration));
        var symbol = new SudokuSymbolId((int)(sequenceIndex % 9) + 1);
        var members = new List<SudokuCellId>();
        for (var row = 0; row < 9; row++)
        for (var column = 0; column < 9; column++)
        {
            var cell = new SudokuCellId(row, column);
            if (board[cell] == symbol.Value) members.Add(cell);
        }
        var startTicks = checked(sequenceIndex * frameDuration.Ticks);
        return new SemanticGroupFrame(sequenceIndex, symbol, TimeSpan.FromTicks(startTicks), frameDuration, members.AsReadOnly());
    }

    public static SemanticGroupFrame Next(SudokuBoardSnapshot board, SemanticGroupFrame current)
    {
        ArgumentNullException.ThrowIfNull(current);
        return At(board, checked(current.SequenceIndex + 1), current.Duration);
    }
}