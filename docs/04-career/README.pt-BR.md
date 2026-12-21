| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 4. Design da carreira

A carreira transforma um jogo de esporte em uma história: um amador do fliperama do
shopping sobe para o circuito profissional, o palco mundial e, por fim, um torneio secreto
contra alienígenas. Este capítulo explica as escolhas de design e onde cada uma fica no
código.

## Cinco capítulos, cinco tipos de mesa

| Etapa | Regras | Rivais | Arena |
|---|---|---|---|
| Playcenter | Um set, gols largos (220), disco mais lento (1100) | Lentos, imprecisos, nunca preveem rebotes nem usam boost | Lâmpadas de fliperama piscando |
| Underground | Melhor de 3, disco até 1350 | Regras da casa: gols pequenos e discos pesados | Simples |
| Circuito Profissional | Regras oficiais | Preveem rebotes, atacam discos soltos | Simples |
| Campeonato Mundial | Mesas lisas (atrito 0,2), disco até 1700, gols de 180 | Campeões estrangeiros, chutes de tabela | Simples |
| Torneio Secreto | Como o Mundial, mais a física de cada alienígena | Mesa escorregadia, vórtice, dois discos, caos | Estrelas |

Uma etapa precisa parecer uma **fase nova**, não só adversários mais fortes. Por isso as
regras também mudam (`StageCatalog.Get`), e os rivais do underground e os alienígenas
trazem seus próprios **modificadores de mesa** (`UndergroundRules`, `AlienTables`). No
torneio secreto, o jogador pega um alienígena mais fraco nas quartas e um mais forte na
final, então cada rodada traz uma física diferente, terminando no caos do campeão.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081423.png" alt="Capítulo 1: o Playcenter"><br><sub>Capítulo 1: o Playcenter</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082010.png" alt="Capítulo 2: o Underground"><br><sub>Capítulo 2: o Underground</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082051.png" alt="Capítulo 3: o Circuito"><br><sub>Capítulo 3: o Circuito</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-082131.png" alt="Capítulo 4: o Palco Mundial"><br><sub>Capítulo 4: o Palco Mundial</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082216.png" alt="Capítulo 5: além das estrelas"><br><sub>Capítulo 5: além das estrelas</sub></td>
</tr>
</table>

## Reputação em vez de liberação em fila

No Paddle Grand Master, vencer uma etapa abria a próxima. Aqui o progresso é medido pela
**reputação**, que só cresce:

| Resultado | Reputação (× multiplicador da etapa) |
|---|---|
| Partida vencida | 10 nas quartas, 15 na semifinal, 20 na final |
| Set vencido sem sofrer gol | +5 cada |
| Título da etapa | +25 |
| Partida perdida | +2 ("garra") |

Multiplicadores: Playcenter ×1, Underground ×2, Circuito Profissional ×3, Mundial ×5,
Secreto ×8. As etapas abrem com 0, 60, 180 e 400 de reputação; o torneio secreto também
precisa de um **convite**: o título mundial. Quem travar numa etapa ainda pode progredir
jogando as anteriores, e as vitórias dominantes são recompensadas. Vencer o Playcenter uma
vez (10 + 15 + 20 + 25 = 70) basta para o Underground.

A reputação também dá **títulos** (`CareerRank`): Desconhecido, Herói do Fliperama (50),
Lenda das Ruas (150), Profissional (350), Classe Mundial (700) e Lenda (1200). A tela de
resultado explica cada ponto ganho (`ReputationGain`) e anuncia as promoções.

As regras ficam em `Core/Career/Reputation.cs`; `CareerProgress.RecordMatch` atualiza o
chaveamento, a reputação, os títulos e a etapa salva em uma única chamada.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081417.png" alt="Tela da carreira"><br><sub>Tela da carreira</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-081954.png" alt="Vitória com reputação e novo título"><br><sub>Vitória com reputação e novo título</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082338.png" alt="Carreira completa (título Lenda)"><br><sub>Carreira completa (título Lenda)</sub></td>
</tr>
</table>

## A história é feita de dados

- **Capítulos.** Na primeira vez que uma etapa abre, `ChapterScene` conta o capítulo com
  efeito de máquina de escrever (`chapter.{Etapa}.title` e `.text`).
  `CareerProgress.SeenChapters` lembra quais já foram mostrados.
- **Apresentação.** Antes de cada partida, `VersusScene` mostra os dois jogadores, o estilo
  do rival, a regra da mesa e o que o rival tem a dizer.
- **Personas.** Todo rival tem uma `RivalPersona`: Wall (defensivo), Striker (agressivo),
  Trickster (chutes de tabela) ou Speedster (rápido, mas desleixado). Ela ajusta o perfil
  da CPU e escolhe as falas: quatro de apresentação, quatro para quando vence e quatro para
  quando perde.
- **Campeões.** Cada etapa termina com um campeão com nome (Token Kid, Madame Noir, Victor
  Steele, Ingrid Frost, Xalthor), com falas próprias (`boss.{id}.*`), sempre o rival mais
  forte do chaveamento.
- **Epílogos.** A cerimônia do troféu mostra `epilogue.{Etapa}`, que leva ao próximo
  capítulo.

Todo texto é uma chave de tradução, então a história existe nos cinco idiomas, e os testes
conferem se toda chave montada a partir dos dados do jogo existe. `CareerText.PickLine`
sorteia uma fala, mas nunca repete a última da mesma persona e do mesmo momento, então uma
carreira longa não fica repetitiva. Os campeões mantêm falas fixas: elas fazem parte do
enredo.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081434.png" alt="Apresentação do rival"><br><sub>Apresentação do rival</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082203.png" alt="Vitória no Campeonato Mundial"><br><sub>Vitória no Campeonato Mundial</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-081959.png" alt="Campeão do Playcenter"><br><sub>Campeão do Playcenter</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-082043.png" alt="Campeão do Underground"><br><sub>Campeão do Underground</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082127.png" alt="Campeão do Circuito Profissional"><br><sub>Campeão do Circuito Profissional</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082208.png" alt="Campeão do Campeonato Mundial"><br><sub>Campeão do Campeonato Mundial</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-082330.png" alt="Campeão do Torneio Secreto"><br><sub>Campeão do Torneio Secreto</sub></td>
</tr>
</table>

## O chaveamento e o save

Os chaveamentos de 8 são eliminatórios; o jogador é o cabeça de chave e só encontra o rival
mais forte na final. As partidas entre duas CPUs são decididas pelo `Rating` delas, sem
serem jogadas. Tudo o que é aleatório vem de uma **semente**, então o save guarda só "etapa,
semente, partidas vencidas" e `Bracket.Restore` reconstrói exatamente o mesmo chaveamento.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-081429.png" alt="Chaveamento do Playcenter"><br><sub>Chaveamento do Playcenter</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-082258.png" alt="Chaveamento do Torneio Secreto"><br><sub>Chaveamento do Torneio Secreto</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-081443.png" alt="Partida da carreira"><br><sub>Partida da carreira</sub></td>
</tr>
</table>

## Balanceamento por simulação

Cada etapa foi ajustada deixando as CPUs de referência jogarem contra os seus rivais (18
partidas cada: o mais fraco, um do meio e o campeão, seis sementes). As CPUs de referência
usam o boost como os rivais (menos a iniciante). Vitórias da CPU de referência:

| Etapa | Rookie | Challenger | Master |
|---|---|---|---|
| Playcenter | 15/18 | 18/18 | 18/18 |
| Underground | 1/18 | 14/18 | 18/18 |
| Circuito Profissional | 1/18 | 8/18 | 18/18 |
| Campeonato Mundial | 0/18 | 2/18 | 16/18 |
| Torneio Secreto | 0/18 | 3/18 | 11/18 |

O Playcenter é vencível até pelo jogador de referência mais desajeitado, e o torneio
secreto ainda tira pontos do mestre.

## Modo debug

Em builds Debug (`dotnet run`), **F9** vence e **F10** perde a partida atual pelos eventos
normais, então o chaveamento, a reputação e o troféu reagem exatamente como numa partida de
verdade. Builds Release nunca têm essas teclas (`GameInfo.IsDebugBuild`). **Reiniciar
carreira**, na tela da carreira, apaga reputação, títulos e capítulos e mantém o perfil.

Anterior: [3. Receitas](../03-how-to/README.pt-BR.md) · Próximo: [5. Áudio](../05-audio/README.pt-BR.md)
