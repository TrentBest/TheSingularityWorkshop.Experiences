using TheSingularityWorkshop.Games.Dominoes;
using Xunit;

namespace TheSingularityWorkshop.Games.Dominoes.Tests;

public sealed class DominoDrawGameTests
{
    [Fact]
    public void DoubleSixSetContainsTwentyEightUniqueTiles()
    {
        var set = DominoTile.CreateDoubleSixSet();
        Assert.Equal(28, set.Count);
        Assert.Equal(28, set.Distinct().Count());
        Assert.Contains(new DominoTile(6, 6), set);
        Assert.Contains(new DominoTile(0, 0), set);
    }

    [Fact]
    public void TileIdentityIsIndependentOfFaceOrientation()
    {
        Assert.Equal(new DominoTile(2, 5), new DominoTile(5, 2));
        Assert.Equal(5, new DominoTile(2, 5).OtherEnd(2));
        Assert.Throws<ArgumentException>(() => new DominoTile(2, 5).OtherEnd(4));
        Assert.Throws<ArgumentOutOfRangeException>(() => new DominoTile(-1, 2));
    }

    [Theory]
    [InlineData(2, 14, 14)]
    [InlineData(3, 15, 13)]
    [InlineData(4, 20, 8)]
    public void CreateShuffled_DealsExpectedHandAndBoneyardSizes(int players, int handTotal, int boneyard)
    {
        var game = DominoDrawGame.CreateShuffled(players, new Random(1234));
        var snapshot = game.Snapshot();
        Assert.Equal(handTotal - 1, snapshot.Players.Sum(player => player.Hand.Count));
        Assert.Equal(boneyard, snapshot.BoneyardCount);
        Assert.Equal(28, snapshot.Players.Sum(player => player.Hand.Count) + snapshot.BoneyardCount + snapshot.Chain.Count);
    }

    [Fact]
    public void CreateShuffled_IsDeterministicForSameSeed()
    {
        var first = DominoDrawGame.CreateShuffled(4, new Random(42)).Snapshot();
        var second = DominoDrawGame.CreateShuffled(4, new Random(42)).Snapshot();
        Assert.Equal(first.CurrentPlayer, second.CurrentPlayer);
        Assert.Equal(first.LeftValue, second.LeftValue);
        Assert.Equal(first.RightValue, second.RightValue);
        Assert.Equal(first.BoneyardCount, second.BoneyardCount);
        Assert.Equal(first.Chain, second.Chain);
        Assert.Equal(first.Players.SelectMany(player => player.Hand), second.Players.SelectMany(player => player.Hand));
    }

    [Fact]
    public void Place_RejectsTileNotHeldAndThenAcceptsLegalTile()
    {
        var game = DominoDrawGame.CreateShuffled(2, new Random(19));
        var state = game.Snapshot();
        var hand = state.Players[state.CurrentPlayer].Hand;
        var activePlayer = state.CurrentPlayer;
        var initialHandCount = hand.Count;
        var legal = hand.First(tile => tile.Matches(state.LeftValue) || tile.Matches(state.RightValue));
        var absent = DominoTile.CreateDoubleSixSet().First(tile => !hand.Contains(tile) && tile != state.Chain[0].Tile);
        Assert.Equal(DominoMoveStatus.TileNotInHand, game.Place(absent, DominoEnd.Left));
        var end = legal.Matches(state.LeftValue) ? DominoEnd.Left : DominoEnd.Right;
        Assert.Equal(DominoMoveStatus.Placed, game.Place(legal, end));
        var after = game.Snapshot();
        Assert.Collection(after.Chain, _ => { }, _ => { });
        Assert.Equal(initialHandCount - 1, after.Players[activePlayer].Hand.Count);
    }

    [Fact]
    public void Snapshot_IsDefensive()
    {
        var game = DominoDrawGame.CreateShuffled(2, new Random(8));
        var snapshot = game.Snapshot();
        Assert.Throws<NotSupportedException>(() => ((IList<DominoTile>)snapshot.Players[0].Hand)[0] = new DominoTile(0, 0));
        Assert.Throws<NotSupportedException>(() => ((IList<DominoPlacement>)snapshot.Chain).Clear());
    }

    [Fact]
    public void DrawAndPassRespectPlayableTileRules()
    {
        var game = DominoDrawGame.CreateShuffled(2, new Random(5));
        var snapshot = game.Snapshot();
        var hand = snapshot.Players[snapshot.CurrentPlayer].Hand;
        var hasPlayable = hand.Any(tile => tile.Matches(snapshot.LeftValue) || tile.Matches(snapshot.RightValue));
        if (hasPlayable)
        {
            Assert.Equal(DominoMoveStatus.CannotDrawPlayableHand, game.Draw());
            Assert.Equal(DominoMoveStatus.MustPlay, game.Pass());
        }
        else
        {
            Assert.Equal(DominoMoveStatus.DrewTile, game.Draw());
            Assert.Equal(hand.Count + 1, game.Snapshot().Players[snapshot.CurrentPlayer].Hand.Count);
            Assert.Equal(DominoMoveStatus.MustDrawOrPass, game.Pass());
        }
    }
}
