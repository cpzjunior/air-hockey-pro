| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 4. Design della carriera

La carriera trasforma un gioco sportivo in una storia: un dilettante della sala giochi del
centro commerciale sale al circuito professionistico, al palco mondiale e, infine, a un
torneo segreto contro gli alieni. Questo capitolo spiega le scelte di design e dove si
trova ciascuna nel codice.

## Cinque capitoli, cinque tipi di tavolo

| Fase | Regole | Rivali | Arena |
|---|---|---|---|
| Playcenter | Un set, porte larghe (220), disco più lento (1100) | Lenti, imprecisi, non prevedono mai i rimbalzi né usano il boost | Lampadine da sala giochi lampeggianti |
| Underground | Al meglio dei 3, disco fino a 1350 | Regole della casa: porte piccole e dischi pesanti | Semplice |
| Circuito Pro | Regole ufficiali | Prevedono i rimbalzi, attaccano i dischi liberi | Semplice |
| Campionato Mondiale | Tavoli lisci (attrito 0,2), disco fino a 1700, porte da 180 | Campioni stranieri, tiri di sponda | Semplice |
| Torneo Segreto | Come il Mondiale, più la fisica di ogni alieno | Tavolo scivoloso, vortice, due dischi, caos | Stelle |

Una fase deve sembrare un **livello nuovo**, non solo avversari più forti. Per questo
cambiano anche le regole (`StageCatalog.Get`), e i rivali dell'underground e gli alieni
portano i propri **modificatori di tavolo** (`UndergroundRules`, `AlienTables`). Nel torneo
segreto il giocatore incontra un alieno più debole ai quarti e uno più forte in finale,
così ogni turno porta una fisica diversa, fino al caos del campione.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081423.png" alt="Capitolo 1: il Playcenter"><br><sub>Capitolo 1: il Playcenter</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082010.png" alt="Capitolo 2: l'Underground"><br><sub>Capitolo 2: l'Underground</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082051.png" alt="Capitolo 3: il Circuito"><br><sub>Capitolo 3: il Circuito</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-082131.png" alt="Capitolo 4: il palcoscenico mondiale"><br><sub>Capitolo 4: il palcoscenico mondiale</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082216.png" alt="Capitolo 5: oltre le stelle"><br><sub>Capitolo 5: oltre le stelle</sub></td>
</tr>
</table>

## La reputazione al posto di uno sblocco in fila

In Paddle Grand Master, vincere una fase apriva la successiva. Qui il progresso si misura
con la **reputazione**, che può solo crescere:

| Risultato | Reputazione (× moltiplicatore della fase) |
|---|---|
| Partita vinta | 10 ai quarti, 15 in semifinale, 20 in finale |
| Set vinto senza subire gol | +5 ciascuno |
| Titolo della fase | +25 |
| Partita persa | +2 ("grinta") |

Moltiplicatori: Playcenter ×1, Underground ×2, Circuito Pro ×3, Mondiale ×5, Segreto ×8.
Le fasi si aprono con 0, 60, 180 e 400 di reputazione; il torneo segreto richiede anche un
**invito**: il titolo mondiale. Chi resta bloccato in una fase può comunque progredire
rigiocando quelle precedenti, e le vittorie nette vengono premiate. Vincere il Playcenter
una volta (10 + 15 + 20 + 25 = 70) basta per l'Underground.

La reputazione dà anche dei **gradi** (`CareerRank`): Sconosciuto, Eroe della Sala Giochi
(50), Leggenda di Strada (150), Professionista (350), Classe Mondiale (700) e Leggenda
(1200). La schermata del risultato spiega ogni punto guadagnato (`ReputationGain`) e
annuncia le promozioni.

Le regole si trovano in `Core/Career/Reputation.cs`; `CareerProgress.RecordMatch` aggiorna
il tabellone, la reputazione, i titoli e la fase salvata con una sola chiamata.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081417.png" alt="Schermata della carriera"><br><sub>Schermata della carriera</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-081954.png" alt="Vittoria con reputazione e nuovo titolo"><br><sub>Vittoria con reputazione e nuovo titolo</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082338.png" alt="Carriera completata (titolo Leggenda)"><br><sub>Carriera completata (titolo Leggenda)</sub></td>
</tr>
</table>

## La storia è fatta di dati

- **Capitoli.** La prima volta che una fase si apre, `ChapterScene` racconta il suo
  capitolo con un effetto macchina da scrivere (`chapter.{Fase}.title` e `.text`).
  `CareerProgress.SeenChapters` ricorda quali sono già stati mostrati.
- **Presentazione.** Prima di ogni partita, `VersusScene` mostra i due giocatori, lo stile
  del rivale, la regola del tavolo e quello che il rivale ha da dire.
- **Personas.** Ogni rivale ha una `RivalPersona`: Wall (difensivo), Striker
  (aggressivo), Trickster (tiri di sponda) o Speedster (veloce ma impreciso). Modifica il
  profilo della CPU e sceglie le battute: quattro di presentazione, quattro per quando vince
  e quattro per quando perde.
- **Campioni.** Ogni fase finisce con un campione con un nome (Token Kid, Madame Noir,
  Victor Steele, Ingrid Frost, Xalthor) con battute proprie (`boss.{id}.*`), sempre il
  rivale più forte del tabellone.
- **Epiloghi.** La cerimonia del trofeo mostra `epilogue.{Fase}`, che porta al capitolo
  successivo.

Ogni testo è una chiave di traduzione, quindi la storia esiste in tutte e cinque le lingue,
e i test controllano che esista ogni chiave costruita dai dati del gioco.
`CareerText.PickLine` sceglie una battuta a caso, ma non ripete mai l'ultima della stessa
persona e dello stesso momento, così una carriera lunga non diventa ripetitiva. I campioni
mantengono battute fisse: fanno parte della trama.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081434.png" alt="Presentazione del rivale"><br><sub>Presentazione del rivale</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082203.png" alt="Vittoria nel Campionato Mondiale"><br><sub>Vittoria nel Campionato Mondiale</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-081959.png" alt="Campione del Playcenter"><br><sub>Campione del Playcenter</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-082043.png" alt="Campione dell'Underground"><br><sub>Campione dell'Underground</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082127.png" alt="Campione del Circuito Pro"><br><sub>Campione del Circuito Pro</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082208.png" alt="Campione del Campionato Mondiale"><br><sub>Campione del Campionato Mondiale</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-082330.png" alt="Campione del Torneo Segreto"><br><sub>Campione del Torneo Segreto</sub></td>
</tr>
</table>

## Il tabellone e il salvataggio

I tabelloni da 8 sono a eliminazione diretta; il giocatore è la prima testa di serie e
incontra il rivale più forte solo in finale. Le partite tra due CPU sono decise dal loro
`Rating`, senza essere giocate. Tutto ciò che è casuale viene da un **seme**, quindi il
salvataggio conserva solo "fase, seme, partite vinte" e `Bracket.Restore` ricostruisce
esattamente lo stesso tabellone.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081429.png" alt="Tabellone del Playcenter"><br><sub>Tabellone del Playcenter</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082258.png" alt="Tabellone del Torneo Segreto"><br><sub>Tabellone del Torneo Segreto</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-081443.png" alt="Partita della carriera"><br><sub>Partita della carriera</sub></td>
</tr>
</table>

## Bilanciamento per simulazione

Ogni fase è stata regolata facendo giocare le CPU di riferimento contro i suoi rivali (18
partite ciascuna: il più debole, uno intermedio e il campione, sei semi). Le CPU di
riferimento usano il boost come i rivali (tranne la principiante). Vittorie della CPU di
riferimento:

| Fase | Rookie | Challenger | Master |
|---|---|---|---|
| Playcenter | 15/18 | 18/18 | 18/18 |
| Underground | 1/18 | 14/18 | 18/18 |
| Circuito Pro | 1/18 | 8/18 | 18/18 |
| Campionato Mondiale | 0/18 | 2/18 | 16/18 |
| Torneo Segreto | 0/18 | 3/18 | 11/18 |

Il Playcenter lo vince anche il giocatore di riferimento più impacciato, e il torneo
segreto toglie ancora punti al maestro.

## Modalità debug

Nelle build Debug (`dotnet run`), **F9** vince e **F10** perde la partita in corso
attraverso gli eventi normali, quindi tabellone, reputazione e trofeo reagiscono
esattamente come in una partita vera. Le build Release non includono mai questi tasti
(`GameInfo.IsDebugBuild`). **Azzera carriera**, nella schermata della carriera, cancella
reputazione, titoli e capitoli e conserva il profilo.

Precedente: [3. Ricette](../03-how-to/README.it.md) · Successivo: [5. Audio](../05-audio/README.it.md)
