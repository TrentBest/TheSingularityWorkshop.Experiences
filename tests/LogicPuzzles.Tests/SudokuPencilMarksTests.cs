using TheSingularityWorkshop.Experiences.LogicPuzzles;
using Xunit;

namespace TheSingularityWorkshop.Experiences.LogicPuzzles.Tests;

public sealed class SudokuPencilMarksTests
{
    [Fact]
    public void MarksArePlayerOwnedDistinctAndReturnedInStableOrder()
    {
        var marks = new SudokuPencilMarks();
        var cell = new SudokuCellId(2, 4);

        Assert.True(marks.Add(cell, new SudokuSymbolId(8)));
        Assert.True(marks.Add(cell, new SudokuSymbolId(2)));
        Assert.False(marks.Add(cell, new SudokuSymbolId(8)));

        Assert.Equal(new[] { 2, 8 }, marks.At(cell).Select(mark => mark.Value));
    }

    [Fact]
    public void MarksRemainIndependentFromBoardCandidateCalculation()
    {
        var game = new SudokuGame(SudokuPuzzleDefinition.CreateVariant(53));
        var marks = new SudokuPencilMarks();
        var emptyIndex = Array.FindIndex(game.Snapshot().Values.ToArray(), value => value == 0);
        var cell = new SudokuCellId(emptyIndex / 9, emptyIndex % 9);
        var annotation = Enumerable.Range(1, 9)
            .Select(value => new SudokuSymbolId(value))
            .First(symbol => !game.CandidatesAt(cell).Contains(symbol));

        Assert.True(marks.Add(cell, annotation));
        Assert.DoesNotContain(annotation, game.CandidatesAt(cell));
        Assert.Contains(annotation, marks.At(cell));
    }

    [Fact]
    public void RemoveAndClearAtOnlyAffectTheRequestedCell()
    {
        var marks = new SudokuPencilMarks();
        var first = new SudokuCellId(0, 0);
        var second = new SudokuCellId(0, 1);
        marks.Add(first, new SudokuSymbolId(3));
        marks.Add(first, new SudokuSymbolId(7));
        marks.Add(second, new SudokuSymbolId(5));

        Assert.True(marks.Remove(first, new SudokuSymbolId(3)));
        Assert.False(marks.Remove(first, new SudokuSymbolId(3)));
        Assert.Equal(1, marks.ClearAt(first));
        Assert.Empty(marks.At(first));
        Assert.Equal(new[] { 5 }, marks.At(second).Select(mark => mark.Value));
    }

    [Fact]
    public void ClearRemovesEveryMark()
    {
        var marks = new SudokuPencilMarks();
        marks.Add(new SudokuCellId(0, 0), new SudokuSymbolId(1));
        marks.Add(new SudokuCellId(8, 8), new SudokuSymbolId(9));

        marks.Clear();

        Assert.Empty(marks.At(new SudokuCellId(0, 0)));
        Assert.Empty(marks.At(new SudokuCellId(8, 8)));
    }

    [Fact]
    public void InvalidCellsAndDefaultSymbolsAreRejected()
    {
        var marks = new SudokuPencilMarks();

        Assert.Throws<ArgumentOutOfRangeException>(() => marks.At(new SudokuCellId(9, 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => marks.Add(new SudokuCellId(0, 0), default));
        Assert.Throws<ArgumentOutOfRangeException>(() => marks.Remove(new SudokuCellId(0, 0), default));
    }
}
