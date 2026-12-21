| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 4. Career design

The career turns a sports game into a story: an amateur from the mall arcade climbs to
the professional circuit, the world stage and, finally, a secret tournament against
aliens. This chapter explains the design choices and where each one lives in the code.

## Five chapters, five kinds of table

| Stage | Rules | Rivals | Arena |
|---|---|---|---|
| Playcenter | One set, wide goals (220), slower puck (1100) | Slow, imprecise, never predict bounces, never boost | Blinking arcade bulbs |
| Underground | Best of 3, puck up to 1350 | House rules: small goals and heavy pucks | Plain |
| Pro Circuit | Official rules | Predict bounces, attack loose pucks | Plain |
| World Championship | Slick tables (friction 0.2), puck up to 1700, goals 180 | Foreign champions, bank shots | Plain |
| Secret Tournament | Like the World, plus each alien's physics | Slippery, vortex, two pucks, chaos | Stars |

A stage must feel like a **new level**, not just stronger opponents. That is why the rules
change too (`StageCatalog.Get`), and why the underground and alien rivals bring their own
**table modifiers** (`UndergroundRules`, `AlienTables`). In the secret tournament the
player meets a weaker alien in the quarterfinal and a stronger one in the final, so every
round brings a different physics, ending with the champion's chaos.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081423.png" alt="Chapter 1: the Playcenter"><br><sub>Chapter 1: the Playcenter</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082010.png" alt="Chapter 2: the Underground"><br><sub>Chapter 2: the Underground</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082051.png" alt="Chapter 3: the Pro Circuit"><br><sub>Chapter 3: the Pro Circuit</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-082131.png" alt="Chapter 4: the World stage"><br><sub>Chapter 4: the World stage</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082216.png" alt="Chapter 5: beyond the stars"><br><sub>Chapter 5: beyond the stars</sub></td>
</tr>
</table>

## Reputation instead of a linear unlock

In Paddle Grand Master, winning a stage opened the next one. Here progress is measured by
**reputation**, which only grows:

| Result | Reputation (× stage multiplier) |
|---|---|
| Match won | 10 in the quarterfinal, 15 in the semifinal, 20 in the final |
| Set won without conceding a goal | +5 each |
| Stage title | +25 |
| Match lost | +2 ("fighting spirit") |

Multipliers: Playcenter ×1, Underground ×2, Pro Circuit ×3, World ×5, Secret ×8.
Stages open at 0, 60, 180 and 400 reputation; the secret tournament also needs an
**invitation**: the world title. A player stuck on a stage can still progress by replaying
earlier ones, and dominant wins are rewarded. Winning the Playcenter once (10 + 15 + 20 +
25 = 70) is enough for the Underground.

Reputation also gives **ranks** (`CareerRank`): Unknown, Arcade Hero (50), Street Legend
(150), Professional (350), World Class (700) and Legend (1200). The result screen explains
every point earned (`ReputationGain`) and announces promotions.

The rules live in `Core/Career/Reputation.cs`; `CareerProgress.RecordMatch` updates the
bracket, the reputation, the titles and the saved run in one call.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081417.png" alt="Career screen"><br><sub>Career screen</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-081954.png" alt="Win with reputation and a new rank"><br><sub>Win with reputation and a new rank</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082338.png" alt="Completed career (Legend rank)"><br><sub>Completed career (Legend rank)</sub></td>
</tr>
</table>

## The story is data

- **Chapters.** The first time a stage opens, `ChapterScene` tells its chapter with a
  typewriter effect (`chapter.{Stage}.title` and `.text`). `CareerProgress.SeenChapters`
  remembers which ones were already shown.
- **Face-off.** Before every match, `VersusScene` shows both players, the rival's style,
  the table rule and what the rival says.
- **Personas.** Every rival has a `RivalPersona`: Wall (defensive), Striker (aggressive),
  Trickster (bank shots) or Speedster (quick but sloppy). It bends the CPU profile and
  chooses the lines: four intros, four for winning and four for losing.
- **Champions.** Each stage ends with a named champion (Token Kid, Madame Noir, Victor
  Steele, Ingrid Frost, Xalthor) with their own lines (`boss.{id}.*`), always the strongest
  rival of the bracket.
- **Epilogues.** The trophy ceremony shows `epilogue.{Stage}`, which leads to the next
  chapter.

Every text is a translation key, so the story exists in all five languages, and the tests
check that every key built from game data exists. `CareerText.PickLine` chooses a line at
random but never the same one twice in a row for the same persona and moment, so a long
career does not keep repeating itself. Champions keep their fixed lines: they are part of
the plot.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081434.png" alt="Rival introduction"><br><sub>Rival introduction</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082203.png" alt="World Championship win"><br><sub>World Championship win</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-081959.png" alt="Playcenter champion"><br><sub>Playcenter champion</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-082043.png" alt="Underground champion"><br><sub>Underground champion</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082127.png" alt="Pro Circuit champion"><br><sub>Pro Circuit champion</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082208.png" alt="World Championship champion"><br><sub>World Championship champion</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-082330.png" alt="Secret Tournament champion"><br><sub>Secret Tournament champion</sub></td>
</tr>
</table>

## The bracket and the save

Brackets of 8 are single elimination; the player is seeded first and meets the strongest
rival only in the final. Matches between two CPUs are decided by their `Rating`, without
being played. Everything random comes from a **seed**, so the save stores only "stage,
seed, matches won" and `Bracket.Restore` rebuilds the exact same bracket.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081429.png" alt="Playcenter bracket"><br><sub>Playcenter bracket</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082258.png" alt="Secret Tournament bracket"><br><sub>Secret Tournament bracket</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-081443.png" alt="Career match"><br><sub>Career match</sub></td>
</tr>
</table>

## Balance by simulation

Each stage was tuned by letting the reference CPUs play against its rivals (18 matches
each: the weakest, a middle one and the champion, six seeds). The reference CPUs use the
boost like the rivals (except the rookie). Wins of the reference CPU:

| Stage | Rookie | Challenger | Master |
|---|---|---|---|
| Playcenter | 15/18 | 18/18 | 18/18 |
| Underground | 1/18 | 14/18 | 18/18 |
| Pro Circuit | 1/18 | 8/18 | 18/18 |
| World Championship | 0/18 | 2/18 | 16/18 |
| Secret Tournament | 0/18 | 3/18 | 11/18 |

The Playcenter is beatable even by the clumsiest reference player, and the secret
tournament still takes points from the master.

## Debug mode

In Debug builds (`dotnet run`), **F9** wins and **F10** loses the current match through
the normal events, so the bracket, reputation and trophy react exactly as in a real match.
Release builds never include these keys (`GameInfo.IsDebugBuild`). **Reset career** on
the career screen erases reputation, titles and chapters, keeping the profile.

Previous: [3. How-to recipes](../03-how-to/README.md) · Next: [5. Audio](../05-audio/README.md)
