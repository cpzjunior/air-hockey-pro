| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 1. Arquitectura

Este capítulo explica **cómo está organizado el código y por qué**. Air Hockey Pro es el
segundo juego de la serie y mantiene la arquitectura de
[Paddle Grand Master](https://github.com/cpzjunior/paddle-grand-master): si leíste ese
proyecto, casi todo te resultará familiar, y la última tabla muestra qué cambió.

## La regla principal: el Core no conoce MonoGame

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
    subgraph Core [Core: C# puro, sin MonoGame]
        Match
        Mallet
        Puck
        CpuController
        Career
        EventBus
    end
```

Todo lo que hay en `Core/` es C# puro. Usa `System.Numerics.Vector2`, nunca los tipos de
MonoGame. Las flechas solo apuntan **hacia** el Core, nunca hacia fuera.

Por qué importa:

- **Testeable.** La física, la CPU y la carrera se ejecutan dentro de pruebas unitarias, en
  milisegundos, sin ventana. `CpuTests.Master_beats_rookie` juega una partida completa
  entre dos CPU.
- **Reutilizable.** Las partidas rápidas y las de la carrera usan la misma clase `Match`;
  solo cambian las `MatchRules`.
- **Simulable.** Como una partida es solo C#, la dificultad de cada etapa se ajustó
  simulando cientos de partidas CPU contra CPU (ver el [capítulo 4](../04-career/README.es.md)).

## Carpeta por carpeta

| Carpeta | Qué contiene | Equivalente en aplicaciones empresariales |
|---|---|---|
| `Core/` | Mesa, disco, mazo, física, marcador, modificadores de mesa, bus de eventos | Dominio |
| `Core/Controllers/` | La interfaz de control, los perfiles y el cerebro de la CPU | Servicios de dominio |
| `Core/Career/` | Etapas, rivales, reputación, cuadro, progreso de la carrera | Dominio (otro agregado) |
| `Scenes/` | Una clase por pantalla, la máquina de estados de escenas, el dibujo de la mesa | Aplicación / controladores |
| `Scenes/Career/` | Centro de la carrera, capítulos, presentación, cuadro, trofeo, perfil | Aplicación |
| `UI/` | El componente `Menu` que usan todas las pantallas | Componentes de UI |
| `Rendering/` | Primitivas de dibujo y texto, temas de color, posición de la mesa | Infraestructura (salida) |
| `Input/` | Teclado, ratón, mando, pantalla táctil y texto escrito | Infraestructura (entrada) |
| `Platform/` | Lo que cambia entre escritorio, navegador y Android | Adaptadores (puertos) |
| `Audio/`, `Audio/Music/` | Efectos de sonido y música sintetizados en el código | Infraestructura |
| `Localization/` | Traducciones leídas de `Content/Lang/*.json` | Infraestructura |
| `Settings/` | Preferencias y carrera guardadas en JSON | Infraestructura (persistencia) |
| `AirHockeyGame.cs` | Crea y conecta todo | Composition root (el `Program.cs` de una API) |

Hay un único proyecto del juego: las capas se separan por carpeta y namespace, no por
assembly. Es suficiente para un juego de este tamaño y mantiene la compilación simple.

## Un juego, varias plataformas

`Platform/IGamePlatform.cs` enumera todo lo que cambia entre sistemas: dónde se guardan las
partidas, si el juego puede cerrarse, qué controles existen, cómo se escribe un nombre. Las
escenas hacen preguntas ("¿puedo salir?") y nunca comprueban en qué sistema están.

| Proyecto | Clase de plataforma | Partidas | Queda fuera |
|---|---|---|---|
| `src/AirHockeyPro` | `DesktopPlatform` | Archivos | — |
| `src/AirHockeyPro.Web` | `WebPlatform` | `localStorage` del navegador | Capturas, "Salir" |
| `src/AirHockeyPro.Android` | `AndroidPlatform` | Archivos de la aplicación | Capturas, opciones de ventana |

Los proyectos web y Android incluyen los archivos del proyecto de escritorio, en lugar de
referenciar una biblioteca, porque cada uno compila con un paquete distinto de MonoGame.

## Dos sistemas de coordenadas

El Core mide todo en **unidades de mesa**, con (0, 0) en la esquina superior izquierda de
la superficie de juego. La pantalla es un área virtual fija de 1280x720.
`Rendering/TableLayout.cs` es el único lugar que sabe dónde está la mesa en la pantalla, y
convierte en los dos sentidos:

- `TableLayout.ToScreen` al dibujar mazos y discos;
- `TableLayout.ToTable` cuando el control del ratón convierte el cursor en un objetivo.

Mover la mesa en la pantalla es cambiar una constante; la física ni se entera.

## Qué es diferente de una aplicación empresarial

| Aplicación empresarial | Este juego | Por qué |
|---|---|---|
| Las peticiones van y vienen | Un **bucle** se ejecuta 60 veces por segundo | El mundo cambia aunque nadie haga clic |
| I/O asíncrona en todas partes | Todo es **síncrono** dentro de un frame | Un frame debe terminar en unos 16 ms, de forma predecible |
| Repositorios, ORMs | Un archivo JSON por objeto (`JsonFileStore<T>`) | Datos pequeños y locales |
| Los servicios se llaman entre sí | La partida **publica eventos**; los demás reaccionan | Añadir una reacción nunca toca la partida |
| Contenedor de inyección de dependencias | Un **composition root** escrito a mano | Pocos servicios; la conexión explícita es más fácil de seguir |

Un *Entity Component System* (ECS) compensaría con miles de objetos parecidos. Aquí hay dos
mazos y uno o dos discos, así que unas pocas clases bien nombradas son más claras.

## Patrones, y dónde encontrarlos

| Patrón | Dónde | En una frase |
|---|---|---|
| Máquina de estados | `Scenes/SceneManager.cs`, `Core/Match.cs` (`MatchPhase`) | Un estado a la vez; las transiciones son explícitas |
| Observer / bus de eventos | `Core/Events/` | Quien publica no conoce a quien escucha |
| Strategy | `IMalletController`: teclado, ratón, mando, CPU | Misma interfaz, comportamientos intercambiables |
| Command | `MalletCommand` | El control dice lo que quiere; el mazo decide lo que está permitido |
| Composition root | `AirHockeyGame.LoadContent` | Todos los servicios se crean en un solo lugar |
| Value objects / records | `MatchRules`, `Rival`, `ReputationGain` | Datos inmutables, modificados con `with` |
| Reglas guiadas por datos | `TableModifiers.Apply`, `StageCatalog` | Las variantes nuevas son datos nuevos, no caminos nuevos en el código |
| Aleatoriedad con semilla | `Bracket`, pruebas, simulaciones | Misma semilla, mismo resultado: partidas guardadas y pruebas reproducibles |

## Qué cambió desde Paddle Grand Master

| Tema | Paddle Grand Master | Air Hockey Pro |
|---|---|---|
| Movimiento | La paleta se desliza en un eje | El mazo se mueve libre en 2D por su mitad |
| Colisión | Prueba de barrido contra la cara plana de la paleta | Círculo contra círculo, con subpasos de física |
| Fuerza del tiro | Dónde golpea la bola en la paleta, más el boost | La velocidad del mazo pasa al disco, más un boost cargable |
| CPU | Predice dónde llega la bola | Elige un plan: proteger la portería, bloquear o atacar |
| Perder tiempo | Imposible: la bola nunca se detiene | La regla de posesión de 7 segundos |
| Progresión | Ganar una etapa abre la siguiente | Reputación, capítulos, campeones con nombre |

Las partes comunes (escenas, menú, localización, audio, ajustes, script de release) se
**copiaron y adaptaron**, no se movieron a una biblioteca compartida. Cada juego de la
serie está pensado para leerse por sí solo, de principio a fin, sin tener que entender
antes un segundo repositorio.

## Reglas de calidad garantizadas por la compilación

Están en `Directory.Build.props` y `AirHockeyPro.csproj`:

- **Los warnings son errores** (`TreatWarningsAsErrors`).
- **Sin implicit usings**: cada archivo enumera lo que usa.
- **Nullable reference types**: el compilador señala posibles `null`.
- **Documentación XML obligatoria**: un tipo o miembro público sin `/// <summary>` rompe la
  compilación (warning `CS1591`). Los miembros privados también se documentan, por
  convención.

Siguiente: [2. La vida de un frame y la física](../02-physics/README.es.md)
