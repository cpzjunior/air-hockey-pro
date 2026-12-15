using System.Collections.Generic;

namespace AirHockeyPro.Audio.Music;

/// <summary>
/// The menu music: an original 16-bar loop composed for this game, with a funky, arcade feel.
/// </summary>
/// <remarks>
/// Choices that keep it pleasant for hours:
/// <list type="bullet">
/// <item>Lively but not frantic tempo (118 BPM) and a D minor groove: Dm7 - G - Bbmaj7 - C.</item>
/// <item>Melody only on the D minor pentatonic scale (D F G A C): no clashing notes.</item>
/// <item>Nothing above G5 (784 Hz): no piercing highs.</item>
/// <item>A syncopated bass (notes between the beats) gives the groove; a quieter middle
/// section without drums gives the ear a break.</item>
/// </list>
/// </remarks>
public static class MenuTheme
{
    /// <summary>Highest MIDI note any instrument may use (G5).</summary>
    public const int HighestNote = 79;

    /// <summary>Pitch classes of the D minor pentatonic scale (D=2, F=5, G=7, A=9, C=0).</summary>
    public static readonly int[] MelodyScale = { 0, 2, 5, 7, 9 };

    private const int BeatsPerBar = 4;

    // Chords as (bass root, arpeggio notes); MIDI numbers.
    private static readonly (int Bass, int[] Arp) Dm7 = (38, new[] { 50, 53, 57, 60 });
    private static readonly (int Bass, int[] Arp) G = (43, new[] { 55, 59, 62, 65 });
    private static readonly (int Bass, int[] Arp) Bbmaj7 = (46, new[] { 58, 62, 65, 69 });
    private static readonly (int Bass, int[] Arp) C = (48, new[] { 60, 64, 67, 72 });
    private static readonly (int Bass, int[] Arp) Gm = (43, new[] { 55, 58, 62, 67 });
    private static readonly (int Bass, int[] Arp) Am = (45, new[] { 57, 60, 64, 69 });

    /// <summary>Builds the song.</summary>
    public static Song Create()
    {
        var chords = new[]
        {
            Dm7, G, Bbmaj7, C, // A
            Dm7, G, Bbmaj7, C, // A'
            Gm, Am, Bbmaj7, C, // B: contrast, no kick drum
            Dm7, G, Bbmaj7, C, // A''
        };

        // Melody per bar: (MIDI note or 0 for a rest, length in beats). Each bar sums to 4 beats.
        var melody = new (int Midi, float Beats)[][]
        {
            new[] { (74, 0.5f), (77, 0.5f), (79, 1f), (77, 0.5f), (74, 1.5f) },
            new[] { (72, 1f), (74, 0.5f), (72, 0.5f), (69, 2f) },
            new[] { (0, 0.5f), (69, 0.5f), (72, 1f), (74, 1f), (77, 1f) },
            new[] { (79, 1.5f), (77, 0.5f), (74, 2f) },

            new[] { (74, 0.5f), (77, 0.5f), (79, 1f), (77, 0.5f), (74, 0.5f), (72, 1f) },
            new[] { (69, 1f), (72, 0.5f), (74, 0.5f), (72, 2f) },
            new[] { (69, 0.5f), (67, 0.5f), (65, 1f), (67, 1f), (69, 1f) },
            new[] { (74, 3f), (0, 1f) },

            new[] { (0, 1f), (67, 1f), (65, 1f), (67, 1f) },
            new[] { (69, 2f), (72, 2f) },
            new[] { (0, 1f), (74, 1f), (72, 1f), (69, 1f) },
            new[] { (67, 3f), (0, 1f) },

            new[] { (74, 0.5f), (77, 0.5f), (79, 1f), (77, 0.5f), (74, 1.5f) },
            new[] { (72, 1f), (74, 0.5f), (77, 0.5f), (79, 2f) },
            new[] { (77, 1f), (74, 1f), (72, 1f), (69, 1f) },
            new[] { (74, 2f), (62, 1f), (0, 1f) },
        };

        var notes = new List<Note>();
        for (var bar = 0; bar < chords.Length; bar++)
        {
            var start = bar * BeatsPerBar;
            var chord = chords[bar];
            var isContrastSection = bar is >= 8 and < 12;

            AddBass(notes, chord.Bass, start);
            AddArpeggio(notes, chord.Arp, start);
            if (!isContrastSection)
            {
                notes.Add(new Note(Instrument.Kick, 0, start, 0.5f));
                notes.Add(new Note(Instrument.Kick, 0, start + 2, 0.5f));
            }

            var beat = (float)start;
            foreach (var (midi, length) in melody[bar])
            {
                if (midi > 0)
                {
                    notes.Add(new Note(Instrument.Lead, midi, beat, length));
                }

                beat += length;
            }
        }

        return new Song(118f, chords.Length * BeatsPerBar, notes);
    }

    /// <summary>
    /// A syncopated funk bass: the root on the beat, then short notes between the beats,
    /// one of them an octave up.
    /// </summary>
    private static void AddBass(List<Note> notes, int root, int barStart)
    {
        notes.Add(new Note(Instrument.Bass, root, barStart, 1f));
        notes.Add(new Note(Instrument.Bass, root, barStart + 1.5f, 0.4f));
        notes.Add(new Note(Instrument.Bass, root + 12, barStart + 2.5f, 0.4f));
        notes.Add(new Note(Instrument.Bass, root, barStart + 3f, 0.75f));
    }

    /// <summary>Eight eighth notes skipping around the chord.</summary>
    private static void AddArpeggio(List<Note> notes, int[] chord, int barStart)
    {
        var pattern = new[] { 0, 2, 1, 3, 2, 1, 3, 2 };
        for (var i = 0; i < pattern.Length; i++)
        {
            notes.Add(new Note(Instrument.Arpeggio, chord[pattern[i]], barStart + i * 0.5f, 0.45f));
        }
    }
}
