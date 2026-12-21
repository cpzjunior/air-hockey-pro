| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 2. La vida de un frame y la física

Un juego es un bucle: leer la entrada, actualizar el mundo y dibujarlo, unas 60 veces por
segundo. MonoGame ejecuta el bucle; este capítulo sigue una vuelta y luego abre la física
que hace que el air hockey se sienta como air hockey.

## Un frame, paso a paso

```mermaid
sequenceDiagram
    participant MG as MonoGame
    participant G as AirHockeyGame
    participant S as MatchScene
    participant C as Controles
    participant M as Match (Core)
    participant B as EventBus
    MG->>G: Update(gameTime)
    G->>G: InputState.Update()
    G->>S: Update(dt)
    S->>C: GetCommand(match, side, dt)
    C-->>S: MalletCommand
    S->>M: Update(dt, left, right)
    M->>B: Publish(PuckHitMallet, PointScored...)
    B-->>S: sonidos, destellos, temblor
    MG->>G: Draw(gameTime)
    G->>S: Draw(renderer)
```

- **Paso de tiempo fijo.** `AirHockeyGame` usa `IsFixedTimeStep = true` con pasos de
  1/60 s, así el disco recorre la misma distancia por paso en cualquier ordenador y las
  pruebas repiten partidas con exactitud. `MatchScene` además limita un paso a 1/30 s, para
  que un tirón nunca teletransporte el disco.
- **Fotos de la entrada.** `InputState` guarda el estado de este frame y del anterior: una
  tecla solo cuenta como *pulsada* en el frame en que baja.
- **Cambio de escena diferido.** `SceneManager.Switch` guarda la siguiente escena y la
  aplica al comienzo del siguiente update, así una escena puede pedir salir mientras aún se
  está ejecutando.

## Comandos, no posiciones

Un control nunca mueve el mazo. Devuelve un `MalletCommand`:

| Modo | Quién lo usa | Significado |
|---|---|---|
| `Target` | Ratón, CPU | "Ve a este punto" |
| `Direction` | Teclado, mando | "Empuja hacia allí" (longitud hasta 1) |
| `Idle` | Nadie pulsa nada | Se desliza hasta detenerse |

`Mallet.PlanStep` convierte el comando en un desplazamiento que respeta el **límite de
velocidad** (`MalletMaxSpeed`) y el **área** del mazo: su propia mitad, nunca dentro de la
portería ni más allá de la línea central. El modo de dirección acelera
(`MalletAcceleration`) hacia la velocidad deseada, así el mazo con teclado arranca y frena
con suavidad. Como todos los dispositivos pasan por las mismas reglas, ninguno puede hacer
trampa.

## Subpasos: por qué el disco nunca atraviesa un mazo

A toda velocidad, un mazo recorre 1500 / 60 = 25 unidades por paso, más que el radio del
disco (20). Moviendo todo una vez por paso, un golpe rápido podría saltar *por encima* del
disco sin llegar a tocarlo ("tunneling"). Por eso `Match.Update` divide cada paso en
`Match.SubSteps` = 4 más pequeños: los mazos recorren un cuarto del desplazamiento
planeado, y luego cada disco se mueve y comprueba las colisiones. Unas 6 unidades por
subpaso es mucho menos que cualquier radio.

## Fricción que no depende del tamaño del paso

Las mesas de aire casi no tienen fricción, pero algo tienen. Cada subpaso multiplica la
velocidad por `e^(-fricción × dt)`:

```csharp
velocity *= MathF.Exp(-Rules.PuckFriction * seconds);
```

Con `PuckFriction = 0.3`, el disco conserva un 74% de su velocidad después de un segundo.
Usar una exponencial (en lugar de restar una cantidad fija) da el mismo resultado si el
segundo se divide en 60 pasos o en 240 subpasos. Por debajo de 3 unidades por segundo el
disco simplemente se detiene, para evitar un deslizamiento invisible sin fin.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-082224.png" alt="Rival alienígena con mesa resbaladiza"><br><sub>Rival alienígena con mesa resbaladiza</sub></td>
</tr>
</table>

## Bandas y porterías

Cada pared refleja la componente de la velocidad que apunta hacia ella y conserva
`WallRestitution` (90%) de ella. Las paredes del fondo tienen una abertura de `GoalWidth` en
el centro: el disco cuenta como dentro de la abertura cuando al menos la mitad cabe entre
los postes, y es **gol** cuando su centro cruza la línea de portería. Quien recibió el gol
tiene el disco en su mitad en el siguiente punto, como en el juego real.

## El corazón del asunto: el mazo golpea el disco

El mazo lo empuja una mano, así que se trata como **infinitamente pesado**: la colisión
nunca lo frena. El truco es mirar el disco *desde el punto de vista del mazo*:

```csharp
var normal = (puck.Position - mallet.Position) / distance;   // del mazo al disco
var relative = puck.Velocity - mallet.Velocity;              // el disco visto desde el mazo
var closing = Vector2.Dot(relative, normal);                 // < 0: se están acercando
relative -= (1f + Rules.MalletRestitution) * closing * normal; // rebote, como en una pared
puck.Velocity = mallet.Velocity + relative;                  // de vuelta a la vista de la mesa
```

Visto desde el mazo, es solo un rebote en una pared. De vuelta en la mesa, la velocidad del
mazo se ha sumado al disco. Un ejemplo con números: un disco quieto golpeado por un mazo a
1000 unidades/s sale a 1000 + 0,9 × 1000 = 1900, y luego lo limita `PuckMaxSpeed` (1500).
Por eso **atravesar el disco con el mazo en movimiento** es un tiro fuerte, y un mazo quieto
solo bloquea.

Dos detalles lo hacen robusto:

- Primero se empuja el disco fuera del mazo, para que nunca queden superpuestos.
- Si el disco queda atrapado entre una pared y un mazo, el que **cede es el mazo**
  (`PushMalletAway`), porque el disco no tiene adónde ir.

## El boost

Cada golpe que publica un evento `PuckHitMallet` llena la barra de quien golpeó en
`BoostPerHit`, más un extra que crece con la velocidad del tiro (`BoostShotBonus`): atacar
rinde más que defender. Con la barra llena, `MalletCommand.UseBoost` arma el boost y el
siguiente golpe lanza el disco a `PuckMaxSpeed × BoostSpeedMultiplier` (1,4 veces el límite
normal). Mientras `Puck.IsBoosted`, el límite de velocidad sube; el boost termina cuando el
mazo rival toca el disco, después de `BoostSeconds` (2,5) o con un gol. El disco se vuelve
dorado, el mazo armado brilla y suena un sonido distinto, así nadie se lleva una sorpresa.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081147.png" alt="Disco con boost (dorado)"><br><sub>Disco con boost (dorado)</sub></td>
</tr>
</table>

## La regla de posesión

Un disco que pasa más de `PossessionLimitSeconds` (7) en una mitad es **falta**: no hay
gol, pero el disco pasa al otro lado. Es la regla del juego real contra perder tiempo, y
además garantiza que un disco quieto donde nadie llega nunca congele la partida.
`Match.Warning` expone la cuenta atrás, que se muestra en los últimos 3 segundos.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081135.png" alt="Aviso de la regla de posesión (últimos 3 segundos)"><br><sub>Aviso de la regla de posesión (últimos 3 segundos)</sub></td>
</tr>
</table>

## El vórtice

El modificador vórtice añade una aceleración alrededor del centro de la mesa, sobre todo a
lo largo del círculo (tangente) y un poco hacia el centro, que se desvanece hasta cero en
`VortexRadius`. Todo tiro que cruza el centro se curva; el remolino de puntos que dibuja
`TableDrawing.DrawVortex` gira en el mismo sentido que la fuerza.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-082306.png" alt="Mesa con vórtice"><br><sub>Mesa con vórtice</sub></td>
</tr>
</table>

## Eventos y reacciones

`Match` nunca reproduce sonidos ni hace temblar la pantalla. Publica eventos, y
`MatchScene` reacciona:

| Evento | Reacción |
|---|---|
| `PuckServed` | Pitido de saque |
| `PuckHitMallet` | "Clac" cuyo tono sube con la velocidad, destello del mazo, temblor en los tiros fuertes; un golpe con boost tiene su propio sonido |
| `BoostReady` / `BoostArmed` | Aviso sonoro para el jugador; la barra late y el mazo brilla |
| `PuckHitWall` | Golpe más grave y suave |
| `PossessionFoul` | Zumbador y un mensaje |
| `PointScored` | "¡GOL!", sonido de gol y un temblor fuerte |
| `SetWon` / `MatchWon` | Fanfarrias, resumen del set, pantalla de resultado |

Un mazo que empuja el disco lo toca en muchos subpasos seguidos. Para que suene como un
solo golpe, el mismo mazo y disco quedan en silencio 0,08 s después de cada evento de
golpe.

## Dibujo

`MatchScene.Draw` pinta de atrás hacia delante: la decoración de la arena (bombillas de
recreativo o estrellas), el marcador, la mesa (`TableDrawing.DrawTable`: bandas,
superficie, agujeros de aire, marcas, aberturas de las porterías), el vórtice, las estelas
y los discos, los mazos y, por último, los mensajes. Todo se dibuja en una pantalla virtual
de 1280x720 que `Renderer.EndFrame` escala a la ventana con franjas negras.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081140.png" alt="Disco con su estela"><br><sub>Disco con su estela</sub></td>
</tr>
</table>

Anterior: [1. Arquitectura](../01-architecture/README.es.md) · Siguiente: [3. Recetas](../03-how-to/README.es.md)
