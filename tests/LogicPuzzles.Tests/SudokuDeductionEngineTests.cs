using TheSingularityWorkshop.Experiences.LogicPuzzles;
using Xunit;

namespace TheSingularityWorkshop.Experiences.LogicPuzzles.Tests;

public sealed class SudokuDeductionEngineTests
{
    [Fact]
    public void FindsNakedSingleBeforeAnyHiddenSingle()
    {
        var values = new int[81];
        for (var column = 1; column < 9; column++) values[column] = column;
        for (var row = 1; row < 8; row++) values[row * 9] = row + 1;

        var board = new SudokuBoardSnapshot(values);
        var deduction = SudokuDeductionEngine.FindNextDeduction(board);

        Assert.NotNull(deduction);
        Assert.Equal(SudokuDeductionTechnique.NakedSingle, deduction.Technique);
        Assert.Equal(new SudokuCellId(0, 0), deduction.Cell);
        Assert.Equal(new SudokuSymbolId(9), deduction.Symbol);
        Assert.Equal(new[] { 9 }, deduction.CandidateSymbols.Select(candidate => candidate.Value));
        Assert.Equal(values, board.Values);
    }

    [Fact]
    public void FindsHiddenSingleEvenWhenTheTargetCellHasMultipleCandidates()
    {
        var values = new int[81];
        // Row zero has four vacancies and is missing 6, 7, 8, and 9.
        // Columns one through three each block 9, leaving it unique at column zero.
        for (var column = 4; column < 9; column++) values[column] = column - 3;
        values[4 * 9 + 1] = 9;
        values[4 * 9 + 2] = 8;
        values[5 * 9 + 3] = 9;
        var board = new SudokuBoardSnapshot(values);

        var deduction = SudokuDeductionEngine.FindNextDeduction(board);

        Assert.NotNull(deduction);
        Assert.Equal(SudokuDeductionTechnique.HiddenSingle, deduction.Technique);
        Assert.Equal(new SudokuCellId(0, 0), deduction.Cell);
        Assert.Equal(new SudokuSymbolId(9), deduction.Symbol);
        Assert.Equal(SudokuUnitKind.Row, deduction.UnitKind);
        Assert.Equal(0, deduction.UnitIndex);
        Assert.Equal(new[] { 6, 7, 8, 9 }, deduction.CandidateSymbols.Select(candidate => candidate.Value));
    }

    [Fact]
    public void ReturnsNullWhenNoSupportedSinglesExistAndDoesNotMutateBoard()
    {
        var board = new SudokuBoardSnapshot(new int[81]);
        var before = board.CopyValues();

        var deduction = SudokuDeductionEngine.FindNextDeduction(board);

        Assert.Null(deduction);
        Assert.Equal(before, board.Values);
    }

    [Fact]
    public void RejectsNullBoard()
    {
        Assert.Throws<ArgumentNullException>(() => SudokuDeductionEngine.FindNextDeduction(null!));
    }
}
