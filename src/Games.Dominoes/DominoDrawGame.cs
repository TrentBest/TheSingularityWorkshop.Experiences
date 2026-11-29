namespace TheSingularityWorkshop.Games.Dominoes;

/// <summary>A standard double-six domino tile. Values are ordered so identity is independent of face orientation.</summary>
public readonly record struct DominoTile
{
    /// <summary>Creates a tile with two pip values from zero through six.</summary>
    public DominoTile(int first, int second)
    {
        if (first is < 0 or > 6) throw new ArgumentOutOfRangeException(nameof(first));
        if (second is < 0 or > 6) throw new ArgumentOutOfRangeException(nameof(second));
        First = Math.Min(first, second);
        Second = Math.Max(first, second);
    }

    /// <summary>Gets the lower pip value.</summary>
    public int First { get; }
    /// <summary>Gets the higher pip value.</summary>
    public int Second { get; }
    /// <summary>Gets the total pip count.</summary>
    public int PipCount => First + Second;
    /// <summary>Gets whether both ends match.</summary>
    public bool IsDouble => First == Second;
    /// <summary>Gets whether this tile can connect to the supplied pip value.</summary>
    public bool Matches(int value) => First == value || Second == value;
    /// <summary>Gets the opposite end when connected to a matching value.</summary>
    public int OtherEnd(int value) => First == value ? Second : Second == value ? First :
        throw new ArgumentException("The tile does not contain the requested value.", nameof(value));

    /// <summary>Creates all 28 unique tiles in a standard double-six set.</summary>
    public static IReadOnlyList<DominoTile> CreateDoubleSixSet()
    {
        var tiles = new List<DominoTile>(28);
        for (var first = 0; first <= 6; first++)
        for (var second = first; second <= 6; second++)
            tiles.Add(new DominoTile(first, second));
        return tiles.AsReadOnly();
    }
}

/// <summary>Identifies which open end of the chain receives a tile.</summary>
public enum DominoEnd
{
    /// <summary>Connect to the left end.</summary>
    Left,
    /// <summary>Connect to the right end.</summary>
    Right
}

/// <summary>Describes why a requested turn action was rejected or accepted.</summary>
public enum DominoMoveStatus
{
    /// <summary>The tile was placed successfully.</summary>
    Placed,
    /// <summary>The player drew one tile but did not yet play.</summary>
    DrewTile,
    /// <summary>The player passed because no playable tile was available.</summary>
    Passed,
    /// <summary>The requested tile is not in the active player's hand.</summary>
    TileNotInHand,
    /// <summary>The requested end does not match the chain.</summary>
    DoesNotMatch,
    /// <summary>The player must draw or pass rather than place.</summary>
    MustDrawOrPass,
    /// <summary>The player cannot draw while a playable tile is in hand.</summary>
    CannotDrawPlayableHand,
    /// <summary>The boneyard is empty and a playable tile remains in hand.</summary>
    MustPlay,
    /// <summary>The round has already ended.</summary>
    RoundComplete
}

/// <summary>One tile placed on the chain, with its resulting left-to-right pip orientation.</summary>
public sealed record DominoPlacement(DominoTile Tile, int LeftValue, int RightValue, int PlayerIndex);

/// <summary>A read-only view of a player's hand.</summary>
public sealed record DominoPlayerSnapshot(int PlayerIndex, IReadOnlyList<DominoTile> Hand, int Score);

/// <summary>A read-only snapshot of the current draw-game state.</summary>
public sealed record DominoGameSnapshot(
    IReadOnlyList<DominoPlayerSnapshot> Players,
    IReadOnlyList<DominoPlacement> Chain,
    int BoneyardCount,
    int CurrentPlayer,
    int LeftValue,
    int RightValue,
    int ConsecutivePasses,
    bool IsRoundComplete,
    int? RoundWinner,
    int RoundPoints);

/// <summary>Rules engine for a standard double-six draw domino game.</summary>
/// <remarks>
/// Two players draw seven tiles each; three or four players draw five each. The highest double opens,
/// or the highest pip-total tile if no double exists. A player draws until a playable tile is found
/// or the boneyard is empty. A blocked round is won by the player with the fewest pips.
/// Presentation, themes, scenery, and host integration are deliberately outside this rules engine.
/// </remarks>
public sealed class DominoDrawGame
{
    private readonly List<DominoTile>[] _hands;
    private readonly List<DominoTile> _boneyard;
    private readonly List<DominoPlacement> _chain = [];
    private readonly int[] _scores;
    private int _consecutivePasses;

    private DominoDrawGame(List<DominoTile>[] hands, List<DominoTile> boneyard, int startingPlayer,
        DominoTile openingTile, int openingHandIndex)
    {
        _hands = hands;
        _boneyard = boneyard;
        _scores = new int[hands.Length];
        _hands[startingPlayer].RemoveAt(openingHandIndex);
        _chain.Add(new DominoPlacement(openingTile, openingTile.First, openingTile.Second, startingPlayer));
        CurrentPlayer = (startingPlayer + 1) % hands.Length;
    }

    /// <summary>Gets the index of the player whose turn is active.</summary>
    public int CurrentPlayer { get; private set; }
    /// <summary>Gets whether the current round has ended.</summary>
    public bool IsRoundComplete { get; private set; }
    /// <summary>Gets the winning player index, or null before the round ends.</summary>
    public int? RoundWinner { get; private set; }
    /// <summary>Gets the points awarded to the round winner.</summary>
    public int RoundPoints { get; private set; }

    /// <summary>Creates and deals a shuffled double-six draw game.</summary>
    public static DominoDrawGame CreateShuffled(int playerCount, Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        if (playerCount is < 2 or > 4) throw new ArgumentOutOfRangeException(nameof(playerCount));
        var tiles = DominoTile.CreateDoubleSixSet().ToList();
        for (var i = tiles.Count - 1; i > 0; i--)
        {
            var j = random.Next(i + 1);
            (tiles[i], tiles[j]) = (tiles[j], tiles[i]);
        }

        var handSize = playerCount == 2 ? 7 : 5;
        var hands = Enumerable.Range(0, playerCount).Select(_ => new List<DominoTile>()).ToArray();
        for (var round = 0; round < handSize; round++)
        for (var player = 0; player < playerCount; player++)
            hands[player].Add(tiles[tiles.Count - 1 - (round * playerCount + player)]);
        var dealt = handSize * playerCount;
        var boneyard = tiles.Take(tiles.Count - dealt).ToList();

        var opening = hands.SelectMany((hand, player) => hand.Select((tile, index) =>
            (Tile: tile, Player: player, Index: index)))
            .OrderByDescending(x => x.Tile.IsDouble)
            .ThenByDescending(x => x.Tile.PipCount)
            .First();
        return new DominoDrawGame(hands, boneyard, opening.Player, opening.Tile, opening.Index);
    }

    /// <summary>Gets a defensive snapshot of the complete game state.</summary>
    public DominoGameSnapshot Snapshot()
    {
        var players = _hands.Select((hand, index) => new DominoPlayerSnapshot(index,
            Array.AsReadOnly(hand.ToArray()), _scores[index])).ToArray();
        return new DominoGameSnapshot(Array.AsReadOnly(players), Array.AsReadOnly(_chain.ToArray()),
            _boneyard.Count, CurrentPlayer, _chain[0].LeftValue, _chain[^1].RightValue,
            _consecutivePasses, IsRoundComplete, RoundWinner, RoundPoints);
    }

    /// <summary>Places a tile from the active player's hand on the selected chain end.</summary>
    public DominoMoveStatus Place(DominoTile tile, DominoEnd end)
    {
        if (IsRoundComplete) return DominoMoveStatus.RoundComplete;
        if (!Enum.IsDefined(end)) throw new ArgumentOutOfRangeException(nameof(end));
        var hand = _hands[CurrentPlayer];
        var index = hand.IndexOf(tile);
        if (index < 0) return DominoMoveStatus.TileNotInHand;
        if (_boneyard.Count > 0 && !HasPlayableTile(hand))
            return DominoMoveStatus.MustDrawOrPass;
        if (end == DominoEnd.Left)
        {
            var exposed = _chain[0].LeftValue;
            if (!tile.Matches(exposed)) return DominoMoveStatus.DoesNotMatch;
            var other = tile.OtherEnd(exposed);
            _chain.Insert(0, new DominoPlacement(tile, other, exposed, CurrentPlayer));
        }
        else
        {
            var exposed = _chain[^1].RightValue;
            if (!tile.Matches(exposed)) return DominoMoveStatus.DoesNotMatch;
            var other = tile.OtherEnd(exposed);
            _chain.Add(new DominoPlacement(tile, exposed, other, CurrentPlayer));
        }

        hand.RemoveAt(index);
        _consecutivePasses = 0;
        if (hand.Count == 0) CompleteRound(CurrentPlayer);
        else AdvancePlayer();
        return DominoMoveStatus.Placed;
    }

    /// <summary>Draws one tile; drawing is allowed only when the hand has no playable tile.</summary>
    public DominoMoveStatus Draw()
    {
        if (IsRoundComplete) return DominoMoveStatus.RoundComplete;
        var hand = _hands[CurrentPlayer];
        if (HasPlayableTile(hand)) return DominoMoveStatus.CannotDrawPlayableHand;
        if (_boneyard.Count == 0) return DominoMoveStatus.MustPlay;
        var tile = _boneyard[^1];
        _boneyard.RemoveAt(_boneyard.Count - 1);
        hand.Add(tile);
        if (HasPlayableTile(hand)) return DominoMoveStatus.DrewTile;
        if (_boneyard.Count > 0) return DominoMoveStatus.DrewTile;
        return DominoMoveStatus.DrewTile;
    }

    /// <summary>Passes when no playable tile remains and the boneyard is empty.</summary>
    public DominoMoveStatus Pass()
    {
        if (IsRoundComplete) return DominoMoveStatus.RoundComplete;
        var hand = _hands[CurrentPlayer];
        if (HasPlayableTile(hand)) return DominoMoveStatus.MustPlay;
        if (_boneyard.Count > 0) return DominoMoveStatus.MustDrawOrPass;
        _consecutivePasses++;
        if (_consecutivePasses >= _hands.Length) CompleteBlockedRound();
        else AdvancePlayer();
        return DominoMoveStatus.Passed;
    }

    private bool HasPlayableTile(IEnumerable<DominoTile> hand) =>
        hand.Any(tile => tile.Matches(_chain[0].LeftValue) || tile.Matches(_chain[^1].RightValue));

    private void AdvancePlayer() => CurrentPlayer = (CurrentPlayer + 1) % _hands.Length;

    private void CompleteRound(int winner)
    {
        RoundWinner = winner;
        RoundPoints = _hands.Where((_, index) => index != winner).Sum(hand => hand.Sum(tile => tile.PipCount));
        _scores[winner] += RoundPoints;
        IsRoundComplete = true;
    }

    private void CompleteBlockedRound()
    {
        var pipTotals = _hands.Select(hand => hand.Sum(tile => tile.PipCount)).ToArray();
        var winner = Array.IndexOf(pipTotals, pipTotals.Min());
        var runnerUp = pipTotals.Where((_, index) => index != winner).Sum();
        RoundWinner = winner;
        RoundPoints = Math.Max(0, runnerUp - pipTotals[winner]);
        _scores[winner] += RoundPoints;
        IsRoundComplete = true;
    }
}
