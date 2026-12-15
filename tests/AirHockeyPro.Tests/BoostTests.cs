using System.Numerics;
using AirHockeyPro.Core;
using AirHockeyPro.Core.Events;
using Xunit;

namespace AirHockeyPro.Tests;

public class BoostTests
{
    private const float Step = 1f / 60f;

    private readonly EventBus _events = new();

    private Match StartedMatch(MatchRules? rules = null)
    {
        var match = new Match(rules ?? MatchRules.Default with { PossessionLimitSeconds = 0f }, Table.Default, _events);
        for (var i = 0; i < 60; i++)
        {
            match.Update(Step, MalletCommand.Idle, MalletCommand.Idle);
        }

        return match;
    }

    /// <summary>Puts the puck in front of the left mallet and swings through it.</summary>
    private static void Swing(Match match, bool useBoost = false)
    {
        var mallet = match.GetMallet(Side.Left);
        var puck = match.Pucks[0];
        puck.Position = mallet.Position + new Vector2(90f, 0f);
        puck.Velocity = Vector2.Zero;
        var target = mallet.Position + new Vector2(400f, 0f);

        match.Update(Step, MalletCommand.MoveTo(target) with { UseBoost = useBoost }, MalletCommand.Idle);
        for (var i = 0; i < 6; i++)
        {
            match.Update(Step, MalletCommand.MoveTo(target), MalletCommand.Idle);
        }

        // Bring the mallet back home so the next swing starts from the same place.
        for (var i = 0; i < 40; i++)
        {
            match.Update(Step, MalletCommand.MoveTo(mallet.Home), MalletCommand.Idle);
            puck.Position = new Vector2(match.Table.CenterX + 200f, 60f);
            puck.Velocity = Vector2.Zero;
        }
    }

    [Fact]
    public void Hits_charge_the_meter_until_it_is_full()
    {
        var match = StartedMatch();
        var ready = 0;
        _events.Subscribe<BoostReady>(_ => ready++);

        for (var i = 0; i < 10; i++)
        {
            Swing(match);
        }

        Assert.Equal(1f, match.BoostMeter(Side.Left));
        Assert.Equal(1, ready);
    }

    [Fact]
    public void The_boost_cannot_be_armed_before_the_meter_is_full()
    {
        var match = StartedMatch();

        match.Update(Step, MalletCommand.Idle with { UseBoost = true }, MalletCommand.Idle);

        Assert.False(match.IsBoostArmed(Side.Left));
    }

    [Fact]
    public void A_boosted_shot_flies_above_the_normal_speed_limit()
    {
        var match = StartedMatch();
        for (var i = 0; i < 10; i++)
        {
            Swing(match);
        }

        match.Update(Step, MalletCommand.Idle with { UseBoost = true }, MalletCommand.Idle);
        Assert.True(match.IsBoostArmed(Side.Left));
        Assert.Equal(0f, match.BoostMeter(Side.Left));

        var mallet = match.GetMallet(Side.Left);
        var puck = match.Pucks[0];
        puck.Position = mallet.Position + new Vector2(90f, 0f);
        puck.Velocity = Vector2.Zero;
        PuckHitMallet? hit = null;
        _events.Subscribe<PuckHitMallet>(e => hit = e);
        var target = mallet.Position + new Vector2(400f, 0f);
        for (var i = 0; i < 5; i++)
        {
            match.Update(Step, MalletCommand.MoveTo(target), MalletCommand.Idle);
        }

        Assert.True(hit!.Boosted);
        Assert.True(puck.IsBoosted);
        Assert.True(puck.Speed > match.Rules.PuckMaxSpeed, $"Boosted speed {puck.Speed} should exceed the limit");
        Assert.False(match.IsBoostArmed(Side.Left));
    }

    [Fact]
    public void The_boost_wears_off_and_the_normal_limit_returns()
    {
        var match = StartedMatch(MatchRules.Default with { PossessionLimitSeconds = 0f, PuckFriction = 0f, BoostSeconds = 0.5f });
        var puck = match.Pucks[0];
        puck.Position = new Vector2(match.Table.CenterX, 100f);
        puck.Velocity = new Vector2(0f, 1f) * match.Rules.PuckMaxSpeed * match.Rules.BoostSpeedMultiplier;
        puck.BoostedBy = Side.Left;
        puck.BoostTimeLeft = match.Rules.BoostSeconds;

        for (var i = 0; i < 45; i++)
        {
            match.Update(Step, MalletCommand.Idle, MalletCommand.Idle);
        }

        Assert.False(puck.IsBoosted);
        Assert.True(puck.Speed <= match.Rules.PuckMaxSpeed + 0.01f);
    }

    [Fact]
    public void Disabled_boost_never_charges()
    {
        var match = StartedMatch(MatchRules.Default with { PossessionLimitSeconds = 0f, BoostEnabled = false });

        for (var i = 0; i < 10; i++)
        {
            Swing(match);
        }

        Assert.Equal(0f, match.BoostMeter(Side.Left));
    }
}
