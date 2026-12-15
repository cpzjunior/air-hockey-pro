using System;
using System.Collections.Generic;
using System.Linq;

namespace AirHockeyPro.Core.Career;

/// <summary>Where the player stands in a bracket.</summary>
public enum BracketStatus
{
    /// <summary>The player still has a match to play.</summary>
    InProgress,

    /// <summary>The player won the final.</summary>
    Champion,

    /// <summary>The player lost a match.</summary>
    Eliminated,
}

/// <summary>Name of a round, based on how many matches it has.</summary>
public enum RoundKind
{
    /// <summary>4 matches.</summary>
    Quarterfinal,

    /// <summary>2 matches.</summary>
    Semifinal,

    /// <summary>1 match.</summary>
    Final,
}

/// <summary>A slot in the bracket: either the player or a rival.</summary>
/// <param name="Name">Display name.</param>
/// <param name="Origin">Country code or planet.</param>
/// <param name="Rival">The rival data, or null for the player.</param>
public sealed record Entrant(string Name, string Origin, Rival? Rival)
{
    /// <summary>True for the human player.</summary>
    public bool IsPlayer => Rival is null;

    /// <summary>Strength used to decide CPU-vs-CPU matches.</summary>
    public int Rating => Rival?.Style.Rating ?? 50;
}

/// <summary>One match of the bracket.</summary>
public sealed class BracketMatch
{
    /// <summary>Creates a match between two entrants.</summary>
    /// <param name="first">Top entrant.</param>
    /// <param name="second">Bottom entrant.</param>
    public BracketMatch(Entrant first, Entrant second)
    {
        First = first;
        Second = second;
    }

    /// <summary>Top entrant.</summary>
    public Entrant First { get; }

    /// <summary>Bottom entrant.</summary>
    public Entrant Second { get; }

    /// <summary>The winner, or null if not played yet.</summary>
    public Entrant? Winner { get; private set; }

    /// <summary>True if the player is in this match.</summary>
    public bool HasPlayer => First.IsPlayer || Second.IsPlayer;

    /// <summary>The entrant that is not the player (only meaningful when <see cref="HasPlayer"/>).</summary>
    public Entrant Opponent => First.IsPlayer ? Second : First;

    /// <summary>Records the result.</summary>
    /// <param name="winner">One of the two entrants.</param>
    internal void SetWinner(Entrant winner) => Winner = winner;
}

/// <summary>
/// Single-elimination bracket of 8: quarterfinals, semifinals and final.
/// The player is seeded first (faces the weakest rival first, the strongest only in the final).
/// Everything random comes from <see cref="Seed"/>, so a bracket can be saved as just
/// "seed + rounds won" and rebuilt exactly with <see cref="Restore"/>.
/// </summary>
public sealed class Bracket
{
    /// <summary>Classic seeding order: 1 vs 8, 4 vs 5, 3 vs 6, 2 vs 7.</summary>
    private static readonly int[] SeedOrder = { 0, 7, 3, 4, 2, 5, 1, 6 };

    private readonly List<List<BracketMatch>> _rounds = new();

    /// <summary>Draws a new bracket.</summary>
    /// <param name="stage">Stage being played.</param>
    /// <param name="player">The human player.</param>
    /// <param name="seed">Seed for rivals and CPU-vs-CPU results.</param>
    public Bracket(StageDefinition stage, PlayerProfile player, int seed)
    {
        Stage = stage;
        Seed = seed;

        var rivals = StageCatalog.CreateRivals(stage.Stage, player.CountryCode, new Random(seed));

        // Seeds: player first, then rivals from strongest to weakest.
        var seeds = new List<Entrant> { new(player.Name, player.CountryCode, null) };
        // Rivals come weakest first, so their index breaks ties between equal ratings.
        seeds.AddRange(rivals
            .Select((rival, index) => (rival, index))
            .OrderByDescending(pair => pair.rival.Style.Rating)
            .ThenByDescending(pair => pair.index)
            .Select(pair => new Entrant(pair.rival.Name, pair.rival.Origin, pair.rival)));

        var firstRound = new List<BracketMatch>();
        for (var i = 0; i < SeedOrder.Length; i += 2)
        {
            firstRound.Add(new BracketMatch(seeds[SeedOrder[i]], seeds[SeedOrder[i + 1]]));
        }

        _rounds.Add(firstRound);
    }

    /// <summary>The stage this bracket belongs to.</summary>
    public StageDefinition Stage { get; }

    /// <summary>Seed that generated this bracket.</summary>
    public int Seed { get; }

    /// <summary>Number of rounds in a full bracket.</summary>
    public int RoundCount => 3;

    /// <summary>Rounds created so far (later rounds appear as earlier ones finish).</summary>
    public IReadOnlyList<IReadOnlyList<BracketMatch>> Rounds => _rounds;

    /// <summary>Index of the round being played.</summary>
    public int CurrentRound => _rounds.Count - 1;

    /// <summary>How many matches the player has won.</summary>
    public int RoundsWon { get; private set; }

    /// <summary>Current status of the player.</summary>
    public BracketStatus Status { get; private set; } = BracketStatus.InProgress;

    /// <summary>The player's next match, or null if the bracket is over for them.</summary>
    public BracketMatch? PlayerMatch =>
        Status == BracketStatus.InProgress ? _rounds[CurrentRound].First(match => match.HasPlayer) : null;

    /// <summary>Rebuilds a saved bracket by replaying the player's wins.</summary>
    /// <param name="stage">Stage being played.</param>
    /// <param name="player">The human player.</param>
    /// <param name="seed">Saved seed.</param>
    /// <param name="roundsWon">Saved number of wins.</param>
    public static Bracket Restore(StageDefinition stage, PlayerProfile player, int seed, int roundsWon)
    {
        var bracket = new Bracket(stage, player, seed);
        for (var i = 0; i < roundsWon && bracket.Status == BracketStatus.InProgress; i++)
        {
            bracket.RecordPlayerResult(playerWon: true);
        }

        return bracket;
    }

    /// <summary>Name of a round.</summary>
    /// <param name="roundIndex">0 = first round.</param>
    public RoundKind KindOf(int roundIndex) => (RoundKind)(roundIndex + (3 - RoundCount));

    /// <summary>
    /// Records the player's match, decides the other matches of the round and, if the player
    /// is still in, builds the next round.
    /// </summary>
    /// <param name="playerWon">Result of the player's match.</param>
    /// <exception cref="InvalidOperationException">The bracket is already over for the player.</exception>
    public void RecordPlayerResult(bool playerWon)
    {
        var playerMatch = PlayerMatch ?? throw new InvalidOperationException("The bracket is over for the player.");
        var player = playerMatch.First.IsPlayer ? playerMatch.First : playerMatch.Second;
        playerMatch.SetWinner(playerWon ? player : playerMatch.Opponent);

        ResolveCpuMatches(_rounds[CurrentRound]);

        if (!playerWon)
        {
            Status = BracketStatus.Eliminated;
            return;
        }

        RoundsWon++;
        if (RoundsWon == RoundCount)
        {
            Status = BracketStatus.Champion;
            return;
        }

        var winners = _rounds[CurrentRound].Select(match => match.Winner!).ToList();
        var nextRound = new List<BracketMatch>();
        for (var i = 0; i < winners.Count; i += 2)
        {
            nextRound.Add(new BracketMatch(winners[i], winners[i + 1]));
        }

        _rounds.Add(nextRound);
    }

    /// <summary>
    /// Decides matches between two CPUs without simulating them: the stronger rival is more
    /// likely, but not certain, to win. Uses a per-round seed so results never depend on timing.
    /// </summary>
    private void ResolveCpuMatches(IEnumerable<BracketMatch> round)
    {
        var random = new Random(unchecked(Seed * 31 + CurrentRound * 7919));

        foreach (var match in round.Where(m => m.Winner is null))
        {
            double a = match.First.Rating * match.First.Rating;
            double b = match.Second.Rating * match.Second.Rating;
            match.SetWinner(random.NextDouble() < a / (a + b) ? match.First : match.Second);
        }
    }
}
