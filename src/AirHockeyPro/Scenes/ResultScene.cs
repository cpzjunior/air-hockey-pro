using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using AirHockeyPro.Core;
using AirHockeyPro.Core.Career;
using AirHockeyPro.Core.Events;
using AirHockeyPro.Rendering;
using AirHockeyPro.UI;

namespace AirHockeyPro.Scenes;

/// <summary>A button of the result screen: translation key and the scene it leads to.</summary>
/// <param name="LabelKey">Translation key of the label.</param>
/// <param name="Next">Builds the scene to show.</param>
public sealed record ResultAction(string LabelKey, Func<IScene> Next);

/// <summary>Career information shown under the score: what the rival said and the reputation earned.</summary>
/// <param name="Quote">The rival's line after the match (already translated).</param>
/// <param name="Reputation">Reputation earned, item by item.</param>
/// <param name="TotalReputation">Reputation after the match.</param>
/// <param name="RankBefore">Rank before the match, to announce a promotion.</param>
public sealed record CareerResult(string Quote, ReputationGain Reputation, int TotalReputation, CareerRank RankBefore);

/// <summary>Shows who won and the score of every set, then offers the given actions.</summary>
public sealed class ResultScene : Scene
{
    private readonly MatchWon _result;
    private readonly string _opponentName;
    private readonly CareerResult? _career;
    private readonly Menu _menu;

    /// <summary>Creates the result screen.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="result">Outcome of the match.</param>
    /// <param name="opponentName">Name of the opponent.</param>
    /// <param name="actions">Buttons to offer (e.g. rematch, main menu, continue).</param>
    /// <param name="career">Career details, or null for a quick match.</param>
    public ResultScene(GameServices services, MatchWon result, string opponentName, IReadOnlyList<ResultAction> actions, CareerResult? career = null)
        : base(services)
    {
        _result = result;
        _opponentName = opponentName;
        _career = career;
        var firstAction = actions[0];
        _menu = new Menu { Top = career is null ? 480f : 540f, OnBack = () => Services.Scenes.Switch(firstAction.Next()) };

        foreach (var action in actions)
        {
            _menu.Add(new ButtonItem(() => Text.Get(action.LabelKey), () => Services.Scenes.Switch(action.Next())));
        }
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        Services.Backdrop.Update(deltaSeconds);
        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        var theme = renderer.Theme;

        var won = _result.Winner == Side.Left;
        renderer.DrawText(
            renderer.TitleFont,
            Text.Get(won ? "result.won" : "result.lost"),
            new Vector2(640f, 60f),
            won ? Services.PlayerColor : theme.Opponent,
            TextAlign.Center);

        renderer.DrawText(renderer.UiFont, $"{Text.Get("match.you")}  vs  {_opponentName}", new Vector2(640f, 150f), theme.TextDim, TextAlign.Center);

        var y = 200f;
        foreach (var set in _result.Sets)
        {
            var line = Text.Format("result.setLine", set.Number, set.LeftPoints, set.RightPoints);
            var color = set.Winner == Side.Left ? Services.PlayerColor : theme.Opponent;
            renderer.DrawText(renderer.UiFont, line, new Vector2(640f, y), color, TextAlign.Center, 0.9f);
            y += 38f;
        }

        if (_career is not null)
        {
            DrawCareer(renderer, _career, MathF.Max(y + 10f, 330f));
        }

        _menu.Draw(renderer);
    }

    /// <summary>The rival's quote, the reputation earned and, if it happened, the new rank.</summary>
    private void DrawCareer(Renderer renderer, CareerResult career, float top)
    {
        var theme = renderer.Theme;
        var quote = $"\"{career.Quote}\" - {_opponentName}";
        var height = renderer.DrawWrapped(renderer.UiFont, quote, 640f, top, 980f, theme.Text, 0.75f);

        var gain = career.Reputation;
        var parts = new List<string>();
        if (gain.Victory > 0)
        {
            parts.Add(Text.Format("reputation.victory", gain.Victory));
        }

        if (gain.CleanSets > 0)
        {
            parts.Add(Text.Format("reputation.cleanSets", gain.CleanSets));
        }

        if (gain.Title > 0)
        {
            parts.Add(Text.Format("reputation.title", gain.Title));
        }

        if (gain.Effort > 0)
        {
            parts.Add(Text.Format("reputation.effort", gain.Effort));
        }

        var line = Text.Format("reputation.gained", gain.Total, career.TotalReputation);
        var lineY = top + height + 14f;
        renderer.DrawText(renderer.UiFont, line, new Vector2(640f, lineY), theme.Accent, TextAlign.Center, 0.85f);
        renderer.DrawText(renderer.UiFont, string.Join("  ·  ", parts), new Vector2(640f, lineY + 32f), theme.TextDim, TextAlign.Center, 0.65f);

        var rank = Reputation.RankOf(career.TotalReputation);
        if (rank != career.RankBefore)
        {
            renderer.DrawText(renderer.UiFont, Text.Format("reputation.promoted", Text.Get($"rank.{rank}")), new Vector2(640f, lineY + 60f), Services.PlayerColor, TextAlign.Center, 0.8f);
        }
    }
}
