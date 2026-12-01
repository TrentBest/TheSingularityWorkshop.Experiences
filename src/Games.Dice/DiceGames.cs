namespace TheSingularityWorkshop.Games.Dice;

/// <summary>A single die with a configurable number of equally likely faces numbered from one.</summary>
public readonly record struct Die
{
    /// <summary>Creates a die with the requested number of faces.</summary>
    public Die(int sides)
    {
        if (sides < 2) throw new ArgumentOutOfRangeException(nameof(sides));
        Sides = sides;
    }

    /// <summary>Gets the number of faces.</summary>
    public int Sides { get; }

    /// <summary>Rolls this die using the supplied random source.</summary>
    public int Roll(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        if (Sides < 2) throw new InvalidOperationException("The default die is uninitialized; construct a die with at least two sides.");
        return random.Next(1, Sides + 1);
    }
}

/// <summary>Stateless dice-cup operations shared by game hosts.</summary>
public static class DiceCup
{
    /// <summary>Rolls the requested number of identical dice.</summary>
    public static IReadOnlyList<int> Roll(int count, Die die, Random random)
    {
        if (count < 1) throw new ArgumentOutOfRangeException(nameof(count));
        ArgumentNullException.ThrowIfNull(random);
        var results = new int[count];
        for (var index = 0; index < count; index++) results[index] = die.Roll(random);
        return Array.AsReadOnly(results);
    }
}

/// <summary>An immutable snapshot of one Pig game.</summary>
public sealed record PigGameState
{
    /// <summary>Creates a validated state snapshot and defensively copies its scores.</summary>
    public PigGameState(IReadOnlyList<int> scores, int currentPlayer, int turnTotal,
        int? lastRoll, int targetScore, bool isComplete, int? winner)
    {
        ArgumentNullException.ThrowIfNull(scores);
        if (scores.Count < 2) throw new ArgumentException("A Pig game requires at least two players.", nameof(scores));
        if (scores.Any(score => score < 0)) throw new ArgumentOutOfRangeException(nameof(scores), "Scores cannot be negative.");
        if (currentPlayer < 0 || currentPlayer >= scores.Count)
            throw new ArgumentOutOfRangeException(nameof(currentPlayer));
        if (turnTotal < 0) throw new ArgumentOutOfRangeException(nameof(turnTotal));
        if (lastRoll is < 1 or > 6) throw new ArgumentOutOfRangeException(nameof(lastRoll));
        if (targetScore < 1) throw new ArgumentOutOfRangeException(nameof(targetScore));
        if (isComplete != winner.HasValue)
            throw new ArgumentException("A completed game must have a winner, and an active game must not.", nameof(winner));
        if (winner is int winnerIndex && (winnerIndex < 0 || winnerIndex >= scores.Count || winnerIndex != currentPlayer))
            throw new ArgumentOutOfRangeException(nameof(winner), "The winner must be the active player in the terminal state.");

        Scores = Array.AsReadOnly(scores.ToArray());
        CurrentPlayer = currentPlayer;
        TurnTotal = turnTotal;
        LastRoll = lastRoll;
        TargetScore = targetScore;
        IsComplete = isComplete;
        Winner = winner;
    }

    /// <summary>Gets a defensive, read-only copy of every player's banked score.</summary>
    public IReadOnlyList<int> Scores { get; }
    /// <summary>Gets the active player index.</summary>
    public int CurrentPlayer { get; }
    /// <summary>Gets the active player's unbanked turn total.</summary>
    public int TurnTotal { get; }
    /// <summary>Gets the last die result, if any.</summary>
    public int? LastRoll { get; }
    /// <summary>Gets the winning score threshold.</summary>
    public int TargetScore { get; }
    /// <summary>Gets whether the game has ended.</summary>
    public bool IsComplete { get; }
    /// <summary>Gets the winner's player index when the game is complete.</summary>
    public int? Winner { get; }
}

/// <summary>The result of applying an action to a Pig game.</summary>
public sealed record PigActionResult(PigGameState State, string Event);

/// <summary>Rules for Pig, a push-your-luck game played with one six-sided die.</summary>
public static class PigGame
{
    /// <summary>Creates a new game with two or more players.</summary>
    public static PigGameState Start(int playerCount, int targetScore = 100)
    {
        if (playerCount < 2) throw new ArgumentOutOfRangeException(nameof(playerCount));
        if (targetScore < 1) throw new ArgumentOutOfRangeException(nameof(targetScore));
        return new PigGameState(new int[playerCount], 0, 0, null, targetScore, false, null);
    }

    /// <summary>Rolls once. A one busts the turn; other faces add to the unbanked turn total.</summary>
    public static PigActionResult Roll(PigGameState state, Random random)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(random);
        EnsureActive(state);
        var value = new Die(6).Roll(random);
        if (value == 1)
        {
            var busted = Copy(state, state.Scores, NextPlayer(state), 0, value, false, null);
            return new PigActionResult(busted, $"Player {state.CurrentPlayer + 1} rolled 1 and busted.");
        }

        var total = state.TurnTotal + value;
        if (state.Scores[state.CurrentPlayer] + total >= state.TargetScore)
        {
            var winner = Copy(state, state.Scores, state.CurrentPlayer, total, value, true, state.CurrentPlayer);
            return new PigActionResult(winner, $"Player {state.CurrentPlayer + 1} reached the target.");
        }

        var rolled = Copy(state, state.Scores, state.CurrentPlayer, total, value, false, null);
        return new PigActionResult(rolled, $"Player {state.CurrentPlayer + 1} rolled {value}.");
    }

    /// <summary>Banks the current turn total and passes play, unless the target score is reached.</summary>
    public static PigActionResult Hold(PigGameState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        EnsureActive(state);
        if (state.TurnTotal == 0) throw new InvalidOperationException("A player cannot hold before rolling.");
        var scores = state.Scores.ToArray();
        scores[state.CurrentPlayer] += state.TurnTotal;
        var won = scores[state.CurrentPlayer] >= state.TargetScore;
        var next = won ? state.CurrentPlayer : NextPlayer(state);
        var held = Copy(state, scores, next, 0, state.LastRoll, won, won ? state.CurrentPlayer : null);
        return new PigActionResult(held, won
            ? $"Player {state.CurrentPlayer + 1} won by banking the target score."
            : $"Player {state.CurrentPlayer + 1} banked {state.TurnTotal} points.");
    }

    private static int NextPlayer(PigGameState state) => (state.CurrentPlayer + 1) % state.Scores.Count;

    private static PigGameState Copy(PigGameState source, IReadOnlyList<int> scores, int player,
        int turnTotal, int? lastRoll, bool complete, int? winner) =>
        new(scores, player, turnTotal, lastRoll, source.TargetScore, complete, winner);

    private static void EnsureActive(PigGameState state)
    {
        if (state.IsComplete) throw new InvalidOperationException("The game is already complete.");
    }
}
