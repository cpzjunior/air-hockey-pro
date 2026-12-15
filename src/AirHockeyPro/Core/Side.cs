namespace AirHockeyPro.Core;

/// <summary>Which half of the table a mallet defends.</summary>
public enum Side
{
    /// <summary>The left half. In single-player games, the human player.</summary>
    Left = 0,

    /// <summary>The right half. In single-player games, the CPU.</summary>
    Right = 1,
}

/// <summary>Helpers that avoid repeating <c>side == Side.Left ? ... : ...</c> everywhere.</summary>
public static class SideExtensions
{
    /// <summary>Returns the other side.</summary>
    /// <param name="side">The side to flip.</param>
    public static Side Opponent(this Side side) => side == Side.Left ? Side.Right : Side.Left;

    /// <summary>
    /// Horizontal direction of attack: +1 (to the right) for <see cref="Side.Left"/>, whose
    /// target is the right goal, and -1 for <see cref="Side.Right"/>.
    /// </summary>
    /// <param name="side">The attacking side.</param>
    public static float AttackDirection(this Side side) => side == Side.Left ? 1f : -1f;
}
