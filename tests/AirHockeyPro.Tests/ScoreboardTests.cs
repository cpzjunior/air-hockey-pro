using System;
using System.Collections.Generic;
using System.Linq;
using AirHockeyPro.Core;
using Xunit;

namespace AirHockeyPro.Tests;

public class ScoreboardTests
{
    private static void Score(Scoreboard board, Side side, int times)
    {
        for (var i = 0; i < times; i++)
        {
            board.AwardPoint(side);
        }
    }

    [Fact]
    public void Points_below_five_do_not_win_the_set()
    {
        var board = new Scoreboard(MatchRules.Default);

        Score(board, Side.Left, 4);

        Assert.Equal(4, board.Points(Side.Left));
        Assert.Equal(0, board.SetsWon(Side.Left));
        Assert.Equal(1, board.CurrentSetNumber);
    }

    [Fact]
    public void Fifth_point_wins_the_set_and_resets_points()
    {
        var board = new Scoreboard(MatchRules.Default);
        Score(board, Side.Right, 3);
        Score(board, Side.Left, 4);

        var outcome = board.AwardPoint(Side.Left);

        Assert.Equal(PointOutcome.SetWon, outcome);
        Assert.Equal(1, board.SetsWon(Side.Left));
        Assert.Equal(0, board.Points(Side.Left));
        Assert.Equal(0, board.Points(Side.Right));
        Assert.Equal(new SetResult(1, 5, 3, Side.Left), board.CompletedSets[0]);
        Assert.Equal(2, board.CurrentSetNumber);
    }

    [Fact]
    public void Winning_two_sets_wins_the_match()
    {
        var board = new Scoreboard(MatchRules.Default);
        Score(board, Side.Left, 5);
        Score(board, Side.Left, 4);

        var outcome = board.AwardPoint(Side.Left);

        Assert.Equal(PointOutcome.MatchWon, outcome);
        Assert.Equal(Side.Left, board.Winner);
    }

    [Fact]
    public void Third_set_decides_when_sets_are_split()
    {
        var board = new Scoreboard(MatchRules.Default);
        Score(board, Side.Left, 5);
        Score(board, Side.Right, 5);
        Assert.Null(board.Winner);

        Score(board, Side.Right, 5);

        Assert.Equal(Side.Right, board.Winner);
        Assert.Equal(3, board.CompletedSets.Count);
    }

    [Fact]
    public void Win_by_two_requires_a_two_point_margin()
    {
        var board = new Scoreboard(MatchRules.Default with { WinByTwo = true });
        Score(board, Side.Left, 4);
        Score(board, Side.Right, 4);

        Assert.Equal(PointOutcome.Point, board.AwardPoint(Side.Left)); // 5-4
        Assert.Equal(PointOutcome.Point, board.AwardPoint(Side.Right)); // 5-5
        Assert.Equal(PointOutcome.Point, board.AwardPoint(Side.Left)); // 6-5
        Assert.Equal(PointOutcome.SetWon, board.AwardPoint(Side.Left)); // 7-5
    }

    [Fact]
    public void Scoring_after_the_match_is_over_throws()
    {
        var board = new Scoreboard(MatchRules.Default);
        Score(board, Side.Left, 10);

        Assert.Throws<InvalidOperationException>(() => board.AwardPoint(Side.Right));
    }

    [Fact]
    public void Set_point_and_match_point_are_detected()
    {
        var board = new Scoreboard(MatchRules.Default);
        Score(board, Side.Left, 4);

        Assert.True(board.IsSetPoint(Side.Left));
        Assert.False(board.IsMatchPoint(Side.Left));
        Assert.False(board.IsSetPoint(Side.Right));

        board.AwardPoint(Side.Left); // wins set 1
        Score(board, Side.Left, 4);

        Assert.True(board.IsMatchPoint(Side.Left));
    }
}
