| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 2. La vita di un frame e la fisica

Un gioco è un ciclo: leggere l'input, aggiornare il mondo e disegnarlo, circa 60 volte al
secondo. MonoGame esegue il ciclo; questo capitolo ne segue un giro e poi apre la fisica
che fa sembrare l'air hockey un vero air hockey.

## Un frame, passo dopo passo

```mermaid
sequenceDiagram
    participant MG as MonoGame
    participant G as AirHockeyGame
    participant S as MatchScene
    participant C as Controlli
    participant M as Match (Core)
    participant B as EventBus
    MG->>G: Update(gameTime)
    G->>G: InputState.Update()
    G->>S: Update(dt)
    S->>C: GetCommand(match, side, dt)
    C-->>S: MalletCommand
    S->>M: Update(dt, left, right)
    M->>B: Publish(PuckHitMallet, PointScored...)
    B-->>S: suoni, lampi, tremolio
    MG->>G: Draw(gameTime)
    G->>S: Draw(renderer)
```

- **Passo di tempo fisso.** `AirHockeyGame` imposta `IsFixedTimeStep = true` con passi da
  1/60 s, quindi il disco percorre la stessa distanza per passo su qualsiasi computer e i
  test ripetono le partite con esattezza. `MatchScene` limita anche un passo a 1/30 s,
  perché un intoppo non teletrasporti mai il disco.
- **Istantanee dell'input.** `InputState` conserva lo stato di questo frame e del
  precedente: un tasto conta come *premuto* solo nel frame in cui scende.
- **Cambio di scena differito.** `SceneManager.Switch` memorizza la scena successiva e la
  applica all'inizio dell'update seguente, così una scena può chiedere di uscire mentre è
  ancora in esecuzione.

## Comandi, non posizioni

Un controllo non muove mai la racchetta. Restituisce un `MalletCommand`:

| Modalità | Chi la usa | Significato |
|---|---|---|
| `Target` | Mouse, CPU | "Vai a questo punto" |
| `Direction` | Tastiera, gamepad | "Spingi da quella parte" (lunghezza fino a 1) |
| `Idle` | Nessuno preme niente | Scivola fino a fermarsi |

`Mallet.PlanStep` trasforma il comando in uno spostamento che rispetta il **limite di
velocità** (`MalletMaxSpeed`) e l'**area** della racchetta: la propria metà, mai dentro la
porta né oltre la linea centrale. La modalità direzione accelera (`MalletAcceleration`)
verso la velocità desiderata, così con la tastiera la racchetta parte e si ferma in modo
morbido. Poiché ogni dispositivo passa per le stesse regole, nessuno può barare.

## Sotto-passi: perché il disco non attraversa mai una racchetta

Alla massima velocità una racchetta percorre 1500 / 60 = 25 unità per passo, più del
raggio del disco (20). Muovendo tutto una volta per passo, un colpo veloce potrebbe saltare
*sopra* il disco senza mai toccarlo ("tunneling"). Per questo `Match.Update` divide ogni
passo in `Match.SubSteps` = 4 più piccoli: le racchette percorrono un quarto dello
spostamento previsto, poi ogni disco si muove e controlla le collisioni. Circa 6 unità per
sotto-passo sono molto meno di qualsiasi raggio.

## Un attrito che non dipende dalla durata del passo

I tavoli ad aria non hanno quasi attrito, ma un po' sì. Ogni sotto-passo moltiplica la
velocità per `e^(-attrito × dt)`:

```csharp
velocity *= MathF.Exp(-Rules.PuckFriction * seconds);
```

Con `PuckFriction = 0.3`, il disco conserva circa il 74% della velocità dopo un secondo.
Usare un esponenziale (invece di sottrarre una quantità fissa) dà lo stesso risultato sia
che il secondo sia diviso in 60 passi sia in 240 sotto-passi. Sotto le 3 unità al secondo
il disco semplicemente si ferma, per evitare uno scivolamento invisibile senza fine.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-082224.png" alt="Rivale alieno con tavolo scivoloso"><br><sub>Rivale alieno con tavolo scivoloso</sub></td>
</tr>
</table>

## Sponde e porte

Ogni parete riflette la componente della velocità che punta verso di essa e ne conserva
`WallRestitution` (90%). Le pareti di fondo hanno un'apertura di `GoalWidth` al centro: il
disco conta come dentro l'apertura quando almeno metà entra tra i pali, ed è **gol** quando
il suo centro supera la linea di porta. Chi ha subito il gol riceve il disco nella propria
metà al punto successivo, come nel gioco reale.

## Il cuore di tutto: la racchetta colpisce il disco

La racchetta è spinta da una mano, quindi viene trattata come **infinitamente pesante**: la
collisione non la rallenta mai. Il trucco è guardare il disco *dal punto di vista della
racchetta*:

```csharp
var normal = (puck.Position - mallet.Position) / distance;   // dalla racchetta al disco
var relative = puck.Velocity - mallet.Velocity;              // il disco visto dalla racchetta
var closing = Vector2.Dot(relative, normal);                 // < 0: si stanno avvicinando
relative -= (1f + Rules.MalletRestitution) * closing * normal; // rimbalzo, come su una parete
puck.Velocity = mallet.Velocity + relative;                  // di nuovo dal punto di vista del tavolo
```

Vista dalla racchetta, è solo un rimbalzo su una parete. Tornati al tavolo, la velocità
della racchetta si è sommata a quella del disco. Un esempio con i numeri: un disco fermo
colpito da una racchetta a 1000 unità/s parte a 1000 + 0,9 × 1000 = 1900, poi limitato da
`PuckMaxSpeed` (1500). Ecco perché **attraversare il disco con la racchetta in movimento**
è un tiro forte, e una racchetta ferma si limita a bloccare.

Due dettagli lo rendono robusto:

- Prima il disco viene spinto fuori dalla racchetta, così non restano mai sovrapposti.
- Se il disco resta intrappolato tra una parete e una racchetta, è la **racchetta a
  cedere** (`PushMalletAway`), perché il disco non ha dove andare.

## Il boost

Ogni colpo che pubblica un evento `PuckHitMallet` riempie la barra di chi ha colpito di
`BoostPerHit`, più un bonus che cresce con la velocità del tiro (`BoostShotBonus`):
attaccare rende più che difendere. Con la barra piena, `MalletCommand.UseBoost` arma il
boost e il colpo successivo lancia il disco a `PuckMaxSpeed × BoostSpeedMultiplier` (1,4
volte il limite normale). Finché `Puck.IsBoosted`, il limite di velocità sale; il boost
finisce quando la racchetta avversaria tocca il disco, dopo `BoostSeconds` (2,5) o con un
gol. Il disco diventa dorato, la racchetta armata si illumina e suona un effetto diverso,
così nessuno viene colto di sorpresa.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081147.png" alt="Disco con boost (dorato)"><br><sub>Disco con boost (dorato)</sub></td>
</tr>
</table>

## La regola del possesso

Un disco che resta più di `PossessionLimitSeconds` (7) in una metà è **fallo**: niente gol,
ma il disco passa dall'altra parte. È la regola del gioco reale contro le perdite di tempo,
e garantisce anche che un disco fermo dove nessuno arriva non blocchi mai la partita.
`Match.Warning` espone il conto alla rovescia, mostrato negli ultimi 3 secondi.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081135.png" alt="Avviso della regola del possesso (ultimi 3 secondi)"><br><sub>Avviso della regola del possesso (ultimi 3 secondi)</sub></td>
</tr>
</table>

## Il vortice

Il modificatore vortice aggiunge un'accelerazione attorno al centro del tavolo, soprattutto
lungo il cerchio (tangente) e un po' verso il centro, che svanisce fino a zero a
`VortexRadius`. Ogni tiro che attraversa il centro si curva; il mulinello di puntini
disegnato da `TableDrawing.DrawVortex` gira nello stesso verso della forza.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-082306.png" alt="Tavolo con vortice"><br><sub>Tavolo con vortice</sub></td>
</tr>
</table>

## Eventi e reazioni

`Match` non riproduce mai suoni né fa tremare lo schermo. Pubblica eventi, e `MatchScene`
reagisce:

| Evento | Reazione |
|---|---|
| `PuckServed` | Bip di servizio |
| `PuckHitMallet` | "Clac" che sale di tono con la velocità, lampo della racchetta, tremolio sui tiri forti; un colpo con boost ha un suono suo |
| `BoostReady` / `BoostArmed` | Avviso sonoro per il giocatore; la barra pulsa e la racchetta si illumina |
| `PuckHitWall` | Colpo più grave e più piano |
| `PossessionFoul` | Cicalino e un messaggio |
| `PointScored` | "GOL!", suono del gol e un tremolio forte |
| `SetWon` / `MatchWon` | Fanfare, riepilogo del set, schermata del risultato |

Una racchetta che spinge il disco lo tocca in molti sotto-passi consecutivi. Perché suoni
come un unico colpo, la stessa racchetta e lo stesso disco restano in silenzio per 0,08 s
dopo ogni evento di colpo.

## Disegno

`MatchScene.Draw` dipinge dal fondo verso il primo piano: la decorazione dell'arena
(lampadine da sala giochi o stelle), il punteggio, il tavolo (`TableDrawing.DrawTable`:
sponde, superficie, fori dell'aria, linee, aperture delle porte), il vortice, le scie e i
dischi, le racchette e infine i messaggi. Tutto è disegnato su uno schermo virtuale di
1280x720 che `Renderer.EndFrame` adatta alla finestra con bande nere.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081140.png" alt="Disco con la scia"><br><sub>Disco con la scia</sub></td>
</tr>
</table>

Precedente: [1. Architettura](../01-architecture/README.it.md) · Successivo: [3. Ricette](../03-how-to/README.it.md)
