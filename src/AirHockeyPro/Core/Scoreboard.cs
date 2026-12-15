using System;
using System.Collections.Generic;

namespace AirHockeyPro.Core;

/// <summary>What a single point caused.</summary>
public enum PointOutcome
{
    /// <summary>Just a goal; the set goes on.</summary>
    Point,

    /// <summary>The point closed a set, but the match goes on.</summary>
    SetWon,

    /// <summary>The point closed the match.</summary>
    MatchWon,
}

/// <summary>Final score of a finished set.</summary>
/// <param name="Number">1 for the first set, 2 for the second...</param>
/// <param name="LeftPoints">Points of the left side.</param>
/// <param name="RightPoints">Points of the right side.</param>
/// <param name="Winner">Who won the set.</param>
public readonly record struct SetResult(int Number, int LeftPoints, int RightPoints, Side Winner);

/// <summary>Best-of-N sets scoring. Knows nothing about pucks or mallets.</summary>
public sealed class Scoreboard
{
    private readonly MatchRules _rules;
    private readonly int[] _points = new int[2];
    private readonly int[] _sets = new int[2];
    private readonly List<SetResult> _completedSets = new();

    /// <summary>Creates an empty scoreboard.</summary>
    /// <param name="rules">Supplies points per set, sets to win and the win-by-two rule.</param>
    public Scoreboard(MatchRules rules)
    {
        _rules = rules;
    }

    /// <summary>Number of the set being played (1-based).</summary>
    public int CurrentSetNumber => _completedSets.Count + 1;

    /// <summary>Results of the sets already finished, in order.</summary>
    public IReadOnlyList<SetResult> CompletedSets => _completedSets;

    /// <summary>The match winner, or null while the match is going on.</summary>
    public Side? Winner { get; private set; }

    /// <summary>Points of a side in the current set.</summary>
    /// <param name="side">The side to query.</param>
    public int Points(Side side) => _points[(int)side];

    /// <summary>Sets won by a side.</summary>
    /// <param name="side">The side to query.</param>
    public int SetsWon(Side side) => _sets[(int)side];

    /// <summary>Gives a point to a side and reports whether it closed a set or the match.</summary>
    /// <param name="scorer">Who scored.</param>
    /// <exception cref="InvalidOperationException">The match is already over.</exception>
    public PointOutcome AwardPoint(Side scorer)
    {
        if (Winner is not null)
        {
            throw new InvalidOperationException("The match is already over.");
        }

        _points[(int)scorer]++;

        if (!HasWonSet(scorer))
        {
            return PointOutcome.Point;
        }

        _completedSets.Add(new SetResult(CurrentSetNumber, _points[0], _points[1], scorer));
        _sets[(int)scorer]++;
        _points[0] = 0;
        _points[1] = 0;

        if (_sets[(int)scorer] >= _rules.SetsToWin)
        {
            Winner = scorer;
            return PointOutcome.MatchWon;
        }

        return PointOutcome.SetWon;
    }

    /// <summary>True if scoring the next point would give this side the set.</summary>
    /// <param name="side">The side to query.</param>
    public bool IsSetPoint(Side side) =>
        Winner is null && WinsSet(_points[(int)side] + 1, _points[(int)side.Opponent()]);

    /// <summary>True if scoring the next point would give this side the match.</summary>
    /// <param name="side">The side to query.</param>
    public bool IsMatchPoint(Side side) =>
        IsSetPoint(side) && _sets[(int)side] + 1 >= _rules.SetsToWin;

    /// <summary>Checks the current points of a side against the set rules.</summary>
    private bool HasWonSet(Side side) =>
        WinsSet(_points[(int)side], _points[(int)side.Opponent()]);

    /// <summary>The set rule itself: enough points and, if required, a two-point lead.</summary>
    private bool WinsSet(int mine, int theirs)
    {
        if (mine < _rules.PointsPerSet)
        {
            return false;
        }

        return !_rules.WinByTwo || mine - theirs >= 2;
    }
}
