using System;
using Microsoft.Xna.Framework;
using AirHockeyPro.Rendering;

namespace AirHockeyPro.Scenes;

/// <summary>Dim "attract mode" table behind the menus, with a puck gliding and bouncing.</summary>
public sealed class Backdrop
{
    private const float PuckRadius = 14f;
    private readonly Rectangle _area;
    private Vector2 _puck;
    private Vector2 _velocity = new(300f, 190f);

    /// <summary>Creates the backdrop for a screen size.</summary>
    /// <param name="width">Virtual screen width.</param>
    /// <param name="height">Virtual screen height.</param>
    public Backdrop(int width, int height)
    {
        _area = new Rectangle(40, 40, width - 80, height - 80);
        _puck = new Vector2(width * 0.3f, height * 0.6f);
    }

    /// <summary>Moves the decorative puck.</summary>
    /// <param name="deltaSeconds">Frame duration.</param>
    public void Update(float deltaSeconds)
    {
        _puck += _velocity * deltaSeconds;

        if (_puck.X < _area.Left + PuckRadius || _puck.X > _area.Right - PuckRadius)
        {
            _velocity.X = -_velocity.X;
            _puck.X = Math.Clamp(_puck.X, _area.Left + PuckRadius, _area.Right - PuckRadius);
        }

        if (_puck.Y < _area.Top + PuckRadius || _puck.Y > _area.Bottom - PuckRadius)
        {
            _velocity.Y = -_velocity.Y;
            _puck.Y = Math.Clamp(_puck.Y, _area.Top + PuckRadius, _area.Bottom - PuckRadius);
        }
    }

    /// <summary>Draws the faded table outline, its markings and the puck.</summary>
    /// <param name="renderer">Where to draw.</param>
    public void Draw(Renderer renderer)
    {
        var line = renderer.Theme.TableLine * 0.35f;
        renderer.DrawRectOutline(_area, line, 3);
        renderer.FillRect(_area.Center.X - 2f, _area.Top, 4f, _area.Height, line);
        renderer.FillCircle(new Vector2(_area.Center.X, _area.Center.Y), 74f, line);
        renderer.FillCircle(new Vector2(_area.Center.X, _area.Center.Y), 70f, renderer.Theme.Background);
        renderer.FillCircle(_puck, PuckRadius, renderer.Theme.Puck * 0.15f);
    }
}

/// <summary>Drawing helpers shared by every screen.</summary>
public static class ScreenDrawing
{
    /// <summary>Darkens everything drawn so far, for overlays and pause screens.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="amount">0 (no change) to 1 (black).</param>
    public static void Dim(Renderer renderer, float amount = 0.65f) =>
        renderer.FillRect(0f, 0f, renderer.Width, renderer.Height, Color.Black * amount);

    /// <summary>Screen title in the standard position.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="title">Text of the title.</param>
    /// <param name="y">Top of the title.</param>
    public static void DrawTitle(Renderer renderer, string title, float y = 60f) =>
        renderer.DrawText(renderer.TitleFont, title, new Vector2(renderer.Width / 2f, y), renderer.Theme.Text, TextAlign.Center, 0.8f);

    /// <summary>Small dim text centered near the bottom of the screen (hints, help).</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="text">Text to draw.</param>
    /// <param name="y">Top of the text.</param>
    public static void DrawFooter(Renderer renderer, string text, float y = 665f) =>
        renderer.DrawText(renderer.UiFont, text, new Vector2(renderer.Width / 2f, y), renderer.Theme.TextDim, TextAlign.Center, 0.7f);
}
