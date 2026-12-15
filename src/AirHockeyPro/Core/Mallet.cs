using System;
using System.Numerics;

namespace AirHockeyPro.Core;

/// <summary>
/// The handle each player slides on their own half of the table. Its velocity matters:
/// it is transferred to the puck on contact, so moving fast into the puck is a strong shot.
/// </summary>
public sealed class Mallet
{
    private Vector2 _glideVelocity;

    /// <summary>Creates a mallet at its home position.</summary>
    /// <param name="side">Which half it defends.</param>
    /// <param name="radius">Radius in table units.</param>
    /// <param name="maxSpeed">Fastest speed it can move.</param>
    /// <param name="acceleration">How quickly direction-driven movement reaches its speed.</param>
    /// <param name="table">The table it plays on (to compute its limits).</param>
    public Mallet(Side side, float radius, float maxSpeed, float acceleration, Table table)
    {
        Side = side;
        Radius = radius;
        MaxSpeed = maxSpeed;
        Acceleration = acceleration;

        // The mallet center stays on its half and never enters the goal or crosses the center line.
        var minX = side == Side.Left ? radius : table.CenterX + radius;
        var maxX = side == Side.Left ? table.CenterX - radius : table.Width - radius;
        Min = new Vector2(minX, radius);
        Max = new Vector2(maxX, table.Height - radius);
        Home = new Vector2(side == Side.Left ? radius + 50f : table.Width - radius - 50f, table.CenterY);
        Position = Home;
    }

    /// <summary>Which half it defends.</summary>
    public Side Side { get; }

    /// <summary>Radius in table units.</summary>
    public float Radius { get; }

    /// <summary>Fastest speed it can move, in table units per second.</summary>
    public float MaxSpeed { get; }

    /// <summary>Acceleration used by direction-driven movement (keyboard, gamepad).</summary>
    public float Acceleration { get; }

    /// <summary>Smallest allowed position of the center (top-left of its area).</summary>
    public Vector2 Min { get; }

    /// <summary>Largest allowed position of the center (bottom-right of its area).</summary>
    public Vector2 Max { get; }

    /// <summary>Where the mallet waits before each serve: in front of its own goal.</summary>
    public Vector2 Home { get; }

    /// <summary>Center of the mallet.</summary>
    public Vector2 Position { get; internal set; }

    /// <summary>Velocity during the current step: what a hit transfers to the puck.</summary>
    public Vector2 Velocity { get; internal set; }

    /// <summary>
    /// Decides where the mallet wants to be at the end of a step, obeying the speed limit and
    /// its half of the table. The match then moves it there in small sub-steps.
    /// </summary>
    /// <param name="command">What the controller asked for.</param>
    /// <param name="deltaSeconds">Duration of the step.</param>
    /// <returns>The planned displacement for this step.</returns>
    public Vector2 PlanStep(MalletCommand command, float deltaSeconds)
    {
        var speedLimit = MaxSpeed * Math.Clamp(command.SpeedScale, 0f, 1f);
        Vector2 displacement;

        switch (command.Mode)
        {
            case MalletCommandMode.Target:
                // Straight toward the target, but no farther than the speed limit allows.
                var target = Clamp(command.Value);
                displacement = Limit(target - Position, speedLimit * deltaSeconds);
                _glideVelocity = displacement / deltaSeconds;
                break;

            default:
                // Direction mode (and idle, which is "direction zero"): accelerate toward the
                // desired velocity, so keyboard movement starts and stops smoothly.
                var direction = command.Mode == MalletCommandMode.Direction ? Limit(command.Value, 1f) : Vector2.Zero;
                var desired = direction * speedLimit;
                _glideVelocity = MoveTowards(_glideVelocity, desired, Acceleration * deltaSeconds);
                displacement = _glideVelocity * deltaSeconds;
                break;
        }

        // Do not plan past the walls or the center line; stop the glide against them.
        var end = Clamp(Position + displacement);
        if (end.X != Position.X + displacement.X)
        {
            _glideVelocity.X = 0f;
        }

        if (end.Y != Position.Y + displacement.Y)
        {
            _glideVelocity.Y = 0f;
        }

        displacement = end - Position;
        Velocity = displacement / deltaSeconds;
        return displacement;
    }

    /// <summary>Puts the mallet back home, at rest (before a serve).</summary>
    internal void ResetToHome()
    {
        Position = Home;
        Velocity = Vector2.Zero;
        _glideVelocity = Vector2.Zero;
    }

    /// <summary>Moves by a displacement and keeps the result inside the mallet's area.</summary>
    /// <param name="displacement">How far to move.</param>
    internal void MoveBy(Vector2 displacement) => Position = Clamp(Position + displacement);

    /// <summary>Keeps a point inside the area the mallet center may occupy.</summary>
    /// <param name="point">Any point.</param>
    public Vector2 Clamp(Vector2 point) => Vector2.Clamp(point, Min, Max);

    /// <summary>Shortens a vector to a maximum length, keeping its direction.</summary>
    private static Vector2 Limit(Vector2 vector, float maxLength)
    {
        var length = vector.Length();
        return length > maxLength && length > 0f ? vector * (maxLength / length) : vector;
    }

    /// <summary>Changes a vector toward a target by at most <paramref name="maxDelta"/>.</summary>
    private static Vector2 MoveTowards(Vector2 current, Vector2 target, float maxDelta)
    {
        var difference = target - current;
        var distance = difference.Length();
        return distance <= maxDelta || distance == 0f ? target : current + difference / distance * maxDelta;
    }
}
