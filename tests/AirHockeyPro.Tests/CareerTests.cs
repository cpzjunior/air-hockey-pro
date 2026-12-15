using System;
using System.Collections.Generic;
using System.Linq;
using AirHockeyPro.Core;
using AirHockeyPro.Core.Career;
using AirHockeyPro.Core.Events;
using Xunit;

namespace AirHockeyPro.Tests;

public class BracketTests
{
    private static readonly PlayerProfile Player = new("Ana", "BR");

    private static Bracket NewBracket(CareerStage stage = CareerStage.Playcenter, int seed = 123) =>
        new(StageCatalog.Get(stage), Player, seed);

    [Fact]
    public void First_round_has_four_matches_and_the_player_faces_the_weakest_rival()
    {
        var bracket = NewBracket();

        Assert.Equal(4, bracket.Rounds[0].Count);
        var playerMatch = bracket.PlayerMatch!;
        Assert.Same(bracket.Rounds[0][0], playerMatch);

        var weakest = bracket.Rounds[0].SelectMany(m => new[] { m.First, m.Second })
            .Where(e => !e.IsPlayer)
            .Min(e => e.Rating);
        Assert.Equal(weakest, playerMatch.Opponent.Rating);
    }

    [Fact]
    public void Winning_three_matches_makes_the_player_champion()
    {
        var bracket = NewBracket();

        bracket.RecordPlayerResult(true);
        Assert.Equal(RoundKind.Semifinal, bracket.KindOf(bracket.CurrentRound));
        bracket.RecordPlayerResult(true);
        Assert.Equal(RoundKind.Final, bracket.KindOf(bracket.CurrentRound));
        bracket.RecordPlayerResult(true);

        Assert.Equal(BracketStatus.Champion, bracket.Status);
        Assert.Null(bracket.PlayerMatch);
        Assert.All(bracket.Rounds.SelectMany(r => r), match => Assert.NotNull(match.Winner));
    }

    [Fact]
    public void Losing_eliminates_the_player()
    {
        var bracket = NewBracket();

        bracket.RecordPlayerResult(false);

        Assert.Equal(BracketStatus.Eliminated, bracket.Status);
        Assert.Throws<InvalidOperationException>(() => bracket.RecordPlayerResult(true));
    }

    [Fact]
    public void Restoring_from_seed_rebuilds_the_same_bracket()
    {
        var original = NewBracket(seed: 77);
        original.RecordPlayerResult(true);

        var restored = Bracket.Restore(StageCatalog.Get(CareerStage.Playcenter), Player, 77, roundsWon: 1);

        Assert.Equal(original.PlayerMatch!.Opponent, restored.PlayerMatch!.Opponent);
        Assert.Equal(
            original.Rounds[1].Select(m => m.First.Name + m.Second.Name),
            restored.Rounds[1].Select(m => m.First.Name + m.Second.Name));
    }
}

public class StageCatalogTests
{
    [Theory]
    [InlineData(CareerStage.Playcenter)]
    [InlineData(CareerStage.Underground)]
    [InlineData(CareerStage.ProCircuit)]
    public void Home_stages_use_rivals_from_the_player_country(CareerStage stage)
    {
        var rivals = StageCatalog.CreateRivals(stage, "BR", new Random(5));

        Assert.All(rivals, rival => Assert.Equal("BR", rival.Origin));
    }

    [Fact]
    public void World_rivals_come_from_other_countries_and_the_champion_from_Sweden()
    {
        var rivals = StageCatalog.CreateRivals(CareerStage.WorldChampionship, "BR", new Random(5));

        Assert.DoesNotContain(rivals, rival => rival.Origin == "BR");
        Assert.Equal("SE", rivals[^1].Origin);
    }

    [Theory]
    [InlineData(CareerStage.Playcenter)]
    [InlineData(CareerStage.Underground)]
    [InlineData(CareerStage.ProCircuit)]
    [InlineData(CareerStage.WorldChampionship)]
    [InlineData(CareerStage.SecretTournament)]
    public void Every_stage_has_one_named_champion_and_it_is_the_strongest(CareerStage stage)
    {
        var rivals = StageCatalog.CreateRivals(stage, "BR", new Random(9));

        Assert.Equal(7, rivals.Count);
        Assert.Single(rivals, rival => rival.IsBoss);
        Assert.True(rivals[^1].IsBoss);
        Assert.Equal(rivals.Max(r => r.Style.Rating), rivals[^1].Style.Rating);
    }

    [Fact]
    public void Secret_tournament_has_aliens_with_a_new_physics_each_round_and_chaos_at_the_end()
    {
        var rivals = StageCatalog.CreateRivals(CareerStage.SecretTournament, "BR", new Random(3));

        Assert.All(rivals, rival => Assert.True(rival.IsAlien));
        Assert.All(rivals, rival => Assert.NotEqual(TableModifier.None, rival.Modifier));
        Assert.Equal(TableModifier.Chaos, rivals[^1].Modifier);
        Assert.Equal("Xalthor", rivals[^1].Name);
    }

    [Fact]
    public void Underground_tables_have_house_rules()
    {
        var rivals = StageCatalog.CreateRivals(CareerStage.Underground, "BR", new Random(3));

        Assert.Contains(rivals, rival => rival.Modifier == TableModifier.SmallGoals);
        Assert.Contains(rivals, rival => rival.Modifier == TableModifier.HeavyPuck);
    }

    [Fact]
    public void Stages_get_harder()
    {
        var averages = Enum.GetValues<CareerStage>()
            .Select(stage => StageCatalog.CreateRivals(stage, "BR", new Random(1)).Average(r => r.Style.Rating))
            .ToArray();

        for (var i = 1; i < averages.Length; i++)
        {
            Assert.True(averages[i] > averages[i - 1], $"Stage {i} is not harder than stage {i - 1}");
        }
    }

    [Fact]
    public void Each_stage_changes_the_rules_not_only_the_rivals()
    {
        var playcenter = StageCatalog.Get(CareerStage.Playcenter).Rules;
        var pro = StageCatalog.Get(CareerStage.ProCircuit).Rules;
        var world = StageCatalog.Get(CareerStage.WorldChampionship).Rules;

        Assert.Equal(1, playcenter.SetsToWin);
        Assert.True(playcenter.GoalWidth > pro.GoalWidth);
        Assert.True(playcenter.PuckMaxSpeed < pro.PuckMaxSpeed);
        Assert.True(world.PuckMaxSpeed > pro.PuckMaxSpeed);
        Assert.True(world.GoalWidth < pro.GoalWidth);
    }

    [Fact]
    public void Rules_against_a_rival_include_its_table_modifier()
    {
        var stage = StageCatalog.Get(CareerStage.SecretTournament);
        var alien = StageCatalog.CreateRivals(CareerStage.SecretTournament, "BR", new Random(3))[^1];

        var rules = stage.RulesAgainst(alien);

        Assert.Equal(2, rules.PuckCount);
        Assert.True(rules.VortexStrength > 0f);
    }
}

public class ReputationTests
{
    private static readonly SetResult[] CleanWin = { new(1, 5, 0, Side.Left) };
    private static readonly SetResult[] CloseWin = { new(1, 5, 4, Side.Left) };
    private static readonly SetResult[] Loss = { new(1, 2, 5, Side.Right) };

    [Fact]
    public void Wins_are_worth_more_in_later_rounds_and_stages()
    {
        var quarterfinal = Reputation.ForMatch(CareerStage.Playcenter, 0, true, CloseWin, false);
        var final = Reputation.ForMatch(CareerStage.Playcenter, 2, true, CloseWin, false);
        var proFinal = Reputation.ForMatch(CareerStage.ProCircuit, 2, true, CloseWin, false);

        Assert.True(final.Total > quarterfinal.Total);
        Assert.Equal(final.Total * 3, proFinal.Total);
    }

    [Fact]
    public void Clean_sets_and_titles_give_bonuses()
    {
        var gain = Reputation.ForMatch(CareerStage.Playcenter, 2, true, CleanWin, wonTitle: true);

        Assert.Equal(20, gain.Victory);
        Assert.Equal(5, gain.CleanSets);
        Assert.Equal(25, gain.Title);
        Assert.Equal(50, gain.Total);
    }

    [Fact]
    public void A_loss_still_gives_a_little_reputation()
    {
        var gain = Reputation.ForMatch(CareerStage.Underground, 1, false, Loss, false);

        Assert.Equal(0, gain.Victory);
        Assert.Equal(4, gain.Effort);
    }

    [Theory]
    [InlineData(0, CareerRank.Unknown)]
    [InlineData(49, CareerRank.Unknown)]
    [InlineData(50, CareerRank.ArcadeHero)]
    [InlineData(400, CareerRank.Professional)]
    [InlineData(5000, CareerRank.Legend)]
    public void Ranks_follow_the_reputation(int reputation, CareerRank expected)
    {
        Assert.Equal(expected, Reputation.RankOf(reputation));
    }

    [Fact]
    public void The_top_rank_has_no_next_threshold()
    {
        Assert.Equal(50, Reputation.NextRankAt(0));
        Assert.Null(Reputation.NextRankAt(5000));
    }
}

public class CareerProgressTests
{
    private static MatchWon Won => new(Side.Left, new[] { new SetResult(1, 5, 3, Side.Left) });

    private static MatchWon Lost => new(Side.Right, new[] { new SetResult(1, 1, 5, Side.Right) });

    private static CareerProgress NewCareer() => new() { Profile = new PlayerProfile("Ana", "BR") };

    [Fact]
    public void Only_the_playcenter_is_open_at_the_start()
    {
        var career = NewCareer();

        Assert.True(career.IsUnlocked(CareerStage.Playcenter));
        Assert.All(Enum.GetValues<CareerStage>().Skip(1), stage => Assert.False(career.IsUnlocked(stage)));
    }

    [Fact]
    public void Winning_the_playcenter_earns_enough_reputation_for_the_underground()
    {
        var career = NewCareer();
        var bracket = career.OpenStage(CareerStage.Playcenter, 7);

        var total = 0;
        for (var i = 0; i < 3; i++)
        {
            total += career.RecordMatch(bracket, Won).Total;
        }

        Assert.Equal(total, career.Reputation);
        Assert.True(career.HasTitle(CareerStage.Playcenter));
        Assert.True(career.IsUnlocked(CareerStage.Underground));
        Assert.Null(career.CurrentRun);
    }

    [Fact]
    public void Reputation_alone_never_opens_the_secret_tournament()
    {
        var career = NewCareer();
        career.Reputation = 100_000;

        Assert.True(career.IsUnlocked(CareerStage.WorldChampionship));
        Assert.False(career.IsUnlocked(CareerStage.SecretTournament));

        career.Titles.Add(CareerStage.WorldChampionship);
        Assert.True(career.IsUnlocked(CareerStage.SecretTournament));
    }

    [Fact]
    public void A_win_saves_the_run_and_a_loss_ends_it()
    {
        var career = NewCareer();
        var bracket = career.OpenStage(CareerStage.Playcenter, 7);

        career.RecordMatch(bracket, Won);
        Assert.Equal(1, career.CurrentRun!.RoundsWon);

        career.RecordMatch(bracket, Lost);
        Assert.Null(career.CurrentRun);
        Assert.False(career.HasTitle(CareerStage.Playcenter));
    }

    [Fact]
    public void Opening_a_stage_in_progress_resumes_it()
    {
        var career = NewCareer();
        var bracket = career.OpenStage(CareerStage.Playcenter, 99);
        career.RecordMatch(bracket, Won);

        var resumed = career.OpenStage(CareerStage.Playcenter, 12345);

        Assert.Equal(99, resumed.Seed);
        Assert.Equal(1, resumed.RoundsWon);
    }

    [Fact]
    public void Chapters_are_shown_only_once()
    {
        var career = NewCareer();

        Assert.True(career.MarkChapterSeen(CareerStage.Playcenter));
        Assert.False(career.MarkChapterSeen(CareerStage.Playcenter));
    }

    [Fact]
    public void Reset_erases_progress_but_keeps_the_profile()
    {
        var career = NewCareer();
        career.Reputation = 500;
        career.Titles.Add(CareerStage.Playcenter);
        career.MarkChapterSeen(CareerStage.Playcenter);
        career.OpenStage(CareerStage.Underground, 1);

        career.ResetProgress();

        Assert.Equal(0, career.Reputation);
        Assert.Empty(career.Titles);
        Assert.Empty(career.SeenChapters);
        Assert.Null(career.CurrentRun);
        Assert.NotNull(career.Profile);
    }
}
