| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 5. Audio: sonidos y música sin archivos de audio

El juego no incluye ningún archivo `.wav` ni `.mp3`. Cada sonido se **sintetiza en el
código** al arrancar el juego y se entrega a MonoGame como un `SoundEffect`. La técnica es
la misma de Paddle Grand Master; los sonidos y la música son nuevos.

## Cómo se hace un sonido

El sonido es una lista de números (*muestras*), decenas de miles por segundo, que describen
cómo se mueve el altavoz. `ToneGenerator` escribe esos números:

1. **Oscilador:** una onda que se repite. La onda *cuadrada* suena áspera (el arcade
   clásico); la *triangular* suena suave, más cerca de una flauta.
2. **Envolvente:** el volumen del sonido a lo largo del tiempo. Una subida rápida evita
   chasquidos; el desvanecimiento da el "blip".
3. **PCM de 16 bits:** cada muestra se convierte en un número entre -32768 y 32767, el
   formato que reproduce MonoGame.

## Los sonidos del air hockey

| Sonido | Receta | Sensación |
|---|---|---|
| `MalletHit` | Triangular, 880 → 620 Hz, 45 ms | Un "clac" corto de plástico |
| `WallHit` | Triangular, 330 → 280 Hz, 40 ms | Un golpe más grave y suave |
| `Goal` | Cuadrada, 220 → 90 Hz, 300 ms | El disco cayendo en la ranura |
| `Foul` | Cuadrada suave, 180 Hz, 350 ms | Un zumbador, no un castigo |
| `BoostReady` | Triangular suave, 660 → 1320 Hz | "Tu boost está listo" |
| `BoostShot` | Cuadrada, 220 → 880 Hz, 180 ms | Un zumbido que sube con el tiro |
| `Serve`, `SetWon`, `MatchWon` | Tonos ascendentes | Inicio y celebración |

El tono del golpe sube con la velocidad del disco, y cada golpe suena del lado del mazo que
lo dio: con los ojos cerrados aún se sabe la fuerza y el lugar.

## La música

`Audio/Music/` contiene un sintetizador diminuto:

- `Song` y `Note` describen la música como datos (altura, inicio, duración, instrumento).
- `MenuTheme` es la partitura: 16 compases de música de recreativo con aire funk a 118 BPM
  en re menor, acordes Dm7 - G - Bbmaj7 - C y una parte central más tranquila (Gm - Am - Bb
  - C) sin batería.
- El **bajo es sincopado**: la tónica en el tiempo, luego notas cortas entre los tiempos,
  una de ellas una octava más arriba. Ese movimiento a contratiempo es lo que da el groove.
- `SongRenderer` convierte la partitura en muestras: melodía, acordes quebrados, bajo y un
  bombo suave, y después un filtro paso bajo ligero.

### Reglas que la mantienen agradable durante horas

| Regla | Por qué | Lo comprueba |
|---|---|---|
| Melodía solo en re, fa, sol, la y do (pentatónica de re menor) | Ninguna nota disonante | `MusicTests` |
| Nada por encima de G5 (784 Hz) | Las notas agudas cansan el oído | `MusicTests` |
| Un bucle completo de 16 compases (64 tiempos) | El bucle nunca tropieza | `MusicTests` |
| Ondas triangulares y filtro paso bajo | Timbre suave, sin aspereza | — |
| Silencios y una parte sin batería | El oído descansa | — |
| Pico de 0,55 | Nunca más alta que el juego | `MusicTests` (pico) |

`MusicService` la repite con fundidos: suena en los menús, se apaga durante las partidas y
vuelve donde se quedó.

Anterior: [4. Diseño de la carrera](../04-career/README.es.md) · Volver al [README](../../README.es.md)
