using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using AirHockeyPro.Audio;
using AirHockeyPro.Core;
using AirHockeyPro.Core.Controllers;
using AirHockeyPro.Core.Events;
using AirHockeyPro.Input;
using AirHockeyPro.Rendering;
using AirHockeyPro.Settings;
using AirHockeyPro.UI;

namespace AirHockeyPro.Scenes;

/// <summary>
/// Hosts one <see cref="Match"/>: feeds it controller commands, listens to its events for
/// sound and visual feedback, and draws it. The game rules live in Core, not here.
/// </summary>
public sealed class MatchScene : Scene
{
    private const float MaxDeltaSeconds = 1f / 30f;
    private const float SetOverAutoContinueSeconds = 4f;
    private const float FinishedDelaySeconds = 1.6f;
    private const float FoulMessageSeconds = 1.6f;
    private const int TrailLength = 8;
    private const int StarCount = 140;
    private const int BulbCount = 32;
    private const float BoostBarWidth = 140f;

    private readonly MatchSetup _setup;
    private readonly EventBus _events = new();
    private readonly Match _match;
    private readonly CpuController _cpu;
    private readonly Menu _pauseMenu;
    private readonly List<IDisposable> _subscriptions = new();
    private readonly Queue<Vector2>[] _trails;
    private readonly Random _effectsRandom = new();
    private readonly Vector3[] _stars;

    private IMalletController _player = null!;
    private bool _paused;
    private float _shake;
    private float _leftFlash;
    private float _rightFlash;
    private float _finishedElapsed;
    private float _foulTimer;
    private Side _foulOffender;
    private float _time;
    private MatchWon? _result;

    /// <summary>Creates the match described by the setup.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="setup">Rules, opponent and what happens afterwards.</param>
    public MatchScene(GameServices services, MatchSetup setup)
        : base(services)
    {
        _setup = setup;
        _match = new Match(setup.Rules, Table.Default, _events);
        _cpu = new CpuController(setup.OpponentStyle, new Random());
        _stars = CreateStars(setup.Arena == ArenaStyle.Space ? StarCount : 0);
        _trails = new Queue<Vector2>[_match.Pucks.Count];
        for (var i = 0; i < _trails.Length; i++)
        {
            _trails[i] = new Queue<Vector2>();
        }

        _pauseMenu = new Menu { Top = 320f, OnBack = Resume }
            .Add(new ButtonItem(() => Text.Get("pause.resume"), Resume))
            .Add(new ButtonItem(() => Text.Get("pause.options"), () => Services.Scenes.Switch(new OptionsScene(Services, this))))
            .Add(new ButtonItem(() => Text.Get("pause.quit"), () => Services.Scenes.Switch(new MainMenuScene(Services))));
    }

    /// <inheritdoc />
    public override bool PlaysMenuMusic => _paused;

    /// <inheritdoc />
    public override void Enter()
    {
        // Re-read on every entry: the player may have changed controls in pause → options.
        _player = MalletControllerFactory.Create(Services.Settings.Control, Input);

        _subscriptions.Add(_events.Subscribe<PuckServed>(_ => Services.Audio.Play(SoundCue.Serve)));
        _subscriptions.Add(_events.Subscribe<PuckHitWall>(OnWallHit));
        _subscriptions.Add(_events.Subscribe<PuckHitMallet>(OnMalletHit));
        _subscriptions.Add(_events.Subscribe<PossessionFoul>(OnFoul));
        _subscriptions.Add(_events.Subscribe<PointScored>(OnPointScored));
        _subscriptions.Add(_events.Subscribe<SetWon>(_ => Services.Audio.Play(SoundCue.SetWon)));
        _subscriptions.Add(_events.Subscribe<MatchWon>(OnMatchWon));
        _subscriptions.Add(_events.Subscribe<BoostReady>(ready =>
        {
            if (ready.Side == Side.Left)
            {
                Services.Audio.Play(SoundCue.BoostReady);
            }
        }));
    }

    /// <inheritdoc />
    public override void Exit()
    {
        foreach (var subscription in _subscriptions)
        {
            subscription.Dispose();
        }

        _subscriptions.Clear();
        Services.SetMouseVisible(true);
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        var dt = MathF.Min(deltaSeconds, MaxDeltaSeconds);
        _time += dt;
        Services.SetMouseVisible(_paused || Services.Settings.Control != ControlScheme.Mouse);

        if (_paused)
        {
            _pauseMenu.Update(Input, Services.Audio);
            return;
        }

        if (Input.Pause || PauseButtonTapped())
        {
            Pause();
            if (_paused)
            {
                return;
            }
        }

        if (GameInfo.IsDebugBuild && _match.Phase != MatchPhase.Finished && (Input.DebugForceWin || Input.DebugForceLoss))
        {
            _match.ForceWin(Input.DebugForceWin ? Side.Left : Side.Right);
        }

        if (_match.Phase == MatchPhase.SetOver
            && (Input.Confirm || Input.LeftClicked || _match.PhaseElapsed > SetOverAutoContinueSeconds))
        {
            _match.ContinueToNextSet();
        }

        var leftCommand = _player.GetCommand(_match, Side.Left, dt);
        var rightCommand = _cpu.GetCommand(_match, Side.Right, dt);
        _match.Update(dt, leftCommand, rightCommand);

        if (_match.Phase == MatchPhase.Finished && _result is not null)
        {
            _finishedElapsed += dt;
            if (_finishedElapsed > FinishedDelaySeconds)
            {
                Services.Scenes.Switch(_setup.OnFinished(_result));
            }
        }

        UpdateEffects(dt);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        var shake = _shake > 0f
            ? new Vector2(RandomSigned() * _shake, RandomSigned() * _shake)
            : Vector2.Zero;

        DrawArena(renderer);
        DrawScore(renderer);
        TableDrawing.DrawTable(renderer, _match.Table, _match.Rules, shake);
        TableDrawing.DrawVortex(renderer, _match.Table, _match.Rules, _time, shake);
        DrawPucks(renderer, shake);
        DrawBoostGlow(renderer, Side.Left, shake);
        DrawBoostGlow(renderer, Side.Right, shake);
        TableDrawing.DrawMallet(renderer, _match.GetMallet(Side.Left), Services.PlayerColor, _leftFlash, shake);
        TableDrawing.DrawMallet(renderer, _match.GetMallet(Side.Right), renderer.Theme.Opponent, _rightFlash, shake);
        DrawPossessionWarning(renderer);
        DrawPhaseMessages(renderer);
        DrawTouchControls(renderer);

        if (GameInfo.IsDebugBuild)
        {
            renderer.DrawText(renderer.UiFont, Text.Get("debug.hint"), new Vector2(1220f, 98f), renderer.Theme.Accent * 0.7f, TextAlign.Right, 0.45f);
        }

        if (_paused)
        {
            ScreenDrawing.Dim(renderer);
            renderer.DrawText(renderer.TitleFont, Text.Get("pause.title"), new Vector2(640f, 180f), renderer.Theme.Text, TextAlign.Center, 0.8f);
            _pauseMenu.Draw(renderer);
        }
    }

    /// <summary>A "clack" whose pitch rises with the puck speed, a flash and a little shake.</summary>
    private void OnMalletHit(PuckHitMallet hit)
    {
        var intensity = Math.Clamp(hit.Speed / _match.Rules.PuckMaxSpeed, 0f, 1f);
        var pan = hit.Side == Side.Left ? -0.5f : 0.5f;
        if (hit.Boosted)
        {
            Services.Audio.Play(SoundCue.BoostShot, pan: pan);
            Shake(8f);
        }
        else
        {
            Services.Audio.Play(SoundCue.MalletHit, pitch: intensity * 0.6f - 0.2f, pan: pan);
        }

        if (hit.Side == Side.Left)
        {
            _leftFlash = 1f;
        }
        else
        {
            _rightFlash = 1f;
        }

        // Only strong shots shake the screen, so pushing the puck around stays calm.
        if (intensity > 0.6f)
        {
            Shake(2f + (intensity - 0.6f) * 10f);
        }
    }

    /// <summary>Wall bounces are quieter and lower than mallet hits.</summary>
    private void OnWallHit(PuckHitWall hit)
    {
        var intensity = Math.Clamp(hit.Speed / _match.Rules.PuckMaxSpeed, 0f, 1f);
        Services.Audio.Play(SoundCue.WallHit, pitch: intensity * 0.4f - 0.2f);
    }

    /// <summary>Buzzer and a message saying who held the puck too long.</summary>
    private void OnFoul(PossessionFoul foul)
    {
        Services.Audio.Play(SoundCue.Foul);
        _foulOffender = foul.Offender;
        _foulTimer = FoulMessageSeconds;
    }

    /// <summary>Goal sound and a stronger shake.</summary>
    private void OnPointScored(PointScored point)
    {
        if (point.Outcome == PointOutcome.Point)
        {
            Services.Audio.Play(SoundCue.Goal);
        }

        _foulTimer = 0f;
        Shake(9f);
    }

    /// <summary>Remembers the result; the scene switches after a short celebration.</summary>
    private void OnMatchWon(MatchWon result)
    {
        _result = result;
        Services.Audio.Play(SoundCue.MatchWon);
    }

    /// <summary>Starts a screen shake, unless motion effects are off.</summary>
    private void Shake(float strength)
    {
        if (Services.Settings.VisualEffects)
        {
            _shake = MathF.Max(_shake, strength);
        }
    }

    /// <summary>Opens the pause menu, unless the match is over or already paused.</summary>
    public void Pause()
    {
        if (_paused || _match.Phase == MatchPhase.Finished)
        {
            return;
        }

        _paused = true;
        _pauseMenu.Select(0);
        Services.Audio.Play(SoundCue.MenuBack);
    }

    /// <summary>True if the touch controls are on the screen.</summary>
    private bool ShowsTouchControls => Services.Settings.Control == ControlScheme.Touch || Input.UsingTouch;

    /// <summary>True on the frame a finger taps the pause button.</summary>
    private bool PauseButtonTapped()
    {
        foreach (var touch in Input.Touches)
        {
            if (touch.Started && TouchLayout.IsOnPause(touch.Position))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>The pause button and, when the finger drives the mallet, the boost button.</summary>
    private void DrawTouchControls(Renderer renderer)
    {
        if (!ShowsTouchControls)
        {
            return;
        }

        var theme = renderer.Theme;
        renderer.FillCircle(TouchLayout.Pause, TouchLayout.PauseRadius, theme.Panel);
        renderer.FillRect(TouchLayout.Pause.X - 8f, TouchLayout.Pause.Y - 9f, 6f, 18f, theme.Text);
        renderer.FillRect(TouchLayout.Pause.X + 2f, TouchLayout.Pause.Y - 9f, 6f, 18f, theme.Text);

        if (!_match.Rules.BoostEnabled || Services.Settings.Control != ControlScheme.Touch)
        {
            return;
        }

        // Faint while charging, bright when it can be used: it sits over the table.
        var ready = _match.BoostMeter(Side.Left) >= 1f || _match.IsBoostArmed(Side.Left);
        var strength = ready ? 0.75f + 0.15f * MathF.Sin(_time * 10f) : 0.18f;
        renderer.FillCircle(TouchLayout.Boost, TouchLayout.BoostRadius, theme.Accent * strength);
        renderer.DrawTextCentered(renderer.UiFont, Text.Get("match.boostArmed"), TouchLayout.Boost, ready ? theme.Background : theme.TextDim, 0.6f);
    }

    /// <summary>Leaves the pause menu.</summary>
    private void Resume() => _paused = false;

    /// <summary>Fades the flashes, shake and messages, and records the puck trails.</summary>
    private void UpdateEffects(float dt)
    {
        _shake = MathF.Max(0f, _shake - 30f * dt);
        _leftFlash = MathF.Max(0f, _leftFlash - 5f * dt);
        _rightFlash = MathF.Max(0f, _rightFlash - 5f * dt);
        _foulTimer = MathF.Max(0f, _foulTimer - dt);

        for (var i = 0; i < _trails.Length; i++)
        {
            var trail = _trails[i];
            if (_match.Phase != MatchPhase.InPlay || !Services.Settings.VisualEffects)
            {
                trail.Clear();
                continue;
            }

            trail.Enqueue(TableLayout.ToScreen(_match.Pucks[i].Position));
            while (trail.Count > TrailLength)
            {
                trail.Dequeue();
            }
        }
    }

    /// <summary>Score digits, names, set pips and the caption line above the table.</summary>
    private void DrawScore(Renderer renderer)
    {
        var score = _match.Score;
        var theme = renderer.Theme;
        var playerColor = Services.PlayerColor;
        const float digitsScale = 0.7f;

        renderer.DrawText(renderer.ScoreFont, score.Points(Side.Left).ToString(Text.Culture), new Vector2(600f, 0f), playerColor * 0.9f, TextAlign.Right, digitsScale);
        renderer.DrawText(renderer.ScoreFont, score.Points(Side.Right).ToString(Text.Culture), new Vector2(680f, 0f), theme.Opponent * 0.9f, TextAlign.Left, digitsScale);
        renderer.FillRect(634f, 42f, 12f, 4f, theme.TextDim);

        // Names are a little smaller than menu text, so long alien names never reach the score.
        renderer.DrawText(renderer.UiFont, Text.Get("match.you"), new Vector2(60f, 24f), playerColor, TextAlign.Left, 0.8f);
        renderer.DrawText(renderer.UiFont, _setup.OpponentName, new Vector2(1220f, 24f), theme.Opponent, TextAlign.Right, 0.75f);
        DrawSetPips(renderer, Side.Left, new Vector2(70f, 80f), 1f, playerColor);
        DrawSetPips(renderer, Side.Right, new Vector2(1210f, 80f), -1f, theme.Opponent);

        if (_match.Rules.BoostEnabled)
        {
            DrawBoostMeter(renderer, Side.Left, 60f, playerColor);
            DrawBoostMeter(renderer, Side.Right, 1220f - BoostBarWidth, theme.Opponent);
        }

        var maxSets = _match.Rules.SetsToWin * 2 - 1;
        var setLabel = Text.Format("match.set", Math.Min(score.CurrentSetNumber, maxSets));
        var caption = _setup.Caption is null ? setLabel : $"{_setup.Caption}  ·  {setLabel}";
        renderer.DrawText(renderer.UiFont, caption, new Vector2(640f, 95f), theme.TextDim, TextAlign.Center, 0.6f);
    }

    /// <summary>
    /// Boost bar under the set pips. Full: it pulses and, for the player, a hint shows which
    /// input arms it. Armed: "BOOST!" until the next hit.
    /// </summary>
    private void DrawBoostMeter(Renderer renderer, Side side, float x, Color color)
    {
        const float y = 100f;
        var theme = renderer.Theme;
        var meter = _match.BoostMeter(side);
        var armed = _match.IsBoostArmed(side);
        var full = meter >= 1f || armed;

        renderer.FillRect(x, y, BoostBarWidth, 8f, theme.TableLine);
        var pulse = full ? 0.75f + 0.25f * MathF.Sin(_time * 10f) : 1f;
        var fill = full ? Color.Lerp(color, theme.Accent, 0.5f) * pulse : color * 0.8f;
        renderer.FillRect(x, y, BoostBarWidth * (armed ? 1f : meter), 8f, fill);

        var label = armed ? Text.Get("match.boostArmed")
            : meter >= 1f && side == Side.Left ? Text.Format("match.boostReady", Text.Get(BoostKeyHint()))
            : null;
        if (label is not null)
        {
            var labelX = side == Side.Left ? x + BoostBarWidth + 10f : x - 10f;
            var align = side == Side.Left ? TextAlign.Left : TextAlign.Right;
            renderer.DrawText(renderer.UiFont, label, new Vector2(labelX, y - 7f), theme.Accent, align, 0.5f);
        }
    }

    /// <summary>Translation key of the input that arms the boost for the current control scheme.</summary>
    private string BoostKeyHint() => Services.Settings.Control switch
    {
        ControlScheme.Keyboard => "boost.key.keyboard",
        ControlScheme.Gamepad => "boost.key.gamepad",
        ControlScheme.Touch => "boost.key.touch",
        _ => "boost.key.mouse",
    };

    /// <summary>A pulsing ring around a mallet whose boost is armed.</summary>
    private void DrawBoostGlow(Renderer renderer, Side side, Vector2 offset)
    {
        if (!_match.IsBoostArmed(side))
        {
            return;
        }

        var mallet = _match.GetMallet(side);
        var center = TableLayout.ToScreen(mallet.Position) + offset;
        var glow = 0.45f + 0.3f * MathF.Sin(_time * 12f);
        renderer.FillCircle(center, mallet.Radius + 9f, renderer.Theme.Accent * glow);
    }

    /// <summary>One circle per set needed to win; filled for each set already won.</summary>
    private void DrawSetPips(Renderer renderer, Side side, Vector2 start, float direction, Color color)
    {
        for (var i = 0; i < _match.Rules.SetsToWin; i++)
        {
            var center = start + new Vector2(direction * i * 26f, 0f);
            var won = _match.Score.SetsWon(side) > i;
            renderer.FillCircle(center, 8f, won ? color : renderer.Theme.TableLine);
        }
    }

    /// <summary>Pucks with fading trails; they blink while waiting for the serve.</summary>
    private void DrawPucks(Renderer renderer, Vector2 offset)
    {
        var phase = _match.Phase;
        var blinkVisible = (int)(_match.PhaseElapsed * 6f) % 2 == 0;
        var visible = phase == MatchPhase.InPlay || (phase == MatchPhase.Serving && blinkVisible);
        if (!visible)
        {
            return;
        }

        for (var i = 0; i < _match.Pucks.Count; i++)
        {
            var puck = _match.Pucks[i];

            // A boosted puck glows in the accent color, so everyone sees the danger coming.
            var color = puck.IsBoosted ? renderer.Theme.Accent : renderer.Theme.Puck;
            var trail = _trails[i];
            var index = 0;
            foreach (var position in trail)
            {
                var strength = (index + 1f) / (trail.Count + 1f);
                renderer.FillCircle(position + offset, puck.Radius * strength, color * (0.2f * strength));
                index++;
            }

            TableDrawing.DrawPuck(renderer, puck, color, offset);
        }
    }

    /// <summary>
    /// Countdown on the half holding the puck for too long, so the possession foul never
    /// comes as a surprise.
    /// </summary>
    private void DrawPossessionWarning(Renderer renderer)
    {
        if (_match.Warning is not { } warning)
        {
            return;
        }

        var table = _match.Table;
        var halfCenterX = warning.Side == Side.Left ? table.Width * 0.25f : table.Width * 0.75f;
        var position = TableLayout.ToScreen(new System.Numerics.Vector2(halfCenterX, 24f));
        var seconds = (int)MathF.Ceiling(warning.SecondsLeft);
        var pulse = 0.6f + 0.4f * MathF.Sin(_time * 12f);
        renderer.DrawText(renderer.UiFont, Text.Format("match.possession", seconds), position, renderer.Theme.Accent * pulse, TextAlign.Center, 0.8f);
    }

    /// <summary>Texts that depend on the phase: set/match point, goal, foul, set summary, final result.</summary>
    private void DrawPhaseMessages(Renderer renderer)
    {
        var score = _match.Score;
        var theme = renderer.Theme;
        var tableCenter = TableLayout.ToScreen(_match.Table.Center);

        if (_foulTimer > 0f)
        {
            var who = _foulOffender == Side.Left ? Text.Get("match.you") : _setup.OpponentName;
            renderer.DrawTextCentered(renderer.UiFont, Text.Format("match.foul", who), tableCenter + new Vector2(0f, -150f), theme.Accent);
        }

        switch (_match.Phase)
        {
            case MatchPhase.Serving:
                var pressure = score.IsMatchPoint(Side.Left) || score.IsMatchPoint(Side.Right) ? "match.matchPoint"
                    : score.IsSetPoint(Side.Left) || score.IsSetPoint(Side.Right) ? "match.setPoint"
                    : null;
                if (pressure is not null)
                {
                    renderer.DrawTextCentered(renderer.UiFont, Text.Get(pressure), tableCenter + new Vector2(0f, 150f), theme.Accent);
                }

                break;

            case MatchPhase.PointScored when _match.LastScorer is { } scorer:
                var color = scorer == Side.Left ? Services.PlayerColor : theme.Opponent;
                renderer.DrawTextCentered(renderer.TitleFont, Text.Get("match.goal"), tableCenter, color);
                break;

            case MatchPhase.SetOver:
                DrawSetOverPanel(renderer);
                break;

            case MatchPhase.Finished when _result is not null:
                ScreenDrawing.Dim(renderer, 0.4f);
                var won = _result.Winner == Side.Left;
                renderer.DrawTextCentered(
                    renderer.TitleFont,
                    Text.Get(won ? "result.won" : "result.lost"),
                    renderer.Center,
                    won ? Services.PlayerColor : theme.Opponent);
                break;
        }
    }

    /// <summary>Panel with the score of the set that just ended.</summary>
    private void DrawSetOverPanel(Renderer renderer)
    {
        var last = _match.Score.CompletedSets[^1];
        var playerWon = last.Winner == Side.Left;
        var theme = renderer.Theme;

        ScreenDrawing.Dim(renderer, 0.55f);
        renderer.FillRect(340f, 250f, 600f, 260f, theme.Panel);

        var title = playerWon
            ? Text.Format("match.setWon", last.Number)
            : Text.Format("match.setLost", last.Number, _setup.OpponentName);
        renderer.DrawText(renderer.UiFont, title, new Vector2(640f, 280f), playerWon ? Services.PlayerColor : theme.Opponent, TextAlign.Center);
        renderer.DrawText(renderer.TitleFont, $"{last.LeftPoints} - {last.RightPoints}", new Vector2(640f, 330f), theme.Text, TextAlign.Center);
        renderer.DrawText(renderer.UiFont, Services.Hint("match.continue"), new Vector2(640f, 450f), theme.TextDim, TextAlign.Center, 0.75f);
    }

    /// <summary>Decoration of the arena, drawn behind everything else.</summary>
    private void DrawArena(Renderer renderer)
    {
        switch (_setup.Arena)
        {
            case ArenaStyle.Space:
                foreach (var star in _stars)
                {
                    var twinkle = 0.35f + 0.35f * MathF.Sin(_time * 1.5f + star.Z);
                    var size = star.Z > MathF.PI ? 2f : 3f;
                    renderer.FillRect(star.X, star.Y, size, size, renderer.Theme.Text * twinkle);
                }

                break;

            case ArenaStyle.Arcade:
                // Two rows of bulbs that light up in a running "chaser" pattern, like an arcade sign.
                var colors = new[] { renderer.Theme.Accent, Services.PlayerColor, renderer.Theme.Opponent };
                for (var i = 0; i < BulbCount; i++)
                {
                    var lit = ((int)(_time * 8f) + i) % 4 == 0;
                    var color = colors[i % colors.Length] * (lit ? 0.9f : 0.18f);
                    var x = 30f + i * (1220f / (BulbCount - 1));
                    renderer.FillCircle(new Vector2(x, 112f), 4f, color);
                    renderer.FillCircle(new Vector2(x, 711f), 4f, color);
                }

                break;
        }
    }

    /// <summary>Random star positions; Z holds each star's twinkle phase.</summary>
    private Vector3[] CreateStars(int count)
    {
        var stars = new Vector3[count];
        for (var i = 0; i < count; i++)
        {
            stars[i] = new Vector3(_effectsRandom.Next(0, 1280), _effectsRandom.Next(0, 720), (float)_effectsRandom.NextDouble() * MathF.PI * 2f);
        }

        return stars;
    }

    /// <summary>Random number between -1 and 1 (for the shake direction).</summary>
    private float RandomSigned() => (float)_effectsRandom.NextDouble() * 2f - 1f;
}
