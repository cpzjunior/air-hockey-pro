| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 4. Diseño de la carrera

La carrera convierte un juego deportivo en una historia: un aficionado de los recreativos
del centro comercial sube al circuito profesional, al escenario mundial y, por último, a un
torneo secreto contra alienígenas. Este capítulo explica las decisiones de diseño y dónde
vive cada una en el código.

## Cinco capítulos, cinco tipos de mesa

| Etapa | Reglas | Rivales | Arena |
|---|---|---|---|
| Playcenter | Un set, porterías anchas (220), disco más lento (1100) | Lentos, imprecisos, nunca predicen rebotes ni usan boost | Bombillas de recreativo parpadeando |
| Underground | Al mejor de 3, disco hasta 1350 | Reglas de la casa: porterías pequeñas y discos pesados | Sencilla |
| Circuito Profesional | Reglas oficiales | Predicen rebotes, atacan discos sueltos | Sencilla |
| Campeonato Mundial | Mesas pulidas (fricción 0,2), disco hasta 1700, porterías de 180 | Campeones extranjeros, tiros de rebote | Sencilla |
| Torneo Secreto | Como el Mundial, más la física de cada alienígena | Mesa resbaladiza, vórtice, dos discos, caos | Estrellas |

Una etapa tiene que sentirse como un **nivel nuevo**, no solo como rivales más fuertes. Por
eso también cambian las reglas (`StageCatalog.Get`), y los rivales del underground y los
alienígenas traen sus propios **modificadores de mesa** (`UndergroundRules`,
`AlienTables`). En el torneo secreto el jugador se enfrenta a un alienígena más débil en
cuartos y a uno más fuerte en la final, así cada ronda trae una física distinta y termina
con el caos del campeón.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081423.png" alt="Capítulo 1: el Playcenter"><br><sub>Capítulo 1: el Playcenter</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082010.png" alt="Capítulo 2: el Underground"><br><sub>Capítulo 2: el Underground</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082051.png" alt="Capítulo 3: el Circuito"><br><sub>Capítulo 3: el Circuito</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-082131.png" alt="Capítulo 4: el escenario mundial"><br><sub>Capítulo 4: el escenario mundial</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082216.png" alt="Capítulo 5: más allá de las estrellas"><br><sub>Capítulo 5: más allá de las estrellas</sub></td>
</tr>
</table>

## Reputación en lugar de un desbloqueo en fila

En Paddle Grand Master, ganar una etapa abría la siguiente. Aquí el progreso se mide con la
**reputación**, que solo crece:

| Resultado | Reputación (× multiplicador de la etapa) |
|---|---|
| Partida ganada | 10 en cuartos, 15 en semifinal, 20 en la final |
| Set ganado sin encajar gol | +5 cada uno |
| Título de la etapa | +25 |
| Partida perdida | +2 ("garra") |

Multiplicadores: Playcenter ×1, Underground ×2, Circuito Profesional ×3, Mundial ×5,
Secreto ×8. Las etapas se abren con 0, 60, 180 y 400 de reputación; el torneo secreto
además necesita una **invitación**: el título mundial. Quien se atasque en una etapa puede
seguir progresando con las anteriores, y las victorias contundentes tienen premio. Ganar el
Playcenter una vez (10 + 15 + 20 + 25 = 70) basta para el Underground.

La reputación también da **rangos** (`CareerRank`): Desconocido, Héroe del Arcade (50),
Leyenda Callejera (150), Profesional (350), Clase Mundial (700) y Leyenda (1200). La
pantalla de resultado explica cada punto ganado (`ReputationGain`) y anuncia los ascensos.

Las reglas están en `Core/Career/Reputation.cs`; `CareerProgress.RecordMatch` actualiza el
cuadro, la reputación, los títulos y la etapa guardada en una sola llamada.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081417.png" alt="Pantalla de la carrera"><br><sub>Pantalla de la carrera</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-081954.png" alt="Victoria con reputación y nuevo título"><br><sub>Victoria con reputación y nuevo título</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082338.png" alt="Carrera completa (título Leyenda)"><br><sub>Carrera completa (título Leyenda)</sub></td>
</tr>
</table>

## La historia son datos

- **Capítulos.** La primera vez que se abre una etapa, `ChapterScene` cuenta su capítulo
  con efecto de máquina de escribir (`chapter.{Etapa}.title` y `.text`).
  `CareerProgress.SeenChapters` recuerda cuáles ya se mostraron.
- **Presentación.** Antes de cada partida, `VersusScene` muestra a los dos jugadores, el
  estilo del rival, la regla de la mesa y lo que el rival tiene que decir.
- **Personas.** Cada rival tiene una `RivalPersona`: Wall (defensivo), Striker (agresivo),
  Trickster (tiros de rebote) o Speedster (rápido pero descuidado). Ajusta el perfil de la
  CPU y elige las frases: cuatro de presentación, cuatro para cuando gana y cuatro para
  cuando pierde.
- **Campeones.** Cada etapa termina con un campeón con nombre (Token Kid, Madame Noir,
  Victor Steele, Ingrid Frost, Xalthor) con frases propias (`boss.{id}.*`), siempre el
  rival más fuerte del cuadro.
- **Epílogos.** La ceremonia del trofeo muestra `epilogue.{Etapa}`, que lleva al siguiente
  capítulo.

Cada texto es una clave de traducción, así que la historia existe en los cinco idiomas, y
las pruebas comprueban que exista toda clave construida a partir de los datos del juego.
`CareerText.PickLine` elige una frase al azar, pero nunca repite la última de la misma
persona y el mismo momento, así una carrera larga no se vuelve repetitiva. Los campeones
conservan sus frases fijas: forman parte de la trama.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081434.png" alt="Presentación del rival"><br><sub>Presentación del rival</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082203.png" alt="Victoria en el Campeonato Mundial"><br><sub>Victoria en el Campeonato Mundial</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-081959.png" alt="Campeón del Playcenter"><br><sub>Campeón del Playcenter</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-082043.png" alt="Campeón del Underground"><br><sub>Campeón del Underground</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082127.png" alt="Campeón del Circuito Profesional"><br><sub>Campeón del Circuito Profesional</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082208.png" alt="Campeón del Campeonato Mundial"><br><sub>Campeón del Campeonato Mundial</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-082330.png" alt="Campeón del Torneo Secreto"><br><sub>Campeón del Torneo Secreto</sub></td>
</tr>
</table>

## El cuadro y la partida guardada

Los cuadros de 8 son de eliminación directa; el jugador es el primer cabeza de serie y solo
se cruza con el rival más fuerte en la final. Las partidas entre dos CPU se deciden por su
`Rating`, sin jugarse. Todo lo aleatorio sale de una **semilla**, así la partida guardada
solo almacena "etapa, semilla, partidas ganadas" y `Bracket.Restore` reconstruye
exactamente el mismo cuadro.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081429.png" alt="Cuadro del Playcenter"><br><sub>Cuadro del Playcenter</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082258.png" alt="Cuadro del Torneo Secreto"><br><sub>Cuadro del Torneo Secreto</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-081443.png" alt="Partido de la carrera"><br><sub>Partido de la carrera</sub></td>
</tr>
</table>

## Equilibrio por simulación

Cada etapa se ajustó dejando que las CPU de referencia jugaran contra sus rivales (18
partidas cada una: el más débil, uno intermedio y el campeón, seis semillas). Las CPU de
referencia usan el boost como los rivales (menos la novata). Victorias de la CPU de
referencia:

| Etapa | Rookie | Challenger | Master |
|---|---|---|---|
| Playcenter | 15/18 | 18/18 | 18/18 |
| Underground | 1/18 | 14/18 | 18/18 |
| Circuito Profesional | 1/18 | 8/18 | 18/18 |
| Campeonato Mundial | 0/18 | 2/18 | 16/18 |
| Torneo Secreto | 0/18 | 3/18 | 11/18 |

El Playcenter lo gana incluso el jugador de referencia más torpe, y el torneo secreto
todavía le quita puntos al maestro.

## Modo debug

En las compilaciones Debug (`dotnet run`), **F9** gana y **F10** pierde la partida actual a
través de los eventos normales, así el cuadro, la reputación y el trofeo reaccionan
exactamente como en una partida real. Las compilaciones Release nunca incluyen estas teclas
(`GameInfo.IsDebugBuild`). **Reiniciar carrera**, en la pantalla de la carrera, borra
reputación, títulos y capítulos, y conserva el perfil.

Anterior: [3. Recetas](../03-how-to/README.es.md) · Siguiente: [5. Audio](../05-audio/README.es.md)
