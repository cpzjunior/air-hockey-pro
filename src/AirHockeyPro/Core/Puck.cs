using System.Numerics;

namespace AirHockeyPro.Core;

/// <summary>The disc that slides on the air cushion. Only <see cref="Match"/> moves it.</summary>
public sealed class Puck
{
    /// <summary>Creates a puck at rest at the origin.</summary>
    /// <param name="radius">Radius in table units.</param>
    public Puck(float radius)
    {
        Radius = radius;
    }

    /// <summary>Radius in table units.</summary>
    public float Radius { get; }

    /// <summary>Center of the puck, in table units.</summary>
    public Vector2 Position { get; internal set; }

    /// <summary>Velocity in table units per second.</summary>
    public Vector2 Velocity { get; internal set; }

    /// <summary>Current speed (length of <see cref="Velocity"/>).</summary>
    public float Speed => Velocity.Length();

    /// <summary>True while the puck flies with the extra speed of a boosted shot.</summary>
    public bool IsBoosted => BoostedBy is not null;

    /// <summary>Side whose boosted shot the puck is carrying, or null.</summary>
    public Side? BoostedBy { get; internal set; }

    /// <summary>Seconds left before the boost wears off.</summary>
    internal float BoostTimeLeft { get; set; }

    /// <summary>Ends the boost: the normal speed limit applies again.</summary>
    internal void ClearBoost()
    {
        BoostedBy = null;
        BoostTimeLeft = 0f;
    }
}
