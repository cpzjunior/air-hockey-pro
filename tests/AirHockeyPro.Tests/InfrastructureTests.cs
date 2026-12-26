using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AirHockeyPro.Audio;
using AirHockeyPro.Core;
using AirHockeyPro.Core.Events;
using AirHockeyPro.Core.Career;
using AirHockeyPro.Localization;
using AirHockeyPro.Settings;
using Xunit;

namespace AirHockeyPro.Tests;

public class EventBusTests
{
    private sealed record Ping(int Value);

    [Fact]
    public void Subscribers_receive_events_until_disposed()
    {
        var bus = new EventBus();
        var received = new List<int>();
        var subscription = bus.Subscribe<Ping>(ping => received.Add(ping.Value));

        bus.Publish(new Ping(1));
        subscription.Dispose();
        bus.Publish(new Ping(2));

        Assert.Equal(new[] { 1 }, received);
    }

    [Fact]
    public void Publishing_without_subscribers_is_a_no_op()
    {
        new EventBus().Publish(new Ping(1));
    }
}

public class LocalizationTests
{
    private static string LangFile(string code) => Path.Combine(AppContext.BaseDirectory, "Lang", $"{code}.json");

    private static IReadOnlyDictionary<string, string> Table(string code)
    {
        using var stream = File.OpenRead(LangFile(code));
        return Localizer.ParseTable(stream);
    }

    private static Localizer LoadLocalizer(string code) =>
        Localizer.Load(language => File.OpenRead(LangFile(language)), code);

    /// <summary>The sprite fonts contain Basic Latin and Latin-1 only (see Content/Fonts/*.spritefont).</summary>
    private static bool IsSupportedByFont(char character) =>
        character is >= ' ' and <= '~' or >= ' ' and <= 'ÿ';

    [Fact]
    public void Every_language_has_exactly_the_same_keys_as_english()
    {
        var englishKeys = Table(LanguageCatalog.English.Code).Keys.OrderBy(k => k).ToArray();

        foreach (var language in LanguageCatalog.All)
        {
            Assert.Equal(englishKeys, Table(language.Code).Keys.OrderBy(k => k).ToArray());
        }
    }

    [Fact]
    public void Every_country_has_a_name_in_every_language()
    {
        foreach (var language in LanguageCatalog.All)
        {
            var table = Table(language.Code);
            foreach (var country in CountryCatalog.All)
            {
                Assert.True(table.ContainsKey($"country.{country.Code}"), $"{language.Code} lacks country.{country.Code}");
            }
        }
    }

    [Fact]
    public void Every_key_built_from_game_data_exists()
    {
        // Many keys are built at runtime from enum names (e.g. $"stage.{stage}"), so a typo or
        // a new enum value would only show up as [missing.key] on screen. This test lists them all.
        var keys = new List<string>();
        foreach (var stage in Enum.GetValues<CareerStage>())
        {
            keys.AddRange(new[] { $"stage.{stage}", $"stage.{stage}.description", $"chapter.{stage}.title", $"chapter.{stage}.text", $"epilogue.{stage}" });
        }

        foreach (var persona in Enum.GetValues<RivalPersona>())
        {
            keys.Add($"persona.{persona}");

            // Four lines per moment, so rivals rarely repeat themselves (see CareerText.LinesPerMoment).
            for (var i = 0; i < 4; i++)
            {
                keys.AddRange(new[] { $"line.{persona}.intro.{i}", $"line.{persona}.win.{i}", $"line.{persona}.lose.{i}" });
            }
        }

        foreach (var stage in Enum.GetValues<CareerStage>())
        {
            var champion = StageCatalog.CreateRivals(stage, "BR", new Random(1)).Single(rival => rival.IsBoss);
            keys.AddRange(new[] { $"boss.{champion.BossId}.intro", $"boss.{champion.BossId}.win", $"boss.{champion.BossId}.lose" });
        }

        keys.AddRange(Enum.GetValues<TableModifier>().SelectMany(m => new[] { $"modifier.{m}", $"modifier.{m}.help" }));
        keys.AddRange(Enum.GetValues<CareerRank>().Select(r => $"rank.{r}"));
        keys.AddRange(Enum.GetValues<RoundKind>().Select(r => $"round.{r}"));
        keys.AddRange(Enum.GetValues<SizeOption>().Select(s => $"size.{s}"));
        keys.AddRange(Enum.GetValues<PuckSpeed>().Select(s => $"speed.{s}"));
        keys.AddRange(Enum.GetValues<CpuDifficulty>().Select(d => $"difficulty.{d}"));
        keys.AddRange(Enum.GetValues<ThemeId>().Select(t => $"theme.{t}"));
        keys.AddRange(Enum.GetValues<MalletColor>().Select(c => $"color.{c}"));
        keys.AddRange(Enum.GetValues<ControlScheme>().Select(c => $"boost.key.{c.ToString().ToLowerInvariant()}"));

        var table = Table(LanguageCatalog.English.Code);
        var missing = keys.Where(key => !table.ContainsKey(key)).ToArray();

        Assert.True(missing.Length == 0, "Missing keys: " + string.Join(", ", missing));
    }

    [Fact]
    public void Every_displayed_text_fits_the_font_character_set()
    {
        var texts = LanguageCatalog.All.SelectMany(language => Table(language.Code).Values)
            .Concat(LanguageCatalog.All.Select(language => language.NativeName))
            .Concat(NamePools.AllNameParts())
            .Concat(NamePools.AlienNames)
            .Concat(NamePools.Planets)
            .Concat(Enum.GetValues<CareerStage>().Select(stage => StageCatalog.CreateRivals(stage, "BR", new Random(1))[^1].Name));

        foreach (var text in texts)
        {
            var unsupported = text.Where(c => !IsSupportedByFont(c)).ToArray();
            Assert.True(unsupported.Length == 0, $"'{text}' has unsupported characters: {new string(unsupported)}");
        }
    }

    [Fact]
    public void Translates_and_switches_language_at_runtime()
    {
        var localizer = LoadLocalizer("en");
        Assert.Equal("Quick match", localizer.Get("menu.quickMatch"));

        localizer.SetLanguage("pt-BR");

        Assert.Equal("Partida rápida", localizer.Get("menu.quickMatch"));
        Assert.Equal("SET 2", localizer.Format("match.set", 2));
        Assert.Equal("Elige tu idioma", localizer.GetIn("es", "language.choose"));
    }

    [Fact]
    public void Unknown_key_is_shown_in_brackets()
    {
        Assert.Equal("[nope]", LoadLocalizer("en").Get("nope"));
    }

    [Fact]
    public void Unknown_language_falls_back_to_english()
    {
        Assert.Equal(LanguageCatalog.English, LoadLocalizer("xx").Current);
    }
}

public class JsonFileStoreTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "ahp-tests-" + Guid.NewGuid());

    private string FilePath(string name) => Path.Combine(_directory, name);

    private FileSaves Storage() => new(new SaveFolder(_directory, IsTemporary: false));

    private JsonFileStore<GameSettings> SettingsStore() =>
        new(Storage(), "settings.json", settings => settings.Sanitize(LanguageCatalog.Codes));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public void Missing_file_returns_defaults_without_language()
    {
        var settings = SettingsStore().Load();

        Assert.Null(settings.Language);
        Assert.Equal(80, settings.MasterVolume);
    }

    [Fact]
    public void Settings_round_trip()
    {
        var store = SettingsStore();
        var original = new GameSettings
        {
            Language = "de",
            MasterVolume = 30,
            MusicVolume = 10,
            Control = ControlScheme.Gamepad,
            Theme = ThemeId.Paper,
            MalletColor = MalletColor.Pink,
            VisualEffects = false,
        };
        original.QuickMatch.PointsPerSet = 9;
        original.QuickMatch.Modifier = TableModifier.Vortex;
        original.QuickMatch.GoalSize = SizeOption.Large;
        store.Save(original);

        var loaded = store.Load();

        Assert.Equal("de", loaded.Language);
        Assert.Equal(30, loaded.MasterVolume);
        Assert.Equal(10, loaded.MusicVolume);
        Assert.Equal(ControlScheme.Gamepad, loaded.Control);
        Assert.Equal(ThemeId.Paper, loaded.Theme);
        Assert.Equal(MalletColor.Pink, loaded.MalletColor);
        Assert.False(loaded.VisualEffects);
        Assert.Equal(9, loaded.QuickMatch.PointsPerSet);
        Assert.Equal(TableModifier.Vortex, loaded.QuickMatch.Modifier);
        Assert.Equal(SizeOption.Large, loaded.QuickMatch.GoalSize);
    }

    [Fact]
    public void Corrupted_file_falls_back_to_defaults()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(FilePath("settings.json"), "{ not json");

        Assert.Equal(80, SettingsStore().Load().SfxVolume);
    }

    [Fact]
    public void Out_of_range_values_are_sanitized()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(
            FilePath("settings.json"),
            """{ "Language": "klingon", "MasterVolume": 400, "SfxVolume": -3, "QuickMatch": { "PointsPerSet": 99 } }""");

        var settings = SettingsStore().Load();

        Assert.Null(settings.Language);
        Assert.Equal(100, settings.MasterVolume);
        Assert.Equal(0, settings.SfxVolume);
        Assert.Equal(QuickMatchSettings.MaxPointsPerSet, settings.QuickMatch.PointsPerSet);
    }

    [Fact]
    public void Career_round_trip_keeps_profile_reputation_titles_chapters_and_run()
    {
        var store = new JsonFileStore<CareerProgress>(Storage(), "career.json");
        var career = new CareerProgress { Profile = new PlayerProfile("Ana", "BR"), Reputation = 95 };
        career.Titles.Add(CareerStage.Playcenter);
        career.SeenChapters.Add(CareerStage.Underground);
        career.CurrentRun = new StageRun { Stage = CareerStage.Underground, Seed = 42, RoundsWon = 1 };
        store.Save(career);

        var loaded = store.Load();

        Assert.Equal(new PlayerProfile("Ana", "BR"), loaded.Profile);
        Assert.Equal(95, loaded.Reputation);
        Assert.Equal(new[] { CareerStage.Playcenter }, loaded.Titles);
        Assert.Equal(new[] { CareerStage.Underground }, loaded.SeenChapters);
        Assert.Equal(42, loaded.CurrentRun!.Seed);
        Assert.Equal(1, loaded.CurrentRun.RoundsWon);
    }

    [Fact]
    public void Saves_of_version_1_2_still_load()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(FilePath("settings.json"), """
            {
              "Language": "pt-BR", "MasterVolume": 80, "MusicVolume": 60, "SfxVolume": 80,
              "Control": "Keyboard", "Fullscreen": true, "Theme": "Sunset", "MalletColor": "Lime",
              "VisualEffects": true, "QuickMatch": { "PointsPerSet": 7, "Modifier": "Vortex" }
            }
            """);
        File.WriteAllText(FilePath("career.json"), """
            {
              "Profile": { "Name": "Ana", "CountryCode": "BR" }, "Reputation": 40,
              "Titles": [ "Playcenter" ], "SeenChapters": [ "Playcenter", "Underground" ],
              "CurrentRun": { "Stage": "Underground", "Seed": 1840211, "RoundsWon": 1 }
            }
            """);

        var settings = SettingsStore().Load();
        var career = new JsonFileStore<CareerProgress>(Storage(), "career.json").Load();

        Assert.Equal(ControlScheme.Keyboard, settings.Control);
        Assert.Equal(ThemeId.Sunset, settings.Theme);
        Assert.Equal(TableModifier.Vortex, settings.QuickMatch.Modifier);
        Assert.Equal(new PlayerProfile("Ana", "BR"), career.Profile);
        Assert.Equal(new[] { CareerStage.Playcenter }, career.Titles);
        Assert.Equal(1840211, career.CurrentRun!.Seed);
    }

    [Fact]
    public void Missing_quick_match_values_are_sanitized()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(FilePath("settings.json"), """{ "QuickMatch": { "Modifier": 99, "GoalSize": 7 } }""");

        var settings = SettingsStore().Load();

        Assert.Equal(TableModifier.None, settings.QuickMatch.Modifier);
        Assert.Equal(SizeOption.Medium, settings.QuickMatch.GoalSize);
    }
}

public class SaveFolderTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "air-hockey-pro-folders-" + Guid.NewGuid());

    private string Place(string name) => Path.Combine(_root, name);

    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }

    [Fact]
    public void The_first_place_that_works_is_used_and_nothing_is_left_behind()
    {
        var folder = SaveFolder.Choose(new[] { () => Place("first"), () => Place("second") }, Place("temporary"));

        Assert.Equal(new SaveFolder(Path.Combine(Place("first"), SaveFolder.FolderName), IsTemporary: false), folder);
        Assert.Empty(Directory.GetFileSystemEntries(folder.FullPath));
        Assert.False(Directory.Exists(Place("second")));
    }

    [Fact]
    public void Empty_failing_and_unusable_places_are_skipped()
    {
        Directory.CreateDirectory(_root);
        File.WriteAllText(Place("file"), "a file cannot hold a folder");

        var folder = SaveFolder.Choose(
            new Func<string>[]
            {
                () => string.Empty,
                () => throw new UnauthorizedAccessException(),
                () => throw new IOException(),
                () => Place("file"),
                () => Place("home"),
            },
            Place("temporary"));

        Assert.False(folder.IsTemporary);
        Assert.StartsWith(Place("home"), folder.FullPath, StringComparison.Ordinal);
    }

    [Fact]
    public void Without_any_place_saves_are_temporary_but_still_work()
    {
        var folder = SaveFolder.Choose(new[] { () => string.Empty }, Place("temporary"));
        var store = new JsonFileStore<GameSettings>(new FileSaves(folder), "settings.json");

        store.Save(new GameSettings { MusicVolume = 10 });

        Assert.True(folder.IsTemporary);
        Assert.Equal(10, store.Load().MusicVolume);
    }
}

public class ToneGeneratorTests
{
    [Fact]
    public void Generates_16_bit_mono_pcm_of_the_requested_length()
    {
        var buffer = ToneGenerator.Generate(440f, 440f, 0.1f);

        Assert.Equal((int)(ToneGenerator.SampleRate * 0.1f) * 2, buffer.Length);
    }

    [Fact]
    public void Samples_stay_within_the_requested_amplitude()
    {
        var buffer = ToneGenerator.Generate(300f, 900f, 0.2f, Waveform.Triangle, amplitude: 0.5f);

        for (var i = 0; i < buffer.Length; i += 2)
        {
            var sample = (short)(buffer[i] | (buffer[i + 1] << 8));
            Assert.InRange(Math.Abs((int)sample), 0, (int)(short.MaxValue * 0.5f) + 1);
        }
    }
}
