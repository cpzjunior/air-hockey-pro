| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 5. Audio: sounds and music without audio files

The game ships no `.wav` or `.mp3` files. Every sound is **synthesized in code** when the
game starts and handed to MonoGame as a `SoundEffect`. The technique is the same as in
Paddle Grand Master; the sounds and the music are new.

## How a sound is made

Sound is a list of numbers (*samples*), tens of thousands per second, describing how the
speaker moves. `ToneGenerator` writes those numbers:

1. **Oscillator:** a repeating wave. A *square* wave sounds buzzy (the classic arcade); a
   *triangle* wave sounds soft, closer to a flute.
2. **Envelope:** how loud the sound is over time. A quick rise avoids clicks; the fade-out
   gives the "blip".
3. **16-bit PCM:** each sample becomes a number between -32768 and 32767, the format
   MonoGame plays.

## The sounds of air hockey

| Cue | Recipe | Feel |
|---|---|---|
| `MalletHit` | Triangle, 880 → 620 Hz, 45 ms | A short plastic "clack" |
| `WallHit` | Triangle, 330 → 280 Hz, 40 ms | A lower, quieter knock |
| `Goal` | Square, 220 → 90 Hz, 300 ms | The puck dropping into the slot |
| `Foul` | Soft square, 180 Hz, 350 ms | A buzzer, not a punishment |
| `BoostReady` | Soft triangle, 660 → 1320 Hz | "Your boost is ready" |
| `BoostShot` | Square, 220 → 880 Hz, 180 ms | A whoosh that rises with the shot |
| `Serve`, `SetWon`, `MatchWon` | Rising tones | Start and celebration |

The hit's pitch rises with the puck speed, and each hit is panned to the side of the
mallet that played it: with closed eyes you can still tell how hard and where.

## The music

`Audio/Music/` holds a tiny synthesizer:

- `Song` and `Note` describe music as data (pitch, start, length, instrument).
- `MenuTheme` is the score: 16 bars of funky arcade music at 118 BPM in D minor, chords
  Dm7 - G - Bbmaj7 - C and a quieter middle section (Gm - Am - Bb - C) without drums.
- The **bass is syncopated**: the root on the beat, then short notes between the beats,
  one of them an octave up. That off-beat movement is what makes it groove.
- `SongRenderer` turns the score into samples: lead, broken chords, bass and a soft kick
  drum, then a gentle low-pass filter.

### Rules that keep it pleasant for hours

| Rule | Why | Checked by |
|---|---|---|
| Melody only on D F G A C (D minor pentatonic) | No dissonant notes | `MusicTests` |
| Nothing above G5 (784 Hz) | High pitches tire the ear | `MusicTests` |
| A complete 16-bar loop (64 beats) | The loop never stumbles | `MusicTests` |
| Triangle waves and a low-pass filter | Soft timbre, no harshness | — |
| Rests and a section without drums | The ear gets breaks | — |
| Peak level 0.55 | Never louder than the game | `MusicTests` (peak) |

`MusicService` loops it with fades: it plays on menus, fades out during matches and
resumes where it stopped.

Previous: [4. Career design](../04-career/README.md) · Back to the [README](../../README.md)
