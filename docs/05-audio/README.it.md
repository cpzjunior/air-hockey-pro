| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 5. Audio: suoni e musica senza file audio

Il gioco non include nessun file `.wav` o `.mp3`. Ogni suono viene **sintetizzato nel
codice** all'avvio e consegnato a MonoGame come `SoundEffect`. La tecnica è la stessa di
Paddle Grand Master; i suoni e la musica sono nuovi.

## Come nasce un suono

Il suono è una lista di numeri (*campioni*), decine di migliaia al secondo, che descrivono
come si muove l'altoparlante. `ToneGenerator` scrive quei numeri:

1. **Oscillatore:** un'onda che si ripete. L'onda *quadra* suona ruvida (l'arcade
   classico); quella *triangolare* suona morbida, più vicina a un flauto.
2. **Inviluppo:** il volume del suono nel tempo. Una salita rapida evita i clic; la
   dissolvenza dà il "blip".
3. **PCM a 16 bit:** ogni campione diventa un numero tra -32768 e 32767, il formato che
   MonoGame riproduce.

## I suoni dell'air hockey

| Suono | Ricetta | Sensazione |
|---|---|---|
| `MalletHit` | Triangolare, 880 → 620 Hz, 45 ms | Un breve "clac" di plastica |
| `WallHit` | Triangolare, 330 → 280 Hz, 40 ms | Un colpo più grave e più piano |
| `Goal` | Quadra, 220 → 90 Hz, 300 ms | Il disco che cade nella fessura |
| `Foul` | Quadra morbida, 180 Hz, 350 ms | Un cicalino, non una punizione |
| `BoostReady` | Triangolare morbida, 660 → 1320 Hz | "Il tuo boost è pronto" |
| `BoostShot` | Quadra, 220 → 880 Hz, 180 ms | Un sibilo che sale con il tiro |
| `Serve`, `SetWon`, `MatchWon` | Toni ascendenti | Inizio e festa |

Il tono del colpo sale con la velocità del disco, e ogni colpo arriva dal lato della
racchetta che l'ha dato: anche a occhi chiusi si capisce la forza e il punto.

## La musica

`Audio/Music/` contiene un minuscolo sintetizzatore:

- `Song` e `Note` descrivono la musica come dati (altezza, inizio, durata, strumento).
- `MenuTheme` è lo spartito: 16 battute di musica da sala giochi con un tocco funk a 118
  BPM in re minore, accordi Dm7 - G - Bbmaj7 - C e una parte centrale più calma (Gm - Am -
  Bb - C) senza batteria.
- Il **basso è sincopato**: la tonica sul tempo, poi note brevi tra i tempi, una delle
  quali un'ottava sopra. È questo movimento in levare a dare il groove.
- `SongRenderer` trasforma lo spartito in campioni: melodia, accordi spezzati, basso e una
  grancassa morbida, poi un leggero filtro passa-basso.

### Regole che la rendono piacevole per ore

| Regola | Perché | Controllata da |
|---|---|---|
| Melodia solo su re, fa, sol, la e do (pentatonica di re minore) | Nessuna nota dissonante | `MusicTests` |
| Niente sopra G5 (784 Hz) | Le note acute stancano l'orecchio | `MusicTests` |
| Un loop completo di 16 battute (64 tempi) | Il loop non inciampa mai | `MusicTests` |
| Onde triangolari e filtro passa-basso | Timbro morbido, senza asprezze | — |
| Pause e una parte senza batteria | L'orecchio riposa | — |
| Picco di 0,55 | Mai più forte del gioco | `MusicTests` (picco) |

`MusicService` la ripete con dissolvenze: suona nei menu, si spegne durante le partite e
riprende da dove si era fermata.

Precedente: [4. Design della carriera](../04-career/README.it.md) · Torna al [README](../../README.it.md)
