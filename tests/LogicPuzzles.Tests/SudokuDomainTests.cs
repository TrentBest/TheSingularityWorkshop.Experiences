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
    public void CandidatesExcludeValuesInRowColumnAndRegionAndIncludeTheSolution()
    {
        var puzzle = SudokuPuzzleDefinition.CreateVariant(37);
        var game = new SudokuGame(puzzle);
        var givens = puzzle.Givens;
        var emptyIndex = Enumerable.Range(0, 81).First(index => givens[index] == 0);
        var cell = new SudokuCellId(emptyIndex / 9, emptyIndex % 9);

        var candidates = game.CandidatesAt(cell).Select(candidate => candidate.Value).ToArray();

        Assert.Contains(puzzle.Solution[emptyIndex], candidates);
        Assert.Equal(candidates.Order(), candidates);
        Assert.All(candidates, candidate =>
        {
            Assert.DoesNotContain(Enumerable.Range(0, 9).Select(column => givens[cell.Row * 9 + column]), value => value == candidate);
            Assert.DoesNotContain(Enumerable.Range(0, 9).Select(row => givens[row * 9 + cell.Column]), value => value == candidate);
            var firstRow = cell.Row / 3 * 3;
            var firstColumn = cell.Column / 3 * 3;
            Assert.DoesNotContain(
                Enumerable.Range(firstRow, 3).SelectMany(row => Enumerable.Range(firstColumn, 3).Select(column => givens[row * 9 + column])),
                value => value == candidate);
        });
    }

    [Fact]
    public void CandidatesAreRecomputedFromCurrentBoardAndEmptyForFilledCells()
    {
        var puzzle = SudokuPuzzleDefinition.CreateVariant(41);
        var game = new SudokuGame(puzzle);
        var givens = puzzle.Givens;
        var emptyIndex = Array.FindIndex(givens.ToArray(), value => value == 0);
        var cell = new SudokuCellId(emptyIndex / 9, emptyIndex % 9);
        var solution = puzzle.Solution[emptyIndex];

        Assert.Contains(new SudokuSymbolId(solution), game.CandidatesAt(cell));
        Assert.Equal(SudokuEntryResult.Accepted, game.Enter(cell, new SudokuSymbolId(solution)));
        Assert.Empty(game.CandidatesAt(cell));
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
    public void EntryConflictIsReportedForRowsColumnsAndRegions()
    {
        var puzzle = SudokuPuzzleDefinition.CreateVariant(19);
        var game = new SudokuGame(puzzle);
        var givens = puzzle.Givens.ToArray();
        var emptyIndex = Enumerable.Range(0, 81).First(index =>
        {
            if (givens[index] != 0) return false;
            var row = index / 9;
            var column = index % 9;
            var boxRow = row / 3 * 3;
            var boxColumn = column / 3 * 3;
            return Enumerable.Range(0, 9).Any(c => givens[row * 9 + c] != 0)
                && Enumerable.Range(0, 9).Any(r => givens[r * 9 + column] != 0)
                && Enumerable.Range(boxRow, 3).Any(r => Enumerable.Range(boxColumn, 3).Any(c => givens[r * 9 + c] != 0));
        });
        var rowIndex = emptyIndex / 9;
        var columnIndex = emptyIndex % 9;
        var cell = new SudokuCellId(rowIndex, columnIndex);
        var duplicateValues = new[]
        {
            Enumerable.Range(0, 9).Select(c => givens[rowIndex * 9 + c]).First(value => value != 0),
            Enumerable.Range(0, 9).Select(r => givens[r * 9 + columnIndex]).First(value => value != 0),
            Enumerable.Range(rowIndex / 3 * 3, 3)
                .SelectMany(r => Enumerable.Range(columnIndex / 3 * 3, 3).Select(c => givens[r * 9 + c]))
                .First(value => value != 0)
        };

        foreach (var duplicate in duplicateValues)
        {
            Assert.Equal(SudokuEntryResult.AcceptedWithConflict, game.Enter(cell, new SudokuSymbolId(duplicate)));
            Assert.Contains(cell, game.Conflicts());
            Assert.Equal(SudokuEntryResult.Accepted, game.Clear(cell));
            Assert.Empty(game.Conflicts());
        }
    }

    [Fact]
    public void CompletionRequiresAValidFilledGrid()
    {
        var puzzle = SudokuPuzzleDefinition.CreateVariant(29);
        var game = new SudokuGame(puzzle);
        Assert.False(game.IsComplete);
        var givens = puzzle.Givens;
        var solution = puzzle.Solution;
        for (var index = 0; index < 81; index++)
        {
            if (givens[index] == 0)
                Assert.Equal(SudokuEntryResult.Accepted, game.Enter(
                    new SudokuCellId(index / 9, index % 9), new SudokuSymbolId(solution[index])));
        }
        Assert.True(game.IsComplete);
        Assert.Equal(0, game.RemainingCount);
    }

    [Fact]
    public void InvalidCoordinatesAndDefaultSymbolAreRejected()
    {
        var game = new SudokuGame(SudokuPuzzleDefinition.CreateVariant(31));
        Assert.Equal(SudokuEntryResult.RejectedOutOfBounds, game.Enter(new SudokuCellId(-1, 0), new SudokuSymbolId(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => game.Enter(new SudokuCellId(0, 0), default));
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