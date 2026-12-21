| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# Air Hockey Pro

Um jogo de air hockey estilo arcade feito com MonoGame (C#/.NET). Saia do fliperama do
shopping, passe pelo circuito profissional e pelo mundial até um torneio secreto contra
alienígenas, ou monte uma partida rápida do jeito que quiser.

Este é um **jogo didático**, feito com a skill
[create-didactic-monogame](https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame): o código é todo
documentado, e a [documentação](#aprenda-com-o-código) explica como e por que ele foi
construído assim.

## Recursos

- **Física de air hockey de verdade:** o taco se move livremente na sua metade da mesa e a
  velocidade dele passa para o disco, então passar rápido pelo disco é um chute forte.
  Atrito, rebote nas tabelas, gols como aberturas na parede e a regra dos 7 segundos.
- **Carreira com história:** cinco capítulos (Playcenter, Underground, Circuito
  Profissional, Campeonato Mundial, Torneio Secreto), cada um com suas mesas, regras e um
  campeão com nome. Ganhe **reputação** e títulos para abrir novas etapas; os rivais têm
  estilos e coisas a dizer.
- **Boost carregável:** as batidas enchem uma barra; cheia, ative-a e a sua próxima batida
  vira um chute bem acima do limite normal de velocidade.
- **Mesas especiais:** gols pequenos, disco pesado, mesa escorregadia, dois discos, um
  vórtice no meio e o caos cósmico do chefão final.
- **Partida rápida:** gols por set, número de sets, vantagem de 2, tamanho do gol e do
  taco, velocidade do disco, dificuldade da CPU, boost, regra de posse e mesa especial.
- **Opções:** 5 idiomas (English, Português, Español, Italiano, Deutsch); volumes geral,
  da música e dos efeitos; mouse, teclado ou gamepad; tela cheia; 4 temas de cores; cor do
  taco; e um botão para os efeitos de movimento.
- **Nenhum arquivo de som:** efeitos e música do menu são sintetizados no código.

## Screenshots

<table>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261221-081045.png" alt="Menu principal"><br><sub>Menu principal</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-081140.png" alt="Disco com rastro"><br><sub>Disco com rastro</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-081147.png" alt="Disco com boost (dourado)"><br><sub>Disco com boost (dourado)</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261221-082306.png" alt="Mesa com vórtice"><br><sub>Mesa com vórtice</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-081337.png" alt="Fim de set"><br><sub>Fim de set</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-081352.png" alt="Resultado da partida"><br><sub>Resultado da partida</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261221-081417.png" alt="Tela da carreira"><br><sub>Tela da carreira</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-082338.png" alt="Carreira completa (título Lenda)"><br><sub>Carreira completa (título Lenda)</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-082330.png" alt="Campeão do Torneio Secreto"><br><sub>Campeão do Torneio Secreto</sub></td>
</tr>
</table>

## Vídeos

> **Nota:** os vídeos não têm som. O MonoGame não expõe a mixagem de áudio, então o gravador do jogo (F3) captura só a imagem.

Clique numa imagem para abrir o vídeo.

<table>
<tr>
<td align="center"><a href="docs/media/videos/video-20261221-081849.mp4"><img src="docs/media/images/screenshot-20261221-081443.png" alt="Final do Playcenter contra Token Kid"></a><br><sub>▶ Final do Playcenter contra Token Kid</sub></td>
<td align="center"><a href="docs/media/videos/video-20261221-082356.mp4"><img src="docs/media/images/screenshot-20261221-082224.png" alt="Mesa escorregadia: quartas do Torneio Secreto"></a><br><sub>▶ Mesa escorregadia: quartas do Torneio Secreto</sub></td>
<td align="center"><a href="docs/media/videos/video-20261221-082443.mp4"><img src="docs/media/images/screenshot-20261221-082306.png" alt="Vórtice: semifinal do Torneio Secreto"></a><br><sub>▶ Vórtice: semifinal do Torneio Secreto</sub></td>
</tr>
</table>

## Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Windows, Linux ou macOS (MonoGame DesktopGL)

## Executar

```bash
dotnet run --project src/AirHockeyPro
dotnet test
```

O primeiro build restaura as ferramentas de conteúdo do MonoGame (`.config/dotnet-tools.json`)
e gera as fontes.

## Como jogar

| | Mouse | Teclado | Gamepad |
|---|---|---|---|
| Mover o taco | Mova o mouse | WASD ou setas | Analógico esquerdo ou direcional |
| Boost (com a barra cheia) | Clique esquerdo | Espaço | A ou X |
| Menus | Passar o mouse, clique, rodinha | Setas, Enter, Esc | Direcional, A, B |
| Pausa | — | Esc ou P | Start |
| Tela cheia | — | F11 ou Alt+Enter | — |
| Screenshot | — | F2 | — |
| Gravar vídeo (precisa do ffmpeg) | — | F3 | — |

O mouse é o controle padrão e o mais natural; troque em **Opções**. Acerte o disco com o
taco em movimento para chutar forte e use as tabelas laterais para chutes de tabela.
Cada batida enche a sua barra de **boost** (chutes fortes enchem mais); cheia, ative-a e a
sua próxima batida sai mais rápida que qualquer chute normal. O disco pode ficar no máximo
7 segundos em uma metade; depois disso, ele vai para o outro lado.

Em builds Debug, **F9** vence e **F10** perde a partida atual, útil para explorar os
capítulos finais ([detalhes](docs/04-career/README.pt-BR.md#modo-debug)). Para começar de
novo, use **Reiniciar carreira** na tela da carreira.

## Aprenda com o código

| Capítulo | O que você vai aprender |
|---|---|
| [1. Arquitetura](docs/01-architecture/README.pt-BR.md) | Camadas, a regra "o Core não conhece o MonoGame", padrões, o que mudou desde o primeiro jogo |
| [2. A vida de um frame e a física](docs/02-physics/README.pt-BR.md) | Game loop, comandos, sub-passos, atrito, colisão entre círculos, velocidade do taco no disco |
| [3. Receitas](docs/03-how-to/README.pt-BR.md) | Adicionar uma tela, um texto, um idioma, uma opção, uma mesa, uma persona, um capítulo, um som |
| [4. Design da carreira](docs/04-career/README.pt-BR.md) | Etapas, reputação, história como dados, campeões, chaveamento, balanceamento por simulação |
| [5. Áudio](docs/05-audio/README.pt-BR.md) | Como sons e música são sintetizados sem arquivos |

Regras garantidas pelo build: warnings são erros, sem implicit usings, nullable reference
types e **documentação XML obrigatória** em todo membro público.

## Release

`scripts/publish.ps1` roda os testes e gera um zip autocontido por sistema em
`artifacts/release/<versão>/` ([detalhes](docs/03-how-to/README.pt-BR.md#publicar-uma-release)).

## Contribuição e licença

Contribuições são bem-vindas: veja o [CONTRIBUTING](CONTRIBUTING.pt-BR.md). O código está
sob a [licença MIT](LICENSE).

## Créditos

Conceito original: [Air Hockey Pro: The Path to Glory](https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/air-hockey-pro-the-path-to-glory), do
repositório [project-ideas](https://github.com/cpzjunior/project-ideas).

Fontes: [Archivo Black](https://github.com/Omnibus-Type/ArchivoBlack) e Anonymous Pro
(Mark Simonson), ambas sob a SIL Open Font License (veja `src/AirHockeyPro/Content/Fonts`).
Música e efeitos sonoros: originais, gerados pelo código do jogo.
