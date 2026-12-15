using System;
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

    /// <summary>
    /// What the rival says before the match. Champions have their own line; other rivals pick
    /// one of their persona's lines, always the same one for the same name.
    /// </summary>
    /// <param name="text">Translations.</param>
    /// <param name="rival">The rival.</param>
    public static string IntroLine(Localizer text, Rival rival)
    {
        if (rival.BossId is { } boss)
        {
            return text.Get($"boss.{boss}.intro");
        }

        // A stable choice: string.GetHashCode changes between runs, so sum the characters instead.
        var sum = 0;
        foreach (var character in rival.Name)
        {
            sum += character;
        }

        return text.Get($"line.{rival.Persona}.intro.{sum % 2}");
    }

    /// <summary>What the rival says after the match.</summary>
    /// <param name="text">Translations.</param>
    /// <param name="rival">The rival.</param>
    /// <param name="playerWon">Result of the match.</param>
    public static string AfterLine(Localizer text, Rival rival, bool playerWon)
    {
        var outcome = playerWon ? "lose" : "win";
        return rival.BossId is { } boss
            ? text.Get($"boss.{boss}.{outcome}")
            : text.Get($"line.{rival.Persona}.{outcome}");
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
