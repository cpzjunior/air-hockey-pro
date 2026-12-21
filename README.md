| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# Air Hockey Pro

An air hockey arcade game built with MonoGame (C#/.NET). Rise from a mall arcade to the
professional circuit, the world stage and a secret tournament against aliens, or set up a
quick match exactly the way you like.

This is a **didactic game**, built with the skill
[create-didactic-monogame](https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame): the code is fully
documented, and the [documentation](#learn-from-the-code) explains how and why it is built
this way.

## Features

- **Real air hockey physics:** the mallet moves freely on your half, and its speed goes
  into the puck, so swinging through the puck is a strong shot. Friction, wall bounces,
  goal openings and the 7-second possession rule.
- **Career with a story:** five chapters (Playcenter, Underground, Pro Circuit, World
  Championship, Secret Tournament), each with its own tables, rules and named champion.
  Earn **reputation** and ranks to open new stages; rivals have styles and things to say.
- **Charged boost:** hits fill a meter; when it is full, arm it and your next hit becomes a
  shot well above the normal speed limit.
- **Special tables:** small goals, heavy puck, slippery table, two pucks, a vortex in the
  middle and the final boss's cosmic chaos.
- **Quick match:** goals per set, number of sets, win by 2, goal and mallet size, puck
  speed, CPU difficulty, boost, possession rule and special table.
- **Options:** 5 languages (English, Português, Español, Italiano, Deutsch); master, music
  and effects volumes; mouse, keyboard or gamepad; fullscreen; 4 color themes; mallet
  color; and a switch for motion effects.
- **No sound files:** effects and menu music are synthesized in code.

## Screenshots

> The captures show the game in Portuguese; switch the language in **Options**.

<table>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261221-081045.png" alt="Main menu"><br><sub>Main menu</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-081140.png" alt="Puck with its trail"><br><sub>Puck with its trail</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-081147.png" alt="Boosted puck (gold)"><br><sub>Boosted puck (gold)</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261221-082306.png" alt="Vortex table"><br><sub>Vortex table</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-081337.png" alt="End of a set"><br><sub>End of a set</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-081352.png" alt="Match result"><br><sub>Match result</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261221-081417.png" alt="Career screen"><br><sub>Career screen</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-082338.png" alt="Completed career (Legend rank)"><br><sub>Completed career (Legend rank)</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-082330.png" alt="Secret Tournament champion"><br><sub>Secret Tournament champion</sub></td>
</tr>
</table>

## Videos

> **Note:** the videos have no sound. MonoGame does not expose the mixed audio output, so the game's recorder (F3) captures only the picture.

Click an image to open the video.

<table>
<tr>
<td align="center"><a href="docs/media/videos/video-20261221-081849.mp4"><img src="docs/media/images/screenshot-20261221-081443.png" alt="Playcenter final against Token Kid"></a><br><sub>▶ Playcenter final against Token Kid</sub></td>
<td align="center"><a href="docs/media/videos/video-20261221-082356.mp4"><img src="docs/media/images/screenshot-20261221-082224.png" alt="Slippery table: Secret Tournament quarterfinal"></a><br><sub>▶ Slippery table: Secret Tournament quarterfinal</sub></td>
<td align="center"><a href="docs/media/videos/video-20261221-082443.mp4"><img src="docs/media/images/screenshot-20261221-082306.png" alt="Vortex: Secret Tournament semifinal"></a><br><sub>▶ Vortex: Secret Tournament semifinal</sub></td>
</tr>
</table>

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Windows, Linux or macOS (MonoGame DesktopGL)

## Run

```bash
dotnet run --project src/AirHockeyPro
dotnet test
```

The first build restores the MonoGame content tools (`.config/dotnet-tools.json`) and
builds the fonts.

## How to play

| | Mouse | Keyboard | Gamepad |
|---|---|---|---|
| Move the mallet | Move the mouse | WASD or arrows | Left stick or D-pad |
| Boost (when the bar is full) | Left click | Space | A or X |
| Menus | Hover, click, wheel | Arrows, Enter, Esc | D-pad, A, B |
| Pause | — | Esc or P | Start |
| Fullscreen | — | F11 or Alt+Enter | — |
| Screenshot | — | F2 | — |
| Record video (needs ffmpeg) | — | F3 | — |

The mouse is the default and the most natural control; change it in **Options**. Hit the
puck while your mallet is moving to shoot hard, and use the side walls for bank shots.
Every hit charges your **boost** bar (strong shots charge more); when it is full, arm it and
your next hit flies faster than any normal shot. A puck may stay on one half for 7 seconds
at most: after that, it goes to the other side.

In Debug builds, **F9** wins and **F10** loses the current match, handy for exploring the
later chapters ([details](docs/04-career/README.md#debug-mode)). To start over, use
**Reset career** on the career screen.

## Learn from the code

| Chapter | What you will learn |
|---|---|
| [1. Architecture](docs/01-architecture/README.md) | Layers, the "Core doesn't know MonoGame" rule, patterns, what changed from the first game |
| [2. The life of a frame and the physics](docs/02-physics/README.md) | Game loop, commands, sub-steps, friction, circle collisions, mallet speed transfer |
| [3. How-to recipes](docs/03-how-to/README.md) | Add a screen, a text, a language, an option, a table, a persona, a chapter, a sound |
| [4. Career design](docs/04-career/README.md) | Stages, reputation, story as data, champions, bracket, balance by simulation |
| [5. Audio](docs/05-audio/README.md) | How sounds and music are synthesized without files |

Rules enforced by the build: warnings are errors, no implicit usings, nullable reference
types and **mandatory XML documentation** for every public member.

## Release

`scripts/publish.ps1` runs the tests and builds a self-contained zip per system in
`artifacts/release/<version>/` ([details](docs/03-how-to/README.md#publish-a-release)).

## Contributing and license

Contributions are welcome: see [CONTRIBUTING](CONTRIBUTING.md). The code is under the
[MIT License](LICENSE).

## Credits

Original concept: [Air Hockey Pro: The Path to Glory](https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/air-hockey-pro-the-path-to-glory), from the
[project-ideas](https://github.com/cpzjunior/project-ideas) repository.

Fonts: [Archivo Black](https://github.com/Omnibus-Type/ArchivoBlack) and Anonymous Pro
(Mark Simonson), both under the SIL Open Font License (see `src/AirHockeyPro/Content/Fonts`).
Music and sound effects: original, generated by the game's code.
