using TheSingularityWorkshop.Games.Dice;
using Xunit;

namespace TheSingularityWorkshop.Games.Dice.Tests;

public sealed class DiceGamesTests
{
    [Fact]
    public void Die_UsesInjectedRandomSourceAndConfiguredSides()
    {
        Assert.Equal(4, new Die(6).Roll(new SequenceRandom(4)));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Die(1));
        Assert.Throws<InvalidOperationException>(() => default(Die).Roll(new SequenceRandom(1)));
    }

    [Fact]
    public void DiceCup_RollsRequestedCountAndReturnsReadOnlyResults()
    {
        var values = DiceCup.Roll(3, new Die(6), new SequenceRandom(2, 4, 6));
        Assert.Equal(new[] { 2, 4, 6 }, values);
        Assert.Throws<NotSupportedException>(() => ((IList<int>)values)[0] = 1);
    }

    [Fact]
    public void Pig_RollAddsToTurnTotalWithoutMutatingPriorState()
    {
        var start = PigGame.Start(2, 20);
        var result = PigGame.Roll(start, new SequenceRandom(5));
        Assert.Equal(5, result.State.TurnTotal);
        Assert.Equal(0, start.TurnTotal);
        Assert.Equal(0, result.State.CurrentPlayer);
        Assert.False(result.State.IsComplete);
    }

    [Fact]
    public void Pig_StateDefensivelyCopiesScoresAndExposesReadOnlyCollection()
    {
        var sourceScores = new[] { 4, 7 };
        var state = new PigGameState(sourceScores, 0, 2, 2, 20, false, null);

        sourceScores[0] = 99;

        Assert.Equal(4, state.Scores[0]);
        Assert.Throws<NotSupportedException>(() => ((IList<int>)state.Scores)[0] = 12);
    }

    [Fact]
    public void Pig_StateRejectsInvalidSnapshots()
    {
        Assert.Throws<ArgumentException>(() => new PigGameState([0], 0, 0, null, 100, false, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PigGameState([-1, 0], 0, 0, null, 100, false, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PigGameState([0, 0], 2, 0, null, 100, false, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PigGameState([0, 0], 0, 0, 7, 100, false, null));
        Assert.Throws<ArgumentException>(() => new PigGameState([0, 0], 0, 0, null, 100, true, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PigGameState([0, 0], 0, 0, null, 100, true, 1));
    }

    [Fact]
    public void Pig_RollingOneBustsAndPassesTurnWithoutBanking()
    {
        var start = PigGame.Roll(PigGame.Start(2), new SequenceRandom(4)).State;
        var busted = PigGame.Roll(start, new SequenceRandom(1)).State;
        Assert.Equal(0, busted.TurnTotal);
        Assert.Equal(0, busted.Scores[0]);
        Assert.Equal(1, busted.CurrentPlayer);
        Assert.Equal(1, busted.LastRoll);
    }

    [Fact]
    public void Pig_HoldBanksPointsAndAdvancesPlayer()
    {
        var rolled = PigGame.Roll(PigGame.Start(2, 20), new SequenceRandom(6)).State;
        var held = PigGame.Hold(rolled).State;
        Assert.Equal(6, held.Scores[0]);
        Assert.Equal(0, held.TurnTotal);
        Assert.Equal(1, held.CurrentPlayer);
    }

    [Fact]
    public void Pig_ReachingTargetOnRollWinsImmediately()
    {
        var state = PigGame.Start(2, 10);
        state = PigGame.Hold(PigGame.Roll(state, new SequenceRandom(6)).State).State;
        state = PigGame.Hold(PigGame.Roll(state, new SequenceRandom(3)).State).State;
        var winning = PigGame.Roll(state, new SequenceRandom(4)).State;
        Assert.True(winning.IsComplete);
        Assert.Equal(0, winning.Winner);
        Assert.Equal(10, winning.Scores[0] + winning.TurnTotal);
        Assert.Throws<InvalidOperationException>(() => PigGame.Roll(winning, new SequenceRandom(2)));
    }

    [Fact]
    public void Pig_RejectsHoldBeforeRolling()
    {
        Assert.Throws<InvalidOperationException>(() => PigGame.Hold(PigGame.Start(2)));
    }

    private sealed class SequenceRandom : Random
    {
        private readonly int[] _values;
        private int _index;

        public SequenceRandom(params int[] values) => _values = values;

        public override int Next(int minValue, int maxValue)
        {
            var value = _values[_index++];
            if (value < minValue || value >= maxValue)
                throw new InvalidOperationException("Test value is outside the requested random range.");
            return value;
        }
    }
}
