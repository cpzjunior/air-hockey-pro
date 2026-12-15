using System;
using System.Collections.Generic;
using System.Linq;

namespace AirHockeyPro.Core.Career;

/// <summary>Groups countries whose rivals share a pool of first and last names.</summary>
public enum NameCulture
{
    /// <summary>Portuguese-speaking countries.</summary>
    Lusophone,

    /// <summary>Spanish-speaking countries.</summary>
    Hispanic,

    /// <summary>English-speaking countries.</summary>
    Anglophone,

    /// <summary>German-speaking countries.</summary>
    German,

    /// <summary>France.</summary>
    French,

    /// <summary>Italy.</summary>
    Italian,

    /// <summary>Nordic countries.</summary>
    Nordic,

    /// <summary>Japan.</summary>
    Japanese,

    /// <summary>Korea.</summary>
    Korean,

    /// <summary>China.</summary>
    Chinese,

    /// <summary>India.</summary>
    Indian,

    /// <summary>West Africa.</summary>
    WestAfrican,
}

/// <summary>A country the player (or a rival) can represent.</summary>
/// <param name="Code">ISO 3166 two-letter code, also used as translation key ("country.BR").</param>
/// <param name="Culture">Which name pool its rivals use.</param>
public sealed record Country(string Code, NameCulture Culture);

/// <summary>Countries available in the game. Display names live in the translation files.</summary>
public static class CountryCatalog
{
    /// <summary>All countries, in code order.</summary>
    public static IReadOnlyList<Country> All { get; } = new[]
    {
        new Country("AR", NameCulture.Hispanic),
        new Country("AU", NameCulture.Anglophone),
        new Country("BR", NameCulture.Lusophone),
        new Country("CA", NameCulture.Anglophone),
        new Country("CL", NameCulture.Hispanic),
        new Country("CN", NameCulture.Chinese),
        new Country("CO", NameCulture.Hispanic),
        new Country("DE", NameCulture.German),
        new Country("ES", NameCulture.Hispanic),
        new Country("FR", NameCulture.French),
        new Country("GB", NameCulture.Anglophone),
        new Country("IN", NameCulture.Indian),
        new Country("IT", NameCulture.Italian),
        new Country("JP", NameCulture.Japanese),
        new Country("KR", NameCulture.Korean),
        new Country("MX", NameCulture.Hispanic),
        new Country("NG", NameCulture.WestAfrican),
        new Country("PT", NameCulture.Lusophone),
        new Country("SE", NameCulture.Nordic),
        new Country("US", NameCulture.Anglophone),
        new Country("ZA", NameCulture.Anglophone),
    };

    /// <summary>Country used when a saved code is unknown.</summary>
    public static Country Fallback => All.First(country => country.Code == "US");

    /// <summary>Finds a country by code (case-insensitive), or returns <see cref="Fallback"/>.</summary>
    /// <param name="code">Two-letter code.</param>
    public static Country Find(string? code) =>
        All.FirstOrDefault(country => string.Equals(country.Code, code, StringComparison.OrdinalIgnoreCase)) ?? Fallback;

    /// <summary>True if the code belongs to a known country.</summary>
    /// <param name="code">Two-letter code.</param>
    public static bool Exists(string? code) =>
        All.Any(country => string.Equals(country.Code, code, StringComparison.OrdinalIgnoreCase));
}
