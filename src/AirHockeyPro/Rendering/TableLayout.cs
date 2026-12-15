using Microsoft.Xna.Framework;
using AirHockeyPro.Core;
using NVector2 = System.Numerics.Vector2;

namespace AirHockeyPro.Rendering;

/// <summary>
/// Where the table sits on the 1280x720 virtual screen. Core works in table units with the
/// origin at the table's top-left corner; this is the single place that converts between
/// table coordinates and screen coordinates.
/// </summary>
public static class TableLayout
{
    /// <summary>Screen position of the table's top-left corner (room above it for the scoreboard).</summary>
    public static readonly Vector2 Origin = new(60f, 130f);

    /// <summary>Thickness of the rails drawn around the table.</summary>
    public const float RailThickness = 10f;

    /// <summary>Converts a table position to the screen.</summary>
    /// <param name="tablePoint">Point in table units.</param>
    public static Vector2 ToScreen(NVector2 tablePoint) => new(Origin.X + tablePoint.X, Origin.Y + tablePoint.Y);

    /// <summary>Converts a screen position (e.g. the mouse) to the table.</summary>
    /// <param name="screenPoint">Point on the virtual screen.</param>
    public static NVector2 ToTable(Vector2 screenPoint) => new(screenPoint.X - Origin.X, screenPoint.Y - Origin.Y);

    /// <summary>Screen area covered by a table.</summary>
    /// <param name="table">The table.</param>
    public static Rectangle Bounds(Table table) =>
        new((int)Origin.X, (int)Origin.Y, (int)table.Width, (int)table.Height);
}
