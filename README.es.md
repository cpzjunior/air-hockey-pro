| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# Air Hockey Pro: The Path to Glory

Un juego de air hockey estilo arcade hecho con MonoGame (C#/.NET). Sube desde los
recreativos del centro comercial hasta el circuito profesional, el escenario mundial y un
torneo secreto contra alienígenas, o arma una partida rápida exactamente a tu gusto.

Es un **juego didáctico**, hecho con la skill
[create-didactic-monogame](https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame): el código está
totalmente documentado y la [documentación](#aprende-del-código) explica cómo y por qué está
construido así.

## Características

- **Física de air hockey de verdad:** el mazo se mueve libremente por tu mitad y su
  velocidad pasa al disco, así que atravesar el disco con el mazo en movimiento es un tiro
  fuerte. Fricción, rebotes en las bandas, porterías como aberturas en la pared y la regla
  de los 7 segundos.
- **Carrera con historia:** cinco capítulos (Playcenter, Underground, Circuito
  Profesional, Campeonato Mundial, Torneo Secreto), cada uno con sus mesas, reglas y un
  campeón con nombre. Gana **reputación** y rangos para abrir nuevas etapas; los rivales
  tienen estilos y cosas que decir.
- **Boost cargable:** los golpes llenan una barra; cuando está llena, actívala y tu
  siguiente golpe será un tiro muy por encima del límite normal de velocidad.
- **Mesas especiales:** porterías pequeñas, disco pesado, mesa resbaladiza, dos discos, un
  vórtice en el centro y el caos cósmico del jefe final.
- **Partida rápida:** goles por set, número de sets, ventaja de 2, tamaño de portería y de
  mazo, velocidad del disco, dificultad de la CPU, boost, regla de posesión y mesa especial.
- **Opciones:** 5 idiomas (English, Português, Español, Italiano, Deutsch); volumen
  general, de música y de efectos; ratón, teclado o mando; pantalla completa; 4 temas de
  color; color del mazo; y un interruptor para los efectos de movimiento.
- **Sin archivos de sonido:** los efectos y la música del menú se sintetizan en el código.

## Capturas de pantalla

> Las capturas muestran el juego en inglés; cambia el idioma en **Opciones**.

<table>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261221-214916.png" alt="Menú principal"><br><sub>Menú principal</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-214926.png" alt="Disco con su estela"><br><sub>Disco con su estela</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-215904.png" alt="Disco con boost (dorado)"><br><sub>Disco con boost (dorado)</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261221-215400.png" alt="Resultado del partido"><br><sub>Resultado del partido</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-215306.png" alt="Pantalla de la carrera"><br><sub>Pantalla de la carrera</sub></td>
</tr>
</table>

## Vídeos

> **Nota:** los vídeos no tienen sonido. MonoGame no expone la mezcla de audio, así que el grabador del juego (F3) captura solo la imagen.

Haz clic en una imagen para abrir el vídeo.

<table>
<tr>
<td align="center"><a href="docs/media/videos/video-20261221-220248.mp4"><img src="docs/media/images/screenshot-20261221-220305.png" alt="Carrera: cuartos del Playcenter contra Bruno Campos"></a><br><sub>▶ Carrera: cuartos del Playcenter contra Bruno Campos</sub></td>
<td align="center"><a href="docs/media/videos/video-20261221-215929.mp4"><img src="docs/media/images/screenshot-20261221-220000.png" alt="Partida rápida con dos discos"></a><br><sub>▶ Partida rápida con dos discos</sub></td>
<td align="center"><a href="docs/media/videos/video-20261221-215844.mp4"><img src="docs/media/images/screenshot-20261221-215904.png" alt="Partida rápida con boost"></a><br><sub>▶ Partida rápida con boost</sub></td>
</tr>
</table>

## Requisitos

El juego de escritorio solo necesita el [.NET 10 SDK](https://dotnet.microsoft.com/download). Las
otras versiones son opcionales:

| Versión | Proyecto | MonoGame | Qué instalar además de .NET |
|---|---|---|---|
| Escritorio (Windows, Linux, macOS) | `src/AirHockeyPro` | DesktopGL 3.8.6.1 | Nada |
| Navegador | `src/AirHockeyPro.Web` | WebGL2 3.8.7-preview.1 (versión preliminar) | Workload `wasm-tools` |
| Android 9 o posterior | `src/AirHockeyPro.Android` | Android 3.8.6.1 | Workload `android`, Android SDK y un JDK |

Los comandos están en [Generar las versiones de navegador y Android](docs/03-how-to/README.es.md#generar-las-versiones-de-navegador-y-android).

## Ejecutar

```bash
dotnet run --project src/AirHockeyPro
dotnet test
```

La primera compilación restaura las herramientas de contenido de MonoGame
(`.config/dotnet-tools.json`) y genera las fuentes.

## Cómo jugar

| | Ratón | Teclado | Mando | Táctil |
|---|---|---|---|---|
| Mover el mazo | Mueve el ratón | WASD o flechas | Stick izquierdo o cruceta | Arrastra un dedo |
| Boost (con la barra llena) | Clic izquierdo | Espacio | A o X | Botón BOOST |
| Menús | Pasar el ratón, clic, rueda | Flechas, Enter, Esc | Cruceta, A, B | Botones en la pantalla, o dos toques en la fila |
| Pausa | — | Esc o P | Start | Botón de la esquina |
| Pantalla completa | — | F11 o Alt+Enter | — | — |
| Captura de pantalla | — | F2 | — | — |
| Grabar vídeo (requiere ffmpeg) | — | F3 | — | — |

El ratón es el control por defecto y el más natural; cámbialo en **Opciones**. Golpea el
disco con el mazo en movimiento para tirar fuerte y usa las bandas laterales para tiros de
rebote. Cada golpe llena tu barra de **boost** (los tiros fuertes llenan más); cuando está
llena, actívala y tu siguiente golpe saldrá más rápido que cualquier tiro normal. El disco
puede quedarse como máximo 7 segundos en una mitad; después, pasa al otro lado.

En las compilaciones Debug, **F9** gana y **F10** pierde la partida actual, útil para
explorar los últimos capítulos ([detalles](docs/04-career/README.es.md#modo-debug)). Para
empezar de nuevo, usa **Reiniciar carrera** en la pantalla de la carrera.

## Aprende del código

| Capítulo | Qué vas a aprender |
|---|---|
| [1. Arquitectura](docs/01-architecture/README.es.md) | Capas, la regla "el Core no conoce MonoGame", patrones, qué cambió desde el primer juego |
| [2. La vida de un frame y la física](docs/02-physics/README.es.md) | Game loop, comandos, subpasos, fricción, colisiones entre círculos, velocidad del mazo en el disco |
| [3. Recetas](docs/03-how-to/README.es.md) | Añadir una pantalla, un texto, un idioma, una opción, una mesa, una persona, un capítulo, un sonido |
| [4. Diseño de la carrera](docs/04-career/README.es.md) | Etapas, reputación, historia como datos, campeones, cuadro, equilibrio por simulación |
| [5. Audio](docs/05-audio/README.es.md) | Cómo se sintetizan sonidos y música sin archivos |

Reglas garantizadas por la compilación: los warnings son errores, sin implicit usings,
nullable reference types y **documentación XML obligatoria** en todo miembro público.

## Release

`scripts/publish.ps1` ejecuta las pruebas y genera un paquete autocontenido por sistema en
`artifacts/release/<versión>/` ([detalles](docs/03-how-to/README.es.md#publicar-una-release)).

## Contribución y licencia

Las contribuciones son bienvenidas: consulta el [CONTRIBUTING](CONTRIBUTING.es.md). El
código está bajo la [licencia MIT](LICENSE).

## Créditos

Concepto original: [Air Hockey Pro: The Path to Glory](https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/air-hockey-pro-the-path-to-glory), del
repositorio [project-ideas](https://github.com/cpzjunior/project-ideas).

Fuentes: [Archivo Black](https://github.com/Omnibus-Type/ArchivoBlack) y Anonymous Pro
(Mark Simonson), ambas bajo la SIL Open Font License (ver `src/AirHockeyPro/Content/Fonts`).
Música y efectos de sonido: originales, generados por el código del juego.
