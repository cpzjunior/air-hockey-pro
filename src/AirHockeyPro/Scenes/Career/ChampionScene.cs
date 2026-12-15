using System;
using Microsoft.Xna.Framework;
using AirHockeyPro.Audio;
using AirHockeyPro.Core.Career;
using AirHockeyPro.Rendering;
using AirHockeyPro.UI;

namespace AirHockeyPro.Scenes.Career;

/// <summary>
/// Trophy ceremony after winning a stage: a trophy, falling confetti and the chapter's
/// epilogue. Offers the next stage when the reputation already opens it.
/// </summary>
public sealed class ChampionScene : Scene
{
    private const int ConfettiCount = 90;
    private static readonly Color Gold = new(250, 196, 60);

    private readonly CareerStage _stage;
    private readonly CareerStage? _nextStage;
    private readonly IScene _careerScene;
    private readonly Menu _menu;
    private readonly Confetto[] _confetti = new Confetto[ConfettiCount];
    private readonly Random _random = new();
    private float _time;

    /// <summary>One piece of confetti.</summary>
    private struct Confetto
    {
        public Vector2 Position;
        public float FallSpeed;
        public float SwayPhase;
        public Color Color;
    }

    /// <summary>Prepares the ceremony.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="stage">Stage that was just won.</param>
    /// <param name="careerScene">Career hub, used by the next bracket's "back" button.</param>
    public ChampionScene(GameServices services, CareerStage stage, IScene careerScene)
        : base(services)
    {
        _stage = stage;
        _careerScene = careerScene;
        _nextStage = CareerText.Next(stage);

        _menu = new Menu { Top = 580f, Width = 700f, RowHeight = 46f, OnBack = () => Services.Scenes.Switch(_careerScene) };
        if (_nextStage is { } next && services.Career.IsUnlocked(next))
        {
            // Short label on purpose: long stage names would overflow the button.
            _menu.Add(new ButtonItem(() => Text.Get("champion.continue"), ContinueToNextStage));
        }

        _menu.Add(new ButtonItem(() => Text.Get("champion.career"), () => Services.Scenes.Switch(_careerScene)));

        for (var i = 0; i < _confetti.Length; i++)
        {
            _confetti[i] = NewConfetto(randomHeight: true);
        }
    }

    /// <summary>A short fanfare when the ceremony starts.</summary>
    public override void Enter() => Services.Audio.Play(SoundCue.SetWon);

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        _time += deltaSeconds;
        _menu.Update(Input, Services.Audio);

        if (!Services.Settings.VisualEffects)
        {
            return;
        }

        for (var i = 0; i < _confetti.Length; i++)
        {
            _confetti[i].Position.Y += _confetti[i].FallSpeed * deltaSeconds;
            if (_confetti[i].Position.Y > 730f)
            {
                _confetti[i] = NewConfetto(randomHeight: false);
            }
        }
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        var theme = renderer.Theme;

        if (Services.Settings.VisualEffects)
        {
            DrawConfetti(renderer);
        }

        renderer.DrawText(renderer.TitleFont, Text.Get("champion.title"), new Vector2(640f, 14f), Gold, TextAlign.Center, 0.85f);
        DrawTrophy(renderer, new Vector2(640f, 110f));

        var stageLine = Text.Format("bracket.champion", CareerText.StageName(Text, _stage));
        var name = Services.Career.Profile?.Name ?? string.Empty;
        renderer.DrawText(renderer.UiFont, $"{name}  ·  {stageLine}", new Vector2(640f, 350f), theme.Accent, TextAlign.Center, 0.85f);

        // The chapter's epilogue: where the story goes next.
        var height = renderer.DrawWrapped(renderer.UiFont, Text.Get($"epilogue.{_stage}"), 640f, 395f, 960f, theme.Text, 0.75f);

        var message = _nextStage switch
        {
            null => Text.Get("champion.final"),
            { } next when Services.Career.IsUnlocked(next) => Text.Format("bracket.unlocked", CareerText.StageName(Text, next)),
            { } next => $"{CareerText.StageName(Text, next)}: {CareerText.LockReason(Text, Services.Career, next)}",
        };
        renderer.DrawText(renderer.UiFont, message, new Vector2(640f, 405f + height), Services.PlayerColor, TextAlign.Center, 0.75f);

        _menu.Draw(renderer);
    }

    /// <summary>
    /// A trophy built only from rectangles and circles: handles, cup, stem and base.
    /// Order matters: later shapes are drawn on top of earlier ones.
    /// </summary>
    private void DrawTrophy(Renderer renderer, Vector2 top)
    {
        var background = renderer.Theme.Background;
        var cx = top.X;
        var y = top.Y;

        // Gentle floating motion.
        y += MathF.Sin(_time * 2f) * 4f;

        // Handles: a gold ring on each side (gold disc with a background-colored hole).
        foreach (var side in new[] { -1f, 1f })
        {
            var handle = new Vector2(cx + side * 72f, y + 48f);
            renderer.FillCircle(handle, 30f, Gold);
            renderer.FillCircle(handle, 17f, background);
        }

        // Cup: a rectangle with a half circle underneath, plus the rim.
        renderer.FillRect(cx - 62f, y, 124f, 70f, Gold);
        renderer.FillCircle(new Vector2(cx, y + 68f), 62f, Gold);
        renderer.FillRect(cx - 74f, y - 10f, 148f, 14f, Gold);

        // Highlight, so it looks shiny.
        renderer.FillRect(cx - 40f, y + 12f, 10f, 70f, Color.White * 0.35f);

        // Stem and two-step base.
        renderer.FillRect(cx - 12f, y + 126f, 24f, 46f, Gold);
        renderer.FillRect(cx - 52f, y + 172f, 104f, 16f, Gold);
        renderer.FillRect(cx - 68f, y + 188f, 136f, 20f, Gold * 0.8f);
    }

    /// <summary>Small rectangles swaying left and right as they fall.</summary>
    private void DrawConfetti(Renderer renderer)
    {
        foreach (var piece in _confetti)
        {
            var sway = MathF.Sin(_time * 3f + piece.SwayPhase) * 12f;
            renderer.FillRect(piece.Position.X + sway, piece.Position.Y, 6f, 10f, piece.Color);
        }
    }

    /// <summary>Creates a piece of confetti above the screen (or anywhere, for the first frame).</summary>
    private Confetto NewConfetto(bool randomHeight)
    {
        var colors = new[] { Gold, Services.PlayerColor, Services.Renderer.Theme.Opponent, Services.Renderer.Theme.Accent, Color.White };
        return new Confetto
        {
            Position = new Vector2(_random.Next(0, 1280), randomHeight ? _random.Next(-720, 720) : _random.Next(-60, -10)),
            FallSpeed = 60f + (float)_random.NextDouble() * 90f,
            SwayPhase = (float)_random.NextDouble() * MathF.PI * 2f,
            Color = colors[_random.Next(colors.Length)] * 0.85f,
        };
    }

    /// <summary>Opens the bracket of the stage just unlocked (its chapter first, the first time).</summary>
    private void ContinueToNextStage()
    {
        if (_nextStage is not { } next)
        {
            return;
        }

        var bracket = Services.Career.OpenStage(next, GameServices.NewSeed());
        var showChapter = Services.Career.MarkChapterSeen(next);
        Services.SaveCareer();
        var bracketScene = new BracketScene(Services, bracket, _careerScene);
        Services.Scenes.Switch(showChapter ? new ChapterScene(Services, next, bracketScene) : bracketScene);
    }
}
