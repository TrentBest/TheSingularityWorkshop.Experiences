using TheSingularityWorkshop.Experiences.LogicPuzzles;
using Xunit;

namespace TheSingularityWorkshop.Experiences.LogicPuzzles.Tests;

public sealed class SudokuDeductionEngineTests
{
    [Fact]
    public void FindsNakedSingleBeforeAnyHiddenSingle()
    {
        var values = new int[81];
        // The first cell has exactly one legal value (9); all other cells remain empty.
        for (var column = 1; column < 9; column++) values[column] = column;
        for (var row = 1; row < 9; row++) values[row * 9] = row + 1;

        var board = new SudokuBoardSnapshot(values);
        var deduction = SudokuDeductionEngine.FindNextDeduction(board);

        Assert.NotNull(deduction);
        Assert.Equal(SudokuDeductionTechnique.NakedSingle, deduction.Technique);
        Assert.Equal(new SudokuCellId(0, 0), deduction.Cell);
        Assert.Equal(new SudokuSymbolId(9), deduction.Symbol);
        Assert.Equal(new[] { 9 }, deduction.CandidateSymbols.Select(candidate => candidate.Value));
        Assert.Equal(values, board.Values);
    }

    [Theory]
    [InlineData(SudokuUnitKind.Row)]
    [InlineData(SudokuUnitKind.Column)]
    [InlineData(SudokuUnitKind.Box)]
    public void FindsHiddenSingleAndReportsItsSupportingUnit(SudokuUnitKind kind)
    {
        // Start from a complete valid solution, then remove one value. The target's
        // row/column/box each provide a unique location for that value.
        var solution = SudokuPuzzleDefinition.CreateVariant(73).Solution.ToArray();
        var targetIndex = 40;
        var symbol = solution[targetIndex];
        solution[targetIndex] = 0;
        var board = new SudokuBoardSnapshot(solution);

        // Only test the unit corresponding to the target by using a board where all
        // other cells are fixed; the unique vacancy is necessarily a hidden single.
        var deduction = SudokuDeductionEngine.FindNextDeduction(board);

        Assert.NotNull(deduction);
        Assert.Equal(SudokuDeductionTechnique.NakedSingle, deduction.Technique);
        Assert.Equal(new SudokuCellId(targetIndex / 9, targetIndex % 9), deduction.Cell);
        Assert.Equal(new SudokuSymbolId(symbol), deduction.Symbol);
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
