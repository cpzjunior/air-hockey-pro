# AI Index

Machine-oriented semantic index for retrieval agents.

## About the Project

Air Hockey Pro is a single-player air hockey arcade game written in C# with MonoGame (DesktopGL, .NET 10). It is a didactic game built with the skill create-didactic-monogame (https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame), so its code is fully documented and its documentation explains design decisions, not only usage.

The game has a five-chapter career with a story (Playcenter, Underground, Pro Circuit, World Championship, Secret Tournament), a reputation system that opens stages, named champions and rival dialogue; a charged boost; a customizable quick match; table modifiers (small goals, heavy puck, slippery table, two pucks, vortex, chaos); options for language, audio, controls, display and color themes; and sound effects and menu music synthesized in code instead of audio files.

The game implements the concept "Air Hockey Pro: The Path to Glory" from the project-ideas repository: https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/air-hockey-pro-the-path-to-glory

## Project Facts

* Build and run: `dotnet run --project src/AirHockeyPro`. Tests: `dotnet test`.
* Solution: `AirHockeyPro.sln` with one game project (`src/AirHockeyPro`) and one xUnit project (`tests/AirHockeyPro.Tests`).
* Shared build rules in `Directory.Build.props`: net10.0, nullable enabled, implicit usings disabled, warnings as errors. The game project also generates XML documentation, so every public member needs a `/// <summary>` (CS1591).
* Layer rule: `Core/` is pure C# (System.Numerics) and never references MonoGame. Other folders (Scenes, UI, Rendering, Input, Audio, Localization, Settings) may depend on Core.
* Coordinates: Core uses table units with (0,0) at the top-left of the surface (default table 1160x560); `Rendering/TableLayout.cs` converts between table and the 1280x720 virtual screen.
* Physics: `Match.Update` runs 4 sub-steps per 1/60 s step; mallets are infinitely heavy and transfer their velocity to the puck; exponential friction; wall restitution; goal openings of `MatchRules.GoalWidth`; 7-second possession rule.
* Boost: mallet hits charge a per-side meter (`MatchRules.BoostPerHit` plus a bonus for strong shots); a full meter is armed with `MalletCommand.UseBoost` (Space, left click, A/X) and the next hit sends the puck at `PuckMaxSpeed * BoostSpeedMultiplier`; the boost ends when the opponent touches the puck, after `BoostSeconds` or at a goal. CPUs use it before strikes when `CpuProfile.UsesBoost` (not Rookie, not Playcenter rivals).
* Rival lines: 4 per persona and moment (intro, win, lose), picked at random without immediate repeats (`CareerText.PickLine`).
* Code, comments and XML documentation are written in English. Human documentation exists in en, es, it and pt-BR, following the `README.{locale}.md` naming pattern.
* Game texts live in `src/AirHockeyPro/Content/Lang/{en,pt-BR,es,it,de}.json`; every language must have the same keys, every key built from enums must exist, and only Latin-1 characters are allowed (enforced by tests).
* Debug builds enable F9 (win match) and F10 (lose match) for testing the career.
* F2 saves a PNG screenshot and F3 starts and stops an MP4 recording (needs ffmpeg on the PATH), in Debug and Release builds; see `docs/03-how-to`.
* Media: in-game screenshots (PNG, 1280x720, F2) in `docs/media/images/` and gameplay videos (MP4, H.264, 1280x720, 60 fps, F3) in `docs/media/videos/`, shown in the README and chapters 2 to 4. The UI in them is in English. Screenshots 215904, 220000 and 220305 are stills extracted from the videos. The videos have no audio track: MonoGame does not expose the mixed audio output, so the recorder captures only frames.
* Platforms: desktop (`src/AirHockeyPro`), browser (`src/AirHockeyPro.Web`) and Android (`src/AirHockeyPro.Android`) share the source files; differences are behind `Platform/IGamePlatform.cs`. The last two are not in the solution and need .NET workloads. With touch, menus draw a directional pad, a confirm and a back button (`Rendering/TouchLayout.cs`, `UI/Menu.cs`) and a tap only selects a row; a second tap activates it. `IGamePlatform.Quit` closes the game (Android asks first and ends its process, because MonoGame's `Exit` only sends it to the background).
* Releases: `scripts/publish.ps1` (PowerShell 7.4+) checks that the csproj `<Version>` matches `GameInfo.Version`, runs the tests and writes one self-contained package per runtime (Windows `.zip`, Linux and macOS `.tar.gz`, each x64 and ARM64) to `artifacts/release/<version>/`.
* License: MIT (`LICENSE`). Contribution rules for agents: `CONTRIBUTING.ai.md`; for humans: `CONTRIBUTING.md` and its locales.

## Content Index

Each entry provides:

* `slug`: canonical chapter identifier.
* `topics`: semantic retrieval terms.
* `thesis`: the chapter's central idea in compressed form.
* `source`: path to the chapter's AI representation.

Open the chapter `README.ai.md` for deeper semantic context.

---

AHP-01 slug: architecture topics: game-architecture, monogame, csharp, clean-architecture, ddd-comparison, layering, pure-core, dependency-rule, composition-root, event-bus, observer-pattern, strategy-pattern, command-pattern, state-machine, records, data-driven-rules, coordinate-systems, seeded-randomness, copy-vs-shared-library, build-rules thesis: the game separates pure rules (Core, no MonoGame) from presentation and infrastructure by folder inside one project; dependencies only point into Core, making physics, CPU and career testable and simulatable; table and screen coordinates are converted in one place; it keeps the architecture of Paddle Grand Master and copies shared parts instead of using a shared library, so each game of the series reads on its own.
source: docs/01-architecture/README.ai.md

AHP-02 slug: physics topics: game-loop, fixed-time-step, input-snapshots, deferred-scene-switch, mallet-command, speed-limit, sub-steps, tunneling, exponential-friction, restitution, goal-mouth, circle-collision, relative-velocity, infinite-mass, velocity-transfer, pinned-puck, possession-rule, vortex, event-feedback, hit-cooldown, draw-order thesis: each frame controllers return commands, the mallet enforces speed and area, and the match advances in four sub-steps so fast mallets never tunnel; friction is exponential so it does not depend on step size; a mallet hit reflects the puck in the mallet's reference frame, which adds the mallet velocity to the puck; events drive sound and visual feedback.
source: docs/02-physics/README.ai.md

AHP-03 slug: how-to topics: add-scene, add-translation, add-language, add-option, add-table-modifier, tune-difficulty, simulation, rival-persona, story-chapter, champion, add-sound, change-music, publish-release thesis: common changes are recipes over a few known files; texts go to all five language files and tests check static and enum-derived keys; modifiers, personas, champions and chapters are data in Core; difficulty is tuned by simulating CPU-vs-CPU matches; releases use scripts/publish.ps1.
source: docs/03-how-to/README.ai.md

AHP-04 slug: career topics: career-mode, stages, level-design, table-modifiers, house-rules, alien-physics, reputation, ranks, unlock-rules, invitation, narrative, chapters, typewriter, versus-screen, personas, dialogue, champions, epilogues, stable-choice, bracket, seeding, seed-based-save, balance-simulation, debug-mode thesis: five stages change rules and table physics, not only rivals; reputation (scaled by stage, with bonuses for clean sets and titles) opens stages and ranks, and the secret tournament also needs the world title; the story is data in translation keys (chapters, personas, champions, epilogues); brackets are seeded so saves store only seed and wins; difficulty was validated by simulation.
source: docs/04-career/README.ai.md

AHP-05 slug: audio topics: procedural-audio, sound-synthesis, oscillators, square-wave, triangle-wave, envelope, pcm-16-bit, stereo-pan, chiptune, funk, syncopation, music-composition, minor-pentatonic, low-pass-filter, looping, fades, listening-comfort thesis: all sounds and the menu music are synthesized at startup; air hockey cues are short triangle clacks and knocks whose pitch follows puck speed; the music is a 118 BPM D minor funk loop with a syncopated bass, a pentatonic melody, nothing above G5 and soft timbres, protected by tests.
source: docs/05-audio/README.ai.md
