using System;
using System.Collections.Generic;
using AirHockeyPro.Core;
using AirHockeyPro.Core.Career;
using AirHockeyPro.Localization;

namespace AirHockeyPro.Scenes.Career;

/// <summary>Turns career data into display texts, in one place for every career screen.</summary>
public static class CareerText
{
    /// <summary>Translated name of a stage.</summary>
    /// <param name="text">Translations.</param>
    /// <param name="stage">The stage.</param>
    public static string StageName(Localizer text, CareerStage stage) => text.Get($"stage.{stage}");

    /// <summary>Translated name of a round.</summary>
    /// <param name="text">Translations.</param>
    /// <param name="round">The round.</param>
    public static string RoundName(Localizer text, RoundKind round) => text.Get($"round.{round}");

    /// <summary>Translated name of a country.</summary>
    /// <param name="text">Translations.</param>
    /// <param name="countryCode">Two-letter code.</param>
    public static string CountryName(Localizer text, string countryCode) => text.Get($"country.{countryCode}");

    /// <summary>Translated name of a table modifier.</summary>
    /// <param name="text">Translations.</param>
    /// <param name="modifier">The modifier.</param>
    public static string ModifierName(Localizer text, TableModifier modifier) => text.Get($"modifier.{modifier}");

    /// <summary>Translated name of a rank.</summary>
    /// <param name="text">Translations.</param>
    /// <param name="rank">The rank.</param>
    public static string RankName(Localizer text, CareerRank rank) => text.Get($"rank.{rank}");

    /// <summary>"Name (BR)" for humans, "Name (Vega)" for aliens.</summary>
    /// <param name="entrant">A bracket entrant.</param>
    public static string WithOrigin(Entrant entrant) => $"{entrant.Name} ({entrant.Origin})";

    /// <summary>Full origin of a rival: the country name, or the planet for aliens.</summary>
    /// <param name="text">Translations.</param>
    /// <param name="rival">The rival.</param>
    public static string OriginName(Localizer text, Rival rival) =>
        rival.IsAlien ? rival.Origin : CountryName(text, rival.Origin);

    /// <summary>How many lines each persona has for each moment (intro, win, lose).</summary>
    public const int LinesPerMoment = 4;

    private static readonly Random LineRandom = new();
    private static readonly Dictionary<string, int> LastLine = new();

    /// <summary>
    /// Translation key of what the rival says before the match. Champions have their own line;
    /// other rivals pick one of their persona's lines at random, never the same one twice in a
    /// row.
    /// </summary>
    /// <remarks>
    /// Every call draws a new line, so call it once (when the screen opens) and keep the key:
    /// calling it from <c>Draw</c> would pick a different line on every frame.
    /// </remarks>
    /// <param name="rival">The rival.</param>
    public static string PickIntroKey(Rival rival) =>
        rival.BossId is { } boss
            ? $"boss.{boss}.intro"
            : PickLine($"line.{rival.Persona}.intro");

    /// <summary>
    /// What the rival says after the match (champions have fixed lines). Like
    /// <see cref="PickIntroKey"/>, it draws a new line on every call.
    /// </summary>
    /// <param name="text">Translations.</param>
    /// <param name="rival">The rival.</param>
    /// <param name="playerWon">Result of the match.</param>
    public static string AfterLine(Localizer text, Rival rival, bool playerWon)
    {
        var outcome = playerWon ? "lose" : "win";
        return rival.BossId is { } boss
            ? text.Get($"boss.{boss}.{outcome}")
            : text.Get(PickLine($"line.{rival.Persona}.{outcome}"));
    }

    /// <summary>
    /// Chooses one of the <see cref="LinesPerMoment"/> keys under a prefix, avoiding the one
    /// chosen last time for the same prefix: random, but never an immediate repeat.
    /// </summary>
    /// <param name="prefix">Key prefix, e.g. "line.Wall.win".</param>
    public static string PickLine(string prefix)
    {
        var index = LineRandom.Next(LinesPerMoment);
        if (LastLine.TryGetValue(prefix, out var last) && index == last)
        {
            index = (index + 1 + LineRandom.Next(LinesPerMoment - 1)) % LinesPerMoment;
        }

        LastLine[prefix] = index;
        return $"{prefix}.{index}";
    }

    /// <summary>Lock reason of a stage: the reputation it needs, or the invitation.</summary>
    /// <param name="text">Translations.</param>
    /// <param name="career">Career progress.</param>
    /// <param name="stage">The locked stage.</param>
    public static string LockReason(Localizer text, CareerProgress career, CareerStage stage)
    {
        var required = StageCatalog.Get(stage).RequiredReputation;
        if (career.Reputation < required)
        {
            return text.Format("career.needsReputation", required);
        }

        return stage == CareerStage.SecretTournament ? text.Get("career.needsInvitation") : string.Empty;
    }

    /// <summary>Chapter number shown on the chapter screen (1 for the first stage).</summary>
    /// <param name="stage">The stage.</param>
    public static int ChapterNumber(CareerStage stage) => (int)stage + 1;

    /// <summary>The stage after this one, or null after the last.</summary>
    /// <param name="stage">The stage.</param>
    public static CareerStage? Next(CareerStage stage)
    {
        var next = stage + 1;
        return Enum.IsDefined(next) ? next : null;
    }
}
