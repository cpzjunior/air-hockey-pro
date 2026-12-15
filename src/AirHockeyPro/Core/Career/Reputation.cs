using System;
using System.Collections.Generic;
using System.Linq;

namespace AirHockeyPro.Core.Career;

/// <summary>Titles the player earns as their reputation grows; shown on the career screen.</summary>
public enum CareerRank
{
    /// <summary>Nobody knows you yet.</summary>
    Unknown,

    /// <summary>The kids at the mall know your name.</summary>
    ArcadeHero,

    /// <summary>Respected on the underground tables.</summary>
    StreetLegend,

    /// <summary>A name on the professional circuit.</summary>
    Professional,

    /// <summary>One of the best in the world.</summary>
    WorldClass,

    /// <summary>A legend of the sport (and beyond).</summary>
    Legend,
}

/// <summary>Reputation earned by one match, item by item, so the result screen can explain it.</summary>
/// <param name="Victory">For winning the match (grows with the round).</param>
/// <param name="CleanSets">Bonus for sets won without conceding a goal.</param>
/// <param name="Title">Bonus for winning the stage.</param>
/// <param name="Effort">Small consolation for a lost match: people saw you play.</param>
public readonly record struct ReputationGain(int Victory, int CleanSets, int Title, int Effort)
{
    /// <summary>Sum of every item.</summary>
    public int Total => Victory + CleanSets + Title + Effort;
}

/// <summary>
/// The reputation system. Reputation only grows: wins, dominant sets and titles add to it,
/// and stages open when it is high enough, so a player stuck on a stage can still progress
/// by replaying earlier ones.
/// </summary>
public static class Reputation
{
    /// <summary>Lowest reputation of each rank, in rank order.</summary>
    private static readonly int[] RankThresholds = { 0, 50, 150, 350, 700, 1200 };

    /// <summary>How much a stage's results are worth: later stages make more headlines.</summary>
    /// <param name="stage">The stage.</param>
    public static int Multiplier(CareerStage stage) => stage switch
    {
        CareerStage.Playcenter => 1,
        CareerStage.Underground => 2,
        CareerStage.ProCircuit => 3,
        CareerStage.WorldChampionship => 5,
        _ => 8,
    };

    /// <summary>Computes what a match was worth.</summary>
    /// <param name="stage">Stage being played.</param>
    /// <param name="roundIndex">0 = quarterfinal, 1 = semifinal, 2 = final.</param>
    /// <param name="playerWon">Result of the match.</param>
    /// <param name="sets">Score of every set (the player is the left side).</param>
    /// <param name="wonTitle">True if the match was the final and the player won it.</param>
    public static ReputationGain ForMatch(CareerStage stage, int roundIndex, bool playerWon, IReadOnlyList<SetResult> sets, bool wonTitle)
    {
        var multiplier = Multiplier(stage);
        if (!playerWon)
        {
            return new ReputationGain(0, 0, 0, 2 * multiplier);
        }

        var cleanSets = sets.Count(set => set.Winner == Side.Left && set.RightPoints == 0);
        return new ReputationGain(
            (10 + 5 * roundIndex) * multiplier,
            5 * cleanSets * multiplier,
            wonTitle ? 25 * multiplier : 0,
            0);
    }

    /// <summary>The rank that corresponds to a reputation.</summary>
    /// <param name="reputation">Reputation points.</param>
    public static CareerRank RankOf(int reputation)
    {
        var rank = CareerRank.Unknown;
        for (var i = 0; i < RankThresholds.Length; i++)
        {
            if (reputation >= RankThresholds[i])
            {
                rank = (CareerRank)i;
            }
        }

        return rank;
    }

    /// <summary>Reputation needed for the next rank, or null at the top rank.</summary>
    /// <param name="reputation">Current reputation.</param>
    public static int? NextRankAt(int reputation)
    {
        var next = (int)RankOf(reputation) + 1;
        return next < RankThresholds.Length ? RankThresholds[next] : null;
    }

    /// <summary>Total number of ranks (used by tests to check every rank is translated).</summary>
    public static int RankCount => Math.Min(RankThresholds.Length, Enum.GetValues<CareerRank>().Length);
}
