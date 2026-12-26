| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 3. Recetas

Guías paso a paso para los cambios más comunes, con los archivos que toca cada uno.
Los comentarios del código siguen en inglés, como el resto del proyecto.

## Añadir una pantalla (escena)

1. Crea `Scenes/MyScene.cs`, heredando de `Scene`.
2. Construye un `Menu` en el constructor y recibe la escena a la que volver.
3. Implementa `Update` (llamando a `_menu.Update(Input, Services.Audio)`) y `Draw`.
4. Ábrela desde otra escena: `Services.Scenes.Switch(new MyScene(Services, this));`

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

## Añadir un texto traducido

1. Añade la clave a **todos** los archivos de `Content/Lang/` (`en`, `pt-BR`, `es`, `it`, `de`).
2. Úsala: `Text.Get("my.key")`, o `Text.Format("my.key", valor)` para los marcadores `{0}`.
3. Ejecuta `dotnet test`. Falla si a un idioma le falta una clave, si falta una clave
   construida a partir de los datos del juego (por ejemplo `stage.{stage}` para una etapa
   nueva) o si un texto usa un carácter que las fuentes no pueden dibujar (solo se incluye
   Latin-1).
4. Mantén los textos cortos: las filas del menú tienen ancho fijo. Los textos largos
   (capítulos, frases, ayudas) se dibujan con `Renderer.DrawWrapped`, que los divide en
   líneas.

## Añadir un idioma

1. Copia `Content/Lang/en.json` a `Content/Lang/{código}.json` y traduce los valores.
2. Regístralo en `Localization/LanguageCatalog.cs` (`All` y, si quieres, `FromCulture`).
3. Si el idioma necesita caracteres fuera de Latin-1, añade un `CharacterRegion` a los
   archivos `.spritefont` de `Content/Fonts/` y usa una fuente que los contenga.

## Añadir una opción

1. Añade la propiedad a `Settings/GameSettings.cs` y limítala en `Sanitize`.
2. Añade un método a `Scenes/GameServices.cs` que la cambie, la aplique y la guarde.
3. Añade una fila a `Scenes/OptionsScene.cs` (`ChoiceItem`, `SliderItem` o `ButtonItem`).
4. Añade la etiqueta a los archivos de traducción.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-214919.png" alt="Opciones"><br><sub>Opciones</sub></td>
</tr>
</table>

## Añadir un modificador de mesa

1. Añade un valor a `TableModifier` en `Core/TableModifier.cs`.
2. Conviértelo en números en `TableModifiers.Apply`. Si ninguna regla existente sirve,
   añade una a `MatchRules` y úsala en `Core/Match.cs`.
3. Traduce `modifier.{Nombre}` y `modifier.{Nombre}.help`. La pantalla de partida rápida
   lo muestra automáticamente.
4. Para usarlo en la carrera, ponlo en `UndergroundRules` o `AlienTables`, en
   `Core/Career/Stages.cs`.
5. Añade un caso a `TableModifierTests.Every_modifier_produces_a_playable_match`.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-214921.png" alt="Partida rápida configurable"><br><sub>Partida rápida configurable</sub></td>
</tr>
</table>

## Ajustar la dificultad de una etapa

Todo está en `Core/Career/Stages.cs`:

- `StageCatalog.Get` define las **reglas** de cada etapa: sets, ancho de portería, límite
  de velocidad del disco, fricción.
- `Bands` define la **habilidad de los rivales**, del más débil al más fuerte: tiempo de
  reacción, velocidad del mazo, error de puntería, predicción de rebotes, agresividad y
  tiros de rebote.

No ajustes solo a ojo. Como `Match` es C# puro, un pequeño programa de consola juega
cientos de partidas entre una CPU de referencia (`CpuProfile.Rookie`, `Challenger`,
`Master`) y los rivales de una etapa en segundos. Los valores actuales se eligieron así;
los resultados están en el [capítulo 4](../04-career/README.es.md#equilibrio-por-simulación).

## Crear una persona de rival

1. Añade un valor a `RivalPersona` en `Core/Career/Stages.cs`.
2. Ajusta el perfil en `StageCatalog.CreateStyle` (por ejemplo, más agresividad y una
   distancia de guardia menor).
3. Traduce `persona.{Nombre}` y cuatro frases para cada momento: `line.{Nombre}.intro.0` a
   `.3`, `line.{Nombre}.win.0` a `.3` y `line.{Nombre}.lose.0` a `.3`. Las pruebas comprueban
   que existan; `CareerText.LinesPerMoment` indica cuántas son.

## Escribir un capítulo nuevo de la historia

La historia son datos. El campeón de una etapa se declara en `Champions` (identificador,
nombre, origen, persona); sus frases son `boss.{id}.intro`, `.win` y `.lose`. La página del
capítulo usa `chapter.{Etapa}.title` y `.text`, y la ceremonia del trofeo muestra
`epilogue.{Etapa}`. Una etapa nueva necesita estas claves, una entrada en `Bands`, sus
reglas en `StageCatalog.Get` y su multiplicador de reputación en `Reputation.Multiplier`.

## Añadir un efecto de sonido

1. Añade un valor a `SoundCue` en `Audio/AudioService.cs`.
2. Sintetízalo en el constructor de `AudioService` con `ToneGenerator.Generate`.
3. Reprodúcelo donde tenga sentido, normalmente en un manejador de eventos de la partida:
   `Services.Audio.Play(SoundCue.MyCue);`

## Cambiar la música

`Audio/Music/MenuTheme.cs` es la partitura: acordes, melodía, bajo y batería como listas de
notas. Cambia las notas, ejecuta el juego y escucha. Los `MusicTests` protegen las reglas
de comodidad (nada por encima de G5, melodía en la escala pentatónica de re menor, un bucle
completo de 16 compases).

## Capturar pantallas y vídeo

Ambos funcionan en builds Debug y Release. Las capturas van a `Imágenes/Air Hockey Pro/`
y los vídeos a `Vídeos/Air Hockey Pro/`.

- **F2** guarda un PNG de la pantalla virtual de 1280x720, sin las barras negras, sea cual
  sea el tamaño de la ventana.
- **F3** inicia y detiene una grabación MP4 (H.264, 60 fps). Un punto rojo parpadeante
  aparece en la ventana mientras se graba; no sale en el vídeo.

Un mensaje corto en la parte inferior de la ventana confirma que cada captura se guardó, o
explica un fallo (ffmpeg no encontrado, archivo no guardado). Igual que el punto
rojo, se dibuja solo en la ventana y nunca sale en las capturas ni en los vídeos.

La grabación necesita [ffmpeg](https://ffmpeg.org) en el `PATH` (en Windows:
`winget install Gyan.FFmpeg` y vuelve a abrir la terminal). Sin él, F3 no hace nada.

Cómo funciona (`Rendering/FrameCapture.cs`): después de `Renderer.EndFrame`, el frame sigue
en el `RenderTarget2D` del renderer. La captura llama a `SaveAsPng` sobre él; el grabador lo
copia con `GetData` y escribe los píxeles en bruto en la entrada estándar de un proceso
`ffmpeg`, que los codifica. A tener en cuenta:

- El vídeo no tiene sonido: MonoGame no expone la mezcla de audio. Usa OBS Studio cuando un
  tráiler necesite sonido.
- Leer la GPU en cada frame cuesta unos milisegundos, y el juego espera si ffmpeg se
  retrasa. No se pierde ningún frame, pero en una máquina lenta el juego va más lento
  mientras graba.
- Cerrar el juego detiene la grabación y deja igualmente un archivo reproducible.

> **Nota:** los vídeos no tienen sonido. MonoGame no expone la mezcla de audio, así que el grabador del juego (F3) captura solo la imagen.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-214916.png" alt="Menú principal"><br><sub>Menú principal</sub></td>
<td align="center"><a href="../media/videos/video-20261221-220248.mp4"><img src="../media/images/screenshot-20261221-220305.png" alt="Carrera: cuartos del Playcenter contra Bruno Campos"></a><br><sub>▶ Carrera: cuartos del Playcenter contra Bruno Campos</sub></td>
</tr>
</table>

## Generar las versiones de navegador y Android

Las dos compilan los mismos archivos del juego de escritorio; cada proyecto solo añade un punto
de entrada y una clase de plataforma. No están en la solución, porque necesitan herramientas
extra y el juego de escritorio no.

### Navegador

**Usa:** el proyecto `src/AirHockeyPro.Web`, .NET compilado a WebAssembly y una versión preliminar
de MonoGame, la primera con soporte web.

**Instala**, solo una vez (`dotnet-serve` es un pequeño servidor web para probar):

```bash
dotnet workload restore src/AirHockeyPro.Web/AirHockeyPro.Web.csproj
dotnet tool install -g dotnet-serve
```

**Genera y prueba:**

```bash
dotnet publish src/AirHockeyPro.Web -c Release -o artifacts/web
dotnet serve -d artifacts/web/wwwroot -p 8080
```

Abre `http://localhost:8080`. Abrir `index.html` desde el disco no funciona. Para publicar, sube el
contenido de `artifacts/web/wwwroot` a itch.io o GitHub Pages tal cual. Las partidas se guardan en
el navegador del jugador.

### Android

**Usa:** el proyecto `src/AirHockeyPro.Android`, el MonoGame estable, el Android SDK y un JDK. Visual
Studio no es necesario.

**Instala**, solo una vez. El segundo comando descarga el Android SDK y el JDK en `C:\android` y
acepta las licencias de Android; los dos últimos le dicen al build dónde están. En Linux y macOS,
cambia las carpetas y define las dos variables en tu shell.

```powershell
dotnet workload install android
dotnet build src/AirHockeyPro.Android -t:InstallAndroidDependencies -f net10.0-android "-p:AndroidSdkDirectory=C:\android\sdk" "-p:JavaSdkDirectory=C:\android\jdk" -p:AcceptAndroidSDKLicenses=True
[Environment]::SetEnvironmentVariable('ANDROID_HOME', 'C:\android\sdk', 'User')
[Environment]::SetEnvironmentVariable('JAVA_HOME', 'C:\android\jdk', 'User')
```

Después, abre una terminal nueva. Si usas Visual Studio, su carga de trabajo de desarrollo de .NET
MAUI sustituye este paso.

**Genera y prueba**, con un teléfono conectado (depuración USB activada) o un emulador abierto:

```bash
dotnet build src/AirHockeyPro.Android -t:Run
```

Para obtener un `.apk` y copiarlo al teléfono, usa `./scripts/publish.ps1 -Android`
([Publicar una release](#publicar-una-release)).

Para admitir otro sistema, implementa `Platform/IGamePlatform.cs` en un proyecto como estos.

## Publicar una release

`scripts/publish.ps1` genera los paquetes que descargan los jugadores. Funciona con
PowerShell 7.4+ (Windows, Linux o macOS):

1. Cambia la versión en **dos** lugares: `<Version>` en `AirHockeyPro.csproj` y
   `GameInfo.Version` (visible en el menú). El script se detiene si no coinciden.
2. Ejecuta `./scripts/publish.ps1` en la raíz del repositorio. Ejecuta las pruebas, publica un
   build Release autocontenido por sistema (el jugador no necesita .NET) y empaqueta cada uno en
   `artifacts/release/<versión>/`.
3. Crea la etiqueta `v<versión>` (por ejemplo `v1.2.0`) en GitHub y adjunta los paquetes a la release.

Por defecto se publican todos los sistemas de escritorio que admite MonoGame: Windows, Linux y
macOS, cada uno en x64 y ARM64. Elige menos con `-Runtimes win-x64, linux-x64`. Los builds
Release no incluyen las teclas de debug (F9/F10). Los paquetes de Windows son `.zip`; los de
Linux y macOS son `.tar.gz`, que conserva el permiso para ejecutar el juego. El build de macOS
no está notarizado por Apple, así que la primera vez el jugador debe autorizarlo en los
ajustes de privacidad y seguridad del sistema.

El script viene de la skill y encuentra solo el proyecto, el nombre y la versión. `-Web` añade
la versión de navegador en `.zip` y `-Android` añade un `.apk`, firmado con la clave de debug
del ordenador que lo genera: el teléfono solo actualiza el juego si el `.apk` nuevo tiene la
misma clave.

Anterior: [2. La vida de un frame y la física](../02-physics/README.es.md) · Siguiente: [4. Diseño de la carrera](../04-career/README.es.md)
