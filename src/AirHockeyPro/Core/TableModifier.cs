using System;

namespace AirHockeyPro.Core;

/// <summary>
/// Special rules that change how a match feels. Used by quick matches, by underground house
/// rules and by the alien rivals of the secret tournament.
/// </summary>
public enum TableModifier
{
    /// <summary>Official rules.</summary>
    None,

    /// <summary>Narrow goals: scoring needs precision.</summary>
    SmallGoals,

    /// <summary>A bigger, heavier puck: it slows down sooner and bounces less off the mallets.</summary>
    HeavyPuck,

    /// <summary>Almost no friction and livelier walls: the puck never slows down.</summary>
    Slippery,

    /// <summary>Two pucks at once.</summary>
    TwoPucks,

    /// <summary>A swirl at the center of the table bends every shot that crosses it.</summary>
    Vortex,

    /// <summary>Two pucks, swirl and slippery table together: the final boss's table.</summary>
    Chaos,
}

/// <summary>Turns a <see cref="TableModifier"/> into concrete <see cref="MatchRules"/> values.</summary>
public static class TableModifiers
{
    /// <summary>Swirl strength used by <see cref="TableModifier.Vortex"/> and <see cref="TableModifier.Chaos"/>.</summary>
    public const float VortexStrength = 900f;

    /// <summary>Returns a copy of the rules with the modifier applied.</summary>
    /// <param name="rules">Base rules.</param>
    /// <param name="modifier">Modifier to apply.</param>
    public static MatchRules Apply(MatchRules rules, TableModifier modifier) => modifier switch
    {
        TableModifier.None => rules,
        TableModifier.SmallGoals => rules with { GoalWidth = rules.GoalWidth * 0.7f },
        TableModifier.HeavyPuck => rules with
        {
            PuckRadius = rules.PuckRadius * 1.3f,
            PuckFriction = rules.PuckFriction * 1.5f,
            MalletRestitution = 0.7f,
        },
        TableModifier.Slippery => Slippery(rules),
        TableModifier.TwoPucks => rules with { PuckCount = 2 },
        TableModifier.Vortex => rules with { VortexStrength = VortexStrength },
        TableModifier.Chaos => Slippery(rules) with { PuckCount = 2, VortexStrength = VortexStrength },
        _ => throw new ArgumentOutOfRangeException(nameof(modifier), modifier, "Unknown modifier."),
    };

    /// <summary>Near-zero friction, livelier walls and a higher speed limit.</summary>
    private static MatchRules Slippery(MatchRules rules) => rules with
    {
        PuckFriction = 0.02f,
        WallRestitution = 0.97f,
        PuckMaxSpeed = rules.PuckMaxSpeed + 250f,
    };
}
