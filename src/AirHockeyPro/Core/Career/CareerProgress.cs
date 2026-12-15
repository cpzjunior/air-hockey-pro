using System.Collections.Generic;
using AirHockeyPro.Core.Events;

namespace AirHockeyPro.Core.Career;

/// <summary>Who the player is in the career.</summary>
/// <param name="Name">Display name.</param>
/// <param name="CountryCode">Two-letter country code.</param>
public sealed record PlayerProfile(string Name, string CountryCode)
{
    /// <summary>Longest name accepted (keeps it readable in the bracket).</summary>
    public const int MaxNameLength = 14;
}

/// <summary>A stage in progress: enough data to rebuild its bracket with <see cref="Bracket.Restore"/>.</summary>
public sealed class StageRun
{
    /// <summary>Stage being played.</summary>
    public CareerStage Stage { get; set; }

    /// <summary>Seed of the bracket.</summary>
    public int Seed { get; set; }

    /// <summary>Matches already won.</summary>
    public int RoundsWon { get; set; }
}

/// <summary>
/// Everything the career remembers between sessions: profile, reputation, titles, chapters
/// already read and the stage in progress. It is saved as JSON, which is why it uses simple
/// settable properties.
/// </summary>
public sealed class CareerProgress
{
    /// <summary>The player's profile, or null before it is created.</summary>
    public PlayerProfile? Profile { get; set; }

    /// <summary>Reputation points; they only grow.</summary>
    public int Reputation { get; set; }

    /// <summary>Stages already won.</summary>
    public List<CareerStage> Titles { get; set; } = new();

    /// <summary>Stages whose opening chapter was already shown.</summary>
    public List<CareerStage> SeenChapters { get; set; } = new();

    /// <summary>The stage being played, if any.</summary>
    public StageRun? CurrentRun { get; set; }

    /// <summary>Current rank, derived from the reputation.</summary>
    public CareerRank Rank => Core.Career.Reputation.RankOf(Reputation);

    /// <summary>
    /// A stage is open when the reputation is high enough. The secret tournament also needs
    /// an invitation: the world title.
    /// </summary>
    /// <param name="stage">Stage to check.</param>
    public bool IsUnlocked(CareerStage stage) =>
        Reputation >= StageCatalog.Get(stage).RequiredReputation
        && (stage != CareerStage.SecretTournament || HasTitle(CareerStage.WorldChampionship));

    /// <summary>True if the stage was already won at least once.</summary>
    /// <param name="stage">Stage to check.</param>
    public bool HasTitle(CareerStage stage) => Titles.Contains(stage);

    /// <summary>Marks a stage's chapter as read.</summary>
    /// <param name="stage">The stage.</param>
    /// <returns>True the first time (the chapter should be shown).</returns>
    public bool MarkChapterSeen(CareerStage stage)
    {
        if (SeenChapters.Contains(stage))
        {
            return false;
        }

        SeenChapters.Add(stage);
        return true;
    }

    /// <summary>
    /// Returns the bracket of a stage: the saved one if that stage is in progress, otherwise
    /// a newly drawn one (which replaces any other run in progress).
    /// </summary>
    /// <param name="stage">Stage to play.</param>
    /// <param name="newSeed">Seed used if a new bracket must be drawn.</param>
    public Bracket OpenStage(CareerStage stage, int newSeed)
    {
        var profile = Profile ?? new PlayerProfile("Player", CountryCatalog.Fallback.Code);
        var definition = StageCatalog.Get(stage);

        if (CurrentRun is { } run && run.Stage == stage)
        {
            return Bracket.Restore(definition, profile, run.Seed, run.RoundsWon);
        }

        CurrentRun = new StageRun { Stage = stage, Seed = newSeed };
        return new Bracket(definition, profile, newSeed);
    }

    /// <summary>Erases reputation, titles, chapters and the stage in progress, keeping the profile.</summary>
    public void ResetProgress()
    {
        Reputation = 0;
        Titles.Clear();
        SeenChapters.Clear();
        CurrentRun = null;
    }

    /// <summary>
    /// Records the result of the player's match in the bracket and in the career: reputation,
    /// titles and the saved run.
    /// </summary>
    /// <param name="bracket">Bracket the match belongs to.</param>
    /// <param name="result">How the match ended (the player is the left side).</param>
    /// <returns>The reputation earned, item by item.</returns>
    public ReputationGain RecordMatch(Bracket bracket, MatchWon result)
    {
        var stage = bracket.Stage.Stage;
        var round = bracket.CurrentRound;
        var playerWon = result.Winner == Side.Left;

        bracket.RecordPlayerResult(playerWon);
        var wonTitle = bracket.Status == BracketStatus.Champion;
        var gain = Core.Career.Reputation.ForMatch(stage, round, playerWon, result.Sets, wonTitle);
        Reputation += gain.Total;

        switch (bracket.Status)
        {
            case BracketStatus.Champion:
                if (!Titles.Contains(stage))
                {
                    Titles.Add(stage);
                }

                CurrentRun = null;
                break;

            case BracketStatus.Eliminated:
                CurrentRun = null;
                break;

            default:
                CurrentRun = new StageRun { Stage = stage, Seed = bracket.Seed, RoundsWon = bracket.RoundsWon };
                break;
        }

        return gain;
    }
}
