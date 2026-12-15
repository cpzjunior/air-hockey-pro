using System;
using System.Collections.Generic;
using System.Numerics;
using AirHockeyPro.Core;
using AirHockeyPro.Core.Events;
using Xunit;

namespace AirHockeyPro.Tests;

public class MatchTests
{
    private const float Step = 1f / 60f;

    private readonly EventBus _events = new();

    private Match NewMatch(MatchRules? rules = null, Side firstPossession = Side.Left) =>
        new(rules ?? MatchRules.Default, Table.Default, _events, firstPossession);

    /// <summary>Runs the match with both mallets idle until the serve delay is over.</summary>
    private static void StartPlay(Match match)
    {
        for (var i = 0; i < 120 && match.Phase == MatchPhase.Serving; i++)
        {
            match.Update(Step, MalletCommand.Idle, MalletCommand.Idle);
        }
    }

    private static void Run(Match match, int steps, MalletCommand? left = null, MalletCommand? right = null)
    {
        for (var i = 0; i < steps; i++)
        {
            match.Update(Step, left ?? MalletCommand.Idle, right ?? MalletCommand.Idle);
        }
    }

    [Fact]
    public void Starts_serving_with_the_puck_on_the_side_with_possession()
    {
        var match = NewMatch(firstPossession: Side.Right);

        Assert.Equal(MatchPhase.Serving, match.Phase);
        Assert.Equal(Side.Right, match.Table.HalfOf(match.Pucks[0].Position.X));
        Assert.Equal(Vector2.Zero, match.Pucks[0].Velocity);
    }

    [Fact]
    public void Serve_delay_leads_to_play_and_announces_the_possession()
    {
        var match = NewMatch();
        PuckServed? served = null;
        _events.Subscribe<PuckServed>(e => served = e);

        StartPlay(match);

        Assert.Equal(MatchPhase.InPlay, match.Phase);
        Assert.Equal(Side.Left, served!.Possession);
    }

    [Fact]
    public void Friction_slows_the_puck_down()
    {
        var match = NewMatch();
        StartPlay(match);
        match.Pucks[0].Position = match.Table.Center;
        match.Pucks[0].Velocity = new Vector2(0f, 400f);

        Run(match, 30);

        Assert.InRange(match.Pucks[0].Speed, 1f, 399f);
    }

    [Fact]
    public void Puck_bounces_on_the_long_walls_and_loses_a_little_speed()
    {
        var rules = MatchRules.Default with { PuckFriction = 0f };
        var match = NewMatch(rules);
        StartPlay(match);
        var hits = 0;
        _events.Subscribe<PuckHitWall>(_ => hits++);
        match.Pucks[0].Position = new Vector2(match.Table.CenterX, 60f);
        match.Pucks[0].Velocity = new Vector2(0f, -600f);

        Run(match, 10);

        Assert.Equal(1, hits);
        Assert.True(match.Pucks[0].Velocity.Y > 0f);
        Assert.Equal(600f * rules.WallRestitution, match.Pucks[0].Velocity.Y, 1);
    }

    [Fact]
    public void Puck_through_the_goal_opening_scores_and_gives_possession_to_the_side_that_conceded()
    {
        var match = NewMatch();
        StartPlay(match);
        PointScored? scored = null;
        _events.Subscribe<PointScored>(e => scored = e);
        // Slightly off-center, so it passes beside the CPU mallet waiting at home.
        match.Pucks[0].Position = new Vector2(match.Table.Width - 60f, match.Table.CenterY + 70f);
        match.Pucks[0].Velocity = new Vector2(900f, 0f);

        Run(match, 10);

        Assert.Equal(Side.Left, scored!.Scorer);
        Assert.Equal(1, match.Score.Points(Side.Left));
        Assert.Equal(Side.Right, match.Possession);
        Assert.Equal(MatchPhase.PointScored, match.Phase);
    }

    [Fact]
    public void Puck_hitting_the_end_wall_outside_the_goal_bounces_back()
    {
        var match = NewMatch();
        StartPlay(match);
        match.Pucks[0].Position = new Vector2(match.Table.Width - 60f, 60f);
        match.Pucks[0].Velocity = new Vector2(900f, 0f);

        Run(match, 10);

        Assert.Equal(0, match.Score.Points(Side.Left));
        Assert.True(match.Pucks[0].Velocity.X < 0f);
    }

    [Fact]
    public void A_moving_mallet_transfers_its_speed_to_the_puck()
    {
        var match = NewMatch();
        StartPlay(match);
        var mallet = match.GetMallet(Side.Left);
        var puck = match.Pucks[0];
        puck.Position = mallet.Position + new Vector2(100f, 0f);
        puck.Velocity = Vector2.Zero;
        PuckHitMallet? hit = null;
        _events.Subscribe<PuckHitMallet>(e => hit = e);

        // Swing straight through the puck.
        Run(match, 8, MalletCommand.MoveTo(mallet.Position + new Vector2(400f, 0f)));

        // A still puck hit by a mallet at full speed leaves faster than the mallet itself
        // (here capped by the puck speed limit, then slightly slowed by friction).
        Assert.NotNull(hit);
        Assert.Equal(Side.Left, hit!.Side);
        Assert.True(puck.Velocity.X > match.Rules.PuckMaxSpeed * 0.85f, $"Puck speed {puck.Velocity.X} is too low");
    }

    [Fact]
    public void A_still_mallet_reflects_the_puck()
    {
        var match = NewMatch();
        StartPlay(match);
        var mallet = match.GetMallet(Side.Left);
        var puck = match.Pucks[0];
        puck.Position = mallet.Position + new Vector2(150f, 0f);
        puck.Velocity = new Vector2(-500f, 0f);

        Run(match, 30);

        Assert.True(puck.Velocity.X > 0f);
        Assert.True(puck.Speed < 500f);
    }

    [Fact]
    public void Mallets_never_cross_the_center_line_or_leave_the_table()
    {
        var match = NewMatch();
        StartPlay(match);

        Run(match, 120, MalletCommand.MoveTo(new Vector2(5000f, -5000f)), MalletCommand.MoveTo(new Vector2(-5000f, 5000f)));

        var left = match.GetMallet(Side.Left);
        var right = match.GetMallet(Side.Right);
        Assert.Equal(match.Table.CenterX - left.Radius, left.Position.X, 2);
        Assert.Equal(left.Radius, left.Position.Y, 2);
        Assert.Equal(match.Table.CenterX + right.Radius, right.Position.X, 2);
        Assert.Equal(match.Table.Height - right.Radius, right.Position.Y, 2);
    }

    [Fact]
    public void Keyboard_movement_accelerates_up_to_the_speed_limit()
    {
        var match = NewMatch();
        var mallet = match.GetMallet(Side.Left);
        var start = mallet.Position;

        match.Update(Step, MalletCommand.Move(new Vector2(0f, 1f)), MalletCommand.Idle);
        var firstStep = mallet.Position.Y - start.Y;
        Run(match, 20, MalletCommand.Move(new Vector2(0f, 1f)));

        Assert.True(firstStep < mallet.MaxSpeed * Step, "The first step should not be at full speed");
        Assert.True(mallet.Velocity.Length() <= mallet.MaxSpeed + 0.01f);
    }

    [Fact]
    public void Holding_the_puck_too_long_is_a_foul_that_gives_it_to_the_opponent()
    {
        var match = NewMatch();
        StartPlay(match);
        PossessionFoul? foul = null;
        _events.Subscribe<PossessionFoul>(e => foul = e);

        // The puck rests on the left half and nobody touches it.
        Run(match, (int)(MatchRules.Default.PossessionLimitSeconds * 60f) + 10);

        Assert.Equal(Side.Left, foul!.Offender);
        Assert.Equal(Side.Right, match.Possession);
        Assert.Equal(MatchPhase.Serving, match.Phase);
        Assert.Equal(Side.Right, match.Table.HalfOf(match.Pucks[0].Position.X));
        Assert.Equal(0, match.Score.Points(Side.Right));
    }

    [Fact]
    public void A_warning_counts_down_before_the_foul()
    {
        var match = NewMatch();
        StartPlay(match);

        Assert.Null(match.Warning);
        Run(match, (int)((MatchRules.Default.PossessionLimitSeconds - 1f) * 60f));

        Assert.NotNull(match.Warning);
        Assert.Equal(Side.Left, match.Warning!.Value.Side);
        Assert.InRange(match.Warning.Value.SecondsLeft, 0f, 1.5f);
    }

    [Fact]
    public void The_possession_rule_can_be_turned_off()
    {
        var match = NewMatch(MatchRules.Default with { PossessionLimitSeconds = 0f });
        StartPlay(match);

        Run(match, 60 * 12);

        Assert.Equal(MatchPhase.InPlay, match.Phase);
        Assert.Null(match.Warning);
    }

    [Fact]
    public void Two_pucks_start_one_on_each_side()
    {
        var match = NewMatch(MatchRules.Default with { PuckCount = 2 });

        Assert.Equal(2, match.Pucks.Count);
        Assert.NotEqual(match.Table.HalfOf(match.Pucks[0].Position.X), match.Table.HalfOf(match.Pucks[1].Position.X));
    }

    [Fact]
    public void Force_win_finishes_the_match_through_the_normal_events()
    {
        var match = NewMatch();
        var sets = new List<SetWon>();
        MatchWon? won = null;
        _events.Subscribe<SetWon>(sets.Add);
        _events.Subscribe<MatchWon>(e => won = e);

        match.ForceWin(Side.Right);

        Assert.Equal(MatchPhase.Finished, match.Phase);
        Assert.Equal(Side.Right, won!.Winner);
        Assert.Single(sets);
        Assert.Equal(2, won.Sets.Count);
    }

    [Fact]
    public void Set_over_waits_and_then_serves_again()
    {
        var match = NewMatch(MatchRules.Default with { PointsPerSet = 1 });
        StartPlay(match);
        match.Pucks[0].Position = new Vector2(match.Table.Width - 40f, match.Table.CenterY + 70f);
        match.Pucks[0].Velocity = new Vector2(900f, 0f);
        Run(match, 10);
        Assert.Equal(MatchPhase.SetOver, match.Phase);

        Run(match, 300);
        Assert.Equal(MatchPhase.SetOver, match.Phase);

        match.ContinueToNextSet();
        Assert.Equal(MatchPhase.Serving, match.Phase);
    }
}
