using System;
using Microsoft.Xna.Framework;
using AirHockeyPro.Settings;

namespace AirHockeyPro.Rendering;

/// <summary>
/// Every color the game uses. Scenes ask the <see cref="Renderer"/> for its current theme
/// instead of hard-coding colors, so switching themes is instant.
/// </summary>
/// <param name="Background">Screen background.</param>
/// <param name="Panel">Boxes drawn over everything else (set summary, bracket slots).</param>
/// <param name="TableLine">Markings on the table and other quiet decorations.</param>
/// <param name="Text">Main text.</param>
/// <param name="TextDim">Secondary text (hints, losers in the bracket).</param>
/// <param name="Accent">Highlights: selected menu row, warnings, titles.</param>
/// <param name="Opponent">The CPU mallet and its texts.</param>
/// <param name="Puck">The puck.</param>
/// <param name="Surface">The playing surface of the table.</param>
/// <param name="Rail">The walls around the table.</param>
public sealed record Theme(
    Color Background,
    Color Panel,
    Color TableLine,
    Color Text,
    Color TextDim,
    Color Accent,
    Color Opponent,
    Color Puck,
    Color Surface,
    Color Rail);

/// <summary>The available themes, indexed by <see cref="ThemeId"/>.</summary>
public static class ThemeCatalog
{
    /// <summary>Returns the colors of a theme.</summary>
    /// <param name="id">Which theme.</param>
    public static Theme Get(ThemeId id) => id switch
    {
        ThemeId.RetroGreen => new Theme(
            new Color(6, 18, 10), new Color(14, 34, 20), new Color(40, 90, 52), new Color(170, 255, 170),
            new Color(90, 150, 100), new Color(220, 255, 120), new Color(255, 150, 90), new Color(200, 255, 200),
            new Color(12, 30, 17), new Color(60, 120, 72)),
        ThemeId.Sunset => new Theme(
            new Color(38, 16, 46), new Color(56, 26, 66), new Color(110, 64, 120), new Color(255, 232, 220),
            new Color(190, 150, 170), new Color(255, 176, 84), new Color(255, 92, 122), new Color(255, 240, 230),
            new Color(52, 24, 62), new Color(150, 84, 150)),
        ThemeId.Paper => new Theme(
            new Color(238, 233, 220), new Color(250, 247, 238), new Color(196, 186, 166), new Color(40, 40, 48),
            new Color(118, 110, 100), new Color(214, 90, 36), new Color(196, 44, 72), new Color(40, 40, 48),
            new Color(250, 248, 242), new Color(150, 140, 122)),
        _ => new Theme(
            new Color(11, 15, 26), new Color(20, 27, 45), new Color(48, 62, 92), new Color(230, 236, 245),
            new Color(128, 142, 170), new Color(255, 206, 84), new Color(255, 107, 129), Color.White,
            new Color(17, 24, 40), new Color(70, 88, 124)),
    };
}

/// <summary>Colors of the player's mallet, indexed by <see cref="MalletColor"/>.</summary>
public static class MalletColors
{
    /// <summary>Returns the color of an option.</summary>
    /// <param name="color">Which option.</param>
    public static Color Get(MalletColor color) => color switch
    {
        MalletColor.Cyan => new Color(72, 200, 240),
        MalletColor.Lime => new Color(110, 210, 90),
        MalletColor.Gold => new Color(240, 190, 60),
        MalletColor.Violet => new Color(160, 120, 255),
        MalletColor.Orange => new Color(255, 140, 50),
        MalletColor.Pink => new Color(255, 110, 200),
        _ => throw new ArgumentOutOfRangeException(nameof(color), color, "Unknown mallet color."),
    };
}
