| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 1. Arquitetura

Este capítulo explica **como o código é organizado e por quê**. Air Hockey Pro é o segundo
jogo da série e mantém a arquitetura do
[Paddle Grand Master](https://github.com/cpzjunior/paddle-grand-master): se você leu aquele
projeto, quase tudo vai parecer familiar, e a última tabela mostra o que mudou.

## A regra principal: o Core não conhece o MonoGame

```mermaid
flowchart TD
    Program --> AirHockeyGame
    AirHockeyGame -->|cria| Services[GameServices]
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
    subgraph Core [Core: C# puro, sem MonoGame]
        Match
        Mallet
        Puck
        CpuController
        Career
        EventBus
    end
```

Tudo em `Core/` é C# puro. Ele usa `System.Numerics.Vector2`, nunca os tipos do MonoGame.
As setas só apontam **para dentro** do Core, nunca para fora.

Por que isso importa:

- **Testável.** A física, a CPU e a carreira rodam dentro de testes de unidade, em
  milissegundos, sem janela. `CpuTests.Master_beats_rookie` joga uma partida inteira entre
  duas CPUs.
- **Reaproveitável.** Partidas rápidas e partidas da carreira usam a mesma classe `Match`;
  só as `MatchRules` mudam.
- **Simulável.** Como uma partida é só C#, a dificuldade de cada etapa foi ajustada
  simulando centenas de partidas CPU contra CPU (veja o [capítulo 4](../04-career/README.pt-BR.md)).

## Pasta por pasta

| Pasta | O que tem lá | Equivalente em sistemas corporativos |
|---|---|---|
| `Core/` | Mesa, disco, taco, física, placar, modificadores de mesa, barramento de eventos | Domínio |
| `Core/Controllers/` | A interface de controle, os perfis e o cérebro da CPU | Serviços de domínio |
| `Core/Career/` | Etapas, rivais, reputação, chaveamento, progresso da carreira | Domínio (outro agregado) |
| `Scenes/` | Uma classe por tela, a máquina de estados de cenas, o desenho da mesa | Aplicação / controllers |
| `Scenes/Career/` | Central da carreira, capítulos, apresentação, chaveamento, troféu, perfil | Aplicação |
| `UI/` | O componente `Menu` usado em todas as telas | Componentes de UI |
| `Rendering/` | Primitivas de desenho e texto, temas de cores, posição da mesa | Infraestrutura (saída) |
| `Input/` | Teclado, mouse, gamepad, toque e texto digitado | Infraestrutura (entrada) |
| `Platform/` | O que muda entre desktop, navegador e Android | Adaptadores (portas) |
| `Audio/`, `Audio/Music/` | Efeitos sonoros e música sintetizados no código | Infraestrutura |
| `Localization/` | Traduções lidas de `Content/Lang/*.json` | Infraestrutura |
| `Settings/` | Preferências e carreira salvas em JSON | Infraestrutura (persistência) |
| `AirHockeyGame.cs` | Cria e conecta tudo | Composition root (o `Program.cs` de uma API) |

Existe um único projeto do jogo: as camadas são separadas por pasta e namespace, não por
assembly. Isso basta para um jogo deste tamanho e deixa o build simples.

## Um jogo, várias plataformas

`Platform/IGamePlatform.cs` lista tudo o que muda entre os sistemas: onde ficam os saves, se o
jogo pode fechar, quais controles existem, como se digita um nome. As cenas fazem perguntas
("posso sair?") e nunca verificam em que sistema estão.

| Projeto | Classe de plataforma | Saves | Fica de fora |
|---|---|---|---|
| `src/AirHockeyPro` | `DesktopPlatform` | Arquivos | — |
| `src/AirHockeyPro.Web` | `WebPlatform` | `localStorage` do navegador | Capturas, "Sair" |
| `src/AirHockeyPro.Android` | `AndroidPlatform` | Arquivos do aplicativo | Capturas, opções de janela |

Os projetos web e Android incluem os arquivos do projeto de desktop, em vez de referenciar uma
biblioteca, porque cada um compila com um pacote diferente do MonoGame.

## Dois sistemas de coordenadas

O Core mede tudo em **unidades da mesa**, com (0, 0) no canto superior esquerdo da
superfície de jogo. A tela é uma área virtual fixa de 1280x720. `Rendering/TableLayout.cs`
é o único lugar que sabe onde a mesa fica na tela, e converte nos dois sentidos:

- `TableLayout.ToScreen` ao desenhar tacos e discos;
- `TableLayout.ToTable` quando o controle do mouse transforma o cursor em um alvo.

Mover a mesa na tela é mudar uma constante; a física nem percebe.

## O que é diferente de um sistema corporativo

| Sistema corporativo | Este jogo | Por quê |
|---|---|---|
| Requisições vão e vêm | Um **loop** roda 60 vezes por segundo | O mundo muda mesmo sem ninguém clicar |
| I/O assíncrono em todo lugar | Tudo é **síncrono** dentro de um frame | Um frame precisa terminar em uns 16 ms, de forma previsível |
| Repositórios, ORMs | Um arquivo JSON por objeto (`JsonFileStore<T>`) | Dados pequenos e locais |
| Serviços chamam uns aos outros | A partida **publica eventos**; os outros reagem | Adicionar uma reação nunca mexe na partida |
| Contêiner de injeção de dependência | Um **composition root** escrito à mão | Poucos serviços; a ligação explícita é mais fácil de seguir |

Um *Entity Component System* (ECS) compensaria com milhares de objetos parecidos. Aqui são
dois tacos e um ou dois discos, então poucas classes bem nomeadas são mais claras.

## Padrões, e onde encontrá-los

| Padrão | Onde | Em uma frase |
|---|---|---|
| Máquina de estados | `Scenes/SceneManager.cs`, `Core/Match.cs` (`MatchPhase`) | Um estado por vez; as transições são explícitas |
| Observer / barramento de eventos | `Core/Events/` | Quem publica não conhece quem escuta |
| Strategy | `IMalletController`: teclado, mouse, gamepad, CPU | Mesma interface, comportamentos intercambiáveis |
| Command | `MalletCommand` | O controle diz o que quer; o taco decide o que é permitido |
| Composition root | `AirHockeyGame.LoadContent` | Todos os serviços são criados em um só lugar |
| Value objects / records | `MatchRules`, `Rival`, `ReputationGain` | Dados imutáveis, alterados com `with` |
| Regras orientadas a dados | `TableModifiers.Apply`, `StageCatalog` | Variações novas são dados novos, não caminhos novos no código |
| Aleatoriedade com semente | `Bracket`, testes, simulações | Mesma semente, mesmo resultado: saves e testes reproduzíveis |

## O que mudou desde o Paddle Grand Master

| Tema | Paddle Grand Master | Air Hockey Pro |
|---|---|---|
| Movimento | A raquete desliza em um eixo | O taco se move livre em 2D na sua metade |
| Colisão | Teste de varredura contra a face reta da raquete | Círculo contra círculo, com sub-passos de física |
| Força do chute | Onde a bola bate na raquete, mais o boost | A velocidade do taco passa para o disco, mais um boost carregável |
| CPU | Prevê onde a bola chega | Escolhe um plano: guardar o gol, bloquear ou atacar |
| Enrolação | Impossível: a bola nunca para | A regra de posse de 7 segundos |
| Progressão | Vencer uma etapa abre a próxima | Reputação, capítulos, campeões com nome |

As partes em comum (cenas, menu, localização, áudio, configurações, script de release)
foram **copiadas e adaptadas**, não movidas para uma biblioteca compartilhada. Cada jogo da
série foi feito para ser lido sozinho, do começo ao fim, sem precisar entender antes um
segundo repositório.

## Regras de qualidade garantidas pelo build

Ficam em `Directory.Build.props` e `AirHockeyPro.csproj`:

- **Warnings são erros** (`TreatWarningsAsErrors`).
- **Sem implicit usings**: cada arquivo lista o que usa.
- **Nullable reference types**: o compilador aponta possíveis `null`.
- **Documentação XML obrigatória**: um tipo ou membro público sem `/// <summary>` quebra o
  build (warning `CS1591`). Membros privados também são documentados, por convenção.

Próximo: [2. A vida de um frame e a física](../02-physics/README.pt-BR.md)
