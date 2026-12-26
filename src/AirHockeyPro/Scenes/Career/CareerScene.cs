using System;
using Microsoft.Xna.Framework;
using AirHockeyPro.Core.Career;
using AirHockeyPro.Rendering;
using AirHockeyPro.UI;

namespace AirHockeyPro.Scenes.Career;

/// <summary>
/// Career hub: profile, rank and reputation, and the list of stages (locked, open, in
/// progress or won). Opening a stage for the first time shows its chapter.
/// </summary>
public sealed class CareerScene : Scene
{
    private readonly IScene _back;
    private readonly Menu _menu;
    private readonly Menu _confirmResetMenu;
    private readonly CareerStage[] _stages = Enum.GetValues<CareerStage>();
    private bool _confirmingReset;

    /// <summary>Builds one row per stage plus profile, reset and back.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="back">Scene shown when going back.</param>
    public CareerScene(GameServices services, IScene back)
        : base(services)
    {
        _back = back;
        var career = services.Career;
        _menu = new Menu { Top = 200f, Width = 860f, RowHeight = 46f, TextScale = 0.9f, OnBack = () => Services.Scenes.Switch(_back) };

        foreach (var stage in _stages)
        {
            _menu.Add(new ButtonItem(
                () => CareerText.StageName(Text, stage),
                () => OpenStage(stage),
                () => StatusText(stage),
                () => career.IsUnlocked(stage)));
        }

        _menu.Add(new ButtonItem(() => Text.Get("career.editProfile"), () => Services.Scenes.Switch(new ProfileScene(Services, this, this))))
             .Add(new ButtonItem(() => Text.Get("career.reset"), AskToReset))
             .Add(new ButtonItem(() => Text.Get("career.back"), () => Services.Scenes.Switch(_back)));

        // Destructive action: a second menu asks for confirmation, with "Cancel" selected by default.
        _confirmResetMenu = new Menu { Top = 400f, Width = 520f, OnBack = CancelReset }
            .Add(new ButtonItem(() => Text.Get("career.resetNo"), CancelReset))
            .Add(new ButtonItem(() => Text.Get("career.resetYes"), ConfirmReset));
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        Services.Backdrop.Update(deltaSeconds);
        if (_confirmingReset)
        {
            _confirmResetMenu.Update(Input, Services.Audio);
            return;
        }

        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        ScreenDrawing.DrawTitle(renderer, Text.Get("career.title"), 30f);

        var career = Services.Career;
        if (career.Profile is { } profile)
        {
            var line = $"{profile.Name}  ·  {CareerText.CountryName(Text, profile.CountryCode)}";
            renderer.DrawText(renderer.UiFont, line, new Vector2(640f, 105f), Services.PlayerColor, TextAlign.Center);
        }

        renderer.DrawText(renderer.UiFont, ReputationLine(career), new Vector2(640f, 145f), renderer.Theme.Accent, TextAlign.Center, 0.8f);

        _menu.Draw(renderer);

        if (_menu.SelectedIndex < _stages.Length)
        {
            var stage = _stages[_menu.SelectedIndex];
            var description = career.IsUnlocked(stage)
                ? Text.Get($"stage.{stage}.description")
                : CareerText.LockReason(Text, career, stage);
            renderer.DrawWrapped(renderer.UiFont, description, 640f, 588f, 1160f, renderer.Theme.TextDim, 0.7f);
        }

        ScreenDrawing.DrawFooter(renderer, Services.Hint("menu.hint"));

        if (_confirmingReset)
        {
            DrawResetConfirmation(renderer);
        }
    }

    /// <summary>"Arcade Hero · 85 reputation (next rank at 150)".</summary>
    private string ReputationLine(CareerProgress career)
    {
        var rank = CareerText.RankName(Text, career.Rank);
        var line = Text.Format("career.reputation", rank, career.Reputation);
        return Reputation.NextRankAt(career.Reputation) is { } next
            ? $"{line}  ·  {Text.Format("career.nextRank", next)}"
            : line;
    }

    /// <summary>Dims the screen and shows the confirmation question over it.</summary>
    private void DrawResetConfirmation(Renderer renderer)
    {
        ScreenDrawing.Dim(renderer, 0.7f);
        renderer.FillRect(240f, 260f, 800f, 270f, renderer.Theme.Panel);
        renderer.DrawText(renderer.UiFont, Text.Get("career.reset"), new Vector2(640f, 285f), renderer.Theme.Accent, TextAlign.Center);
        renderer.DrawWrapped(renderer.UiFont, Text.Get("career.resetConfirm"), 640f, 330f, 740f, renderer.Theme.Text, 0.75f);
        _confirmResetMenu.Draw(renderer);
    }

    /// <summary>Opens the confirmation, with "Cancel" highlighted.</summary>
    private void AskToReset()
    {
        _confirmResetMenu.Select(0);
        _confirmingReset = true;
    }

    /// <summary>Closes the confirmation without changing anything.</summary>
    private void CancelReset() => _confirmingReset = false;

    /// <summary>Erases reputation, titles and progress, saves, and closes the confirmation.</summary>
    private void ConfirmReset()
    {
        Services.Career.ResetProgress();
        Services.SaveCareer();
        _confirmingReset = false;
        _menu.Select(0);
    }

    /// <summary>Right-hand text of a stage row.</summary>
    private string? StatusText(CareerStage stage)
    {
        var career = Services.Career;
        if (!career.IsUnlocked(stage))
        {
            return Text.Get("career.locked");
        }

        if (career.CurrentRun?.Stage == stage)
        {
            return Text.Get("career.inProgress");
        }

        return career.HasTitle(stage) ? Text.Get("career.titleWon") : string.Empty;
    }

    /// <summary>Resumes or draws the bracket of a stage; the first time, its chapter comes first.</summary>
    private void OpenStage(CareerStage stage)
    {
        var bracket = Services.Career.OpenStage(stage, GameServices.NewSeed());
        var showChapter = Services.Career.MarkChapterSeen(stage);
        Services.SaveCareer();

        var bracketScene = new BracketScene(Services, bracket, this);
        Services.Scenes.Switch(showChapter ? new ChapterScene(Services, stage, bracketScene) : bracketScene);
    }
}
