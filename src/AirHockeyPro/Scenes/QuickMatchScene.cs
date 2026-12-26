using System;
using AirHockeyPro.Core;
using AirHockeyPro.Rendering;
using AirHockeyPro.Settings;
using AirHockeyPro.UI;

namespace AirHockeyPro.Scenes;

/// <summary>
/// Lets the player customize a single match against the CPU. The choices are remembered
/// (saved in the settings) for next time.
/// </summary>
public sealed class QuickMatchScene : Scene
{
    private static readonly bool[] OnOff = { false, true };
    private static readonly int[] SetOptions = { 1, 2, 3 };

    private readonly IScene _returnTo;
    private readonly Menu _menu;
    private readonly MenuItem _winByTwoItem;
    private readonly MenuItem _possessionItem;
    private readonly MenuItem _boostItem;
    private readonly MenuItem _modifierItem;

    /// <summary>Builds the setup menu.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="returnTo">Scene to go back to.</param>
    public QuickMatchScene(GameServices services, IScene returnTo)
        : base(services)
    {
        _returnTo = returnTo;
        var quick = services.Settings.QuickMatch;

        _winByTwoItem = Choice("quick.winByTwo", OnOff, () => quick.WinByTwo, v => quick.WinByTwo = v, OnOffText);
        _boostItem = Choice("quick.boost", OnOff, () => quick.Boost, v => quick.Boost = v, OnOffText);
        _possessionItem = Choice("quick.possession", OnOff, () => quick.PossessionRule, v => quick.PossessionRule = v, OnOffText);
        _modifierItem = Choice("quick.modifier", Enum.GetValues<TableModifier>(), () => quick.Modifier, v => quick.Modifier = v,
            v => Text.Get($"modifier.{v}"));

        _menu = new Menu { Top = 92f, Width = 820f, RowHeight = 40f, TextScale = 0.88f, OnBack = GoBack }
            .Add(new ButtonItem(() => Text.Get("quick.start"), Start))
            .Add(new SliderItem(
                () => Text.Get("quick.pointsPerSet"),
                () => quick.PointsPerSet,
                v => Change(() => quick.PointsPerSet = v),
                step: 1,
                min: QuickMatchSettings.MinPointsPerSet,
                max: QuickMatchSettings.MaxPointsPerSet,
                format: v => v.ToString(Text.Culture)))
            .Add(Choice("quick.sets", SetOptions, () => quick.SetsToWin, v => quick.SetsToWin = v, FormatSets))
            .Add(_winByTwoItem)
            .Add(Choice("quick.goalSize", Enum.GetValues<SizeOption>(), () => quick.GoalSize, v => quick.GoalSize = v,
                v => Text.Get($"size.{v}")))
            .Add(Choice("quick.malletSize", Enum.GetValues<SizeOption>(), () => quick.MalletSize, v => quick.MalletSize = v,
                v => Text.Get($"size.{v}")))
            .Add(Choice("quick.puckSpeed", Enum.GetValues<PuckSpeed>(), () => quick.PuckSpeed, v => quick.PuckSpeed = v,
                v => Text.Get($"speed.{v}")))
            .Add(Choice("quick.difficulty", Enum.GetValues<CpuDifficulty>(), () => quick.Difficulty, v => quick.Difficulty = v,
                v => Text.Get($"difficulty.{v}")))
            .Add(_boostItem)
            .Add(_possessionItem)
            .Add(_modifierItem)
            .Add(new ButtonItem(() => Text.Get("quick.back"), GoBack));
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
        ScreenDrawing.DrawTitle(renderer, Text.Get("quick.title"), 14f);
        _menu.Draw(renderer);

        var help = _menu.Selected == _winByTwoItem ? Text.Get("quick.winByTwo.help")
            : _menu.Selected == _possessionItem ? Text.Get("quick.possession.help")
            : _menu.Selected == _boostItem ? Text.Get("quick.boost.help")
            : _menu.Selected == _modifierItem ? Text.Get($"modifier.{Services.Settings.QuickMatch.Modifier}.help")
            : null;
        if (help is not null)
        {
            renderer.DrawWrapped(renderer.UiFont, help, 640f, 604f, 1160f, renderer.Theme.TextDim, 0.7f);
        }

        ScreenDrawing.DrawFooter(renderer, Services.Hint("menu.hint"));
    }

    /// <summary>Shortcut for a choice row that saves the settings after every change.</summary>
    private ChoiceItem<T> Choice<T>(string labelKey, T[] options, Func<T> get, Action<T> set, Func<T, string> format) =>
        new(() => Text.Get(labelKey), options, get, value => Change(() => set(value)), format);

    /// <summary>Applies a change and saves, so the choices survive a restart.</summary>
    private void Change(Action apply)
    {
        apply();
        Services.SaveSettings();
    }

    /// <summary>"On" or "Off" in the current language.</summary>
    private string OnOffText(bool value) => Text.Get(value ? "options.on" : "options.off");

    /// <summary>"Single set", "Best of 3", "Best of 5".</summary>
    private string FormatSets(int setsToWin) =>
        setsToWin == 1 ? Text.Get("quick.sets.single") : Text.Format("quick.sets.bestOf", setsToWin * 2 - 1);

    /// <summary>Starts the match; afterwards the result screen offers a rematch with the same setup.</summary>
    private void Start()
    {
        var quick = Services.Settings.QuickMatch;
        MatchSetup? setup = null;
        setup = new MatchSetup(
            quick.ToRules(),
            Text.Get("match.cpu"),
            quick.ToCpuProfile(),
            quick.Modifier == TableModifier.None ? null : Text.Get($"modifier.{quick.Modifier}"),
            result => new ResultScene(Services, result, Text.Get("match.cpu"), new[]
            {
                new ResultAction("result.rematch", () => new MatchScene(Services, setup!)),
                new ResultAction("quick.title", () => this),
                new ResultAction("result.menu", () => new MainMenuScene(Services)),
            }),
            quick.Modifier is TableModifier.Vortex or TableModifier.Chaos ? ArenaStyle.Space : ArenaStyle.Classic);

        Services.Scenes.Switch(new MatchScene(Services, setup));
    }

    /// <summary>Returns to the main menu.</summary>
    private void GoBack() => Services.Scenes.Switch(_returnTo);
}
