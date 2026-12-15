| 🇺🇸 [en](CONTRIBUTING.md) | 🇪🇸 [es](CONTRIBUTING.es.md) | 🇮🇹 [it](CONTRIBUTING.it.md) | 🇧🇷 [pt-BR](CONTRIBUTING.pt-BR.md) | 🤖 [ai](CONTRIBUTING.ai.md) |
|---|---|---|---|---|

# Contribuindo

Contribuições para o Air Hockey Pro são bem-vindas.

Este é o segundo jogo de uma série didática, então o código foi feito para ser lido tanto
quanto jogado. As contribuições podem incluir correções de bugs, ideias de jogabilidade,
ajustes de balanceamento, traduções, melhorias na documentação e código mais claro.

## Issues

Use as issues para relatar bugs, propor ideias ou discutir mudanças relevantes.

Para um bug, informe sempre que possível:

* Versão do jogo (mostrada no menu principal) e sistema operacional
* Controle usado (teclado, mouse ou gamepad)
* Passos para reproduzir, o que aconteceu e o que você esperava

Para uma ideia, explique a motivação e como ela muda a forma de jogar.

## Pull Requests

Mantenha os pull requests focados e explique o que foi alterado e por quê.

Para mudanças relevantes (novos modos, novos torneios, mudanças de arquitetura), abra uma
issue antes para discutir a proposta.

Antes de abrir um pull request:

* Rode `dotnet build` e `dotnet test`. Warnings são erros, então o build precisa sair limpo.
* Jogue a mudança pelo menos uma vez: os testes não mostram se algo ficou divertido.

## Diretrizes de Código

As contribuições devem:

* Manter `Core/` livre de MonoGame: as regras do jogo continuam testáveis sem janela.
* Se comunicar por eventos (`EventBus`) em vez de chamadas diretas entre sistemas.
* Documentar todo membro público com `/// <summary>`; o build falha sem isso.
* Escrever todo `using` explicitamente (os implicit usings estão desligados).
* Adicionar ou atualizar testes em `tests/` para mudanças em `Core/`.
* Escrever os comentários do código em inglês e explicar o porquê, não só o quê: tem gente
  aprendendo com eles.
* Manter as mudanças de física em `Core/Match.cs` e `Core/Mallet.cs`, cobertas por testes
  em `MatchTests`.
* Embasar mudanças de balanceamento com números, por exemplo uma simulação de muitas
  partidas (veja as [Receitas](docs/03-how-to/README.pt-BR.md)).

## Traduções

O jogo e a documentação estão disponíveis em inglês, espanhol, italiano, português do
Brasil e alemão (só o jogo).

* Um texto novo precisa da sua chave em todos os arquivos de
  `src/AirHockeyPro/Content/Lang/`.
* Os textos só podem usar caracteres Latin-1 (a faixa incluída nas fontes) e devem ser
  curtos, porque botões e linhas de menu têm largura fixa.
* Uma mudança na documentação deve chegar a todos os idiomas. Se você não conseguir
  traduzir, altere a versão em inglês e avise no pull request.
* Os textos da história (capítulos, falas dos rivais, epílogos) fazem parte do jogo: um
  texto novo também precisa de todos os idiomas.
* Falantes nativos são especialmente bem-vindos para revisar as traduções existentes.

## Recursos

A arte é feita de formas primitivas, e todos os sons e músicas são sintetizados pelo
código. Não adicione imagens, sons, músicas ou fontes que você não tenha direito de
compartilhar. Fontes novas precisam de uma licença que permita redistribuição, como a SIL
Open Font License.

## Discussões

Diferentes perspectivas são bem-vindas. Critique ideias e código, não pessoas, e mantenha
as discussões construtivas.

## Licença

Ao contribuir, você concorda que suas contribuições poderão ser distribuídas sob a
[licença MIT](LICENSE) do projeto.
