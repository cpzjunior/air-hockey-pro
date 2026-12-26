| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 3. Receitas

Passo a passo das mudanças mais comuns, com os arquivos envolvidos em cada uma.
Os comentários do código ficam em inglês, como no resto do projeto.

## Adicionar uma tela (cena)

1. Crie `Scenes/MyScene.cs`, herdando de `Scene`.
2. Monte um `Menu` no construtor e receba a cena para onde voltar.
3. Implemente `Update` (chamando `_menu.Update(Input, Services.Audio)`) e `Draw`.
4. Abra a tela a partir de outra cena: `Services.Scenes.Switch(new MyScene(Services, this));`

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

## Adicionar um texto traduzido

1. Adicione a chave em **todos** os arquivos de `Content/Lang/` (`en`, `pt-BR`, `es`, `it`, `de`).
2. Use-a: `Text.Get("my.key")`, ou `Text.Format("my.key", valor)` para os marcadores `{0}`.
3. Rode `dotnet test`. Ele falha se faltar uma chave em algum idioma, se faltar uma chave
   montada a partir dos dados do jogo (por exemplo `stage.{stage}` para uma etapa nova) ou
   se um texto usar um caractere que as fontes não desenham (só o Latin-1 está incluído).
4. Mantenha os textos curtos: as linhas do menu têm largura fixa. Textos longos
   (capítulos, falas, ajudas) são desenhados com `Renderer.DrawWrapped`, que os quebra em
   linhas.

## Adicionar um idioma

1. Copie `Content/Lang/en.json` para `Content/Lang/{código}.json` e traduza os valores.
2. Registre-o em `Localization/LanguageCatalog.cs` (`All` e, se quiser, `FromCulture`).
3. Se o idioma precisar de caracteres além do Latin-1, adicione um `CharacterRegion` nos
   arquivos `.spritefont` de `Content/Fonts/` e use uma fonte que os tenha.

## Adicionar uma opção

1. Adicione a propriedade em `Settings/GameSettings.cs` e limite-a em `Sanitize`.
2. Crie um método em `Scenes/GameServices.cs` que altera, aplica e salva.
3. Adicione uma linha em `Scenes/OptionsScene.cs` (`ChoiceItem`, `SliderItem` ou `ButtonItem`).
4. Coloque o rótulo nos arquivos de tradução.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-214919.png" alt="Opções"><br><sub>Opções</sub></td>
</tr>
</table>

## Adicionar um modificador de mesa

1. Adicione um valor em `TableModifier`, no arquivo `Core/TableModifier.cs`.
2. Transforme-o em números em `TableModifiers.Apply`. Se nenhuma regra existente servir,
   crie uma em `MatchRules` e use-a em `Core/Match.cs`.
3. Traduza `modifier.{Nome}` e `modifier.{Nome}.help`. A tela de partida rápida o lista
   automaticamente.
4. Para usá-lo na carreira, coloque-o em `UndergroundRules` ou `AlienTables`, em
   `Core/Career/Stages.cs`.
5. Adicione um caso em `TableModifierTests.Every_modifier_produces_a_playable_match`.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-214921.png" alt="Partida rápida configurável"><br><sub>Partida rápida configurável</sub></td>
</tr>
</table>

## Ajustar a dificuldade de uma etapa

Tudo fica em `Core/Career/Stages.cs`:

- `StageCatalog.Get` define as **regras** de cada etapa: sets, largura do gol, limite de
  velocidade do disco, atrito.
- `Bands` define a **habilidade dos rivais**, do mais fraco ao mais forte: tempo de reação,
  velocidade do taco, erro de mira, previsão de rebotes, agressividade e chutes de tabela.

Não ajuste só no feeling. Como `Match` é C# puro, um programinha de console joga centenas
de partidas entre uma CPU de referência (`CpuProfile.Rookie`, `Challenger`, `Master`) e os
rivais de uma etapa em segundos. Os valores atuais foram escolhidos assim; os resultados
estão no [capítulo 4](../04-career/README.pt-BR.md#balanceamento-por-simulação).

## Criar uma persona de rival

1. Adicione um valor em `RivalPersona`, em `Core/Career/Stages.cs`.
2. Ajuste o perfil em `StageCatalog.CreateStyle` (por exemplo, mais agressividade e uma
   distância de guarda menor).
3. Traduza `persona.{Nome}` e quatro falas para cada momento: `line.{Nome}.intro.0` a `.3`,
   `line.{Nome}.win.0` a `.3` e `line.{Nome}.lose.0` a `.3`. Os testes conferem se elas
   existem; `CareerText.LinesPerMoment` diz quantas são.

## Escrever um capítulo novo da história

A história é feita de dados. O campeão de uma etapa é declarado em `Champions`
(identificador, nome, origem, persona); as falas dele são `boss.{id}.intro`, `.win` e
`.lose`. A página do capítulo usa `chapter.{Etapa}.title` e `.text`, e a cerimônia do
troféu mostra `epilogue.{Etapa}`. Uma etapa nova precisa dessas chaves, de uma entrada em
`Bands`, das suas regras em `StageCatalog.Get` e do multiplicador de reputação em
`Reputation.Multiplier`.

## Adicionar um efeito sonoro

1. Adicione um valor em `SoundCue`, em `Audio/AudioService.cs`.
2. Sintetize-o no construtor do `AudioService` com `ToneGenerator.Generate`.
3. Toque-o onde fizer sentido, normalmente num tratador de evento da partida:
   `Services.Audio.Play(SoundCue.MyCue);`

## Mudar a música

`Audio/Music/MenuTheme.cs` é a partitura: acordes, melodia, baixo e bateria como listas de
notas. Mude as notas, rode o jogo e escute. Os `MusicTests` protegem as regras de conforto
(nada acima de G5, melodia na escala pentatônica de ré menor, um loop completo de 16
compassos).

## Capturar screenshots e vídeo

Os dois funcionam em builds Debug e Release. Screenshots vão para `Imagens/Air Hockey Pro/`
e vídeos para `Vídeos/Air Hockey Pro/`.

- **F2** salva um PNG da tela virtual de 1280x720, sem as barras pretas, seja qual for o
  tamanho da janela.
- **F3** inicia e para uma gravação MP4 (H.264, 60 fps). Um ponto vermelho piscando aparece
  na janela durante a gravação; ele não entra no vídeo.

Uma mensagem curta no rodapé da janela confirma que cada captura foi salva, ou
explica uma falha (ffmpeg não encontrado, arquivo não salvo). Como o ponto vermelho, ela é
desenhada só na janela e nunca aparece nas screenshots nem nos vídeos.

A gravação precisa do [ffmpeg](https://ffmpeg.org) no `PATH` (no Windows:
`winget install Gyan.FFmpeg` e reabra o terminal). Sem ele, F3 não faz nada.

Como funciona (`Rendering/FrameCapture.cs`): depois de `Renderer.EndFrame`, o frame continua
no `RenderTarget2D` do renderer. A screenshot chama `SaveAsPng` nele; o gravador o copia com
`GetData` e escreve os pixels brutos na entrada padrão de um processo `ffmpeg`, que os
codifica. Pontos importantes:

- O vídeo sai sem som: o MonoGame não expõe a mixagem de áudio. Use o OBS Studio quando um
  trailer precisar de som.
- Ler a GPU a cada frame custa alguns milissegundos, e o jogo espera se o ffmpeg atrasar.
  Nenhum frame é perdido, mas numa máquina lenta o jogo fica mais lento durante a gravação.
- Fechar o jogo encerra a gravação e ainda deixa um arquivo que toca normalmente.

> **Nota:** os vídeos não têm som. O MonoGame não expõe a mixagem de áudio, então o gravador do jogo (F3) captura só a imagem.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-214916.png" alt="Menu principal"><br><sub>Menu principal</sub></td>
<td align="center"><a href="../media/videos/video-20261221-220248.mp4"><img src="../media/images/screenshot-20261221-220305.png" alt="Carreira: quartas do Playcenter contra Bruno Campos"></a><br><sub>▶ Carreira: quartas do Playcenter contra Bruno Campos</sub></td>
</tr>
</table>

## Gerar as versões de navegador e Android

As duas compilam os mesmos arquivos do jogo de desktop; cada projeto só acrescenta um ponto de
entrada e uma classe de plataforma. Elas não estão na solution, porque precisam de ferramentas
extras e o jogo de desktop não.

### Navegador

**Usa:** o projeto `src/AirHockeyPro.Web`, o .NET compilado para WebAssembly e uma prévia do
MonoGame, a primeira com suporte à web.

**Instale**, só uma vez (o `dotnet-serve` é um pequeno servidor web para testar):

```bash
dotnet workload restore src/AirHockeyPro.Web/AirHockeyPro.Web.csproj
dotnet tool install -g dotnet-serve
```

**Gere e teste:**

```bash
dotnet publish src/AirHockeyPro.Web -c Release -o artifacts/web
dotnet serve -d artifacts/web/wwwroot -p 8080
```

Abra `http://localhost:8080`. Abrir o `index.html` direto do disco não funciona. Para publicar,
envie o conteúdo de `artifacts/web/wwwroot` para o itch.io ou o GitHub Pages como está. Os saves
ficam no navegador do jogador.

### Android

**Usa:** o projeto `src/AirHockeyPro.Android`, o MonoGame estável, o Android SDK e um JDK. O Visual
Studio não é necessário.

**Instale**, só uma vez. O segundo comando baixa o Android SDK e o JDK para `C:\android` e aceita
as licenças do Android; os dois últimos dizem ao build onde eles estão. No Linux e no macOS, troque
as pastas e defina as duas variáveis no seu shell.

```powershell
dotnet workload install android
dotnet build src/AirHockeyPro.Android -t:InstallAndroidDependencies -f net10.0-android "-p:AndroidSdkDirectory=C:\android\sdk" "-p:JavaSdkDirectory=C:\android\jdk" -p:AcceptAndroidSDKLicenses=True
[Environment]::SetEnvironmentVariable('ANDROID_HOME', 'C:\android\sdk', 'User')
[Environment]::SetEnvironmentVariable('JAVA_HOME', 'C:\android\jdk', 'User')
```

Depois, abra um novo terminal. Se você usa o Visual Studio, a carga de trabalho "Desenvolvimento de
interface do usuário de aplicativo multiplataforma do .NET" substitui este passo.

**Gere e teste**, com um celular conectado (depuração USB ligada) ou um emulador aberto:

```bash
dotnet build src/AirHockeyPro.Android -t:Run
```

Para ter um `.apk` e copiar para o celular, use `./scripts/publish.ps1 -Android`
([Publicar uma release](#publicar-uma-release)).

Para atender outro sistema, implemente `Platform/IGamePlatform.cs` em um projeto como esses.

## Publicar uma release

`scripts/publish.ps1` gera os pacotes que os jogadores baixam. Ele roda no PowerShell 7.4+
(Windows, Linux ou macOS):

1. Mude a versão em **dois** lugares: `<Version>` no `AirHockeyPro.csproj` e
   `GameInfo.Version` (mostrada no menu). O script para se os dois não baterem.
2. Rode `./scripts/publish.ps1` na raiz do repositório. Ele roda os testes, publica um build
   Release autocontido por sistema (o jogador não precisa do .NET) e empacota cada um em
   `artifacts/release/<versão>/`.
3. Crie a tag `v<versão>` (por exemplo `v1.2.0`) no GitHub e anexe os pacotes na release.

O padrão são todos os sistemas desktop que o MonoGame suporta: Windows, Linux e macOS, cada um
em x64 e ARM64. Escolha menos com `-Runtimes win-x64, linux-x64`. Builds Release não têm as
teclas de debug (F9/F10). Os pacotes de Windows são `.zip`; os de Linux e macOS são `.tar.gz`,
que guarda a permissão de executar o jogo. O build de macOS não é notarizado pela Apple, então
na primeira abertura o jogador precisa autorizá-lo nos ajustes de privacidade e segurança do
sistema.

O script vem da skill e encontra sozinho o projeto, o nome e a versão. `-Web` acrescenta a
versão de navegador em `.zip` e `-Android` acrescenta um `.apk`, assinado com a chave de debug
do computador que o gera: o celular só atualiza o jogo se o `.apk` novo tiver a mesma chave.

Anterior: [2. A vida de um frame e a física](../02-physics/README.pt-BR.md) · Próximo: [4. Design da carreira](../04-career/README.pt-BR.md)
