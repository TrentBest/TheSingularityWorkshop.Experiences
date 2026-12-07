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
        values[3 * 9 + 1] = 9;
        values[4 * 9 + 2] = 9;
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
    public void FindsHiddenSingleInAColumnAfterTheRowSearchFindsNoEarlierDeduction()
    {
        var rowValues = new int[81];
        for (var column = 4; column < 9; column++) rowValues[column] = column - 3;
        rowValues[3 * 9 + 1] = 9;
        rowValues[4 * 9 + 2] = 9;
        rowValues[5 * 9 + 3] = 9;
        var transposed = new int[81];
        for (var row = 0; row < 9; row++)
        for (var column = 0; column < 9; column++)
            transposed[column * 9 + row] = rowValues[row * 9 + column];

        var deduction = SudokuDeductionEngine.FindNextDeduction(new SudokuBoardSnapshot(transposed));

        Assert.NotNull(deduction);
        Assert.Equal(SudokuDeductionTechnique.HiddenSingle, deduction.Technique);
        Assert.Equal(new SudokuCellId(0, 0), deduction.Cell);
        Assert.Equal(new SudokuSymbolId(9), deduction.Symbol);
        Assert.Equal(SudokuUnitKind.Column, deduction.UnitKind);
        Assert.Equal(0, deduction.UnitIndex);
    }

    [Fact]
    public void FindsHiddenSingleInABoxAfterRowAndColumnSearchesFindNoEarlierDeduction()
    {
        int[] values =
        [
            0,3,0, 0,6,9, 0,8,0,
            6,0,0, 0,7,0, 0,9,3,
            1,9,0, 0,3,0, 5,0,0,
            0,2,6, 1,9,0, 0,0,0,
            0,0,0, 0,0,0, 0,0,0,
            9,0,1, 0,4,0, 0,0,0,
            0,1,0, 0,0,0, 0,7,0,
            2,4,0, 9,0,7, 0,0,0,
            0,6,0, 4,0,0, 0,0,0
        ];

        var deduction = SudokuDeductionEngine.FindNextDeduction(new SudokuBoardSnapshot(values));

        Assert.NotNull(deduction);
        Assert.Equal(SudokuDeductionTechnique.HiddenSingle, deduction.Technique);
        Assert.Equal(new SudokuCellId(1, 5), deduction.Cell);
        Assert.Equal(new SudokuSymbolId(1), deduction.Symbol);
        Assert.Equal(SudokuUnitKind.Box, deduction.UnitKind);
        Assert.Equal(1, deduction.UnitIndex);
        Assert.Equal(new[] { 1, 2, 4, 5, 8 }, deduction.CandidateSymbols.Select(candidate => candidate.Value));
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
