| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 2. A vida de um frame e a física

Um jogo é um loop: ler a entrada, atualizar o mundo e desenhá-lo, umas 60 vezes por
segundo. O MonoGame roda o loop; este capítulo acompanha uma volta dele e depois abre a
física que faz o air hockey parecer air hockey.

## Um frame, passo a passo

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
    B-->>S: sons, brilhos, tremor
    MG->>G: Draw(gameTime)
    G->>S: Draw(renderer)
```

- **Passo de tempo fixo.** `AirHockeyGame` define `IsFixedTimeStep = true` com passos de
  1/60 s, então o disco anda a mesma distância por passo em qualquer computador, e os
  testes repetem partidas com exatidão. `MatchScene` também limita um passo a 1/30 s, para
  que um engasgo nunca teletransporte o disco.
- **Fotos da entrada.** `InputState` guarda o estado deste frame e do anterior: uma tecla
  só conta como *pressionada* no frame em que desce.
- **Troca de cena adiada.** `SceneManager.Switch` guarda a próxima cena e a aplica no
  começo do próximo update, então uma cena pode pedir para sair enquanto ainda está rodando.

## Comandos, não posições

Um controle nunca move o taco. Ele devolve um `MalletCommand`:

| Modo | Quem usa | Significado |
|---|---|---|
| `Target` | Mouse, CPU | "Vá até este ponto" |
| `Direction` | Teclado, gamepad | "Empurre para lá" (tamanho até 1) |
| `Idle` | Ninguém apertando nada | Desliza até parar |

`Mallet.PlanStep` transforma o comando em um deslocamento que respeita o **limite de
velocidade** (`MalletMaxSpeed`) e a **área** do taco: a própria metade, nunca dentro do gol
nem além da linha central. O modo de direção acelera (`MalletAcceleration`) até a
velocidade desejada, então o taco no teclado começa e para com suavidade. Como todo
dispositivo passa pelas mesmas regras, nenhum consegue trapacear.

## Sub-passos: por que o disco nunca atravessa o taco

Em velocidade máxima, um taco anda 1500 / 60 = 25 unidades por passo, mais que o raio do
disco (20). Movendo tudo uma vez por passo, um movimento rápido poderia pular *por cima* do
disco sem nunca encostar nele ("tunneling"). Por isso `Match.Update` divide cada passo em
`Match.SubSteps` = 4 menores: os tacos andam um quarto do deslocamento planejado, e então
cada disco anda e confere as colisões. Umas 6 unidades por sub-passo é bem menos que
qualquer raio.

## Atrito que não depende do tamanho do passo

Mesas de ar quase não têm atrito, mas têm um pouco. Cada sub-passo multiplica a velocidade
por `e^(-atrito × dt)`:

```csharp
velocity *= MathF.Exp(-Rules.PuckFriction * seconds);
```

Com `PuckFriction = 0.3`, o disco mantém uns 74% da velocidade depois de um segundo. Usar
uma exponencial (em vez de subtrair um valor fixo) dá o mesmo resultado com o segundo
dividido em 60 passos ou em 240 sub-passos. Abaixo de 3 unidades por segundo o disco
simplesmente para, para evitar um deslizamento invisível sem fim.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-082224.png" alt="Rival alienígena com mesa escorregadia"><br><sub>Rival alienígena com mesa escorregadia</sub></td>
</tr>
</table>

## Tabelas e gols

Cada parede reflete a componente da velocidade que aponta para ela e mantém
`WallRestitution` (90%) dela. As paredes do fundo têm uma abertura de `GoalWidth` no meio:
o disco conta como dentro da abertura quando pelo menos metade dele cabe entre as traves, e
é **gol** quando o centro dele cruza a linha do gol. Quem sofreu o gol recebe o disco na
sua metade no ponto seguinte, como no jogo de verdade.

## O coração da coisa: o taco acerta o disco

O taco é empurrado por uma mão, então é tratado como **infinitamente pesado**: a colisão
nunca o freia. O truque é olhar o disco *do ponto de vista do taco*:

```csharp
var normal = (puck.Position - mallet.Position) / distance;   // do taco para o disco
var relative = puck.Velocity - mallet.Velocity;              // o disco visto do taco
var closing = Vector2.Dot(relative, normal);                 // < 0: estão se aproximando
relative -= (1f + Rules.MalletRestitution) * closing * normal; // rebate, como numa parede
puck.Velocity = mallet.Velocity + relative;                  // de volta ao ponto de vista da mesa
```

Visto do taco, é só um rebote numa parede. De volta à mesa, a velocidade do taco foi somada
à do disco. Um exemplo com números: um disco parado, atingido por um taco a 1000
unidades/s, sai a 1000 + 0,9 × 1000 = 1900, depois limitado por `PuckMaxSpeed` (1500). Por
isso **passar pelo disco com o taco em movimento** é um chute forte, e um taco parado só
bloqueia.

Dois detalhes deixam isso robusto:

- Primeiro o disco é empurrado para fora do taco, para nunca ficarem sobrepostos.
- Se o disco fica preso entre uma parede e um taco, quem **cede é o taco**
  (`PushMalletAway`), porque o disco não tem para onde ir.

## O boost

Cada batida que publica um evento `PuckHitMallet` enche a barra de quem bateu em
`BoostPerHit`, mais um bônus que cresce com a velocidade do chute (`BoostShotBonus`): atacar
rende mais que defender. Com a barra cheia, `MalletCommand.UseBoost` arma o boost e a
próxima batida manda o disco a `PuckMaxSpeed × BoostSpeedMultiplier` (1,4 vez o limite
normal). Enquanto `Puck.IsBoosted`, o limite de velocidade sobe; o boost acaba quando o taco
adversário toca no disco, depois de `BoostSeconds` (2,5) ou num gol. O disco fica dourado, o
taco armado brilha e toca um som diferente, então ninguém é pego de surpresa.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081147.png" alt="Disco com boost (dourado)"><br><sub>Disco com boost (dourado)</sub></td>
</tr>
</table>

## A regra de posse

Um disco que fica mais de `PossessionLimitSeconds` (7) em uma metade é **falta**: não há
gol, mas o disco vai para o outro lado. É a regra do jogo real contra a enrolação, e ela
também garante que um disco parado onde ninguém alcança nunca congela a partida.
`Match.Warning` expõe a contagem regressiva, mostrada nos últimos 3 segundos.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081135.png" alt="Aviso da regra de posse (últimos 3 segundos)"><br><sub>Aviso da regra de posse (últimos 3 segundos)</sub></td>
</tr>
</table>

## O vórtice

O modificador vórtice soma uma aceleração em volta do centro da mesa, principalmente ao
longo do círculo (tangente) e um pouco em direção ao centro, sumindo até zero em
`VortexRadius`. Todo chute que cruza o meio faz curva; o redemoinho de pontos desenhado por
`TableDrawing.DrawVortex` gira no mesmo sentido da força.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-082306.png" alt="Mesa com vórtice"><br><sub>Mesa com vórtice</sub></td>
</tr>
</table>

## Eventos e reações

`Match` nunca toca sons nem treme a tela. Ele publica eventos, e `MatchScene` reage:

| Evento | Reação |
|---|---|
| `PuckServed` | Bipe de saque |
| `PuckHitMallet` | "Clack" que fica mais agudo com a velocidade, brilho no taco, tremor nos chutes fortes; uma batida com boost tem som próprio |
| `BoostReady` / `BoostArmed` | Aviso sonoro para o jogador; a barra pulsa e o taco brilha |
| `PuckHitWall` | Batida mais grave e baixa |
| `PossessionFoul` | Campainha e uma mensagem |
| `PointScored` | "GOL!", som de gol e um tremor forte |
| `SetWon` / `MatchWon` | Fanfarras, resumo do set, tela de resultado |

Um taco empurrando o disco encosta nele em muitos sub-passos seguidos. Para isso soar como
uma batida só, o mesmo taco e disco ficam em silêncio por 0,08 s depois de cada evento de
batida.

## Desenho

`MatchScene.Draw` pinta de trás para a frente: a decoração da arena (lâmpadas de
fliperama ou estrelas), o placar, a mesa (`TableDrawing.DrawTable`: bordas, superfície,
furos de ar, marcações, aberturas dos gols), o vórtice, os rastros e os discos, os tacos
e, por fim, as mensagens. Tudo é desenhado numa tela virtual de 1280x720 que
`Renderer.EndFrame` estica até a janela, com faixas pretas.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081140.png" alt="Disco com rastro"><br><sub>Disco com rastro</sub></td>
</tr>
</table>

Anterior: [1. Arquitetura](../01-architecture/README.pt-BR.md) · Próximo: [3. Receitas](../03-how-to/README.pt-BR.md)
