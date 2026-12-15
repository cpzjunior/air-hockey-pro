using System;
using Microsoft.Xna.Framework;
using AirHockeyPro.Core;
using AirHockeyPro.Rendering;

namespace AirHockeyPro.Scenes;

/// <summary>
/// Draws the table, mallets and pucks from simple shapes. Everything is in table coordinates
/// converted by <see cref="TableLayout"/>, plus an offset used by the screen shake.
/// </summary>
public static class TableDrawing
{
    private const float AirHoleSpacing = 40f;
    private const float FaceoffRadius = 80f;
    private const float CreaseRadius = 110f;
    private const float LineThickness = 4f;

    /// <summary>
    /// Rails, surface, air holes and markings: center line, faceoff circle, goal creases and
    /// the goal openings (whose size depends on the rules).
    /// </summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="table">Table size.</param>
    /// <param name="rules">Rules (goal width).</param>
    /// <param name="offset">Displacement (screen shake).</param>
    public static void DrawTable(Renderer renderer, Table table, MatchRules rules, Vector2 offset)
    {
        var theme = renderer.Theme;
        var origin = TableLayout.Origin + offset;
        const float rail = TableLayout.RailThickness;
        var center = origin + new Vector2(table.CenterX, table.CenterY);

        renderer.FillRect(origin.X - rail, origin.Y - rail, table.Width + rail * 2f, table.Height + rail * 2f, theme.Rail);
        renderer.FillRect(origin.X, origin.Y, table.Width, table.Height, theme.Surface);

        // Faceoff circle as a ring: a line-colored disc with a surface-colored disc on top.
        renderer.FillCircle(center, FaceoffRadius, theme.TableLine);
        renderer.FillCircle(center, FaceoffRadius - LineThickness, theme.Surface);

        // Goal creases: half rings in front of each goal.
        var leftGoal = origin + new Vector2(0f, table.CenterY);
        var rightGoal = origin + new Vector2(table.Width, table.CenterY);
        renderer.FillHalfCircle(leftGoal, CreaseRadius, theme.TableLine, rightHalf: true);
        renderer.FillHalfCircle(leftGoal, CreaseRadius - LineThickness, theme.Surface, rightHalf: true);
        renderer.FillHalfCircle(rightGoal, CreaseRadius, theme.TableLine, rightHalf: false);
        renderer.FillHalfCircle(rightGoal, CreaseRadius - LineThickness, theme.Surface, rightHalf: false);

        // The tiny holes the air comes out of: what makes it an air hockey table.
        var hole = theme.TableLine * 0.45f;
        for (var x = AirHoleSpacing / 2f; x < table.Width; x += AirHoleSpacing)
        {
            for (var y = AirHoleSpacing / 2f; y < table.Height; y += AirHoleSpacing)
            {
                renderer.FillRect(origin.X + x - 1f, origin.Y + y - 1f, 2f, 2f, hole);
            }
        }

        renderer.FillRect(center.X - LineThickness / 2f, origin.Y, LineThickness, table.Height, theme.TableLine);
        renderer.FillCircle(center, 6f, theme.TableLine);

        // Goal openings: dark slots cut into the end rails.
        var goalTop = center.Y - rules.GoalWidth / 2f;
        var slot = Color.Black * 0.85f;
        renderer.FillRect(origin.X - rail, goalTop, rail, rules.GoalWidth, slot);
        renderer.FillRect(origin.X + table.Width, goalTop, rail, rules.GoalWidth, slot);
    }

    /// <summary>
    /// The swirl of the vortex modifier: dots spiraling around the center, turning slowly in
    /// the same direction as the force.
    /// </summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="table">Table size.</param>
    /// <param name="rules">Rules (vortex radius).</param>
    /// <param name="time">Seconds since the match started (animates the spiral).</param>
    /// <param name="offset">Displacement (screen shake).</param>
    public static void DrawVortex(Renderer renderer, Table table, MatchRules rules, float time, Vector2 offset)
    {
        if (rules.VortexStrength <= 0f)
        {
            return;
        }

        var center = TableLayout.Origin + offset + new Vector2(table.CenterX, table.CenterY);
        const int arms = 3;
        const int dotsPerArm = 14;
        for (var arm = 0; arm < arms; arm++)
        {
            for (var i = 1; i <= dotsPerArm; i++)
            {
                var t = i / (float)dotsPerArm;
                var angle = arm * MathF.Tau / arms + t * 3.2f - time * 1.6f;
                var radius = t * rules.VortexRadius * 0.9f;
                var position = center + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * radius;
                renderer.FillCircle(position, 2f + 3f * (1f - t), renderer.Theme.Accent * (0.35f * (1f - t) + 0.08f));
            }
        }
    }

    /// <summary>A mallet: shadow, base, darker ring and a lighter knob on top.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="mallet">The mallet.</param>
    /// <param name="color">Its color.</param>
    /// <param name="flash">0 to 1: how white it flashes right after a hit.</param>
    /// <param name="offset">Displacement (screen shake).</param>
    public static void DrawMallet(Renderer renderer, Mallet mallet, Color color, float flash, Vector2 offset)
    {
        var center = TableLayout.ToScreen(mallet.Position) + offset;
        var radius = mallet.Radius;
        var tint = Color.Lerp(color, Color.White, flash * 0.6f);

        renderer.FillCircle(center + new Vector2(4f, 5f), radius, Color.Black * 0.3f);
        renderer.FillCircle(center, radius, tint);
        renderer.FillCircle(center, radius * 0.78f, Color.Lerp(tint, Color.Black, 0.28f));
        renderer.FillCircle(center, radius * 0.42f, Color.Lerp(tint, Color.White, 0.35f));
    }

    /// <summary>A puck: shadow, disc and an inner ring.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="puck">The puck.</param>
    /// <param name="color">Its color.</param>
    /// <param name="offset">Displacement (screen shake).</param>
    public static void DrawPuck(Renderer renderer, Puck puck, Color color, Vector2 offset)
    {
        var center = TableLayout.ToScreen(puck.Position) + offset;
        var radius = puck.Radius;

        renderer.FillCircle(center + new Vector2(3f, 4f), radius, Color.Black * 0.3f);
        renderer.FillCircle(center, radius, color);
        renderer.FillCircle(center, radius * 0.7f, Color.Lerp(color, Color.Black, 0.18f));
        renderer.FillCircle(center, radius * 0.55f, color);
    }
}
