using System;
using AirHockeyPro.Core;
using AirHockeyPro.Core.Controllers;
using AirHockeyPro.Core.Events;

namespace AirHockeyPro.Scenes;

/// <summary>Decoration around the table: it tells the player where in the story they are.</summary>
public enum ArenaStyle
{
    /// <summary>Plain background.</summary>
    Classic,

    /// <summary>Blinking arcade bulbs, for the mall's playcenter.</summary>
    Arcade,

    /// <summary>Twinkling stars, for the secret tournament.</summary>
    Space,
}

/// <summary>
/// Everything a <see cref="MatchScene"/> needs to know: rules, who the opponent is and what
/// happens afterwards. Quick matches and career matches differ only in this object.
/// </summary>
/// <param name="Rules">Rules of the match.</param>
/// <param name="OpponentName">Name shown on the scoreboard.</param>
/// <param name="OpponentStyle">How the CPU plays.</param>
/// <param name="Caption">Optional line under the score (e.g. "Semifinal · Small goals").</param>
/// <param name="OnFinished">Builds the scene to show when the match ends.</param>
/// <param name="Arena">Decoration around the table.</param>
public sealed record MatchSetup(
    MatchRules Rules,
    string OpponentName,
    CpuProfile OpponentStyle,
    string? Caption,
    Func<MatchWon, IScene> OnFinished,
    ArenaStyle Arena = ArenaStyle.Classic);
