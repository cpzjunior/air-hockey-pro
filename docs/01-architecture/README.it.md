| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 1. Architettura

Questo capitolo spiega **come è organizzato il codice e perché**. Air Hockey Pro è il
secondo gioco della serie e mantiene l'architettura di
[Paddle Grand Master](https://github.com/cpzjunior/paddle-grand-master): se hai letto quel
progetto, quasi tutto ti sembrerà familiare, e l'ultima tabella mostra cosa è cambiato.

## La regola principale: il Core non conosce MonoGame

```mermaid
flowchart TD
    Program --> AirHockeyGame
    AirHockeyGame -->|crea| Services[GameServices]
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
    subgraph Core [Core: C# puro, senza MonoGame]
        Match
        Mallet
        Puck
        CpuController
        Career
        EventBus
    end
```

Tutto ciò che sta in `Core/` è C# puro. Usa `System.Numerics.Vector2`, mai i tipi di
MonoGame. Le frecce puntano solo **verso** il Core, mai verso l'esterno.

Perché è importante:

- **Testabile.** La fisica, la CPU e la carriera girano dentro i test unitari, in
  millisecondi, senza finestra. `CpuTests.Master_beats_rookie` gioca una partita intera tra
  due CPU.
- **Riutilizzabile.** Le partite veloci e quelle della carriera usano la stessa classe
  `Match`; cambiano solo le `MatchRules`.
- **Simulabile.** Poiché una partita è solo C#, la difficoltà di ogni fase è stata regolata
  simulando centinaia di partite CPU contro CPU (vedi il [capitolo 4](../04-career/README.it.md)).

## Cartella per cartella

| Cartella | Cosa contiene | Equivalente nelle applicazioni aziendali |
|---|---|---|
| `Core/` | Tavolo, disco, racchetta, fisica, punteggio, modificatori di tavolo, bus di eventi | Dominio |
| `Core/Controllers/` | L'interfaccia di controllo, i profili e il cervello della CPU | Servizi di dominio |
| `Core/Career/` | Fasi, rivali, reputazione, tabellone, progresso della carriera | Dominio (un altro aggregato) |
| `Scenes/` | Una classe per schermata, la macchina a stati delle scene, il disegno del tavolo | Applicazione / controller |
| `Scenes/Career/` | Centro della carriera, capitoli, presentazione, tabellone, trofeo, profilo | Applicazione |
| `UI/` | Il componente `Menu` usato da tutte le schermate | Componenti UI |
| `Rendering/` | Primitive di disegno e testo, temi di colore, posizione del tavolo | Infrastruttura (output) |
| `Input/` | Tastiera, mouse, gamepad, tocco e testo digitato | Infrastruttura (input) |
| `Platform/` | Ciò che cambia tra desktop, browser e Android | Adattatori (porte) |
| `Audio/`, `Audio/Music/` | Effetti sonori e musica sintetizzati nel codice | Infrastruttura |
| `Localization/` | Traduzioni lette da `Content/Lang/*.json` | Infrastruttura |
| `Settings/` | Preferenze e carriera salvate in JSON | Infrastruttura (persistenza) |
| `AirHockeyGame.cs` | Crea e collega tutto | Composition root (il `Program.cs` di un'API) |

C'è un solo progetto del gioco: i livelli sono separati per cartella e namespace, non per
assembly. Basta per un gioco di queste dimensioni e mantiene semplice la compilazione.

## Un gioco, più piattaforme

`Platform/IGamePlatform.cs` elenca tutto ciò che cambia tra i sistemi: dove vanno i salvataggi,
se il gioco può chiudersi, quali controlli esistono, come si scrive un nome. Le scene fanno
domande ("posso uscire?") e non controllano mai su quale sistema si trovano.

| Progetto | Classe di piattaforma | Salvataggi | Resta fuori |
|---|---|---|---|
| `src/AirHockeyPro` | `DesktopPlatform` | File | — |
| `src/AirHockeyPro.Web` | `WebPlatform` | `localStorage` del browser | Catture, "Esci" |
| `src/AirHockeyPro.Android` | `AndroidPlatform` | File dell'applicazione | Catture, opzioni della finestra |

I progetti web e Android includono i file del progetto desktop, invece di fare riferimento a
una libreria, perché ognuno compila con un pacchetto MonoGame diverso.

## Due sistemi di coordinate

Il Core misura tutto in **unità del tavolo**, con (0, 0) nell'angolo in alto a sinistra
della superficie di gioco. Lo schermo è un'area virtuale fissa di 1280x720.
`Rendering/TableLayout.cs` è l'unico punto che sa dove si trova il tavolo sullo schermo, e
converte nei due sensi:

- `TableLayout.ToScreen` quando disegna racchette e dischi;
- `TableLayout.ToTable` quando il controllo del mouse trasforma il cursore in un bersaglio.

Spostare il tavolo sullo schermo significa cambiare una costante; la fisica non se ne
accorge.

## Cosa cambia rispetto a un'applicazione aziendale

| Applicazione aziendale | Questo gioco | Perché |
|---|---|---|
| Le richieste vanno e vengono | Un **ciclo** gira 60 volte al secondo | Il mondo cambia anche se nessuno clicca |
| I/O asincrono ovunque | Tutto è **sincrono** dentro un frame | Un frame deve finire in circa 16 ms, in modo prevedibile |
| Repository, ORM | Un file JSON per oggetto (`JsonFileStore<T>`) | Dati piccoli e locali |
| I servizi si chiamano a vicenda | La partita **pubblica eventi**; gli altri reagiscono | Aggiungere una reazione non tocca mai la partita |
| Contenitore di dependency injection | Un **composition root** scritto a mano | Pochi servizi; il collegamento esplicito è più facile da seguire |

Un *Entity Component System* (ECS) converrebbe con migliaia di oggetti simili. Qui ci sono
due racchette e uno o due dischi, quindi poche classi con nomi chiari sono più leggibili.

## Pattern, e dove trovarli

| Pattern | Dove | In una frase |
|---|---|---|
| Macchina a stati | `Scenes/SceneManager.cs`, `Core/Match.cs` (`MatchPhase`) | Uno stato alla volta; le transizioni sono esplicite |
| Observer / bus di eventi | `Core/Events/` | Chi pubblica non conosce chi ascolta |
| Strategy | `IMalletController`: tastiera, mouse, gamepad, CPU | Stessa interfaccia, comportamenti intercambiabili |
| Command | `MalletCommand` | Il controllo dice cosa vuole; la racchetta decide cosa è permesso |
| Composition root | `AirHockeyGame.LoadContent` | Tutti i servizi vengono creati in un solo punto |
| Value object / record | `MatchRules`, `Rival`, `ReputationGain` | Dati immutabili, modificati con `with` |
| Regole guidate dai dati | `TableModifiers.Apply`, `StageCatalog` | Le varianti nuove sono dati nuovi, non percorsi nuovi nel codice |
| Casualità con seme | `Bracket`, test, simulazioni | Stesso seme, stesso risultato: salvataggi e test riproducibili |

## Cosa è cambiato da Paddle Grand Master

| Tema | Paddle Grand Master | Air Hockey Pro |
|---|---|---|
| Movimento | La racchetta scorre su un asse | La racchetta si muove libera in 2D nella sua metà |
| Collisione | Test di spazzata contro la faccia piatta della racchetta | Cerchio contro cerchio, con sotto-passi di fisica |
| Forza del tiro | Dove la palla colpisce la racchetta, più il boost | La velocità della racchetta passa al disco, più un boost caricabile |
| CPU | Prevede dove arriva la palla | Sceglie un piano: proteggere la porta, bloccare o attaccare |
| Perdere tempo | Impossibile: la palla non si ferma mai | La regola del possesso di 7 secondi |
| Progressione | Vincere una fase apre la successiva | Reputazione, capitoli, campioni con un nome |

Le parti comuni (scene, menu, localizzazione, audio, impostazioni, script di release) sono
state **copiate e adattate**, non spostate in una libreria condivisa. Ogni gioco della
serie è pensato per essere letto da solo, dall'inizio alla fine, senza dover prima capire
un secondo repository.

## Regole di qualità garantite dalla compilazione

Si trovano in `Directory.Build.props` e `AirHockeyPro.csproj`:

- **I warning sono errori** (`TreatWarningsAsErrors`).
- **Niente implicit usings**: ogni file elenca ciò che usa.
- **Nullable reference types**: il compilatore segnala i possibili `null`.
- **Documentazione XML obbligatoria**: un tipo o membro pubblico senza `/// <summary>`
  rompe la compilazione (warning `CS1591`). Anche i membri privati sono documentati, per
  convenzione.

Successivo: [2. La vita di un frame e la fisica](../02-physics/README.it.md)
