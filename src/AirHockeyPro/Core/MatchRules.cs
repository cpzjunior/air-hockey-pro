namespace AirHockeyPro.Core;

/// <summary>
/// Every tunable number of a match. Quick matches build one from the player's choices and
/// career stages define their own, so the match logic itself never changes.
/// </summary>
/// <remarks>
/// It is a <c>record</c>, so variations are created with <c>with</c>:
/// <code>var rules = MatchRules.Default with { GoalWidth = 140f };</code>
/// Distances are in table units, speeds in units per second.
/// </remarks>
public sealed record MatchRules
{
    /// <summary>Standard rules: best of 3 sets, 5 goals per set.</summary>
    public static MatchRules Default { get; } = new();

    /// <summary>Goals needed to win a set.</summary>
    public int PointsPerSet { get; init; } = 5;

    /// <summary>Sets needed to win the match (2 means "best of 3").</summary>
    public int SetsToWin { get; init; } = 2;

    /// <summary>If true, a set only ends when the winner leads by at least 2 goals.</summary>
    public bool WinByTwo { get; init; }

    /// <summary>Size of the opening in each end wall.</summary>
    public float GoalWidth { get; init; } = 190f;

    /// <summary>Radius of each puck.</summary>
    public float PuckRadius { get; init; } = 20f;

    /// <summary>Upper limit of the puck speed.</summary>
    public float PuckMaxSpeed { get; init; } = 1500f;

    /// <summary>
    /// How quickly the air cushion slows the puck, per second. Each second the speed is
    /// multiplied by e^-friction: 0.3 keeps about 74% of the speed after one second.
    /// </summary>
    public float PuckFriction { get; init; } = 0.3f;

    /// <summary>Fraction of the speed kept when the puck bounces on a wall (0 to 1).</summary>
    public float WallRestitution { get; init; } = 0.9f;

    /// <summary>How "bouncy" a hit with a mallet is (0 = the puck sticks, 1 = perfect bounce).</summary>
    public float MalletRestitution { get; init; } = 0.9f;

    /// <summary>How many pucks are in play at once (2 = "two pucks" modifier).</summary>
    public int PuckCount { get; init; } = 1;

    /// <summary>Radius of each mallet.</summary>
    public float MalletRadius { get; init; } = 32f;

    /// <summary>Fastest a mallet can move.</summary>
    public float MalletMaxSpeed { get; init; } = 1500f;

    /// <summary>How quickly keyboard and gamepad movement reaches full speed.</summary>
    public float MalletAcceleration { get; init; } = 9000f;

    /// <summary>
    /// Strength of the swirl at the center of the table (zero = no swirl). The swirl pulls
    /// the puck around the faceoff circle, bending its path.
    /// </summary>
    public float VortexStrength { get; init; }

    /// <summary>Radius of the swirl area around the center.</summary>
    public float VortexRadius { get; init; } = 300f;

    /// <summary>
    /// Seconds a puck may stay on one half before a foul gives it to the opponent, as in the
    /// real game's possession rule. Zero turns the rule off.
    /// </summary>
    public float PossessionLimitSeconds { get; init; } = 7f;

    /// <summary>If true, hits charge a boost meter; a full meter powers up one shot.</summary>
    public bool BoostEnabled { get; init; } = true;

    /// <summary>Meter gained per hit (the meter goes from 0 to 1).</summary>
    public float BoostPerHit { get; init; } = 0.12f;

    /// <summary>Extra meter for strong shots, scaled by how close the shot is to the speed limit.</summary>
    public float BoostShotBonus { get; init; } = 0.08f;

    /// <summary>
    /// How much faster than <see cref="PuckMaxSpeed"/> a boosted shot flies. The boosted puck
    /// may exceed the normal speed limit until the opponent touches it or the boost wears off.
    /// </summary>
    public float BoostSpeedMultiplier { get; init; } = 1.4f;

    /// <summary>Seconds a boosted puck keeps its extra speed if nobody touches it.</summary>
    public float BoostSeconds { get; init; } = 2.5f;

    /// <summary>Seconds the puck waits before each point starts.</summary>
    public float ServeDelaySeconds { get; init; } = 0.8f;

    /// <summary>Seconds of pause after a goal.</summary>
    public float PointPauseSeconds { get; init; } = 1.1f;
}
