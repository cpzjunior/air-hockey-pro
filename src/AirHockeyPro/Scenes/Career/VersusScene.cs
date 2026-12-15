using Microsoft.Xna.Framework;
using AirHockeyPro.Core;
using AirHockeyPro.Core.Career;
using AirHockeyPro.Rendering;
using AirHockeyPro.UI;

namespace AirHockeyPro.Scenes.Career;

/// <summary>
/// The face-off before a career match: who the rival is, how they play, the special rule of
/// their table and what they have to say. Champions get a gold frame.
/// </summary>
public sealed class VersusScene : Scene
{
    private static readonly Color Gold = new(250, 196, 60);

    private readonly Rival _rival;
    private readonly string _roundName;
    private readonly string _introKey;
    private readonly Menu _menu;
    private float _time;

    /// <summary>Creates the face-off screen.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="rival">The opponent.</param>
    /// <param name="roundName">Translated name of the round.</param>
    /// <param name="match">Scene of the match itself.</param>
    /// <param name="back">Scene shown when going back (the bracket).</param>
    public VersusScene(GameServices services, Rival rival, string roundName, IScene match, IScene back)
        : base(services)
    {
        _rival = rival;
        _roundName = roundName;

        // Drawn once: picking in Draw would show a different line every frame.
        _introKey = CareerText.PickIntroKey(rival);
        _menu = new Menu { Top = 560f, Width = 520f, RowHeight = 50f, OnBack = () => Services.Scenes.Switch(back) }
            .Add(new ButtonItem(() => Text.Get("versus.play"), () => Services.Scenes.Switch(match)))
            .Add(new ButtonItem(() => Text.Get("bracket.back"), () => Services.Scenes.Switch(back)));
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        _time += deltaSeconds;
        Services.Backdrop.Update(deltaSeconds);
        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        var theme = renderer.Theme;
        var profile = Services.Career.Profile;

        renderer.DrawText(renderer.UiFont, _roundName, new Vector2(640f, 30f), theme.TextDim, TextAlign.Center, 0.8f);

        // Player on the left, rival on the right, "VS" in between.
        DrawCard(renderer, new Rectangle(80, 90, 440, 220), profile?.Name ?? Text.Get("match.you"),
            profile is null ? string.Empty : CareerText.CountryName(Text, profile.CountryCode), Services.PlayerColor, null);
        var frame = _rival.IsBoss ? Gold : (Color?)null;
        DrawCard(renderer, new Rectangle(760, 90, 440, 220), _rival.Name, CareerText.OriginName(Text, _rival), theme.Opponent, frame);

        var pulse = 1f + 0.06f * System.MathF.Sin(_time * 4f);
        renderer.DrawTextCentered(renderer.TitleFont, "VS", new Vector2(640f, 200f), theme.Accent, pulse);

        var style = Text.Get($"persona.{_rival.Persona}");
        var details = _rival.Modifier == TableModifier.None
            ? style
            : $"{style}  ·  {Text.Format("bracket.rule", CareerText.ModifierName(Text, _rival.Modifier))}";
        if (_rival.IsBoss)
        {
            details = $"{Text.Get("versus.champion")}  ·  {details}";
        }

        renderer.DrawText(renderer.UiFont, details, new Vector2(640f, 340f), _rival.IsBoss ? Gold : theme.Text, TextAlign.Center, 0.8f);

        var quote = $"\"{Text.Get(_introKey)}\"";
        renderer.DrawWrapped(renderer.UiFont, quote, 640f, 400f, 940f, theme.Text, 0.85f);

        if (_rival.Modifier != TableModifier.None)
        {
            ScreenDrawing.DrawFooter(renderer, Text.Get($"modifier.{_rival.Modifier}.help"), 520f);
        }

        _menu.Draw(renderer);
    }

    /// <summary>A name card: a mallet in the side's color, the name and where they come from.</summary>
    private static void DrawCard(Renderer renderer, Rectangle area, string name, string origin, Color color, Color? frame)
    {
        renderer.FillRect(area, renderer.Theme.Panel);
        renderer.DrawRectOutline(area, frame ?? color * 0.5f, frame is null ? 2 : 4);

        var mallet = new Vector2(area.Center.X, area.Y + 70f);
        renderer.FillCircle(mallet, 38f, color);
        renderer.FillCircle(mallet, 29f, Color.Lerp(color, Color.Black, 0.28f));
        renderer.FillCircle(mallet, 16f, Color.Lerp(color, Color.White, 0.35f));

        renderer.DrawText(renderer.UiFont, name, new Vector2(area.Center.X, area.Y + 125f), color, TextAlign.Center);
        renderer.DrawText(renderer.UiFont, origin, new Vector2(area.Center.X, area.Y + 168f), renderer.Theme.TextDim, TextAlign.Center, 0.75f);
    }
}
