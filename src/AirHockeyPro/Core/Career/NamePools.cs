using System;
using System.Collections.Generic;

namespace AirHockeyPro.Core.Career;

/// <summary>
/// Raw material for rival names. First and last names are combined at random, so rivals
/// are fictional people. Only characters supported by the game fonts are used (Latin-1).
/// </summary>
public static class NamePools
{
    private static readonly Dictionary<NameCulture, (string[] First, string[] Last)> Pools = new()
    {
        [NameCulture.Lusophone] = (
            new[] { "Ana", "Bruno", "Carla", "Diego", "Eduarda", "Felipe", "Gabi", "Heitor", "Iara", "Júlia", "Lucas", "Marina", "Otávio", "Renata" },
            new[] { "Souza", "Lima", "Prado", "Rocha", "Teixeira", "Moura", "Azevedo", "Campos", "Barros", "Fontes", "Siqueira", "Valente" }),
        [NameCulture.Hispanic] = (
            new[] { "Alejandro", "Camila", "Diego", "Elena", "Fernando", "Isabel", "Javier", "Lucía", "Mateo", "Paula", "Rodrigo", "Valeria" },
            new[] { "Ortega", "Ramírez", "Castro", "Navarro", "Vega", "Salazar", "Morales", "Fuentes", "Herrera", "Rivas", "Paredes", "Molina" }),
        [NameCulture.Anglophone] = (
            new[] { "Alex", "Brooke", "Casey", "Dylan", "Emma", "Finn", "Grace", "Hunter", "Ivy", "Jack", "Kelsey", "Liam" },
            new[] { "Carter", "Hughes", "Bennett", "Foster", "Hayes", "Morgan", "Porter", "Reed", "Sullivan", "Walsh", "Turner", "Brooks" }),
        [NameCulture.German] = (
            new[] { "Anna", "Ben", "Clara", "Felix", "Greta", "Jonas", "Lena", "Lukas", "Mia", "Niklas", "Paul", "Sophie" },
            new[] { "Becker", "Hoffmann", "Krüger", "Lehmann", "Neumann", "Richter", "Schäfer", "Vogel", "Wagner", "Zimmermann", "Brandt", "Keller" }),
        [NameCulture.French] = (
            new[] { "Amélie", "Bastien", "Chloé", "Damien", "Élodie", "Florian", "Inès", "Julien", "Léa", "Mathis", "Noémie", "Théo" },
            new[] { "Moreau", "Girard", "Lefèvre", "Roussel", "Fontaine", "Mercier", "Dupont", "Lambert", "Bonnet", "Garnier", "Chevalier", "Perrin" }),
        [NameCulture.Italian] = (
            new[] { "Alessia", "Bianca", "Davide", "Elisa", "Francesco", "Giulia", "Lorenzo", "Marco", "Martina", "Matteo", "Sara", "Tommaso" },
            new[] { "Bianchi", "Colombo", "Conti", "De Luca", "Esposito", "Ferrari", "Galli", "Marino", "Ricci", "Romano", "Russo", "Greco" }),
        [NameCulture.Nordic] = (
            new[] { "Astrid", "Bjorn", "Elsa", "Erik", "Freja", "Gustav", "Ingrid", "Lars", "Maja", "Nils", "Saga", "Viktor" },
            new[] { "Andersson", "Berg", "Dahl", "Eklund", "Holm", "Lindqvist", "Lund", "Nyberg", "Sandberg", "Strand", "Wikström", "Åberg" }),
        [NameCulture.Japanese] = (
            new[] { "Aiko", "Daichi", "Emi", "Haruto", "Hina", "Kaito", "Kenji", "Mei", "Ren", "Sakura", "Takumi", "Yui" },
            new[] { "Sato", "Suzuki", "Takahashi", "Tanaka", "Watanabe", "Ito", "Yamamoto", "Nakamura", "Kobayashi", "Kato", "Mori", "Ishikawa" }),
        [NameCulture.Korean] = (
            new[] { "Ji-ho", "Min-jun", "Seo-yeon", "Ha-eun", "Do-yun", "Ji-woo", "Eun-ji", "Hyun-woo", "Soo-ah", "Tae-yang", "Yuna", "Jun-seo" },
            new[] { "Kim", "Lee", "Park", "Choi", "Jung", "Kang", "Cho", "Yoon", "Jang", "Lim", "Han", "Shin" }),
        [NameCulture.Chinese] = (
            new[] { "Wei", "Fang", "Hao", "Jing", "Lei", "Li Na", "Ming", "Xiao", "Yan", "Yi", "Zhen", "Lan" },
            new[] { "Wang", "Li", "Zhang", "Liu", "Chen", "Yang", "Huang", "Zhao", "Wu", "Zhou", "Xu", "Sun" }),
        [NameCulture.Indian] = (
            new[] { "Aarav", "Ananya", "Arjun", "Diya", "Ishaan", "Kavya", "Meera", "Neha", "Rohan", "Saanvi", "Vikram", "Priya" },
            new[] { "Sharma", "Patel", "Reddy", "Iyer", "Nair", "Gupta", "Mehta", "Rao", "Singh", "Kapoor", "Joshi", "Bose" }),
        [NameCulture.WestAfrican] = (
            new[] { "Adaeze", "Chinedu", "Emeka", "Folake", "Ifeoma", "Kunle", "Ngozi", "Obinna", "Tolu", "Tunde", "Yetunde", "Zainab" },
            new[] { "Okafor", "Adeyemi", "Eze", "Balogun", "Nwosu", "Bello", "Okonkwo", "Adebayo", "Obi", "Afolabi", "Ogunleye", "Nnamdi" }),
    };

    /// <summary>Names of alien competitors in the secret tournament.</summary>
    public static IReadOnlyList<string> AlienNames { get; } = new[]
    {
        "Zorg Vex", "Quibble-9", "Nyx Altair", "Glorp", "Vrenn Tak", "Oomu Oomu",
        "Ky-Thar", "Plinth", "Zeebo Kronn", "Mira Q'Tal", "Blorbulus", "Xel Naru",
    };

    /// <summary>Home worlds of the aliens (fictional or astronomical, never translated).</summary>
    public static IReadOnlyList<string> Planets { get; } = new[]
    {
        "Kepler-22b", "Andromeda", "Zeta Reticuli", "Proxima b", "Trappist-1e", "Vega", "Sirius B", "Tau Ceti",
    };

    /// <summary>Creates a random full name from a culture's pool.</summary>
    /// <param name="culture">Which pool to use.</param>
    /// <param name="random">Source of randomness.</param>
    public static string RandomName(NameCulture culture, Random random)
    {
        var (first, last) = Pools[culture];
        return $"{first[random.Next(first.Length)]} {last[random.Next(last.Length)]}";
    }

    /// <summary>Every first and last name of every pool, used by tests to check the font covers them.</summary>
    public static IEnumerable<string> AllNameParts()
    {
        foreach (var (first, last) in Pools.Values)
        {
            foreach (var name in first)
            {
                yield return name;
            }

            foreach (var name in last)
            {
                yield return name;
            }
        }
    }
}
