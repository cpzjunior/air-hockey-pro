using System;
using System.Numerics;

namespace AirHockeyPro.Core;

/// <summary>
/// Predicts where a puck will be, ignoring friction, the swirl and mallets. Used by the CPU to
/// decide where to block; good CPUs use it, beginners just look at where the puck is now.
/// </summary>
public static class PuckPath
{
    /// <summary>
    /// Y position of the puck center when it reaches <paramref name="targetX"/>, bouncing on
    /// the long walls. Returns the current Y if the puck is not moving toward that X.
    /// </summary>
    /// <param name="position">Current puck center.</param>
    /// <param name="velocity">Current puck velocity.</param>
    /// <param name="radius">Puck radius (the center bounces one radius away from each wall).</param>
    /// <param name="targetX">Vertical line of interest.</param>
    /// <param name="tableHeight">Distance between the long walls.</param>
    public static float PredictY(Vector2 position, Vector2 velocity, float radius, float targetX, float tableHeight)
    {
        if (MathF.Abs(velocity.X) < 1e-3f || MathF.Sign(targetX - position.X) != MathF.Sign(velocity.X))
        {
            return position.Y;
        }

        var time = (targetX - position.X) / velocity.X;
        var unfoldedY = position.Y + velocity.Y * time;
        return Fold(unfoldedY, radius, tableHeight - radius);
    }

    /// <summary>
    /// Seconds until the puck reaches <paramref name="targetX"/>, or infinity if it is not
    /// moving toward it.
    /// </summary>
    /// <param name="position">Current puck center.</param>
    /// <param name="velocity">Current puck velocity.</param>
    /// <param name="targetX">Vertical line of interest.</param>
    public static float TimeToReach(Vector2 position, Vector2 velocity, float targetX)
    {
        if (MathF.Abs(velocity.X) < 1e-3f || MathF.Sign(targetX - position.X) != MathF.Sign(velocity.X))
        {
            return float.PositiveInfinity;
        }

        return (targetX - position.X) / velocity.X;
    }

    /// <summary>
    /// The "unfolding" trick: instead of simulating each bounce, let the puck travel in a
    /// straight line through mirrored copies of the table, then fold the result back.
    /// </summary>
    private static float Fold(float y, float min, float max)
    {
        var span = max - min;
        if (span <= 0f)
        {
            return min;
        }

        var period = span * 2f;
        var t = (y - min) % period;
        if (t < 0f)
        {
            t += period;
        }

        return t <= span ? min + t : max - (t - span);
    }
}
