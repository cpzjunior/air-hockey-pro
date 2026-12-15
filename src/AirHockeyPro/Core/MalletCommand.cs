using System.Numerics;

namespace AirHockeyPro.Core;

/// <summary>How the <see cref="MalletCommand.Value"/> of a command must be interpreted.</summary>
public enum MalletCommandMode
{
    /// <summary>No input: the mallet glides to a stop.</summary>
    Idle,

    /// <summary>Value is a direction (length up to 1). Used by keyboard and gamepad.</summary>
    Direction,

    /// <summary>Value is a target position on the table. Used by mouse and CPU.</summary>
    Target,
}

/// <summary>
/// What a controller wants its mallet to do this step. The mallet decides how far it can
/// actually move, so every input device obeys the same speed limit and the same half of the table.
/// </summary>
/// <param name="Mode">How to read <paramref name="Value"/>.</param>
/// <param name="Value">A direction or a target point, depending on <paramref name="Mode"/>.</param>
/// <param name="SpeedScale">Fraction of the mallet's max speed to use (CPUs move slower than the limit).</param>
public readonly record struct MalletCommand(MalletCommandMode Mode, Vector2 Value, float SpeedScale = 1f)
{
    /// <summary>
    /// True on the frame the controller asks to arm the boost. Ignored unless the meter is full.
    /// </summary>
    public bool UseBoost { get; init; }

    /// <summary>A command with no input.</summary>
    public static MalletCommand Idle => new(MalletCommandMode.Idle, Vector2.Zero);

    /// <summary>Accelerates in a direction.</summary>
    /// <param name="direction">Desired direction; longer than 1 is treated as 1.</param>
    /// <param name="speedScale">Fraction of the max speed to use.</param>
    public static MalletCommand Move(Vector2 direction, float speedScale = 1f) =>
        new(MalletCommandMode.Direction, direction, speedScale);

    /// <summary>Moves toward a point as fast as allowed, without overshooting it.</summary>
    /// <param name="target">Where the mallet center should go.</param>
    /// <param name="speedScale">Fraction of the max speed to use.</param>
    public static MalletCommand MoveTo(Vector2 target, float speedScale = 1f) =>
        new(MalletCommandMode.Target, target, speedScale);
}
