| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# Air Hockey Pro: The Path to Glory

Un gioco arcade di air hockey realizzato con MonoGame (C#/.NET). Parti dalla sala giochi
del centro commerciale e arriva al circuito professionistico, al palco mondiale e a un
torneo segreto contro gli alieni, oppure prepara una partita veloce esattamente come vuoi.

È un **gioco didattico**, realizzato con la skill
[create-didactic-monogame](https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame): il codice è
interamente documentato e la [documentazione](#impara-dal-codice) spiega come e perché è
costruito così.

## Caratteristiche

- **Vera fisica da air hockey:** la racchetta si muove liberamente nella tua metà e la sua
  velocità passa al disco, quindi attraversare il disco con la racchetta in movimento è un
  tiro forte. Attrito, rimbalzi sulle sponde, porte come aperture nella parete e la regola
  dei 7 secondi.
- **Carriera con una storia:** cinque capitoli (Playcenter, Underground, Circuito Pro,
  Campionato Mondiale, Torneo Segreto), ognuno con i suoi tavoli, le sue regole e un
  campione con un nome. Guadagna **reputazione** e gradi per aprire nuove fasi; i rivali
  hanno stili e cose da dire.
- **Boost caricabile:** i colpi riempiono una barra; quando è piena, attivala e il tuo
  prossimo colpo diventa un tiro ben oltre il normale limite di velocità.
- **Tavoli speciali:** porte piccole, disco pesante, tavolo scivoloso, due dischi, un
  vortice al centro e il caos cosmico del boss finale.
- **Partita veloce:** gol per set, numero di set, scarto di 2, dimensione della porta e
  della racchetta, velocità del disco, difficoltà della CPU, boost, regola del possesso e
  tavolo speciale.
- **Opzioni:** 5 lingue (English, Português, Español, Italiano, Deutsch); volume generale,
  della musica e degli effetti; mouse, tastiera o gamepad; schermo intero; 4 temi di
  colore; colore della racchetta; e un interruttore per gli effetti di movimento.
- **Nessun file audio:** effetti e musica del menu sono sintetizzati nel codice.

## Screenshot

> Le catture mostrano il gioco in inglese; cambia la lingua in **Opzioni**.

<table>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261221-214916.png" alt="Menu principale"><br><sub>Menu principale</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-214926.png" alt="Disco con la scia"><br><sub>Disco con la scia</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-215904.png" alt="Disco con boost (dorato)"><br><sub>Disco con boost (dorato)</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261221-215400.png" alt="Risultato della partita"><br><sub>Risultato della partita</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-215306.png" alt="Schermata della carriera"><br><sub>Schermata della carriera</sub></td>
</tr>
</table>

## Video

> **Nota:** i video non hanno audio. MonoGame non espone il mix audio, quindi il registratore del gioco (F3) cattura solo l'immagine.

Clicca su un'immagine per aprire il video.

<table>
<tr>
<td align="center"><a href="docs/media/videos/video-20261221-220248.mp4"><img src="docs/media/images/screenshot-20261221-220305.png" alt="Carriera: quarti del Playcenter contro Bruno Campos"></a><br><sub>▶ Carriera: quarti del Playcenter contro Bruno Campos</sub></td>
<td align="center"><a href="docs/media/videos/video-20261221-215929.mp4"><img src="docs/media/images/screenshot-20261221-220000.png" alt="Partita rapida con due dischi"></a><br><sub>▶ Partita rapida con due dischi</sub></td>
<td align="center"><a href="docs/media/videos/video-20261221-215844.mp4"><img src="docs/media/images/screenshot-20261221-215904.png" alt="Partita rapida con boost"></a><br><sub>▶ Partita rapida con boost</sub></td>
</tr>
</table>

## Requisiti

Il gioco desktop richiede solo il [.NET 10 SDK](https://dotnet.microsoft.com/download). Le altre
versioni sono facoltative:

| Versione | Progetto | MonoGame | Cosa installare oltre a .NET |
|---|---|---|---|
| Desktop (Windows, Linux, macOS) | `src/AirHockeyPro` | DesktopGL 3.8.6.1 | Niente |
| Browser | `src/AirHockeyPro.Web` | WebGL2 3.8.7-preview.1 (un'anteprima) | Workload `wasm-tools` |
| Android 9 o successivo | `src/AirHockeyPro.Android` | Android 3.8.6.1 | Workload `android`, Android SDK e un JDK |

I comandi sono in [Generare le versioni browser e Android](docs/03-how-to/README.it.md#generare-le-versioni-browser-e-android).

## Esecuzione

```bash
dotnet run --project src/AirHockeyPro
dotnet test
```

La prima compilazione ripristina gli strumenti di contenuto di MonoGame
(`.config/dotnet-tools.json`) e genera i font.

## Come si gioca

| | Mouse | Tastiera | Gamepad | Tocco |
|---|---|---|---|---|
| Muovere la racchetta | Muovi il mouse | WASD o frecce | Levetta sinistra o croce direzionale | Trascina un dito |
| Boost (con la barra piena) | Clic sinistro | Spazio | A o X | Pulsante BOOST |
| Menu | Passaggio del mouse, clic, rotella | Frecce, Invio, Esc | Croce, A, B | Pulsanti sullo schermo, o due tocchi sulla riga |
| Pausa | — | Esc o P | Start | Pulsante nell'angolo |
| Schermo intero | — | F11 o Alt+Invio | — | — |
| Screenshot | — | F2 | — | — |
| Registrare un video (serve ffmpeg) | — | F3 | — | — |

Il mouse è il controllo predefinito e il più naturale; cambialo in **Opzioni**. Colpisci il
disco con la racchetta in movimento per tirare forte e usa le sponde laterali per i tiri di
sponda. Ogni colpo riempie la tua barra del **boost** (i tiri forti la riempiono di più);
quando è piena, attivala e il tuo prossimo colpo sarà più veloce di qualsiasi tiro normale.
Il disco può restare al massimo 7 secondi in una metà; poi passa all'altra.

Nelle build Debug, **F9** vince e **F10** perde la partita in corso, comodo per esplorare
gli ultimi capitoli ([dettagli](docs/04-career/README.it.md#modalità-debug)). Per
ricominciare, usa **Azzera carriera** nella schermata della carriera.

## Impara dal codice

| Capitolo | Cosa imparerai |
|---|---|
| [1. Architettura](docs/01-architecture/README.it.md) | Livelli, la regola "il Core non conosce MonoGame", pattern, cosa è cambiato dal primo gioco |
| [2. La vita di un frame e la fisica](docs/02-physics/README.it.md) | Game loop, comandi, sotto-passi, attrito, collisioni tra cerchi, velocità della racchetta nel disco |
| [3. Ricette](docs/03-how-to/README.it.md) | Aggiungere una schermata, un testo, una lingua, un'opzione, un tavolo, una persona, un capitolo, un suono |
| [4. Design della carriera](docs/04-career/README.it.md) | Fasi, reputazione, storia come dati, campioni, tabellone, bilanciamento per simulazione |
| [5. Audio](docs/05-audio/README.it.md) | Come si sintetizzano suoni e musica senza file |

Regole garantite dalla compilazione: i warning sono errori, niente implicit usings,
nullable reference types e **documentazione XML obbligatoria** per ogni membro pubblico.

## Release

`scripts/publish.ps1` esegue i test e genera un pacchetto autonomo per sistema in
`artifacts/release/<versione>/` ([dettagli](docs/03-how-to/README.it.md#pubblicare-una-release)).

## Contributi e licenza

I contributi sono benvenuti: vedi il [CONTRIBUTING](CONTRIBUTING.it.md). Il codice è sotto
la [licenza MIT](LICENSE).

## Crediti

Concept originale: [Air Hockey Pro: The Path to Glory](https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/air-hockey-pro-the-path-to-glory), dal
repository [project-ideas](https://github.com/cpzjunior/project-ideas).

Font: [Archivo Black](https://github.com/Omnibus-Type/ArchivoBlack) e Anonymous Pro
(Mark Simonson), entrambi sotto la SIL Open Font License (vedi `src/AirHockeyPro/Content/Fonts`).
Musica ed effetti sonori: originali, generati dal codice del gioco.
