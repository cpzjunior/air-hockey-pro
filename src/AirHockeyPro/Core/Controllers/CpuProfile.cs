using System;

namespace AirHockeyPro.Core.Controllers;

/// <summary>
/// Personality of a CPU opponent. Mixing these values creates rivals with different styles:
/// a cautious wall, a reckless striker, a trickster who banks shots off the walls...
/// </summary>
/// <param name="Id">Identifier, useful for logs and tests.</param>
/// <param name="ReactionTime">Seconds between decisions (also the delay before reacting to a new situation).</param>
/// <param name="SpeedScale">Fraction of the mallet's max speed the CPU uses.</param>
/// <param name="AimError">Random error, in table units, of where it blocks and where it aims.</param>
/// <param name="PredictsBounces">If true, blocks where the puck will arrive after wall bounces; otherwise follows the puck.</param>
/// <param name="Aggression">0 to 1: how readily it attacks a puck on its half instead of waiting.</param>
/// <param name="BankShots">0 to 1: how often it aims at a wall so the puck bounces into the goal.</param>
/// <param name="GuardDistance">How far in front of its goal it waits when defending.</param>
/// <param name="UsesBoost">If true, arms its boost when the meter is full and it is about to strike.</param>
public sealed record CpuProfile(
    string Id,
    float ReactionTime,
    float SpeedScale,
    float AimError,
    bool PredictsBounces,
    float Aggression,
    float BankShots = 0f,
    float GuardDistance = 110f,
    bool UsesBoost = true)
{
    /// <summary>Beginner: slow, imprecise, rarely attacks, never boosts. Meant to be beaten by first-time players.</summary>
    public static CpuProfile Rookie { get; } = new("rookie", 0.34f, 0.42f, 70f, false, 0.35f, UsesBoost: false);

    /// <summary>Intermediate: predicts bounces and attacks loose pucks.</summary>
    public static CpuProfile Challenger { get; } = new("challenger", 0.20f, 0.65f, 40f, true, 0.6f, 0.15f);

    /// <summary>Expert: quick, precise and aggressive, with bank shots.</summary>
    public static CpuProfile Master { get; } = new("master", 0.11f, 0.85f, 22f, true, 0.85f, 0.35f);

    /// <summary>
    /// A rough 1-100 strength estimate, used to decide matches between two CPUs in a
    /// career bracket without simulating them.
    /// </summary>
    public int Rating
    {
        get
        {
            var score = (0.4f - ReactionTime) * 120f
                + SpeedScale * 50f
                + (80f - AimError) * 0.6f
                + (PredictsBounces ? 8f : 0f)
                + Aggression * 10f
                + BankShots * 6f;
            // The raw score goes from about 0 (weakest arcade player) to 145 (strongest alien);
            // map it to 1-100 so ratings never saturate and always keep the order.
            return Math.Clamp((int)MathF.Round((score + 5f) / 155f * 100f), 1, 100);
        }
    }
}
