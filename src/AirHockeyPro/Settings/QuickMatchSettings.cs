using System;
using AirHockeyPro.Core;
using AirHockeyPro.Core.Controllers;

namespace AirHockeyPro.Settings;

/// <summary>Size options shared by goals and mallets.</summary>
public enum SizeOption
{
    /// <summary>Smaller than standard.</summary>
    Small,

    /// <summary>Standard size.</summary>
    Medium,

    /// <summary>Bigger than standard.</summary>
    Large,
}

/// <summary>Top speed of the puck.</summary>
public enum PuckSpeed
{
    /// <summary>Slower puck: more time to react.</summary>
    Slow,

    /// <summary>Standard speed.</summary>
    Normal,

    /// <summary>Faster puck: pure reflexes.</summary>
    Fast,
}

/// <summary>Skill of the quick match opponent.</summary>
public enum CpuDifficulty
{
    /// <summary>See <see cref="CpuProfile.Rookie"/>.</summary>
    Rookie,

    /// <summary>See <see cref="CpuProfile.Challenger"/>.</summary>
    Challenger,

    /// <summary>See <see cref="CpuProfile.Master"/>.</summary>
    Master,
}

/// <summary>
/// Choices of the quick match screen. They only affect quick matches: career stages have
/// fixed rules, otherwise the career could be trivialized.
/// </summary>
public sealed class QuickMatchSettings
{
    /// <summary>Smallest allowed value of <see cref="PointsPerSet"/>.</summary>
    public const int MinPointsPerSet = 3;

    /// <summary>Largest allowed value of <see cref="PointsPerSet"/>.</summary>
    public const int MaxPointsPerSet = 11;

    /// <summary>Goals needed to win a set.</summary>
    public int PointsPerSet { get; set; } = 5;

    /// <summary>Sets needed to win (1 = single set, 2 = best of 3, 3 = best of 5).</summary>
    public int SetsToWin { get; set; } = 2;

    /// <summary>If true, sets need a two-goal lead.</summary>
    public bool WinByTwo { get; set; }

    /// <summary>Width of the goal openings.</summary>
    public SizeOption GoalSize { get; set; } = SizeOption.Medium;

    /// <summary>Size of both mallets.</summary>
    public SizeOption MalletSize { get; set; } = SizeOption.Medium;

    /// <summary>Top speed of the puck.</summary>
    public PuckSpeed PuckSpeed { get; set; } = PuckSpeed.Normal;

    /// <summary>Opponent skill.</summary>
    public CpuDifficulty Difficulty { get; set; } = CpuDifficulty.Challenger;

    /// <summary>Charged boost on or off.</summary>
    public bool Boost { get; set; } = true;

    /// <summary>The seven-second possession rule on or off.</summary>
    public bool PossessionRule { get; set; } = true;

    /// <summary>Special rule (small goals, two pucks, vortex...).</summary>
    public TableModifier Modifier { get; set; } = TableModifier.None;

    /// <summary>Turns the menu choices into the numbers the match understands.</summary>
    public MatchRules ToRules()
    {
        var defaults = MatchRules.Default;
        var rules = defaults with
        {
            PointsPerSet = PointsPerSet,
            SetsToWin = SetsToWin,
            WinByTwo = WinByTwo,
            GoalWidth = GoalSize switch
            {
                SizeOption.Small => 140f,
                SizeOption.Large => 240f,
                _ => defaults.GoalWidth,
            },
            MalletRadius = MalletSize switch
            {
                SizeOption.Small => 26f,
                SizeOption.Large => 40f,
                _ => defaults.MalletRadius,
            },
            PuckMaxSpeed = PuckSpeed switch
            {
                PuckSpeed.Slow => 1150f,
                PuckSpeed.Fast => 1850f,
                _ => defaults.PuckMaxSpeed,
            },
            PossessionLimitSeconds = PossessionRule ? defaults.PossessionLimitSeconds : 0f,
            BoostEnabled = Boost,
        };

        return TableModifiers.Apply(rules, Modifier);
    }

    /// <summary>The CPU personality for the chosen difficulty.</summary>
    public CpuProfile ToCpuProfile() => Difficulty switch
    {
        CpuDifficulty.Rookie => CpuProfile.Rookie,
        CpuDifficulty.Master => CpuProfile.Master,
        _ => CpuProfile.Challenger,
    };

    /// <summary>Brings every value back into its valid range.</summary>
    public void Sanitize()
    {
        PointsPerSet = Math.Clamp(PointsPerSet, MinPointsPerSet, MaxPointsPerSet);
        SetsToWin = Math.Clamp(SetsToWin, 1, 3);
        GoalSize = Enum.IsDefined(GoalSize) ? GoalSize : SizeOption.Medium;
        MalletSize = Enum.IsDefined(MalletSize) ? MalletSize : SizeOption.Medium;
        PuckSpeed = Enum.IsDefined(PuckSpeed) ? PuckSpeed : PuckSpeed.Normal;
        Difficulty = Enum.IsDefined(Difficulty) ? Difficulty : CpuDifficulty.Challenger;
        Modifier = Enum.IsDefined(Modifier) ? Modifier : TableModifier.None;
    }
}
