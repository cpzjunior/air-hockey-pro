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
}
