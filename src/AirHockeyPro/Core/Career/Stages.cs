using System;
using System.Collections.Generic;
using System.Linq;
using AirHockeyPro.Core.Controllers;

namespace AirHockeyPro.Core.Career;

/// <summary>The five chapters of the player's career, in unlock order.</summary>
public enum CareerStage
{
    /// <summary>The arcade at the mall: casual players, slow pucks, wide goals.</summary>
    Playcenter,

    /// <summary>Back-room tables with house rules (small goals, heavy pucks).</summary>
    Underground,

    /// <summary>The national professional circuit: official rules.</summary>
    ProCircuit,

    /// <summary>The world's best, on fast tournament tables.</summary>
    WorldChampionship,

    /// <summary>The tournament nobody talks about: alien players and tables that defy physics.</summary>
    SecretTournament,
}

/// <summary>Playing style of a rival. It changes how the CPU plays and what the rival says.</summary>
public enum RivalPersona
{
    /// <summary>Defensive: stays close to the goal and waits for mistakes.</summary>
    Wall,

    /// <summary>Aggressive: attacks every loose puck.</summary>
    Striker,

    /// <summary>Banks shots off the walls.</summary>
    Trickster,

    /// <summary>Very quick but a little sloppy.</summary>
    Speedster,
}

/// <summary>A CPU competitor of a stage.</summary>
/// <param name="Name">Display name (never translated).</param>
/// <param name="Origin">Country code (e.g. "BR") for humans, or a planet name for aliens.</param>
/// <param name="IsAlien">True if <paramref name="Origin"/> is a planet instead of a country code.</param>
/// <param name="Style">How it plays.</param>
/// <param name="Persona">Its personality (style adjustments and dialogue lines).</param>
/// <param name="Modifier">Special rule of its table: a house rule underground, a home world's physics for aliens.</param>
/// <param name="BossId">Identifier of a named champion with their own lines, or null for ordinary rivals.</param>
public sealed record Rival(
    string Name,
    string Origin,
    bool IsAlien,
    CpuProfile Style,
    RivalPersona Persona,
    TableModifier Modifier = TableModifier.None,
    string? BossId = null)
{
    /// <summary>True for the named champion of a stage.</summary>
    public bool IsBoss => BossId is not null;
}

/// <summary>Rules and reputation values of one stage.</summary>
/// <param name="Stage">Which stage.</param>
/// <param name="Rules">Base rules of every match in the stage.</param>
/// <param name="RequiredReputation">Reputation needed to enter.</param>
public sealed record StageDefinition(CareerStage Stage, MatchRules Rules, int RequiredReputation)
{
    /// <summary>Number of competitors in the bracket, player included.</summary>
    public const int BracketSize = 8;

    /// <summary>Rules of a match against a specific rival (adds the rival's table modifier).</summary>
    /// <param name="rival">The opponent.</param>
    public MatchRules RulesAgainst(Rival rival) => TableModifiers.Apply(Rules, rival.Modifier);
}

/// <summary>Design data of every stage: rules, difficulty bands, champions and rival generation.</summary>
public static class StageCatalog
{
    /// <summary>Ranges a stage's rival profiles are drawn from: weakest values first, strongest second.</summary>
    private sealed record SkillBand(
        (float Weak, float Strong) ReactionTime,
        (float Weak, float Strong) SpeedScale,
        (float Weak, float Strong) AimError,
        float PredictsFrom,
        (float Weak, float Strong) Aggression,
        (float Weak, float Strong) BankShots,
        bool UsesBoost = true);

    /// <summary>A named champion: fixed name, origin and personality.</summary>
    private sealed record Champion(string Id, string Name, string? Origin, RivalPersona Persona);

    private static readonly Dictionary<CareerStage, SkillBand> Bands = new()
    {
        // Never predicts bounces (PredictsFrom above 1), never banks shots, never boosts.
        [CareerStage.Playcenter] = new((0.46f, 0.36f), (0.24f, 0.36f), (95f, 75f), 1.1f, (0.20f, 0.40f), (0f, 0f), UsesBoost: false),
        [CareerStage.Underground] = new((0.30f, 0.22f), (0.42f, 0.56f), (62f, 46f), 0.5f, (0.40f, 0.65f), (0f, 0.25f)),
        [CareerStage.ProCircuit] = new((0.23f, 0.16f), (0.55f, 0.70f), (46f, 34f), 0f, (0.50f, 0.75f), (0.10f, 0.30f)),
        [CareerStage.WorldChampionship] = new((0.17f, 0.11f), (0.68f, 0.84f), (34f, 24f), 0f, (0.60f, 0.85f), (0.15f, 0.40f)),
        [CareerStage.SecretTournament] = new((0.13f, 0.08f), (0.78f, 0.94f), (28f, 18f), 0f, (0.70f, 0.95f), (0.20f, 0.50f)),
    };

    private static readonly Dictionary<CareerStage, Champion> Champions = new()
    {
        [CareerStage.Playcenter] = new("tokenKid", "Token Kid", null, RivalPersona.Speedster),
        [CareerStage.Underground] = new("madameNoir", "Madame Noir", null, RivalPersona.Trickster),
        [CareerStage.ProCircuit] = new("victorSteele", "Victor Steele", null, RivalPersona.Wall),
        [CareerStage.WorldChampionship] = new("ingridFrost", "Ingrid Frost", "SE", RivalPersona.Striker),
        [CareerStage.SecretTournament] = new("xalthor", "Xalthor", "Andromeda", RivalPersona.Trickster),
    };

    /// <summary>
    /// House rules of the underground tables, weakest rival first. The champion's table has
    /// the narrow goals.
    /// </summary>
    private static readonly TableModifier[] UndergroundRules =
    {
        TableModifier.None, TableModifier.SmallGoals, TableModifier.HeavyPuck,
        TableModifier.None, TableModifier.HeavyPuck, TableModifier.SmallGoals,
        TableModifier.SmallGoals,
    };

    /// <summary>
    /// Home-world physics of each alien, weakest first. The player meets a weak rival in the
    /// quarterfinal and a strong one in the final, so every round brings a new physics,
    /// ending with the champion's chaos.
    /// </summary>
    private static readonly TableModifier[] AlienTables =
    {
        TableModifier.Slippery, TableModifier.Slippery,
        TableModifier.Vortex, TableModifier.Vortex,
        TableModifier.TwoPucks, TableModifier.TwoPucks,
        TableModifier.Chaos,
    };

    /// <summary>Returns the definition of a stage.</summary>
    /// <param name="stage">Which stage.</param>
    /// <remarks>
    /// Each stage changes more than the rivals, so it feels like a new level:
    /// <list type="table">
    /// <item><term>Playcenter</term><description>one set, slower puck, wide goals.</description></item>
    /// <item><term>Underground</term><description>best of 3; house rules on many tables.</description></item>
    /// <item><term>Pro Circuit</term><description>official rules.</description></item>
    /// <item><term>World Championship</term><description>slick, fast tables and narrower goals.</description></item>
    /// <item><term>Secret Tournament</term><description>world-class speed plus each alien's physics.</description></item>
    /// </list>
    /// </remarks>
    public static StageDefinition Get(CareerStage stage) => stage switch
    {
        CareerStage.Playcenter => new(stage, MatchRules.Default with
        {
            SetsToWin = 1,
            GoalWidth = 220f,
            PuckMaxSpeed = 1100f,
        }, 0),
        CareerStage.Underground => new(stage, MatchRules.Default with { PuckMaxSpeed = 1350f }, 60),
        CareerStage.ProCircuit => new(stage, MatchRules.Default, 180),
        CareerStage.WorldChampionship => new(stage, MatchRules.Default with
        {
            PuckMaxSpeed = 1700f,
            PuckFriction = 0.2f,
            GoalWidth = 180f,
        }, 400),
        CareerStage.SecretTournament => new(stage, MatchRules.Default with
        {
            PuckMaxSpeed = 1700f,
            PuckFriction = 0.2f,
            GoalWidth = 180f,
        }, 700),
        _ => throw new ArgumentOutOfRangeException(nameof(stage), stage, "Unknown stage."),
    };

    /// <summary>
    /// Creates the 7 rivals of a stage, weakest first; the last is the stage's champion.
    /// Playcenter, underground and pro rivals come from the player's country, world rivals
    /// from other countries, and the secret tournament's are aliens.
    /// </summary>
    /// <param name="stage">Which stage.</param>
    /// <param name="playerCountry">Country code of the player.</param>
    /// <param name="random">Source of randomness (seeded, so a bracket can be rebuilt from its seed).</param>
    public static IReadOnlyList<Rival> CreateRivals(CareerStage stage, string playerCountry, Random random)
    {
        const int count = StageDefinition.BracketSize - 1;
        var band = Bands[stage];
        var rivals = new List<Rival>(count);
        var usedNames = new HashSet<string>();
        var player = CountryCatalog.Find(playerCountry);
        var foreignCountries = CountryCatalog.All.Where(c => c.Code != player.Code).OrderBy(_ => random.Next()).ToList();
        var planets = NamePools.Planets.OrderBy(_ => random.Next()).ToList();
        var aliens = NamePools.AlienNames.OrderBy(_ => random.Next()).ToList();
        var personas = Enum.GetValues<RivalPersona>();

        for (var i = 0; i < count - 1; i++)
        {
            // Skill grows with the index, with some randomness inside each slot.
            var skill = (i + (float)random.NextDouble()) / count;
            var persona = personas[random.Next(personas.Length)];
            var style = CreateStyle($"{stage}-{i}", band, skill, persona);
            var modifier = ModifierFor(stage, i);

            var rival = stage switch
            {
                CareerStage.SecretTournament => new Rival(aliens[i], planets[i % planets.Count], true, style, persona, modifier),
                CareerStage.WorldChampionship => CreateHuman(foreignCountries[i % foreignCountries.Count], style, persona, modifier, random, usedNames),
                _ => CreateHuman(player, style, persona, modifier, random, usedNames),
            };

            usedNames.Add(rival.Name);
            rivals.Add(rival);
        }

        rivals.Add(CreateChampion(stage, player, band));
        return rivals;
    }

    /// <summary>The stage's named champion: the strongest rival, always in the bracket.</summary>
    private static Rival CreateChampion(CareerStage stage, Country player, SkillBand band)
    {
        var champion = Champions[stage];
        var style = CreateStyle($"{stage}-champion", band, 1f, champion.Persona);
        return new Rival(
            champion.Name,
            champion.Origin ?? player.Code,
            stage == CareerStage.SecretTournament,
            style,
            champion.Persona,
            ModifierFor(stage, StageDefinition.BracketSize - 2),
            champion.Id);
    }

    /// <summary>Table modifier of the rival in a given slot (weakest = 0, champion = 6).</summary>
    private static TableModifier ModifierFor(CareerStage stage, int index) => stage switch
    {
        CareerStage.Underground => UndergroundRules[index],
        CareerStage.SecretTournament => AlienTables[index],
        _ => TableModifier.None,
    };

    /// <summary>Picks a name not used yet in this bracket.</summary>
    private static Rival CreateHuman(Country country, CpuProfile style, RivalPersona persona, TableModifier modifier, Random random, HashSet<string> usedNames)
    {
        string name;
        do
        {
            name = NamePools.RandomName(country.Culture, random);
        }
        while (usedNames.Contains(name));

        return new Rival(name, country.Code, false, style, persona, modifier);
    }

    /// <summary>
    /// Interpolates every trait of the band according to the skill (0 = weakest, 1 = strongest),
    /// then bends it toward the persona.
    /// </summary>
    private static CpuProfile CreateStyle(string id, SkillBand band, float skill, RivalPersona persona)
    {
        var style = new CpuProfile(
            id,
            Lerp(band.ReactionTime, skill),
            Lerp(band.SpeedScale, skill),
            Lerp(band.AimError, skill),
            skill >= band.PredictsFrom,
            Lerp(band.Aggression, skill),
            Lerp(band.BankShots, skill),
            UsesBoost: band.UsesBoost);

        return persona switch
        {
            RivalPersona.Wall => style with
            {
                Aggression = MathF.Max(0.1f, style.Aggression - 0.2f),
                AimError = style.AimError * 0.85f,
                GuardDistance = 80f,
            },
            RivalPersona.Striker => style with
            {
                Aggression = MathF.Min(1f, style.Aggression + 0.25f),
                GuardDistance = 140f,
            },
            RivalPersona.Trickster => style with { BankShots = MathF.Min(0.8f, style.BankShots + 0.35f) },
            RivalPersona.Speedster => style with
            {
                SpeedScale = MathF.Min(1f, style.SpeedScale + 0.08f),
                ReactionTime = MathF.Max(0.06f, style.ReactionTime - 0.03f),
                AimError = style.AimError * 1.2f,
            },
            _ => style,
        };
    }

    /// <summary>Linear interpolation between the weak and strong ends of a range.</summary>
    private static float Lerp((float Weak, float Strong) range, float t) =>
        range.Weak + (range.Strong - range.Weak) * Math.Clamp(t, 0f, 1f);
}
