using System;
using Microsoft.Xna.Framework;
using AirHockeyPro.Core;
using AirHockeyPro.Core.Career;
using AirHockeyPro.Rendering;
using AirHockeyPro.UI;

namespace AirHockeyPro.Scenes.Career;

/// <summary>
/// Shows the bracket of a stage and drives it: play the next match, retry after an
/// elimination, or move on to the next stage after winning.
/// </summary>
public sealed class BracketScene : Scene
{
    private const float SlotHeight = 34f;
    private const float EntrantSpacing = 40f;
    private const float TextScale = 0.68f;
    private static readonly float[] ColumnX = { 40f, 380f, 700f };
    private static readonly float[] ColumnWidth = { 300f, 280f, 260f };
    private const float ChampionX = 1000f;
    private const float ChampionWidth = 240f;

    private readonly Bracket _bracket;
    private readonly IScene _careerScene;
    private Menu _menu = new();

    /// <summary>Creates the screen for a bracket.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="bracket">The bracket to show and play.</param>
    /// <param name="careerScene">Career hub, shown when going back.</param>
    public BracketScene(GameServices services, Bracket bracket, IScene careerScene)
        : base(services)
    {
        _bracket = bracket;
        _careerScene = careerScene;
    }

    /// <summary>The menu depends on the bracket status, which changes after every match.</summary>
    public override void Enter() => _menu = BuildMenu();

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        Services.Backdrop.Update(deltaSeconds);
        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        renderer.DrawText(
            renderer.TitleFont,
            CareerText.StageName(Text, _bracket.Stage.Stage),
            new Vector2(640f, 22f),
            renderer.Theme.Text,
            TextAlign.Center,
            0.6f);

        for (var round = 0; round < _bracket.RoundCount; round++)
        {
            DrawRoundHeader(renderer, round);
            DrawRound(renderer, round);
        }

        DrawChampion(renderer);
        renderer.DrawText(renderer.UiFont, StatusLine(), new Vector2(640f, 520f), renderer.Theme.Accent, TextAlign.Center, 0.85f);
        _menu.Draw(renderer);
    }

    /// <summary>Options that make sense for the current status.</summary>
    private Menu BuildMenu()
    {
        var menu = new Menu { Top = 565f, Width = 640f, RowHeight = 50f, OnBack = GoBack };

        switch (_bracket.Status)
        {
            case BracketStatus.InProgress:
                var round = CareerText.RoundName(Text, _bracket.KindOf(_bracket.CurrentRound));
                menu.Add(new ButtonItem(() => Text.Format("bracket.play", round), PlayNextMatch));
                break;

            case BracketStatus.Eliminated:
                menu.Add(new ButtonItem(() => Text.Get("bracket.retry"), Retry));
                break;

            case BracketStatus.Champion when NextStage() is { } next && Services.Career.IsUnlocked(next):
                menu.Add(new ButtonItem(() => Text.Get("bracket.nextStage"), OpenNextStage));
                break;
        }

        menu.Add(new ButtonItem(() => Text.Get("bracket.back"), GoBack));
        return menu;
    }

    /// <summary>One sentence about where the player stands.</summary>
    private string StatusLine()
    {
        switch (_bracket.Status)
        {
            case BracketStatus.Eliminated:
                // CurrentRound is the round in which the player lost.
                return Text.Format("bracket.eliminated", CareerText.RoundName(Text, _bracket.KindOf(_bracket.CurrentRound)));

            case BracketStatus.Champion:
                return Text.Format("bracket.champion", CareerText.StageName(Text, _bracket.Stage.Stage));

            default:
                var opponent = _bracket.PlayerMatch!.Opponent;
                var line = Text.Format("bracket.next", CareerText.WithOrigin(opponent));
                var modifier = opponent.Rival?.Modifier ?? TableModifier.None;
                return modifier == TableModifier.None
                    ? line
                    : $"{line}  ·  {Text.Format("bracket.rule", CareerText.ModifierName(Text, modifier))}";
        }
    }

    /// <summary>"Quarterfinal", "Semifinal", "Final" above each column.</summary>
    private void DrawRoundHeader(Renderer renderer, int round)
    {
        var name = CareerText.RoundName(Text, _bracket.KindOf(round));
        renderer.DrawText(renderer.UiFont, name, new Vector2(ColumnX[round], 80f), renderer.Theme.TextDim, TextAlign.Left, 0.6f);
    }

    /// <summary>Draws every match of a round, or empty slots if the round has not started.</summary>
    private void DrawRound(Renderer renderer, int round)
    {
        var matchCount = 4 >> round;
        for (var i = 0; i < matchCount; i++)
        {
            var top = MatchTop(round, i);
            var match = round < _bracket.Rounds.Count ? _bracket.Rounds[round][i] : null;

            DrawSlot(renderer, round, top, match?.First, match);
            DrawSlot(renderer, round, top + EntrantSpacing, match?.Second, match);

            if (match is not null && match.HasPlayer && match == _bracket.PlayerMatch)
            {
                var frame = new Rectangle((int)ColumnX[round] - 4, (int)top - 4, (int)ColumnWidth[round] + 8, (int)(EntrantSpacing + SlotHeight) + 8);
                renderer.DrawRectOutline(frame, renderer.Theme.Accent);
            }
        }
    }

    /// <summary>One name box: player in their color, winners bright, losers faded.</summary>
    private void DrawSlot(Renderer renderer, int round, float top, Entrant? entrant, BracketMatch? match)
    {
        var theme = renderer.Theme;
        var x = ColumnX[round];
        var width = ColumnWidth[round];
        renderer.FillRect(x, top, width, SlotHeight, theme.Panel);

        if (entrant is null)
        {
            renderer.DrawText(renderer.UiFont, "?", new Vector2(x + 10f, top + 4f), theme.TextDim, TextAlign.Left, TextScale);
            return;
        }

        var lost = match?.Winner is not null && match.Winner != entrant;
        var color = entrant.IsPlayer ? Services.PlayerColor : theme.Text;
        if (lost)
        {
            color = theme.TextDim * 0.7f;
        }

        renderer.DrawText(renderer.UiFont, entrant.Name, new Vector2(x + 10f, top + 4f), color, TextAlign.Left, TextScale);
        if (!entrant.Rival?.IsAlien ?? true)
        {
            renderer.DrawText(renderer.UiFont, entrant.Origin, new Vector2(x + width - 10f, top + 4f), theme.TextDim, TextAlign.Right, TextScale);
        }
    }

    /// <summary>The box to the right of the final: the champion's name, once there is one.</summary>
    private void DrawChampion(Renderer renderer)
    {
        var theme = renderer.Theme;
        var top = MatchTop(2, 0) + EntrantSpacing / 2f;
        renderer.FillRect(ChampionX, top, ChampionWidth, SlotHeight, theme.Panel);
        renderer.DrawRectOutline(new Rectangle((int)ChampionX, (int)top, (int)ChampionWidth, (int)SlotHeight), theme.Accent * 0.6f);

        var finalRound = _bracket.Rounds.Count == _bracket.RoundCount ? _bracket.Rounds[^1][0] : null;
        var champion = finalRound?.Winner;
        var text = champion?.Name ?? "?";
        var color = champion is null ? theme.TextDim : champion.IsPlayer ? Services.PlayerColor : theme.Text;
        renderer.DrawText(renderer.UiFont, text, new Vector2(ChampionX + ChampionWidth / 2f, top + 4f), color, TextAlign.Center, TextScale);
    }

    /// <summary>
    /// Y of the top slot of a match. Each round's matches sit halfway between the two matches
    /// that feed them, which draws the classic bracket shape.
    /// </summary>
    private static float MatchTop(int round, int index)
    {
        const float firstTop = 110f;
        const float firstSpacing = 100f;
        var factor = 1 << round;
        return firstTop + (factor - 1) * firstSpacing / 2f + index * firstSpacing * factor;
    }

    /// <summary>The stage after this one, or null after the last.</summary>
    private CareerStage? NextStage() => CareerText.Next(_bracket.Stage.Stage);

    /// <summary>
    /// Shows the face-off and then the match; when it ends, records the result (bracket,
    /// reputation, titles) and shows what happened.
    /// </summary>
    private void PlayNextMatch()
    {
        var match = _bracket.PlayerMatch;
        if (match?.Opponent.Rival is not { } rival)
        {
            return;
        }

        var stage = _bracket.Stage.Stage;
        var round = CareerText.RoundName(Text, _bracket.KindOf(_bracket.CurrentRound));
        var caption = rival.Modifier == TableModifier.None
            ? round
            : $"{round}  ·  {CareerText.ModifierName(Text, rival.Modifier)}";
        var opponentName = CareerText.WithOrigin(match.Opponent);
        var recorded = false;
        CareerResult? careerResult = null;

        var setup = new MatchSetup(
            _bracket.Stage.RulesAgainst(rival),
            opponentName,
            rival.Style,
            caption,
            result =>
            {
                // Guard: the result must be recorded exactly once.
                if (!recorded)
                {
                    recorded = true;
                    var career = Services.Career;
                    var rankBefore = career.Rank;
                    var gain = career.RecordMatch(_bracket, result);
                    Services.SaveCareer();
                    var quote = CareerText.AfterLine(Text, rival, result.Winner == Side.Left);
                    careerResult = new CareerResult(quote, gain, career.Reputation, rankBefore);
                }

                // After the final, the trophy ceremony comes before the bracket.
                return new ResultScene(
                    Services,
                    result,
                    opponentName,
                    new[]
                    {
                        new ResultAction("result.continue", () => _bracket.Status == BracketStatus.Champion
                            ? new ChampionScene(Services, stage, _careerScene)
                            : this),
                    },
                    careerResult);
            },
            ArenaFor(stage));

        Services.Scenes.Switch(new VersusScene(Services, rival, round, new MatchScene(Services, setup), this));
    }

    /// <summary>Decoration of each stage's arena.</summary>
    private static ArenaStyle ArenaFor(CareerStage stage) => stage switch
    {
        CareerStage.Playcenter => ArenaStyle.Arcade,
        CareerStage.SecretTournament => ArenaStyle.Space,
        _ => ArenaStyle.Classic,
    };

    /// <summary>After an elimination: draws a new bracket for the same stage.</summary>
    private void Retry()
    {
        var bracket = Services.Career.OpenStage(_bracket.Stage.Stage, GameServices.NewSeed());
        Services.SaveCareer();
        Services.Scenes.Switch(new BracketScene(Services, bracket, _careerScene));
    }

    /// <summary>After a title: opens the next stage (its chapter first, the first time).</summary>
    private void OpenNextStage()
    {
        if (NextStage() is not { } next)
        {
            return;
        }

        var bracket = Services.Career.OpenStage(next, GameServices.NewSeed());
        var showChapter = Services.Career.MarkChapterSeen(next);
        Services.SaveCareer();
        var bracketScene = new BracketScene(Services, bracket, _careerScene);
        Services.Scenes.Switch(showChapter ? new ChapterScene(Services, next, bracketScene) : bracketScene);
    }

    /// <summary>Returns to the career hub.</summary>
    private void GoBack() => Services.Scenes.Switch(_careerScene);
}
