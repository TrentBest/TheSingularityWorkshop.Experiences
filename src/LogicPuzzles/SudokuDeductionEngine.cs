namespace TheSingularityWorkshop.Experiences.LogicPuzzles;

/// <summary>The deterministic unit family used to explain a hidden-single deduction.</summary>
public enum SudokuUnitKind
{
    None,
    Row,
    Column,
    Box
}

/// <summary>The elementary, explainable solving technique that supports a deduction.</summary>
public enum SudokuDeductionTechnique
{
    NakedSingle,
    HiddenSingle
}

/// <summary>
/// One logically supported placement. CandidateSymbols records the target cell's legal
/// candidates immediately before the placement; unit metadata explains hidden singles.
/// </summary>
public sealed record SudokuDeduction(
    SudokuDeductionTechnique Technique,
    SudokuCellId Cell,
    SudokuSymbolId Symbol,
    SudokuUnitKind UnitKind,
    int UnitIndex,
    IReadOnlyList<SudokuSymbolId> CandidateSymbols);

/// <summary>
/// Finds the next deterministic single-step deduction without mutating the supplied board.
/// Naked singles take priority; hidden singles are then searched by row, column, box, symbol.
/// This is an explanation-producing technique detector, not a complete Sudoku solver.
/// </summary>
public static class SudokuDeductionEngine
{
    public static SudokuDeduction? FindNextDeduction(SudokuBoardSnapshot board)
    {
        ArgumentNullException.ThrowIfNull(board);
        var values = board.CopyValues();
        var candidates = new SudokuSymbolId[81][];
        for (var index = 0; index < 81; index++)
        {
            if (values[index] != 0)
            {
                candidates[index] = Array.Empty<SudokuSymbolId>();
                continue;
            }

            candidates[index] = FindCandidates(board, index);
            if (candidates[index].Length == 1)
            {
                var cell = ToCell(index);
                return new SudokuDeduction(
                    SudokuDeductionTechnique.NakedSingle,
                    cell,
                    candidates[index][0],
                    default,
                    -1,
                    Array.AsReadOnly(candidates[index]));
            }
        }

        foreach (var unitKind in new[] { SudokuUnitKind.Row, SudokuUnitKind.Column, SudokuUnitKind.Box })
        for (var unitIndex = 0; unitIndex < 9; unitIndex++)
        for (var symbolValue = 1; symbolValue <= 9; symbolValue++)
        {
            var symbol = new SudokuSymbolId(symbolValue);
            var cells = UnitCells(unitKind, unitIndex);
            if (cells.Any(cell => board[cell] == symbolValue)) continue;

            SudokuCellId? onlyLocation = null;
            foreach (var cell in cells)
            {
                if (board[cell] != 0 || !candidates[cell.Row * 9 + cell.Column].Contains(symbol))
                    continue;

                if (onlyLocation.HasValue)
                {
                    onlyLocation = null;
                    break;
                }

                onlyLocation = cell;
            }

            if (onlyLocation is not { } target) continue;
            var targetCandidates = candidates[target.Row * 9 + target.Column];
            return new SudokuDeduction(
                SudokuDeductionTechnique.HiddenSingle,
                target,
                symbol,
                unitKind,
                unitIndex,
                Array.AsReadOnly((SudokuSymbolId[])targetCandidates.Clone()));
        }

        return null;
    }

    private static SudokuSymbolId[] FindCandidates(SudokuBoardSnapshot board, int index)
    {
        var row = index / 9;
        var column = index % 9;
        var used = new bool[10];
        for (var offset = 0; offset < 9; offset++)
        {
            var rowValue = board[new SudokuCellId(row, offset)];
            var columnValue = board[new SudokuCellId(offset, column)];
            if (rowValue != 0) used[rowValue] = true;
            if (columnValue != 0) used[columnValue] = true;
        }

        var firstRow = row / 3 * 3;
        var firstColumn = column / 3 * 3;
        for (var boxRow = firstRow; boxRow < firstRow + 3; boxRow++)
        for (var boxColumn = firstColumn; boxColumn < firstColumn + 3; boxColumn++)
        {
            var value = board[new SudokuCellId(boxRow, boxColumn)];
            if (value != 0) used[value] = true;
        }

        return Enumerable.Range(1, 9)
            .Where(value => !used[value])
            .Select(value => new SudokuSymbolId(value))
            .ToArray();
    }

    private static SudokuCellId[] UnitCells(SudokuUnitKind kind, int unitIndex)
    {
        return kind switch
        {
            SudokuUnitKind.Row => Enumerable.Range(0, 9)
                .Select(column => new SudokuCellId(unitIndex, column)).ToArray(),
            SudokuUnitKind.Column => Enumerable.Range(0, 9)
                .Select(row => new SudokuCellId(row, unitIndex)).ToArray(),
            SudokuUnitKind.Box => Enumerable.Range(0, 9)
                .Select(offset => new SudokuCellId(unitIndex / 3 * 3 + offset / 3,
                    unitIndex % 3 * 3 + offset % 3)).ToArray(),
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
    }

    private static SudokuCellId ToCell(int index) => new(index / 9, index % 9);
}
