| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 3. Ricette

Guide passo passo per le modifiche più comuni, con i file coinvolti in ciascuna.
I commenti del codice restano in inglese, come il resto del progetto.

## Aggiungere una schermata (scena)

1. Crea `Scenes/MyScene.cs`, che eredita da `Scene`.
2. Costruisci un `Menu` nel costruttore e ricevi la scena a cui tornare.
3. Implementa `Update` (chiamando `_menu.Update(Input, Services.Audio)`) e `Draw`.
4. Aprila da un'altra scena: `Services.Scenes.Switch(new MyScene(Services, this));`

```csharp
/// <summary>Example screen with a single button.</summary>
public sealed class MyScene : Scene
{
    private readonly Menu _menu;

    /// <summary>Builds the menu.</summary>
    public MyScene(GameServices services, IScene back)
        : base(services)
    {
        _menu = new Menu { OnBack = () => Services.Scenes.Switch(back) }
            .Add(new ButtonItem(() => Text.Get("options.back"), () => Services.Scenes.Switch(back)));
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds) => _menu.Update(Input, Services.Audio);

    /// <inheritdoc />
    public override void Draw(Renderer renderer) => _menu.Draw(renderer);
}
```

## Aggiungere un testo tradotto

1. Aggiungi la chiave a **tutti** i file di `Content/Lang/` (`en`, `pt-BR`, `es`, `it`, `de`).
2. Usala: `Text.Get("my.key")`, oppure `Text.Format("my.key", valore)` per i segnaposto `{0}`.
3. Esegui `dotnet test`. Fallisce se a una lingua manca una chiave, se manca una chiave
   costruita dai dati del gioco (per esempio `stage.{stage}` per una fase nuova) o se un
   testo usa un carattere che i font non sanno disegnare (è incluso solo il Latin-1).
4. Tieni i testi brevi: le righe dei menu hanno una larghezza fissa. I testi lunghi
   (capitoli, battute, aiuti) vengono disegnati con `Renderer.DrawWrapped`, che li spezza
   in righe.

## Aggiungere una lingua

1. Copia `Content/Lang/en.json` in `Content/Lang/{codice}.json` e traduci i valori.
2. Registrala in `Localization/LanguageCatalog.cs` (`All` e, se vuoi, `FromCulture`).
3. Se la lingua ha bisogno di caratteri oltre il Latin-1, aggiungi un `CharacterRegion` ai
   file `.spritefont` di `Content/Fonts/` e usa un font che li contenga.

## Aggiungere un'opzione

1. Aggiungi la proprietà a `Settings/GameSettings.cs` e limitala in `Sanitize`.
2. Aggiungi un metodo a `Scenes/GameServices.cs` che la cambia, la applica e la salva.
3. Aggiungi una riga a `Scenes/OptionsScene.cs` (`ChoiceItem`, `SliderItem` o `ButtonItem`).
4. Aggiungi l'etichetta ai file di traduzione.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-214919.png" alt="Opzioni"><br><sub>Opzioni</sub></td>
</tr>
</table>

## Aggiungere un modificatore di tavolo

1. Aggiungi un valore a `TableModifier` in `Core/TableModifier.cs`.
2. Trasformalo in numeri in `TableModifiers.Apply`. Se nessuna regola esistente va bene,
   aggiungine una a `MatchRules` e usala in `Core/Match.cs`.
3. Traduci `modifier.{Nome}` e `modifier.{Nome}.help`. La schermata della partita veloce lo
   elenca automaticamente.
4. Per usarlo nella carriera, mettilo in `UndergroundRules` o `AlienTables`, in
   `Core/Career/Stages.cs`.
5. Aggiungi un caso a `TableModifierTests.Every_modifier_produces_a_playable_match`.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-214921.png" alt="Partita rapida personalizzabile"><br><sub>Partita rapida personalizzabile</sub></td>
</tr>
</table>

## Regolare la difficoltà di una fase

Tutto si trova in `Core/Career/Stages.cs`:

- `StageCatalog.Get` definisce le **regole** di ogni fase: set, larghezza della porta,
  limite di velocità del disco, attrito.
- `Bands` definisce l'**abilità dei rivali**, dal più debole al più forte: tempo di
  reazione, velocità della racchetta, errore di mira, previsione dei rimbalzi, aggressività
  e tiri di sponda.

Non regolare solo a sensazione. Poiché `Match` è C# puro, un piccolo programma da console
gioca centinaia di partite tra una CPU di riferimento (`CpuProfile.Rookie`, `Challenger`,
`Master`) e i rivali di una fase in pochi secondi. I valori attuali sono stati scelti così;
i risultati sono nel [capitolo 4](../04-career/README.it.md#bilanciamento-per-simulazione).

## Creare una persona di rivale

1. Aggiungi un valore a `RivalPersona` in `Core/Career/Stages.cs`.
2. Modifica il profilo in `StageCatalog.CreateStyle` (per esempio, più aggressività e una
   distanza di guardia minore).
3. Traduci `persona.{Nome}` e quattro battute per ogni momento: `line.{Nome}.intro.0` fino a
   `.3`, `line.{Nome}.win.0` fino a `.3` e `line.{Nome}.lose.0` fino a `.3`. I test
   controllano che esistano; `CareerText.LinesPerMoment` dice quante sono.

## Scrivere un nuovo capitolo della storia

La storia è fatta di dati. Il campione di una fase è dichiarato in `Champions`
(identificatore, nome, origine, persona); le sue battute sono `boss.{id}.intro`, `.win` e
`.lose`. La pagina del capitolo usa `chapter.{Fase}.title` e `.text`, e la cerimonia del
trofeo mostra `epilogue.{Fase}`. Una fase nuova ha bisogno di queste chiavi, di una voce in
`Bands`, delle sue regole in `StageCatalog.Get` e del moltiplicatore di reputazione in
`Reputation.Multiplier`.

## Aggiungere un effetto sonoro

1. Aggiungi un valore a `SoundCue` in `Audio/AudioService.cs`.
2. Sintetizzalo nel costruttore di `AudioService` con `ToneGenerator.Generate`.
3. Riproducilo dove ha senso, di solito in un gestore di eventi della partita:
   `Services.Audio.Play(SoundCue.MyCue);`

## Cambiare la musica

`Audio/Music/MenuTheme.cs` è lo spartito: accordi, melodia, basso e batteria come liste di
note. Cambia le note, avvia il gioco e ascolta. I `MusicTests` proteggono le regole di
comfort (niente sopra G5, melodia sulla scala pentatonica di re minore, un loop completo di
16 battute).

## Catturare screenshot e video

Entrambi funzionano nelle build Debug e Release. Gli screenshot vanno in `Immagini/Air Hockey Pro/`
e i video in `Video/Air Hockey Pro/`.

- **F2** salva un PNG dello schermo virtuale 1280x720, senza le bande nere, qualunque sia la
  dimensione della finestra.
- **F3** avvia e ferma una registrazione MP4 (H.264, 60 fps). Un punto rosso lampeggiante
  appare sulla finestra durante la registrazione; non finisce nel video.

Un breve messaggio in fondo alla finestra conferma che ogni cattura è stata salvata, o
spiega un errore (ffmpeg non trovato, file non salvato). Come il punto rosso, viene disegnato
solo sulla finestra e non compare mai negli screenshot o nei video.

La registrazione richiede [ffmpeg](https://ffmpeg.org) nel `PATH` (su Windows:
`winget install Gyan.FFmpeg`, poi riapri il terminale). Senza, F3 non fa nulla.

Come funziona (`Rendering/FrameCapture.cs`): dopo `Renderer.EndFrame`, il frame resta nel
`RenderTarget2D` del renderer. Lo screenshot chiama `SaveAsPng` su di esso; il registratore
lo copia con `GetData` e scrive i pixel grezzi sullo standard input di un processo `ffmpeg`,
che li codifica. Da sapere:

- Il video è muto: MonoGame non espone il mix audio. Usa OBS Studio quando un trailer ha
  bisogno del suono.
- Leggere la GPU a ogni frame costa qualche millisecondo, e il gioco aspetta se ffmpeg resta
  indietro. Nessun frame va perso, ma su una macchina lenta il gioco rallenta durante la
  registrazione.
- Chiudere il gioco ferma la registrazione e lascia comunque un file riproducibile.

> **Nota:** i video non hanno audio. MonoGame non espone il mix audio, quindi il registratore del gioco (F3) cattura solo l'immagine.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-214916.png" alt="Menu principale"><br><sub>Menu principale</sub></td>
<td align="center"><a href="../media/videos/video-20261221-220248.mp4"><img src="../media/images/screenshot-20261221-220305.png" alt="Carriera: quarti del Playcenter contro Bruno Campos"></a><br><sub>▶ Carriera: quarti del Playcenter contro Bruno Campos</sub></td>
</tr>
</table>

## Generare le versioni browser e Android

Entrambe compilano gli stessi file del gioco desktop; ogni progetto aggiunge solo un punto di
ingresso e una classe di piattaforma. Non sono nella solution, perché richiedono strumenti
extra e il gioco desktop no.

### Browser

**Usa:** il progetto `src/AirHockeyPro.Web`, .NET compilato in WebAssembly e un'anteprima di
MonoGame, la prima con supporto web.

**Installa**, una sola volta (`dotnet-serve` è un piccolo server web per le prove):

```bash
dotnet workload restore src/AirHockeyPro.Web/AirHockeyPro.Web.csproj
dotnet tool install -g dotnet-serve
```

**Genera e prova:**

```bash
dotnet publish src/AirHockeyPro.Web -c Release -o artifacts/web
dotnet serve -d artifacts/web/wwwroot -p 8080
```

Apri `http://localhost:8080`. Aprire `index.html` dal disco non funziona. Per pubblicare, carica il
contenuto di `artifacts/web/wwwroot` su itch.io o GitHub Pages così com'è. I salvataggi restano nel
browser del giocatore.

### Android

**Usa:** il progetto `src/AirHockeyPro.Android`, il MonoGame stabile, l'Android SDK e un JDK. Visual
Studio non è necessario.

**Installa**, una sola volta. Il secondo comando scarica l'Android SDK e il JDK in `C:\android` e
accetta le licenze di Android; gli ultimi due dicono al build dove si trovano. Su Linux e macOS,
cambia le cartelle e definisci le due variabili nella tua shell.

```powershell
dotnet workload install android
dotnet build src/AirHockeyPro.Android -t:InstallAndroidDependencies -f net10.0-android "-p:AndroidSdkDirectory=C:\android\sdk" "-p:JavaSdkDirectory=C:\android\jdk" -p:AcceptAndroidSDKLicenses=True
[Environment]::SetEnvironmentVariable('ANDROID_HOME', 'C:\android\sdk', 'User')
[Environment]::SetEnvironmentVariable('JAVA_HOME', 'C:\android\jdk', 'User')
```

Poi apri un nuovo terminale. Se usi Visual Studio, il suo carico di lavoro per lo sviluppo .NET MAUI
sostituisce questo passo.

**Genera e prova**, con un telefono collegato (debug USB attivo) o un emulatore aperto:

```bash
dotnet build src/AirHockeyPro.Android -t:Run
```

Per avere un `.apk` da copiare sul telefono, usa `./scripts/publish.ps1 -Android`
([Pubblicare una release](#pubblicare-una-release)).

Per supportare un altro sistema, implementa `Platform/IGamePlatform.cs` in un progetto come
questi.

## Pubblicare una release

`scripts/publish.ps1` crea i pacchetti che i giocatori scaricano. Funziona con PowerShell 7.4+
(Windows, Linux o macOS):

1. Cambia la versione in **due** punti: `<Version>` in `AirHockeyPro.csproj` e
   `GameInfo.Version` (mostrata nel menu). Lo script si ferma se non coincidono.
2. Esegui `./scripts/publish.ps1` dalla radice del repository. Esegue i test, pubblica una
   build Release autonoma per ogni sistema (il giocatore non ha bisogno di .NET) e crea
   un pacchetto per ciascuna in `artifacts/release/<versione>/`.
3. Crea il tag `v<versione>` (per esempio `v1.2.0`) su GitHub e allega i pacchetti alla release.

Per impostazione predefinita si pubblicano tutti i sistemi desktop supportati da MonoGame:
Windows, Linux e macOS, ciascuno in x64 e ARM64. Scegline meno con
`-Runtimes win-x64, linux-x64`. Le build Release non includono i tasti di debug (F9/F10). I
pacchetti per Windows sono `.zip`; quelli per Linux e macOS sono `.tar.gz`, che conserva il
permesso di eseguire il gioco. La build per macOS non è autenticata da Apple, quindi al primo
avvio il giocatore deve autorizzarla nelle impostazioni di privacy e sicurezza del sistema.

Lo script viene dalla skill e trova da solo il progetto, il nome e la versione. `-Web`
aggiunge la versione browser in `.zip` e `-Android` aggiunge un `.apk`, firmato con la chiave
di debug del computer che lo genera: il telefono aggiorna il gioco solo se il nuovo `.apk` ha
la stessa chiave.

Precedente: [2. La vita di un frame e la fisica](../02-physics/README.it.md) · Successivo: [4. Design della carriera](../04-career/README.it.md)
