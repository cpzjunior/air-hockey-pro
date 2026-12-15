| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 5. Áudio: sons e música sem arquivos de áudio

O jogo não traz nenhum arquivo `.wav` ou `.mp3`. Todo som é **sintetizado no código** quando
o jogo abre e entregue ao MonoGame como um `SoundEffect`. A técnica é a mesma do Paddle
Grand Master; os sons e a música são novos.

## Como um som é feito

Som é uma lista de números (*amostras*), dezenas de milhares por segundo, que descrevem
como o alto-falante se move. `ToneGenerator` escreve esses números:

1. **Oscilador:** uma onda que se repete. A onda *quadrada* soa áspera (o fliperama
   clássico); a *triangular* soa suave, mais perto de uma flauta.
2. **Envelope:** o volume do som ao longo do tempo. Uma subida rápida evita estalos; o
   decaimento dá o "blip".
3. **PCM de 16 bits:** cada amostra vira um número entre -32768 e 32767, o formato que o
   MonoGame toca.

## Os sons do air hockey

| Som | Receita | Sensação |
|---|---|---|
| `MalletHit` | Triangular, 880 → 620 Hz, 45 ms | Um "clack" curto de plástico |
| `WallHit` | Triangular, 330 → 280 Hz, 40 ms | Uma batida mais grave e baixa |
| `Goal` | Quadrada, 220 → 90 Hz, 300 ms | O disco caindo na abertura do gol |
| `Foul` | Quadrada suave, 180 Hz, 350 ms | Uma campainha, não um castigo |
| `BoostReady` | Triangular suave, 660 → 1320 Hz | "Seu boost está pronto" |
| `BoostShot` | Quadrada, 220 → 880 Hz, 180 ms | Um zunido que sobe junto com o chute |
| `Serve`, `SetWon`, `MatchWon` | Tons subindo | Início e comemoração |

A batida fica mais aguda conforme a velocidade do disco, e cada batida sai do lado do taco
que a fez: de olhos fechados ainda dá para saber a força e o lugar.

## A música

`Audio/Music/` guarda um sintetizador minúsculo:

- `Song` e `Note` descrevem a música como dados (altura, início, duração, instrumento).
- `MenuTheme` é a partitura: 16 compassos de música de fliperama com pegada funk a 118 BPM
  em ré menor, acordes Dm7 - G - Bbmaj7 - C e uma parte do meio mais calma (Gm - Am - Bb -
  C) sem bateria.
- O **baixo é sincopado**: a tônica no tempo, depois notas curtas entre os tempos, uma
  delas uma oitava acima. É esse movimento fora do tempo que dá o groove.
- `SongRenderer` transforma a partitura em amostras: melodia, acordes quebrados, baixo e um
  bumbo suave, e depois um filtro passa-baixa leve.

### Regras que deixam a música agradável por horas

| Regra | Por quê | Conferida por |
|---|---|---|
| Melodia só em ré, fá, sol, lá e dó (pentatônica de ré menor) | Nenhuma nota dissonante | `MusicTests` |
| Nada acima de G5 (784 Hz) | Notas agudas cansam o ouvido | `MusicTests` |
| Um loop completo de 16 compassos (64 tempos) | O loop nunca tropeça | `MusicTests` |
| Ondas triangulares e filtro passa-baixa | Timbre suave, sem aspereza | — |
| Pausas e uma parte sem bateria | O ouvido descansa | — |
| Pico de 0,55 | Nunca mais alta que o jogo | `MusicTests` (pico) |

`MusicService` repete a música com fades: ela toca nos menus, some durante as partidas e
volta de onde parou.

Anterior: [4. Design da carreira](../04-career/README.pt-BR.md) · Voltar ao [README](../../README.pt-BR.md)
