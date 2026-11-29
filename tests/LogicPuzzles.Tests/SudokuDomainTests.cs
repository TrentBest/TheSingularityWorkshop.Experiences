using TheSingularityWorkshop.Experiences.LogicPuzzles;
using Xunit;

namespace TheSingularityWorkshop.Experiences.LogicPuzzles.Tests;

public sealed class SudokuDomainTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(42)]
    [InlineData(20261129)]
    public void GeneratedVariantsAreValidAndUniquelySolvable(int seed)
    {
        var puzzle = SudokuPuzzleDefinition.CreateVariant(seed);
        Assert.True(SudokuPuzzleDefinition.IsSolvedGrid(puzzle.Solution));
        Assert.True(puzzle.HasUniqueSolution());
        Assert.Equal(1, puzzle.CountSolutions());
    }

    [Fact]
    public void SameSeedProducesSamePuzzleAndSolution()
    {
        var first = SudokuPuzzleDefinition.CreateVariant(12345);
        var second = SudokuPuzzleDefinition.CreateVariant(12345);
        Assert.Equal(first.Givens, second.Givens);
        Assert.Equal(first.Solution, second.Solution);
    }

    [Fact]
    public void ConstructorRejectsGivenThatDisagreesWithSolution()
    {
        var puzzle = SudokuPuzzleDefinition.CreateVariant(7);
        var givens = puzzle.Givens.ToArray();
        var index = Array.FindIndex(givens, value => value != 0);
        givens[index] = givens[index] % 9 + 1;
        Assert.Throws<ArgumentException>(() => new SudokuPuzzleDefinition(givens, puzzle.Solution));
    }

    [Fact]
    public void GameProtectsGivensAndAcceptsCorrectPlayerEntry()
    {
        var puzzle = SudokuPuzzleDefinition.CreateVariant(11);
        var game = new SudokuGame(puzzle);
        var givens = puzzle.Givens.ToArray();
        var givenIndex = Array.FindIndex(givens, value => value != 0);
        Assert.Equal(SudokuEntryResult.RejectedGivenCell,
            game.Clear(new SudokuCellId(givenIndex / 9, givenIndex % 9)));
        var emptyIndex = Array.FindIndex(givens, value => value == 0);
        Assert.Equal(SudokuEntryResult.Accepted,
            game.Enter(new SudokuCellId(emptyIndex / 9, emptyIndex % 9), new SudokuSymbolId(puzzle.Solution[emptyIndex])));
    }

    [Fact]
    public void EntryConflictIsReportedAndCanBeCleared()
    {
        var puzzle = SudokuPuzzleDefinition.CreateVariant(19);
        var game = new SudokuGame(puzzle);
        var givens = puzzle.Givens.ToArray();
        var emptyIndex = Array.FindIndex(givens, value => value == 0);
        var row = emptyIndex / 9;
        var duplicate = Enumerable.Range(0, 9).Select(column => givens[row * 9 + column]).First(value => value != 0);
        var cell = new SudokuCellId(row, emptyIndex % 9);
        Assert.Equal(SudokuEntryResult.AcceptedWithConflict, game.Enter(cell, new SudokuSymbolId(duplicate)));
        Assert.Contains(cell, game.Conflicts());
        Assert.Equal(SudokuEntryResult.Accepted, game.Clear(cell));
        Assert.Empty(game.Conflicts());
    }

    [Fact]
    public void ResetRestoresOnlyOriginalGivens()
    {
        var puzzle = SudokuPuzzleDefinition.CreateVariant(23);
        var game = new SudokuGame(puzzle);
        var givens = puzzle.Givens.ToArray();
        var empty = Array.FindIndex(givens, value => value == 0);
        game.Enter(new SudokuCellId(empty / 9, empty % 9), new SudokuSymbolId(puzzle.Solution[empty]));
        game.Reset();
        Assert.Equal(givens, game.Snapshot().Values);
    }

    [Fact]
    public void SemanticGroupFrameSelectsAllMatchingCellsInRowMajorOrder()
    {
        var values = new int[81];
        values[0] = 4;
        values[10] = 4;
        values[80] = 4;
        values[2] = 3;
        var frame = SemanticGroupUpdateContract.At(new SudokuBoardSnapshot(values), 3);
        Assert.Equal(new SudokuSymbolId(4), frame.Symbol);
        Assert.Equal(TimeSpan.FromMilliseconds(4500), frame.StartOffset);
        Assert.Equal(TimeSpan.FromMilliseconds(1500), frame.Duration);
        Assert.Equal(new[] { new SudokuCellId(0, 0), new SudokuCellId(1, 1), new SudokuCellId(8, 8) }, frame.Members);
    }

    [Fact]
    public void SemanticGroupCycleIsDeterministicAndWrapsAfterNineSymbols()
    {
        var board = new SudokuBoardSnapshot(new int[81]);
        var frames = Enumerable.Range(0, 10).Select(index => SemanticGroupUpdateContract.At(board, index)).ToArray();
        Assert.Equal(Enumerable.Range(1, 9).Append(1), frames.Select(frame => frame.Symbol.Value));
        Assert.Equal(TimeSpan.Zero, frames[0].StartOffset);
        Assert.Equal(TimeSpan.FromSeconds(13.5), frames[9].StartOffset);
        Assert.Equal(9, frames[9].SequenceIndex);
    }

    [Fact]
    public void NextPreservesDurationAndAdvancesOneDiscreteStep()
    {
        var board = new SudokuBoardSnapshot(new int[81]);
        var first = SemanticGroupUpdateContract.At(board, 0, TimeSpan.FromSeconds(2));
        var second = SemanticGroupUpdateContract.Next(board, first);
        Assert.Equal(1, second.SequenceIndex);
        Assert.Equal(new SudokuSymbolId(2), second.Symbol);
        Assert.Equal(TimeSpan.FromSeconds(2), second.StartOffset);
        Assert.Equal(first.Duration, second.Duration);
    }

    [Fact]
    public void InvalidSequenceAndDurationAreRejected()
    {
        var board = new SudokuBoardSnapshot(new int[81]);
        Assert.Throws<ArgumentOutOfRangeException>(() => SemanticGroupUpdateContract.At(board, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => SemanticGroupUpdateContract.At(board, 0, TimeSpan.Zero));
    }
}