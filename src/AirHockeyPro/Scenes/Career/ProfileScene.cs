using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using AirHockeyPro.Core.Career;
using AirHockeyPro.Rendering;
using AirHockeyPro.UI;

namespace AirHockeyPro.Scenes.Career;

/// <summary>Creates or edits the player's career profile: name and country.</summary>
public sealed class ProfileScene : Scene
{
    private readonly IScene _next;
    private readonly IScene _back;
    private readonly TextInputItem _nameItem;
    private readonly Menu _menu;
    private Country _country;
    private float _blinkTimer;
    private Task<string?>? _nameQuestion;

    /// <summary>Builds the form, prefilled with the current profile (if any).</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="next">Scene shown after confirming.</param>
    /// <param name="back">Scene shown when going back without saving.</param>
    public ProfileScene(GameServices services, IScene next, IScene back)
        : base(services)
    {
        _next = next;
        _back = back;

        var profile = services.Career.Profile;
        _country = profile is null ? GuessCountry() : CountryCatalog.Find(profile.CountryCode);

        // Sorted by the translated name, so the list reads alphabetically in any language.
        var countries = CountryCatalog.All.OrderBy(c => CareerText.CountryName(Text, c.Code), StringComparer.CurrentCulture).ToArray();

        _nameItem = new TextInputItem(() => Text.Get("profile.name"), profile?.Name ?? string.Empty, PlayerProfile.MaxNameLength, IsAllowed);
        _menu = new Menu { Top = 240f, Width = 760f, OnBack = () => Services.Scenes.Switch(_back), OnTextFieldTapped = AskName }
            .Add(_nameItem)
            .Add(new ChoiceItem<Country>(
                () => Text.Get("profile.country"),
                countries,
                () => _country,
                country => _country = country,
                country => CareerText.CountryName(Text, country.Code)))
            .Add(new ButtonItem(() => Text.Get("profile.confirm"), Confirm));
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        Services.Backdrop.Update(deltaSeconds);

        if (_nameQuestion is not null)
        {
            // The on-screen keyboard covers the game: wait for its answer.
            ReadNameAnswer();
            return;
        }

        _menu.Update(Input, Services.Audio);

        _blinkTimer += deltaSeconds;
        _nameItem.ShowCursor = _menu.Selected == _nameItem && (int)(_blinkTimer * 2f) % 2 == 0;
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer);
        ScreenDrawing.DrawTitle(renderer, Text.Get("profile.title"), 100f);
        _menu.Draw(renderer);
        renderer.DrawText(renderer.UiFont, Services.Hint("profile.help"), new Vector2(640f, 450f), renderer.Theme.TextDim, TextAlign.Center, 0.8f);
        ScreenDrawing.DrawFooter(renderer, Services.Hint("menu.hint"));
    }

    /// <summary>Opens the on-screen keyboard, on systems that have one.</summary>
    private void AskName() =>
        _nameQuestion = Services.Platform.AskTextAsync(Text.Get("profile.name"), _nameItem.Text);

    /// <summary>Takes the answer of the on-screen keyboard once it arrives.</summary>
    private void ReadNameAnswer()
    {
        if (_nameQuestion is not { IsCompleted: true } question)
        {
            return;
        }

        _nameQuestion = null;

        // Null: cancelled. A failed question changes nothing either.
        if (question.IsCompletedSuccessfully && question.Result is { } name)
        {
            _nameItem.Replace(name);
        }
    }

    /// <summary>Only characters the font can draw (Latin-1), and no leading spaces.</summary>
    private bool IsAllowed(char character) =>
        character is >= ' ' and <= '~' or >= ' ' and <= 'ÿ'
        && !(character == ' ' && _nameItem.Text.Length == 0);

    /// <summary>Saves the profile. Changing country restarts the stage in progress, since rivals depend on it.</summary>
    private void Confirm()
    {
        var name = _nameItem.Text.Trim();
        if (name.Length == 0)
        {
            name = Text.Get("profile.defaultName");
        }

        var career = Services.Career;
        if (career.Profile is not null && career.Profile.CountryCode != _country.Code)
        {
            career.CurrentRun = null;
        }

        career.Profile = new PlayerProfile(name, _country.Code);
        Services.SaveCareer();
        Services.Scenes.Switch(_next);
    }

    /// <summary>Uses the operating system region as the initial country, when it is in the list.</summary>
    private static Country GuessCountry()
    {
        try
        {
            var region = RegionInfo.CurrentRegion.TwoLetterISORegionName;
            return CountryCatalog.Exists(region) ? CountryCatalog.Find(region) : CountryCatalog.Fallback;
        }
        catch (ArgumentException)
        {
            return CountryCatalog.Fallback;
        }
    }
}
