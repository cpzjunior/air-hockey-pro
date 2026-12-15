using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AirHockeyPro.Core.Events;

namespace AirHockeyPro.Core;

/// <summary>The moments a match goes through, in order.</summary>
public enum MatchPhase
{
    /// <summary>The pucks wait on their spots; mallets can move but cannot hit yet.</summary>
    Serving,

    /// <summary>The pucks are free; goals can be scored.</summary>
    InPlay,

    /// <summary>Short pause after a goal.</summary>
    PointScored,

    /// <summary>A set ended; waits for <see cref="Match.ContinueToNextSet"/>.</summary>
    SetOver,

    /// <summary>Someone won; nothing moves anymore.</summary>
    Finished,
}

/// <summary>A puck is about to break the possession rule.</summary>
/// <param name="Side">Half where the puck has been for too long.</param>
/// <param name="SecondsLeft">Time left before the foul.</param>
public readonly record struct PossessionWarning(Side Side, float SecondsLeft);

/// <summary>
/// Read-only view of a match, given to controllers (player and CPU) and to the renderer.
/// Exposing an interface instead of <see cref="Match"/> keeps them from changing the game state.
/// </summary>
public interface IMatchView
{
    /// <summary>Size of the table.</summary>
    Table Table { get; }

    /// <summary>Rules this match is played with.</summary>
    MatchRules Rules { get; }

    /// <summary>All pucks (usually one; two with the "two pucks" modifier).</summary>
    IReadOnlyList<Puck> Pucks { get; }

    /// <summary>Current phase.</summary>
    MatchPhase Phase { get; }

    /// <summary>Goals and sets.</summary>
    Scoreboard Score { get; }

    /// <summary>The most urgent possession warning, or null if no puck is close to a foul.</summary>
    PossessionWarning? Warning { get; }

    /// <summary>Returns the mallet of a side.</summary>
    /// <param name="side">Which side.</param>
    Mallet GetMallet(Side side);

    /// <summary>Boost meter of a side, from 0 (empty) to 1 (full).</summary>
    /// <param name="side">Which side.</param>
    float BoostMeter(Side side);

    /// <summary>True if the side's next hit will be a boosted shot.</summary>
    /// <param name="side">Which side.</param>
    bool IsBoostArmed(Side side);
}

/// <summary>
/// The rules and physics of a single match, advanced in fixed time steps by <see cref="Update"/>.
/// Pure C#: no MonoGame, so it is fully unit-testable and reusable by quick matches and the
/// career alike. Things that happen (hits, goals, fouls...) are announced through an
/// <see cref="IEventBus"/> instead of calling audio or graphics code directly.
/// </summary>
/// <remarks>
/// Each step is split into <see cref="SubSteps"/> smaller ones. A fast mallet moves up to
/// 25 units per 1/60 s step, more than half a puck; in four sub-steps it moves about 6 units,
/// so it can never jump over the puck ("tunneling").
/// </remarks>
public sealed class Match : IMatchView
{
    /// <summary>How many physics sub-steps each <see cref="Update"/> runs.</summary>
    public const int SubSteps = 4;

    /// <summary>Warnings start when this many seconds are left before a possession foul.</summary>
    public const float WarningSeconds = 3f;

    /// <summary>Below this speed the puck is considered stopped (avoids endless tiny drift).</summary>
    private const float StopSpeed = 3f;

    /// <summary>Softer contacts (a mallet resting against the puck) do not publish hit events.</summary>
    private const float MinHitImpact = 60f;

    /// <summary>Softer wall touches do not publish events.</summary>
    private const float MinWallSpeed = 40f;

    /// <summary>
    /// After a hit event, the same mallet and puck stay quiet for this long. A mallet pushing
    /// the puck touches it in many consecutive sub-steps, which should sound like one hit.
    /// </summary>
    private const float HitEventCooldown = 0.08f;

    private readonly IEventBus _events;
    private readonly Mallet _left;
    private readonly Mallet _right;
    private readonly Puck[] _pucks;
    private readonly Side[] _puckHalf;
    private readonly float[] _halfSeconds;
    private readonly float[,] _hitCooldown;
    private readonly float[] _boostMeter = new float[2];
    private readonly bool[] _boostArmed = new bool[2];
    private float _phaseTimer;

    /// <summary>Creates a match, already in the <see cref="MatchPhase.Serving"/> phase.</summary>
    /// <param name="rules">Scoring, physics and modifiers.</param>
    /// <param name="table">Table size.</param>
    /// <param name="events">Where match events are published.</param>
    /// <param name="firstPossession">Who gets the puck on the first point.</param>
    public Match(MatchRules rules, Table table, IEventBus events, Side firstPossession = Side.Left)
    {
        Rules = rules;
        Table = table;
        _events = events;
        Score = new Scoreboard(rules);
        Possession = firstPossession;

        var count = Math.Clamp(rules.PuckCount, 1, 2);
        _pucks = Enumerable.Range(0, count).Select(_ => new Puck(rules.PuckRadius)).ToArray();
        _puckHalf = new Side[count];
        _halfSeconds = new float[count];
        _hitCooldown = new float[2, count];

        _left = new Mallet(Side.Left, rules.MalletRadius, rules.MalletMaxSpeed, rules.MalletAcceleration, table);
        _right = new Mallet(Side.Right, rules.MalletRadius, rules.MalletMaxSpeed, rules.MalletAcceleration, table);

        BeginServe();
    }

    /// <inheritdoc />
    public Table Table { get; }

    /// <inheritdoc />
    public MatchRules Rules { get; }

    /// <inheritdoc />
    public IReadOnlyList<Puck> Pucks => _pucks;

    /// <inheritdoc />
    public Scoreboard Score { get; }

    /// <inheritdoc />
    public MatchPhase Phase { get; private set; }

    /// <summary>Side that gets the puck on its half at the next serve (the side that conceded).</summary>
    public Side Possession { get; private set; }

    /// <summary>Who scored the last goal, or null before the first one.</summary>
    public Side? LastScorer { get; private set; }

    /// <summary>Seconds spent in the current phase (useful for blinking texts and timeouts).</summary>
    public float PhaseElapsed { get; private set; }

    /// <inheritdoc />
    public PossessionWarning? Warning
    {
        get
        {
            if (Phase != MatchPhase.InPlay || Rules.PossessionLimitSeconds <= 0f)
            {
                return null;
            }

            PossessionWarning? warning = null;
            for (var i = 0; i < _pucks.Length; i++)
            {
                var left = Rules.PossessionLimitSeconds - _halfSeconds[i];
                if (left <= WarningSeconds && (warning is null || left < warning.Value.SecondsLeft))
                {
                    warning = new PossessionWarning(_puckHalf[i], MathF.Max(0f, left));
                }
            }

            return warning;
        }
    }

    /// <inheritdoc />
    public Mallet GetMallet(Side side) => side == Side.Left ? _left : _right;

    /// <inheritdoc />
    public float BoostMeter(Side side) => _boostMeter[(int)side];

    /// <inheritdoc />
    public bool IsBoostArmed(Side side) => _boostArmed[(int)side];

    /// <summary>Advances the match by one time step.</summary>
    /// <param name="deltaSeconds">Duration of the step; the game uses a fixed 1/60 s.</param>
    /// <param name="leftCommand">What the left controller wants this step.</param>
    /// <param name="rightCommand">What the right controller wants this step.</param>
    public void Update(float deltaSeconds, MalletCommand leftCommand, MalletCommand rightCommand)
    {
        if (Phase is MatchPhase.Finished or MatchPhase.SetOver || deltaSeconds <= 0f)
        {
            return;
        }

        PhaseElapsed += deltaSeconds;
        TryArmBoost(Side.Left, leftCommand.UseBoost);
        TryArmBoost(Side.Right, rightCommand.UseBoost);
        var leftMove = _left.PlanStep(leftCommand, deltaSeconds);
        var rightMove = _right.PlanStep(rightCommand, deltaSeconds);

        if (Phase != MatchPhase.InPlay)
        {
            // Between points the mallets move freely, but nothing touches the pucks.
            _left.MoveBy(leftMove);
            _right.MoveBy(rightMove);
            _phaseTimer -= deltaSeconds;
            if (_phaseTimer <= 0f)
            {
                if (Phase == MatchPhase.Serving)
                {
                    SetPhase(MatchPhase.InPlay);
                    _events.Publish(new PuckServed(Possession));
                }
                else
                {
                    BeginServe();
                }
            }

            return;
        }

        for (var i = 0; i < _pucks.Length; i++)
        {
            _hitCooldown[0, i] -= deltaSeconds;
            _hitCooldown[1, i] -= deltaSeconds;
        }

        var subStep = deltaSeconds / SubSteps;
        for (var step = 0; step < SubSteps; step++)
        {
            _left.MoveBy(leftMove / SubSteps);
            _right.MoveBy(rightMove / SubSteps);

            for (var i = 0; i < _pucks.Length; i++)
            {
                if (StepPuck(i, subStep) is { } scorer)
                {
                    AwardPoint(scorer, _pucks[i].Speed);
                    return;
                }
            }
        }

        UpdatePossession(deltaSeconds);
    }

    /// <summary>Leaves the <see cref="MatchPhase.SetOver"/> pause and serves the first point of the next set.</summary>
    public void ContinueToNextSet()
    {
        if (Phase == MatchPhase.SetOver)
        {
            BeginServe();
        }
    }

    /// <summary>
    /// Debug helper: gives one side every remaining goal until the match ends. The usual
    /// events (<see cref="PointScored"/>, <see cref="SetWon"/>, <see cref="MatchWon"/>) are
    /// published, so the rest of the game reacts exactly as in a real match.
    /// </summary>
    /// <param name="winner">Side that wins the match.</param>
    public void ForceWin(Side winner)
    {
        while (Phase != MatchPhase.Finished)
        {
            AwardPoint(winner, 0f);
        }
    }

    /// <summary>Changes phase and restarts the phase clocks.</summary>
    private void SetPhase(MatchPhase phase, float timer = 0f)
    {
        Phase = phase;
        PhaseElapsed = 0f;
        _phaseTimer = timer;
    }

    /// <summary>Arms the boost when the controller asks for it and the meter is full.</summary>
    private void TryArmBoost(Side side, bool requested)
    {
        var index = (int)side;
        if (!requested || !Rules.BoostEnabled || _boostArmed[index] || _boostMeter[index] < 1f)
        {
            return;
        }

        _boostArmed[index] = true;
        _boostMeter[index] = 0f;
        _events.Publish(new BoostArmed(side));
    }

    /// <summary>
    /// Fills the meter after a hit: a base amount plus a bonus for strong shots, which rewards
    /// attacking instead of only blocking.
    /// </summary>
    private void ChargeBoost(Side side, float shotSpeed)
    {
        if (!Rules.BoostEnabled)
        {
            return;
        }

        var index = (int)side;
        var before = _boostMeter[index];
        var strength = Math.Clamp(shotSpeed / Rules.PuckMaxSpeed, 0f, 1f);
        _boostMeter[index] = MathF.Min(1f, before + Rules.BoostPerHit + strength * Rules.BoostShotBonus);
        if (before < 1f && _boostMeter[index] >= 1f)
        {
            _events.Publish(new BoostReady(side));
        }
    }

    /// <summary>Mallets go home and the pucks wait on their spots for the next point.</summary>
    private void BeginServe()
    {
        _left.ResetToHome();
        _right.ResetToHome();

        // The first puck goes to the side with possession; a second one to the other side,
        // so with two pucks each player starts with one.
        for (var i = 0; i < _pucks.Length; i++)
        {
            var owner = i == 0 ? Possession : Possession.Opponent();
            var x = owner == Side.Left ? Table.Width * 0.25f : Table.Width * 0.75f;
            _pucks[i].Position = new Vector2(x, Table.CenterY);
            _pucks[i].Velocity = Vector2.Zero;
            _pucks[i].ClearBoost();
            _puckHalf[i] = owner;
            _halfSeconds[i] = 0f;
        }

        SetPhase(MatchPhase.Serving, Rules.ServeDelaySeconds);
    }

    /// <summary>Moves one puck for one sub-step: swirl, friction, mallets and walls.</summary>
    /// <returns>The side that scored, if the puck went into a goal.</returns>
    private Side? StepPuck(int index, float seconds)
    {
        var puck = _pucks[index];
        var velocity = puck.Velocity + VortexAcceleration(puck.Position) * seconds;

        // Exponential decay: the same friction gives the same result whatever the step size.
        velocity *= MathF.Exp(-Rules.PuckFriction * seconds);
        puck.Velocity = velocity;
        puck.Position += velocity * seconds;

        HitMallet(index, _left);
        HitMallet(index, _right);

        if (ResolveWalls(puck) is { } scorer)
        {
            return scorer;
        }

        // A puck trapped between a wall and a mallet cannot move away, so the mallet yields.
        PushMalletAway(_left, puck);
        PushMalletAway(_right, puck);

        if (puck.IsBoosted)
        {
            puck.BoostTimeLeft -= seconds;
            if (puck.BoostTimeLeft <= 0f)
            {
                puck.ClearBoost();
            }
        }

        // A boosted puck may fly faster than the normal limit until its boost ends.
        var speedLimit = puck.IsBoosted ? Rules.PuckMaxSpeed * Rules.BoostSpeedMultiplier : Rules.PuckMaxSpeed;
        var speed = puck.Velocity.Length();
        if (speed > speedLimit)
        {
            puck.Velocity *= speedLimit / speed;
        }
        else if (speed < StopSpeed)
        {
            puck.Velocity = Vector2.Zero;
        }

        return null;
    }

    /// <summary>
    /// The swirl: inside <see cref="MatchRules.VortexRadius"/>, a force mostly around the
    /// center (tangent) and a little toward it, stronger near the middle.
    /// </summary>
    private Vector2 VortexAcceleration(Vector2 position)
    {
        if (Rules.VortexStrength <= 0f)
        {
            return Vector2.Zero;
        }

        var toCenter = Table.Center - position;
        var distance = toCenter.Length();
        if (distance < 1f || distance > Rules.VortexRadius)
        {
            return Vector2.Zero;
        }

        var inward = toCenter / distance;
        var around = new Vector2(-inward.Y, inward.X);
        var falloff = 1f - distance / Rules.VortexRadius;
        return (around + inward * 0.35f) * Rules.VortexStrength * falloff;
    }

    /// <summary>
    /// Collision between a puck and a mallet. The mallet is treated as infinitely heavy (a
    /// hand is pushing it), so it is not slowed down; the puck bounces off it as seen from
    /// the mallet, which is how the mallet's speed ends up in the puck.
    /// </summary>
    private void HitMallet(int puckIndex, Mallet mallet)
    {
        var puck = _pucks[puckIndex];
        var offset = puck.Position - mallet.Position;
        var distance = offset.Length();
        var minimum = puck.Radius + mallet.Radius;
        if (distance >= minimum)
        {
            return;
        }

        // Contact normal: from the mallet center to the puck center.
        var normal = distance > 0.0001f ? offset / distance : new Vector2(mallet.Side.AttackDirection(), 0f);
        puck.Position = mallet.Position + normal * minimum;

        // Velocity of the puck relative to the mallet; only its part along the normal bounces.
        var relative = puck.Velocity - mallet.Velocity;
        var closing = Vector2.Dot(relative, normal);
        if (closing >= 0f)
        {
            return;
        }

        relative -= (1f + Rules.MalletRestitution) * closing * normal;
        puck.Velocity = mallet.Velocity + relative;

        // Touching the opponent's boosted puck absorbs the boost.
        if (puck.BoostedBy is { } booster && booster != mallet.Side)
        {
            puck.ClearBoost();
        }

        ref var cooldown = ref _hitCooldown[(int)mallet.Side, puckIndex];
        if (-closing < MinHitImpact || cooldown > 0f)
        {
            return;
        }

        cooldown = HitEventCooldown;
        var side = (int)mallet.Side;
        if (_boostArmed[side])
        {
            // The boosted shot: same direction, but at well above the normal speed limit.
            _boostArmed[side] = false;
            var direction = puck.Velocity.LengthSquared() > 1f ? Vector2.Normalize(puck.Velocity) : normal;
            puck.Velocity = direction * Rules.PuckMaxSpeed * Rules.BoostSpeedMultiplier;
            puck.BoostedBy = mallet.Side;
            puck.BoostTimeLeft = Rules.BoostSeconds;
            _events.Publish(new PuckHitMallet(mallet.Side, puck.Speed, -closing, Boosted: true));
            return;
        }

        var shotSpeed = MathF.Min(puck.Velocity.Length(), Rules.PuckMaxSpeed);
        ChargeBoost(mallet.Side, shotSpeed);
        _events.Publish(new PuckHitMallet(mallet.Side, shotSpeed, -closing));
    }

    /// <summary>Bounces the puck on the walls, or reports a goal when it crosses a goal line.</summary>
    private Side? ResolveWalls(Puck puck)
    {
        var position = puck.Position;
        var velocity = puck.Velocity;
        var radius = puck.Radius;

        // Long side walls.
        if (position.Y < radius)
        {
            position.Y = radius;
            velocity.Y = Bounce(velocity.Y, 1f);
        }
        else if (position.Y > Table.Height - radius)
        {
            position.Y = Table.Height - radius;
            velocity.Y = Bounce(velocity.Y, -1f);
        }

        // End walls, with the goal openings in the middle. A puck counts as inside the
        // opening when at least half of it fits between the posts.
        var inMouth = MathF.Abs(position.Y - Table.CenterY) <= Rules.GoalWidth / 2f - radius * 0.5f;
        if (position.X < radius)
        {
            if (inMouth)
            {
                if (position.X < 0f)
                {
                    puck.Position = position;
                    return Side.Right;
                }
            }
            else
            {
                position.X = radius;
                velocity.X = Bounce(velocity.X, 1f);
            }
        }
        else if (position.X > Table.Width - radius)
        {
            if (inMouth)
            {
                if (position.X > Table.Width)
                {
                    puck.Position = position;
                    return Side.Left;
                }
            }
            else
            {
                position.X = Table.Width - radius;
                velocity.X = Bounce(velocity.X, -1f);
            }
        }

        puck.Position = position;
        puck.Velocity = velocity;
        return null;
    }

    /// <summary>
    /// Reflects one velocity component off a wall whose inside points to <paramref name="inward"/>
    /// (+1 or -1), losing some speed; publishes an event for audible bounces.
    /// </summary>
    private float Bounce(float component, float inward)
    {
        if (component * inward >= 0f)
        {
            return component;
        }

        var bounced = -component * Rules.WallRestitution;
        if (MathF.Abs(component) >= MinWallSpeed)
        {
            _events.Publish(new PuckHitWall(MathF.Abs(component)));
        }

        return bounced;
    }

    /// <summary>If a mallet still overlaps a puck (the puck was pinned), moves the mallet back.</summary>
    private static void PushMalletAway(Mallet mallet, Puck puck)
    {
        var offset = mallet.Position - puck.Position;
        var distance = offset.Length();
        var minimum = puck.Radius + mallet.Radius;
        if (distance >= minimum || distance < 0.0001f)
        {
            return;
        }

        mallet.Position = mallet.Clamp(puck.Position + offset / distance * minimum);
    }

    /// <summary>
    /// Counts how long each puck has been on its current half and calls a foul when it
    /// exceeds the limit: the real game's rule against stalling.
    /// </summary>
    private void UpdatePossession(float deltaSeconds)
    {
        for (var i = 0; i < _pucks.Length; i++)
        {
            var half = Table.HalfOf(_pucks[i].Position.X);
            if (half != _puckHalf[i])
            {
                _puckHalf[i] = half;
                _halfSeconds[i] = 0f;
                continue;
            }

            _halfSeconds[i] += deltaSeconds;
            if (Rules.PossessionLimitSeconds > 0f && _halfSeconds[i] > Rules.PossessionLimitSeconds)
            {
                _events.Publish(new PossessionFoul(half));
                Possession = half.Opponent();
                BeginServe();
                return;
            }
        }
    }

    /// <summary>Updates the score and decides what comes next: another serve, a set break or the end.</summary>
    private void AwardPoint(Side scorer, float shotSpeed)
    {
        LastScorer = scorer;
        var outcome = Score.AwardPoint(scorer);

        // As in the real game, the side that conceded gets the puck.
        Possession = scorer.Opponent();
        foreach (var puck in _pucks)
        {
            puck.Velocity = Vector2.Zero;
            puck.ClearBoost();
        }

        _events.Publish(new PointScored(scorer, outcome, shotSpeed));

        switch (outcome)
        {
            case PointOutcome.MatchWon:
                SetPhase(MatchPhase.Finished);
                _events.Publish(new MatchWon(scorer, Score.CompletedSets.ToArray()));
                break;

            case PointOutcome.SetWon:
                SetPhase(MatchPhase.SetOver);
                _events.Publish(new SetWon(Score.CompletedSets[^1], Score.SetsWon(Side.Left), Score.SetsWon(Side.Right)));
                break;

            default:
                SetPhase(MatchPhase.PointScored, Rules.PointPauseSeconds);
                break;
        }
    }
}
