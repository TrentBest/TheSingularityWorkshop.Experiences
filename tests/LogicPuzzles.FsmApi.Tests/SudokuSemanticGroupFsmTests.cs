using TheSingularityWorkshop.Experiences.LogicPuzzles;
using TheSingularityWorkshop.Experiences.LogicPuzzles.FsmApi;
using IntegerFsmApi = TheSingularityWorkshop.FSM_API.IntegerBacked.FsmApi;
using Xunit;

namespace TheSingularityWorkshop.Experiences.LogicPuzzles.FsmApi.Tests;

public sealed class SudokuSemanticGroupFsmTests
{
    [Fact]
    public void HostProcessingGroupTicksAdvanceTheSemanticGroupCycle()
    {
        const int fsmId = 980_041;
        const int processingGroupId = 980_042;
        var game = new SudokuGame(SudokuPuzzleDefinition.CreateVariant(41));
        var givens = game.Snapshot().Values;
        var empty = Enumerable.Range(0, 81).First(index => givens[index] == 0);
        var target = new SudokuCellId(empty / 9, empty % 9);
        Assert.Equal(SudokuEntryResult.Accepted, game.Enter(target, new SudokuSymbolId(1)));

        using (var driver = new SudokuSemanticGroupFsm(fsmId, processingGroupId, game))
        {
            Assert.Null(driver.CurrentFrame);

            void Tick(TimeSpan elapsed)
            {
                driver.AccumulateElapsed(elapsed);
                IntegerFsmApi.Interaction.Update(processingGroupId);
            }

            Tick(TimeSpan.FromMilliseconds(500));
            var firstFrame = Assert.IsType<SemanticGroupFrame>(driver.CurrentFrame);
            Assert.Equal(0, firstFrame.SequenceIndex);
            Assert.Equal(new SudokuSymbolId(1), firstFrame.Symbol);
            Assert.Contains(target, firstFrame.Members);

            Tick(TimeSpan.FromMilliseconds(500));
            Tick(TimeSpan.FromMilliseconds(500));
            Assert.Equal(0, Assert.IsType<SemanticGroupFrame>(driver.CurrentFrame).SequenceIndex);

            // The transition becomes eligible at 1.5 seconds; the following FSM tick enters the next state.
            Tick(TimeSpan.FromMilliseconds(500));
            Tick(TimeSpan.Zero);
            var secondFrame = Assert.IsType<SemanticGroupFrame>(driver.CurrentFrame);
            Assert.Equal(1, secondFrame.SequenceIndex);
            Assert.Equal(new SudokuSymbolId(2), secondFrame.Symbol);
            Assert.Equal(TimeSpan.FromMilliseconds(1500), secondFrame.Duration);

            for (var i = 0; i < 20; i++)
                IntegerFsmApi.Interaction.Update(processingGroupId);
            Assert.Equal(1, Assert.IsType<SemanticGroupFrame>(driver.CurrentFrame).SequenceIndex);
            Assert.Throws<ArgumentOutOfRangeException>(() => driver.AccumulateElapsed(TimeSpan.FromTicks(-1)));
            Assert.Equal(fsmId, driver.FsmId);
            Assert.Equal(processingGroupId, driver.ProcessingGroupId);
        }

        Assert.False(IntegerFsmApi.Runtime.Contains(fsmId));
    }

    [Fact]
    public void AdapterRejectsAnAlreadyRegisteredFsmIdentity()
    {
        const int fsmId = 980_051;
        const int processingGroupId = 980_052;
        var definition = IntegerFsmApi.Create.CreateFiniteStateMachine(fsmId, processRate: -1, processingGroupID: processingGroupId)
            .State(0)
            .WithInitialState(0)
            .BuildDefinition();
        IntegerFsmApi.Create.RegisterDefinition(definition);
        try
        {
            Assert.Throws<InvalidOperationException>(() =>
                new SudokuSemanticGroupFsm(fsmId, processingGroupId, new SudokuGame(SudokuPuzzleDefinition.CreateVariant(51))));
        }
        finally
        {
            IntegerFsmApi.Interaction.Unregister(fsmId);
        }
    }
}