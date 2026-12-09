using TheSingularityWorkshop.Experiences.LogicPuzzles;
using Xunit;

namespace TheSingularityWorkshop.Experiences.LogicPuzzles.Tests;

public sealed class SudokuDeductionSessionTests
{
    private static readonly int[] Solution =
    [
        4,3,5,2,6,9,7,8,1,
        6,8,2,5,7,1,4,9,3,
        1,9,7,8,3,4,5,6,2,
        8,2,6,1,9,5,3,4,7,
        3,7,4,6,8,2,9,1,5,
        9,5,1,7,4,3,6,2,8,
        5,1,9,3,2,6,8,7,4,
        2,4,8,9,5,7,1,3,6,
        7,6,3,4,1,8,2,5,9
    ];

    [Fact]
    public void AppliesOneNakedSingleOnlyWhenRequestedAndRecordsBeforeAndAfterBoards()
    {
        var givens = (int[])Solution.Clone();
        givens[0] = 0;
        var session = new SudokuDeductionSession(new SudokuPuzzleDefinition(givens, Solution));

        var preview = session.FindNextDeduction();

        Assert.NotNull(preview);
        Assert.Equal(SudokuDeductionTechnique.NakedSingle, preview.Technique);
        Assert.Equal(0, session.Snapshot()[new SudokuCellId(0, 0)]);
        Assert.Empty(session.History);

        var step = session.ApplyNextDeduction();

        Assert.NotNull(step);
        Assert.Equal(1, step.SequenceNumber);
        Assert.Equal(preview.Technique, step.Deduction.Technique);
        Assert.Equal(preview.Cell, step.Deduction.Cell);
        Assert.Equal(preview.Symbol, step.Deduction.Symbol);
        Assert.Equal(preview.CandidateSymbols.Select(symbol => symbol.Value),
            step.Deduction.CandidateSymbols.Select(symbol => symbol.Value));
        Assert.Equal(0, step.BoardBefore[new SudokuCellId(0, 0)]);
        Assert.Equal(4, step.BoardAfter[new SudokuCellId(0, 0)]);
        Assert.Equal(4, session.Snapshot()[new SudokuCellId(0, 0)]);
        Assert.Single(session.History);
        Assert.True(session.IsComplete);
    }

    [Fact]
    public void ReturnsNullWithoutChangingBoardOrHistoryWhenNoSupportedSinglesExist()
    {
        var session = new SudokuDeductionSession(
            new SudokuPuzzleDefinition(new int[81], Solution));

        var before = session.Snapshot();

        Assert.Null(session.FindNextDeduction());
        Assert.Null(session.ApplyNextDeduction());
        Assert.Equal(before.Values, session.Snapshot().Values);
        Assert.Empty(session.History);
        Assert.False(session.IsComplete);
    }

    [Fact]
    public void ResetRestoresGivensAndClearsTheAppliedStepHistory()
    {
        var givens = (int[])Solution.Clone();
        givens[0] = 0;
        var session = new SudokuDeductionSession(new SudokuPuzzleDefinition(givens, Solution));

        Assert.NotNull(session.ApplyNextDeduction());
        Assert.Single(session.History);

        session.Reset();

        Assert.Equal(givens, session.Snapshot().Values);
        Assert.Empty(session.History);
        Assert.False(session.IsComplete);
    }
}
