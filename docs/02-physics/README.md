| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 2. The life of a frame and the physics

A game is a loop: read input, update the world, draw it, about 60 times per second.
MonoGame runs the loop; this chapter follows one turn of it, and then opens the physics
that make air hockey feel like air hockey.

## One frame, step by step

```mermaid
sequenceDiagram
    participant MG as MonoGame
    participant G as AirHockeyGame
    participant S as MatchScene
    participant C as Controllers
    participant M as Match (Core)
    participant B as EventBus
    MG->>G: Update(gameTime)
    G->>G: InputState.Update()
    G->>S: Update(dt)
    S->>C: GetCommand(match, side, dt)
    C-->>S: MalletCommand
    S->>M: Update(dt, left, right)
    M->>B: Publish(PuckHitMallet, PointScored...)
    B-->>S: sounds, flashes, shake
    MG->>G: Draw(gameTime)
    G->>S: Draw(renderer)
```

- **Fixed time step.** `AirHockeyGame` sets `IsFixedTimeStep = true` with 1/60 s steps, so
  the puck moves the same distance per step on any computer, and tests replay matches
  exactly. `MatchScene` also caps a step at 1/30 s, so a hiccup never teleports the puck.
- **Input snapshots.** `InputState` keeps this frame's and the previous frame's state: a
  key counts as *pressed* only on the frame it goes down.
- **Deferred scene switch.** `SceneManager.Switch` stores the next scene and applies it at
  the start of the next update, so a scene can ask to leave while it is still running.

## Commands, not positions

A controller never moves the mallet. It returns a `MalletCommand`:

| Mode | Who uses it | Meaning |
|---|---|---|
| `Target` | Mouse, CPU | "Go to this point" |
| `Direction` | Keyboard, gamepad | "Push this way" (length up to 1) |
| `Idle` | Nobody pressing anything | Glide to a stop |

`Mallet.PlanStep` turns the command into a displacement that obeys the **speed limit**
(`MalletMaxSpeed`) and the mallet's **area**: its own half, never inside the goal or past
the center line. Direction mode accelerates (`MalletAcceleration`) toward the desired
velocity, so keyboard movement starts and stops smoothly. Because every device goes
through the same rules, none of them can cheat.

## Sub-steps: why the puck never passes through a mallet

At full speed a mallet moves 1500 / 60 = 25 units per step, more than the puck's radius
(20). Moving everything once per step, a fast swing could jump *over* the puck without
ever overlapping it ("tunneling"). `Match.Update` therefore splits each step into
`Match.SubSteps` = 4 smaller ones: the mallets move a quarter of their planned
displacement, then every puck moves and checks collisions. About 6 units per sub-step is
far less than any radius.

## Friction that does not depend on the step size

Air tables are almost frictionless, but not quite. Each sub-step multiplies the velocity
by `e^(-friction × dt)`:

```csharp
velocity *= MathF.Exp(-Rules.PuckFriction * seconds);
```

With `PuckFriction = 0.3`, the puck keeps about 74% of its speed after one second. Using
an exponential (instead of subtracting a fixed amount) gives the same result whether the
second is split into 60 steps or 240 sub-steps. Below 3 units per second the puck simply
stops, to avoid endless invisible drift.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-082224.png" alt="Alien rival with a slippery table"><br><sub>Alien rival with a slippery table</sub></td>
</tr>
</table>

## Walls and goals

Each wall reflects the velocity component that points into it and keeps
`WallRestitution` (90%) of it. The end walls have an opening of `GoalWidth` in the middle:
a puck counts as inside the opening when at least half of it fits between the posts, and
it is a **goal** when its center crosses the goal line. The side that conceded gets the
puck on its half for the next point, as in the real game.

## The heart of it: mallet hits puck

The mallet is pushed by a hand, so it is treated as **infinitely heavy**: the collision
never slows it down. The trick is to look at the puck *from the mallet's point of view*:

```csharp
var normal = (puck.Position - mallet.Position) / distance;   // from mallet to puck
var relative = puck.Velocity - mallet.Velocity;              // puck seen from the mallet
var closing = Vector2.Dot(relative, normal);                 // < 0: they are approaching
relative -= (1f + Rules.MalletRestitution) * closing * normal; // bounce, as off a wall
puck.Velocity = mallet.Velocity + relative;                  // back to the table's view
```

Seen from the mallet, it is just a bounce off a wall. Back on the table, the mallet's
velocity has been added to the puck. A worked example: a resting puck hit by a mallet at
1000 units/s leaves at 1000 + 0.9 × 1000 = 1900, then capped by `PuckMaxSpeed` (1500).
That is why **swinging through the puck** is a strong shot and a still mallet only blocks.

Two details make it robust:

- The puck is first pushed out of the mallet, so they never stay overlapped.
- If the puck is trapped between a wall and a mallet, the **mallet yields** instead
  (`PushMalletAway`), because the puck has nowhere to go.

## The boost

Every hit that publishes a `PuckHitMallet` event fills the hitter's meter by
`BoostPerHit`, plus a bonus that grows with the shot speed (`BoostShotBonus`): attacking
pays more than blocking. With a full meter, `MalletCommand.UseBoost` arms the boost and the
next hit sends the puck at `PuckMaxSpeed × BoostSpeedMultiplier` (1.4 times the normal
limit). While `Puck.IsBoosted`, the speed limit is raised; the boost ends when the
opponent's mallet touches the puck, after `BoostSeconds` (2.5) or at a goal. The puck turns
gold, the armed mallet glows and a different sound plays, so nobody is caught by surprise.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081147.png" alt="Boosted puck (gold)"><br><sub>Boosted puck (gold)</sub></td>
</tr>
</table>

## The possession rule

A puck that stays on one half for more than `PossessionLimitSeconds` (7) is a **foul**:
no goal, but the puck goes to the other side. It is the real game's rule against
stalling, and it also guarantees that a puck resting where nobody can reach it never
freezes the match. `Match.Warning` exposes the countdown, shown for the last 3 seconds.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081135.png" alt="Possession rule warning (last 3 seconds)"><br><sub>Possession rule warning (last 3 seconds)</sub></td>
</tr>
</table>

## The vortex

The vortex modifier adds an acceleration around the center of the table, mostly along the
circle (tangent) and a little toward the center, fading to zero at `VortexRadius`. Every
shot that crosses the middle is bent; the swirl of dots drawn by `TableDrawing.DrawVortex`
turns the same way as the force.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-082306.png" alt="Vortex table"><br><sub>Vortex table</sub></td>
</tr>
</table>

## Events and feedback

`Match` never plays sounds or shakes the screen. It publishes events, and `MatchScene`
reacts:

| Event | Reaction |
|---|---|
| `PuckServed` | Serve beep |
| `PuckHitMallet` | "Clack" whose pitch rises with the speed, mallet flash, shake on hard shots; a boosted hit has its own sound |
| `BoostReady` / `BoostArmed` | Chime for the player; the bar pulses and the mallet glows |
| `PuckHitWall` | Lower, quieter bounce |
| `PossessionFoul` | Buzzer and a message |
| `PointScored` | "GOAL!", goal sound and a strong shake |
| `SetWon` / `MatchWon` | Fanfares, set summary, result screen |

A mallet pushing the puck touches it in many consecutive sub-steps. To make that sound
like one hit, the same mallet and puck stay quiet for 0.08 s after each hit event.

## Drawing

`MatchScene.Draw` paints back to front: arena decoration (arcade bulbs or stars), score,
the table (`TableDrawing.DrawTable`: rails, surface, air holes, markings, goal slots), the
vortex, puck trails and pucks, mallets, and finally messages. Everything is drawn on a
1280x720 virtual screen that `Renderer.EndFrame` scales to the window with black bars.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081140.png" alt="Puck with its trail"><br><sub>Puck with its trail</sub></td>
</tr>
</table>

Previous: [1. Architecture](../01-architecture/README.md) · Next: [3. How-to recipes](../03-how-to/README.md)
