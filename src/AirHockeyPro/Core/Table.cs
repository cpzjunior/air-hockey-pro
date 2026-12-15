using System.Numerics;

namespace AirHockeyPro.Core;

/// <summary>
/// Size of the playing surface in "table units". The renderer draws one table unit as one
/// pixel of the 1280x720 virtual screen, but the rules never need to know that.
/// </summary>
/// <remarks>
/// The origin (0, 0) is the top-left corner of the surface. The left goal is an opening in
/// the wall at x = 0 and the right goal an opening at x = <see cref="Width"/>, both centered
/// vertically; their size comes from <see cref="MatchRules.GoalWidth"/>.
/// </remarks>
/// <param name="Width">Distance between the two goal walls.</param>
/// <param name="Height">Distance between the two side walls (the long rails).</param>
public sealed record Table(float Width, float Height)
{
    /// <summary>The standard table, sized to leave room for the scoreboard on screen.</summary>
    public static Table Default { get; } = new(1160f, 560f);

    /// <summary>X coordinate of the center line, which no mallet may cross.</summary>
    public float CenterX => Width / 2f;

    /// <summary>Y coordinate of the middle of the table (and of both goals).</summary>
    public float CenterY => Height / 2f;

    /// <summary>Center point of the table, where the faceoff circle is drawn.</summary>
    public Vector2 Center => new(CenterX, CenterY);

    /// <summary>Center of the goal a side defends.</summary>
    /// <param name="side">The defending side.</param>
    public Vector2 GoalCenter(Side side) => new(side == Side.Left ? 0f : Width, CenterY);

    /// <summary>Which half a point belongs to (the center line itself counts as the right half).</summary>
    /// <param name="x">Horizontal position.</param>
    public Side HalfOf(float x) => x < CenterX ? Side.Left : Side.Right;
}
