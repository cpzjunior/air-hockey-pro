| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 1. Architecture

This chapter explains **how the code is organized and why**. Air Hockey Pro is the second
game of the series and keeps the architecture of
[Paddle Grand Master](https://github.com/cpzjunior/paddle-grand-master): if you read that
project, most of this will feel familiar, and the last table lists what changed.

## The one rule: Core does not know MonoGame

```mermaid
flowchart TD
    Program --> AirHockeyGame
    AirHockeyGame -->|creates| Services[GameServices]
    AirHockeyGame --> Scenes
    Scenes --> UI
    Scenes --> Rendering
    Scenes --> Input
    Scenes --> Audio
    Scenes --> Localization
    Scenes --> Settings
    Scenes --> Core
    Input --> Core
    Settings --> Core
    subgraph Core [Core: pure C#, no MonoGame]
        Match
        Mallet
        Puck
        CpuController
        Career
        EventBus
    end
```

Everything in `Core/` is plain C#. It uses `System.Numerics.Vector2`, never MonoGame's
types. The arrows only point **into** Core, never out of it.

Why it matters:

- **Testable.** The physics, the CPU and the career run inside unit tests, in milliseconds,
  without a window. `CpuTests.Master_beats_rookie` plays a whole match between two CPUs.
- **Reusable.** Quick matches and career matches use the same `Match` class; only the
  `MatchRules` change.
- **Simulatable.** Because a match is just C#, the difficulty of every stage was tuned by
  simulating hundreds of CPU-vs-CPU matches (see [chapter 4](../04-career/README.md)).

## Folder by folder

| Folder | What lives there | Business-app equivalent |
|---|---|---|
| `Core/` | Table, puck, mallet, physics, scoring, table modifiers, event bus | Domain |
| `Core/Controllers/` | The controller interface, CPU profiles and the CPU brain | Domain services |
| `Core/Career/` | Stages, rivals, reputation, bracket, career progress | Domain (another aggregate) |
| `Scenes/` | One class per screen, the scene state machine, table drawing | Application / controllers |
| `Scenes/Career/` | Career hub, chapters, face-off, bracket, trophy, profile | Application |
| `UI/` | The `Menu` widget used by every screen | UI components |
| `Rendering/` | Drawing primitives and text, color themes, table position | Infrastructure (output) |
| `Input/` | Keyboard, mouse, gamepad, touch and typed text | Infrastructure (input) |
| `Platform/` | What changes between desktop, browser and Android | Adapters (ports) |
| `Audio/`, `Audio/Music/` | Sound effects and music synthesized in code | Infrastructure |
| `Localization/` | Translations loaded from `Content/Lang/*.json` | Infrastructure |
| `Settings/` | Preferences and career saved as JSON | Infrastructure (persistence) |
| `AirHockeyGame.cs` | Creates and wires everything | Composition root (`Program.cs` of an API) |

There is a single game project: layers are separated by folder and namespace, not by
assembly. That is enough for a game this size and keeps the build simple.

## One game, several platforms

`Platform/IGamePlatform.cs` lists everything that changes between systems: where the saves go,
whether the game can quit, which controls exist, how a name is typed. Scenes ask it questions
("can I quit?") and never check which system they run on.

| Project | Platform class | Saves | Left out |
|---|---|---|---|
| `src/AirHockeyPro` | `DesktopPlatform` | Files | — |
| `src/AirHockeyPro.Web` | `WebPlatform` | The browser's `localStorage` | Captures, "Quit" |
| `src/AirHockeyPro.Android` | `AndroidPlatform` | Files of the app | Captures, window options |

The web and Android projects include the source files of the desktop project, instead of
referencing a library, because each one compiles against a different MonoGame package.

## Two coordinate systems

Core measures everything in **table units**, with (0, 0) at the top-left corner of the
playing surface. The screen is a fixed virtual area of 1280x720. `Rendering/TableLayout.cs`
is the only place that knows where the table sits on screen, and converts both ways:

- `TableLayout.ToScreen` when drawing mallets and pucks;
- `TableLayout.ToTable` when the mouse controller turns the cursor into a target.

Moving the table on screen means changing one constant; the physics never notices.

## What is different from a business application

| Business application | This game | Why |
|---|---|---|
| Requests come and go | A **loop** runs 60 times per second | The world changes even when nobody clicks |
| Async I/O everywhere | Everything is **synchronous** inside a frame | A frame must finish in about 16 ms, predictably |
| Repositories, ORMs | One JSON file per object (`JsonFileStore<T>`) | Tiny, local data |
| Services call each other | The match **publishes events**; others react | Adding a reaction never touches the match |
| Dependency injection container | A hand-written **composition root** | Few services; explicit wiring is easier to follow |

An *Entity Component System* (ECS) would pay off with thousands of similar objects. Here
there are two mallets and one or two pucks, so a few well-named classes are clearer.

## Patterns, and where to find them

| Pattern | Where | In one sentence |
|---|---|---|
| State machine | `Scenes/SceneManager.cs`, `Core/Match.cs` (`MatchPhase`) | One state at a time; transitions are explicit |
| Observer / event bus | `Core/Events/` | Publishers don't know their listeners |
| Strategy | `IMalletController`: keyboard, mouse, gamepad, CPU | Same interface, interchangeable behaviors |
| Command | `MalletCommand` | Controllers say what they want; the mallet decides what is allowed |
| Composition root | `AirHockeyGame.LoadContent` | All services are created in one place |
| Value objects / records | `MatchRules`, `Rival`, `ReputationGain` | Immutable data, changed with `with` |
| Data-driven rules | `TableModifiers.Apply`, `StageCatalog` | New variants are new data, not new code paths |
| Seeded randomness | `Bracket`, tests, simulations | Same seed, same result: saves and tests are reproducible |

## What changed from Paddle Grand Master

| Topic | Paddle Grand Master | Air Hockey Pro |
|---|---|---|
| Movement | The paddle slides on one axis | The mallet moves freely in 2D on its own half |
| Collision | Swept test against a flat paddle face | Circle against circle, with physics sub-steps |
| Shot power | Where the ball hits the paddle, plus the boost | The mallet's speed is transferred to the puck, plus a charged boost |
| CPU | Predicts where the ball arrives | Chooses a plan: guard the goal, block or attack |
| Stalling | Impossible: the ball never stops | The 7-second possession rule |
| Progression | Win a stage to open the next | Reputation, chapters, named champions |

The shared parts (scenes, menu, localization, audio, settings, release script) were
**copied and adapted**, not moved to a shared library. Each game of the series is meant to
be read on its own, from top to bottom, without a second repository to understand first.

## Quality rules enforced by the build

They live in `Directory.Build.props` and `AirHockeyPro.csproj`:

- **Warnings are errors** (`TreatWarningsAsErrors`).
- **No implicit usings**: every file lists what it uses.
- **Nullable reference types**: the compiler flags possible `null`s.
- **Mandatory XML documentation**: a public type or member without `/// <summary>` breaks
  the build (warning `CS1591`). Private members are documented too, by convention.

Next: [2. The life of a frame and the physics](../02-physics/README.md)
