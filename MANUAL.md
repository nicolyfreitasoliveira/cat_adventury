Manual do jogador — Cat Adventure

1. Como executar o jogo no Windows

Para jogar Cat Adventure, não é necessário instalar a Unity ou qualquer outro programa de desenvolvimento. Basta baixar os arquivos do jogo e seguir os passos abaixo:

1. Acesse o repositório do projeto no GitHub e clique no botão verde Code.
2. Selecione a opção Download ZIP.
3. Após o download, extraia completamente o arquivo ZIP.
4. Abra a pasta extraída e entre em **00-Build-Windows.
5. Localize e execute o arquivo CatAdventure.exe.

Importante: todos os arquivos e subpastas que estão dentro de `00-Build-Windows` precisam permanecer juntos. Não copie somente o executável e não tente abrir o jogo diretamente de dentro do arquivo ZIP.

Depois de iniciar o jogo, basta selecionar a opção **Iniciar aventura** no menu principal.

A versão disponibilizada foi preparada para Windows x64 e possui as seguintes características:

- Quantidade de arquivos: 176.
- Tamanho total: 141,17 MiB (148.022.854 bytes).
- Maior arquivo: `CatAdventure_Data/data.unity3d`, com 50,12 MiB.

2. Conhecendo o jogo

Em Cat Adventure, o jogador acompanha a aventura de um gatinho laranja que precisa encontrar o caminho de volta para casa.

A história começa no Parque, onde o pequeno gato está preso no galho de uma árvore. Para conseguir descer, ele utiliza a cabeça de uma pessoa como apoio e começa a explorar o caminho de volta.

Durante a aventura, será necessário atravessar diferentes cenários, enfrentar alguns obstáculos, desviar de inimigos e coletar itens que ajudam o personagem.

O percurso é dividido em três fases:

- Parque;
- Rua Residencial;
- Caminho de Casa.

O objetivo final é chegar até a casa do gatinho, identificada por um portão com uma pegada.

Ao concluir a aventura, será exibida a mensagem:

“Lar, doce lar! Você encontrou o caminho de volta para casa!”

A proposta é oferecer uma experiência simples e divertida, com foco na exploração dos cenários e nas mecânicas de plataforma.

3. Controles do jogo

Os comandos são simples e foram organizados para facilitar a movimentação do personagem durante as fases.

| Tecla | Ação |
|---|---|
| A/D ou setas esquerda/direita | Movimentar o gatinho para os lados. |
| Shift | Correr enquanto houver energia disponível. |
| Espaço | Pular. Também permite derrotar inimigos ao cair sobre eles. |
| S | Descer de uma plataforma em que o personagem esteja apoiado. |
| W/S | Subir ou descer em áreas próprias para escalada. |
| Esc | Abrir o menu de pausa ou voltar ao jogo. |

Alguns detalhes importantes:

- A tecla S não permite atravessar o chão sólido.
- Ao utilizar S sobre uma plataforma, o personagem desce apenas daquele apoio.
- Nas áreas de escalada, W e S controlam a movimentação vertical, respeitando a prioridade da descida de plataformas.
- Os menus podem ser utilizados para iniciar a aventura, pausar, reiniciar a fase, voltar ao menu principal e ajustar o volume.

4. Vida, energia e itens

Durante a aventura, o gatinho precisa tomar cuidado com os inimigos e administrar seus recursos para conseguir chegar ao destino.

4.1. Sistema de vida

O personagem começa cada nova partida com três corações.

Quando encosta em um inimigo pela lateral, perde um coração e sofre um pequeno recuo. Após receber o dano, fica temporariamente invulnerável por 1,5 segundo. Esse tempo evita que um único contato provoque várias perdas de vida seguidas.

Se perder todos os corações, o jogador chega à tela de Game Over.

4.2. Como derrotar os inimigos

Existe uma maneira de derrotar os inimigos sem perder vida: pular sobre eles.

Para isso, o gatinho precisa atingir a parte de cima do inimigo durante a queda. Quando o pisão funciona:

- O inimigo é derrotado.
- O jogador recebe 200 pontos.
- O personagem ganha um impulso para continuar o percurso.

Antes de desaparecer, o inimigo apresenta uma pose de derrota.

É importante evitar o contato lateral, pois ele pode causar dano ao personagem.

4.3. Itens coletáveis

Durante as fases, o jogador encontrará alguns itens espalhados pelos cenários.

| Item | Efeito |
|---|---|
| Peixe | Adiciona 10 pontos à pontuação. |
| Tigela de leite | Recupera um coração, até o máximo de três. |
| Sachê | Recupera 50 pontos de energia, até o máximo de 100. |

Os itens de recuperação continuam disponíveis mesmo quando a vida ou a energia já estão completas.

4.4. Sistema de energia

A energia é utilizada principalmente para permitir que o gatinho corra.

O personagem possui uma capacidade máxima de 100 pontos de energia.

- Correr consome 20 pontos por segundo.
- Caminhar normalmente recupera 8 pontos por segundo.
- Quando a energia chega a zero, a corrida fica indisponível.
- Para correr novamente, é necessário recuperar pelo menos 20 pontos.

Mesmo quando está sem energia, o gatinho continua podendo andar e pular normalmente.

5. Plataformas e obstáculos

Ao longo das fases, o jogador encontrará diferentes estruturas que podem ser utilizadas para avançar pelo cenário.

Entre elas estão bancos, fontes, galhos, carros, caixas, lixeiras, cercas e outros apoios.

Essas plataformas permitem que o gatinho passe por baixo delas durante os pulos e consiga pousar sobre suas superfícies.

Também é possível descer de uma plataforma utilizando a tecla S, sem precisar voltar pelo mesmo caminho.

Além das plataformas, existem inimigos que exigem atenção:

- Cachorros: circulam pelo chão, inclusive nas áreas abaixo dos apoios. Para evitá-los, o jogador pode pular ou utilizar as plataformas, mantendo distância física.
- Pombos: patrulham as áreas superiores do cenário e podem ser derrotados utilizando o pisão.

A melhor estratégia é observar o posicionamento dos inimigos antes de avançar e aproveitar as plataformas disponíveis.

6. Checkpoints e progresso

Durante as fases, existem checkpoints que salvam temporariamente o ponto de retorno do personagem.

Eles são ativados automaticamente quando o gatinho passa por determinados locais do cenário, mas não possuem marcadores visíveis.

Caso o personagem caia e precise retornar, aparecerá no último checkpoint ativado. Se ainda não tiver passado por nenhum, voltará ao ponto inicial da fase.

Os peixes coletados e os pontos conquistados permanecem após esse retorno.

É importante diferenciar o respawn do reinício da fase:

- Respawn: o personagem retorna ao último checkpoint, mantendo as coletas e os pontos já obtidos.
- Reiniciar fase: os objetos coletáveis da fase atual são restaurados e seus pontos e itens são reiniciados. A pontuação acumulada nas fases anteriores permanece.
- Nova partida: o jogo começa novamente com três corações e a pontuação zerada.

Nesta versão, o progresso não é salvo permanentemente. Isso significa que, ao fechar o jogo, a campanha é encerrada e não pode ser retomada do ponto em que foi deixada.

Os ajustes de volume permanecem apenas durante a sessão aberta.

A coleta de peixes não é obrigatória para concluir as fases. Os itens servem principalmente para aumentar a pontuação. Para vencer, basta chegar até a casa na terceira fase.

7. Conhecendo as fases

A aventura é dividida em três cenários, cada um representando uma parte do caminho de volta para casa.

| Fase | Nome | Objetivo |
|---|---|---|
| 1 | Parque | Descer da árvore utilizando a cabeça da pessoa como apoio e seguir até o portão. |
| 2 | Rua Residencial | Percorrer a rua e encontrar a entrada da viela final. |
| 3 | Caminho de Casa | Sair da viela, atravessar a rua e chegar até o portão com a pegada. |

Cada fase leva aproximadamente de 2 a 3 minutos para ser concluída, dependendo da habilidade do jogador, da utilização da corrida e do tempo dedicado à exploração.

A dificuldade aumenta gradualmente, acompanhando o avanço da aventura.

A pessoa encontrada no Parque permanece parada e funciona apenas como uma plataforma para o gatinho. Ela não possui movimentação, inteligência artificial ou diálogos.

A viela inicial e a casa que representa o destino final aparecem uma única vez, na terceira fase.

Existe também uma área chamada Sandbox, utilizada durante o desenvolvimento para testar as mecânicas. Ela permanece disponível como área técnica opcional, mas não faz parte da campanha principal.

8. Câmera e menus

A câmera acompanha o gatinho horizontalmente, com movimentação suave e limites que evitam mostrar áreas externas ao cenário.

O tamanho ortográfico utilizado é 6,5.

Nas fases 2 e 3, a câmera possui alturas fixas para manter o enquadramento adequado:

- Fase 2: Y = 4,92.
- Fase 3: Y = 6,22193.

Esses ajustes permitem acompanhar os pulos e visualizar as plataformas sem perder o enquadramento planejado para cada cenário.

A câmera também respeita essas posições durante os respawns e as transições entre as fases.

8.1. Menu de pausa

Durante o jogo, basta pressionar Esc para abrir o menu de pausa.

Nele, o jogador encontra as seguintes opções:

- Continuar: fecha o menu e retoma a aventura.
- Reiniciar fase: começa novamente a fase atual.
- Menu inicial: retorna à tela principal do jogo.
- Música/Efeitos: permite ajustar os volumes disponíveis.

Nas telas de Game Over e de vitória, também existem opções para começar uma nova partida ou retornar ao menu inicial.

Para fechar o jogo, basta utilizar o botão de fechamento da janela ou pressionar Alt+F4.

9. Integridade e possíveis problemas

Para evitar problemas durante a execução, é importante manter todos os arquivos da build na mesma pasta.

Se o jogo não abrir ou apresentar mensagens indicando arquivos ausentes, como `UnityPlayer.dll` ou a pasta `CatAdventure_Data`, uma das primeiras medidas é extrair novamente o ZIP baixado.

Não execute o arquivo `.exe` separado das demais dependências.

O projeto também acompanha o arquivo `SHA256SUMS.txt`, que contém os códigos de verificação dos arquivos. Com uma ferramenta de verificação SHA-256, é possível comparar os códigos e confirmar se os arquivos correspondem aos que foram inventariados.

O jogo foi preparado para Windows x64 e precisa de um ambiente gráfico compatível com a Unity.

Os testes automatizados realizados não substituem a avaliação do desempenho gráfico em diferentes computadores.

Caso o objetivo seja abrir ou editar o projeto na Unity, as orientações estão disponíveis na seção correspondente do README do repositório.

Para simplesmente jogar, não é necessário instalar Unity Hub, Unity Editor ou qualquer compilador C#.

Lembre-se também de que não existe um arquivo de salvamento permanente para recuperar uma campanha depois que o jogo é fechado.

10. Validação final

Antes da entrega, foram realizados testes para verificar o funcionamento das principais mecânicas e garantir que a campanha pudesse ser concluída corretamente.

O resultado foi:

<escape> 107/107 testes aprovados, sem falhas ou testes ignorados. ****</escape>

O tempo total da execução foi de 357,27 segundos.

Os testes verificaram elementos como movimentação, plataformas, inimigos, coleta de itens, vida, energia, checkpoints, respawn, menus, áudio, câmera e conclusão da campanha.

A responsável pelo projeto também informou que a versão anterior havia sido aprovada manualmente.

Após os últimos ajustes, principalmente os relacionados à estabilidade vertical da câmera nas fases 2 e 3, permanece a conferência manual da build definitiva no Windows.

Com isso, o Cat Adventure está preparado para ser executado e testado pelo jogador.
