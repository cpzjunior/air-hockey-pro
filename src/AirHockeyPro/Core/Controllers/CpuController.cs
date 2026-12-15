using System;
using System.Numerics;

namespace AirHockeyPro.Core.Controllers;

/// <summary>
/// Computer opponent. Every <see cref="CpuProfile.ReactionTime"/> seconds it picks a plan
/// (guard the goal, block an incoming shot or attack the puck) and rolls fresh mistakes;
/// between decisions it carries the plan out. Slow decisions and deliberate errors are what
/// make it beatable and human-like.
/// </summary>
public sealed class CpuController : IMalletController
{
    /// <summary>Puck speed below which a puck moving toward the goal is still safe to attack.</summary>
    private const float BaseAttackSpeed = 250f;

    /// <summary>How far past the puck the mallet aims when striking, so it hits at full speed.</summary>
    private const float FollowThrough = 140f;

    /// <summary>Puck speed at which the blocking error is exactly <see cref="CpuProfile.AimError"/>.</summary>
    private const float ErrorReferenceSpeed = 450f;

    private readonly CpuProfile _profile;
    private readonly Random _random;
    private float _decisionTimer;
    private Plan _plan = Plan.Guard;
    private Puck? _focus;
    private float _blockError;
    private float _aimOffset;
    private int _bankWall;
    private bool _striking;

    /// <summary>Creates a CPU with a given personality.</summary>
    /// <param name="profile">Its style and skill.</param>
    /// <param name="random">Source of its decisions and mistakes; pass a seeded one for repeatable tests.</param>
    public CpuController(CpuProfile profile, Random random)
    {
        _profile = profile;
        _random = random;
    }

    /// <summary>What the CPU is trying to do.</summary>
    private enum Plan
    {
        /// <summary>Stand between the puck and the goal.</summary>
        Guard,

        /// <summary>Move to where an incoming puck will cross the guard line.</summary>
        Block,

        /// <summary>Get behind the puck and strike it toward the opponent's goal.</summary>
        Attack,
    }

    /// <inheritdoc />
    public MalletCommand GetCommand(IMatchView match, Side side, float deltaSeconds)
    {
        var mallet = match.GetMallet(side);
        if (match.Phase != MatchPhase.InPlay)
        {
            // Between points: wait in front of the goal, ready for the next decision.
            _decisionTimer = 0f;
            return MalletCommand.MoveTo(mallet.Home, _profile.SpeedScale);
        }

        _decisionTimer -= deltaSeconds;
        if (_decisionTimer <= 0f || _focus is null)
        {
            Decide(match, side);
        }

        var puck = _focus!;

        // An attack only makes sense while the puck is on our half; drop it right away otherwise.
        if (_plan == Plan.Attack && match.Table.HalfOf(puck.Position.X) != side)
        {
            _plan = Plan.Guard;
        }

        _striking = false;
        var target = _plan switch
        {
            Plan.Attack => AttackPoint(match, side, mallet, puck),
            Plan.Block => BlockPoint(match, side, puck),
            _ => GuardPoint(match, side, puck),
        };

        // Arms the boost right before a strike, so it is not wasted on a defensive touch.
        var useBoost = _striking && _profile.UsesBoost && match.BoostMeter(side) >= 1f && !match.IsBoostArmed(side);
        return MalletCommand.MoveTo(target, _profile.SpeedScale) with { UseBoost = useBoost };
    }

    /// <summary>Chooses which puck to watch and what to do about it, and rolls new errors.</summary>
    private void Decide(IMatchView match, Side side)
    {
        _decisionTimer = _profile.ReactionTime;
        _focus = MostDangerousPuck(match, side);

        var puck = _focus;
        var direction = side.AttackDirection();
        var onOurHalf = match.Table.HalfOf(puck.Position.X) == side;
        var incomingSpeed = -puck.Velocity.X * direction;
        var attackSpeedLimit = BaseAttackSpeed + 500f * _profile.Aggression;

        if (onOurHalf && incomingSpeed < attackSpeedLimit && _random.NextDouble() < 0.4 + 0.6 * _profile.Aggression)
        {
            _plan = Plan.Attack;
        }
        else if (incomingSpeed > 60f)
        {
            _plan = Plan.Block;
        }
        else
        {
            _plan = Plan.Guard;
        }

        // Mistakes: where it blocks and where it aims are a little off, every decision.
        // Fast pucks are harder to read, so the blocking error grows with the puck speed.
        var speedFactor = MathF.Max(1f, puck.Speed / ErrorReferenceSpeed);
        _blockError = RandomSigned() * _profile.AimError * speedFactor;
        _aimOffset = RandomSigned() * (match.Rules.GoalWidth * 0.3f + _profile.AimError);
        _bankWall = _random.NextDouble() < _profile.BankShots ? (_random.Next(2) == 0 ? -1 : 1) : 0;
    }

    /// <summary>Pucks on our half come first; otherwise the one that will reach us soonest.</summary>
    private static Puck MostDangerousPuck(IMatchView match, Side side)
    {
        var table = match.Table;
        var goalX = table.GoalCenter(side).X;
        Puck? best = null;
        var bestScore = float.MaxValue;

        foreach (var puck in match.Pucks)
        {
            var score = table.HalfOf(puck.Position.X) == side
                ? MathF.Abs(puck.Position.X - goalX) / 1000f
                : 1f + MathF.Min(PuckPath.TimeToReach(puck.Position, puck.Velocity, table.CenterX), 100f);
            if (score < bestScore)
            {
                bestScore = score;
                best = puck;
            }
        }

        return best ?? match.Pucks[0];
    }

    /// <summary>On the line between the puck and the goal center, at the guard distance.</summary>
    private Vector2 GuardPoint(IMatchView match, Side side, Puck puck)
    {
        var goal = match.Table.GoalCenter(side);
        var toPuck = puck.Position - goal;
        var direction = toPuck.LengthSquared() > 1f
            ? Vector2.Normalize(toPuck)
            : new Vector2(side.AttackDirection(), 0f);
        var guard = goal + direction * _profile.GuardDistance;
        return match.GetMallet(side).Clamp(guard + new Vector2(0f, _blockError * 0.5f));
    }

    /// <summary>Where the incoming puck will cross the guard line (with this CPU's error).</summary>
    private Vector2 BlockPoint(IMatchView match, Side side, Puck puck)
    {
        var table = match.Table;
        var lineX = table.GoalCenter(side).X + side.AttackDirection() * _profile.GuardDistance;
        var y = _profile.PredictsBounces
            ? PuckPath.PredictY(puck.Position, puck.Velocity, puck.Radius, lineX, table.Height)
            : puck.Position.Y;
        return match.GetMallet(side).Clamp(new Vector2(lineX, y + _blockError));
    }

    /// <summary>
    /// Gets behind the puck (on the side away from the target) and then drives through it.
    /// If the mallet is in front of the puck, it first goes around it, to avoid knocking the
    /// puck into its own goal.
    /// </summary>
    private Vector2 AttackPoint(IMatchView match, Side side, Mallet mallet, Puck puck)
    {
        var table = match.Table;
        var aim = table.GoalCenter(side.Opponent()) + new Vector2(0f, _aimOffset);
        if (_bankWall != 0)
        {
            // Bank shot: aim at the goal's mirror image beyond a wall; the bounce does the rest.
            aim.Y = _bankWall < 0 ? -aim.Y : 2f * table.Height - aim.Y;
        }

        // Aim at where the puck will be a moment from now.
        var puckSoon = puck.Position + puck.Velocity * 0.08f;
        var shot = aim - puckSoon;
        shot = shot.LengthSquared() > 1f ? Vector2.Normalize(shot) : new Vector2(side.AttackDirection(), 0f);

        var contact = puck.Radius + mallet.Radius;
        var fromPuck = mallet.Position - puckSoon;
        var along = Vector2.Dot(fromPuck, shot);
        var across = new Vector2(-shot.Y, shot.X);
        var lateral = Vector2.Dot(fromPuck, across);

        Vector2 target;
        if (along < -contact * 0.5f && MathF.Abs(lateral) < puck.Radius * 0.8f)
        {
            // Lined up behind the puck: strike through it.
            _striking = true;
            target = puckSoon + shot * FollowThrough;
        }
        else if (along > -puck.Radius * 0.3f)
        {
            // In front of or beside the puck: go around it first.
            var sideSign = lateral >= 0f ? 1f : -1f;
            target = puckSoon - shot * (contact + 10f) + across * sideSign * (contact + 10f);
        }
        else
        {
            // Behind the puck but not lined up: get into the strike position.
            target = puckSoon - shot * (contact + 6f);
        }

        return mallet.Clamp(target);
    }

    /// <summary>Random number between -1 and 1.</summary>
    private float RandomSigned() => (float)_random.NextDouble() * 2f - 1f;
}
