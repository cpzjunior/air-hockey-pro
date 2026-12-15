using System;
using System.Numerics;
using AirHockeyPro.Core;
using AirHockeyPro.Core.Controllers;
using AirHockeyPro.Core.Events;
using Xunit;

namespace AirHockeyPro.Tests;

public class PuckPathTests
{
    [Fact]
    public void Straight_path_needs_no_bounce()
    {
        var y = PuckPath.PredictY(new Vector2(100f, 200f), new Vector2(100f, 0f), 20f, 500f, 560f);

        Assert.Equal(200f, y, 2);
    }

    [Fact]
    public void Path_folds_back_after_a_wall_bounce()
    {
        // Moves 1 unit down per unit right; would reach y = 700 at x = 600, past the bottom wall
        // (center limit 540), so it bounces back 160 units: 540 - 160 = 380.
        var y = PuckPath.PredictY(new Vector2(100f, 200f), new Vector2(100f, 100f), 20f, 600f, 560f);

        Assert.Equal(380f, y, 2);
    }

    [Fact]
    public void Puck_moving_away_is_never_reached()
    {
        Assert.True(float.IsPositiveInfinity(PuckPath.TimeToReach(new Vector2(500f, 0f), new Vector2(100f, 0f), 100f)));
    }
}

public class CpuTests
{
    private const float Step = 1f / 60f;

    [Fact]
    public void Ratings_keep_the_order_of_the_built_in_profiles()
    {
        Assert.True(CpuProfile.Rookie.Rating < CpuProfile.Challenger.Rating);
        Assert.True(CpuProfile.Challenger.Rating < CpuProfile.Master.Rating);
        Assert.InRange(CpuProfile.Master.Rating, 1, 100);
    }

    [Fact]
    public void Cpu_attacks_a_puck_resting_on_its_half()
    {
        var events = new EventBus();
        var hits = 0;
        events.Subscribe<PuckHitMallet>(hit => hits += hit.Side == Side.Right ? 1 : 0);
        var match = new Match(MatchRules.Default, Table.Default, events, Side.Right);
        var cpu = new CpuController(CpuProfile.Master, new Random(1));

        for (var i = 0; i < 60 * 4 && hits == 0; i++)
        {
            match.Update(Step, MalletCommand.Idle, cpu.GetCommand(match, Side.Right, Step));
        }

        Assert.True(hits > 0, "The CPU should strike a puck waiting on its side");
    }

    [Fact]
    public void Master_beats_rookie()
    {
        var events = new EventBus();
        var match = new Match(MatchRules.Default with { SetsToWin = 1 }, Table.Default, events);
        var rookie = new CpuController(CpuProfile.Rookie, new Random(2));
        var master = new CpuController(CpuProfile.Master, new Random(3));

        for (var i = 0; i < 60 * 60 * 10 && match.Phase != MatchPhase.Finished; i++)
        {
            match.Update(Step, rookie.GetCommand(match, Side.Left, Step), master.GetCommand(match, Side.Right, Step));
        }

        Assert.Equal(Side.Right, match.Score.Winner);
    }

    [Fact]
    public void Cpu_waits_at_home_between_points()
    {
        var match = new Match(MatchRules.Default, Table.Default, new EventBus());
        var cpu = new CpuController(CpuProfile.Challenger, new Random(1));

        var command = cpu.GetCommand(match, Side.Right, Step);

        Assert.Equal(MalletCommandMode.Target, command.Mode);
        Assert.Equal(match.GetMallet(Side.Right).Home, command.Value);
    }
}

public class TableModifierTests
{
    [Theory]
    [InlineData(TableModifier.None)]
    [InlineData(TableModifier.SmallGoals)]
    [InlineData(TableModifier.HeavyPuck)]
    [InlineData(TableModifier.Slippery)]
    [InlineData(TableModifier.TwoPucks)]
    [InlineData(TableModifier.Vortex)]
    [InlineData(TableModifier.Chaos)]
    public void Every_modifier_produces_a_playable_match(TableModifier modifier)
    {
        var rules = TableModifiers.Apply(MatchRules.Default with { SetsToWin = 1, PointsPerSet = 2 }, modifier);
        var match = new Match(rules, Table.Default, new EventBus());
        var left = new CpuController(CpuProfile.Challenger, new Random(4));
        var right = new CpuController(CpuProfile.Challenger, new Random(5));

        for (var i = 0; i < 60 * 60 * 5 && match.Phase != MatchPhase.Finished; i++)
        {
            match.Update(Step, left.GetCommand(match, Side.Left, Step), right.GetCommand(match, Side.Right, Step));
        }

        Assert.Equal(MatchPhase.Finished, match.Phase);
    }

    [Fact]
    public void Small_goals_are_narrower_and_heavy_pucks_are_bigger()
    {
        var standard = MatchRules.Default;

        Assert.True(TableModifiers.Apply(standard, TableModifier.SmallGoals).GoalWidth < standard.GoalWidth);
        Assert.True(TableModifiers.Apply(standard, TableModifier.HeavyPuck).PuckRadius > standard.PuckRadius);
    }

    [Fact]
    public void Chaos_combines_two_pucks_vortex_and_slippery_table()
    {
        var chaos = TableModifiers.Apply(MatchRules.Default, TableModifier.Chaos);

        Assert.Equal(2, chaos.PuckCount);
        Assert.True(chaos.VortexStrength > 0f);
        Assert.True(chaos.PuckFriction < MatchRules.Default.PuckFriction);
    }

    [Fact]
    public void Vortex_bends_a_straight_shot()
    {
        var events = new EventBus();
        var rules = TableModifiers.Apply(MatchRules.Default with { PossessionLimitSeconds = 0f }, TableModifier.Vortex);
        var match = new Match(rules, Table.Default, events);
        for (var i = 0; i < 60; i++)
        {
            match.Update(Step, MalletCommand.Idle, MalletCommand.Idle);
        }

        var puck = match.Pucks[0];
        puck.Position = new Vector2(match.Table.CenterX - 250f, match.Table.CenterY - 60f);
        puck.Velocity = new Vector2(600f, 0f);
        for (var i = 0; i < 30; i++)
        {
            match.Update(Step, MalletCommand.Idle, MalletCommand.Idle);
        }

        Assert.True(MathF.Abs(puck.Velocity.Y) > 50f, "The swirl should push the puck sideways");
    }

    private const float Step = 1f / 60f;
}
