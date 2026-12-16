GDD — Cat Adventure

1. Conceito e experiência do jogo

Cat Adventure é um jogo de plataforma 2D desenvolvido em pixel art para Windows x64. O jogo conta com uma campanha linear composta por três fases, nas quais o jogador acompanha a jornada de um gatinho laranja que precisa encontrar o caminho de volta para casa.

A experiência combina exploração dos cenários, saltos entre plataformas, desvio de inimigos e coleta de itens. Além disso, o jogador precisa administrar os corações e a energia do personagem para conseguir avançar pelos obstáculos.

A proposta é oferecer um jogo simples, divertido e de fácil compreensão, com mecânicas acessíveis e uma dificuldade que aumenta gradualmente conforme o jogador avança.

2. História e ambientação

A aventura começa quando um gatinho laranja fica preso no galho de uma árvore, localizado em um Parque. Para conseguir descer, ele utiliza a cabeça de uma pessoa como apoio e começa sua jornada em busca do caminho de volta para casa.

Durante o percurso, o jogador passa por diferentes ambientes, começando pelo Parque, seguindo pela Rua Residencial e chegando ao Caminho de Casa.

Ao longo dessa jornada, o gatinho precisa superar obstáculos, utilizar os apoios disponíveis nos cenários e evitar os inimigos que aparecem pelo caminho.

O destino final é uma casa identificada por um portão com uma pegada. Quando o personagem consegue chegar até ela, a campanha é encerrada com a mensagem:

“Lar, doce lar! Você encontrou o caminho de volta para casa!”

A história foi pensada para ser direta e não depender de explicações complexas. Por isso, o jogo não possui diálogos elaborados, cutscenes, fases adicionais ou uma área interna explorável da casa.

3. Controles e movimentação

Os controles foram organizados para permitir que o jogador se movimente pelo cenário de maneira simples, utilizando principalmente o teclado.

| Tecla | Função |
|---|---|
| A/D ou setas esquerda/direita | Movimentar o personagem e alterar sua direção. |
| Shift | Correr enquanto houver energia disponível. |
| Espaço | Pular e utilizar o pisão para derrotar inimigos. |
| S | Descer de plataformas unidirecionais. |
| W/S | Controlar a subida e a descida nas áreas de escalada. |
| Esc | Abrir ou fechar o menu de pausa. |

A movimentação também considera o tipo de superfície em que o personagem está. Por exemplo, a tecla S permite descer de determinadas plataformas, mas não atravessar o chão sólido.

Nas áreas de escalada, W e S controlam a movimentação vertical, com prioridade para a descida de plataformas quando o personagem está apoiado em uma delas.

Os menus permitem iniciar a aventura, pausar, continuar, reiniciar a fase, retornar ao menu principal e ajustar os volumes disponíveis.

4. Mecânicas e regras do jogo

4.1. Sistema de vida

O gatinho começa cada nova partida com três corações, que representam sua vida.

Quando entra em contato com um inimigo pela lateral, recebe dano e sofre um pequeno recuo. Para evitar que um mesmo contato provoque perdas consecutivas, foi implementado um período de invulnerabilidade de 1,5 segundo após o dano.

Caso os três corações sejam perdidos, o jogador chega à tela de Game Over.

4.2. Sistema de combate

A principal forma de derrotar os inimigos é utilizando o salto.

Quando o gatinho cai sobre a parte superior de um inimigo, consegue derrotá-lo por meio de um pisão. Essa ação concede 200 pontos e também impulsiona o personagem, permitindo que ele continue seu movimento.

Após ser derrotado, o inimigo apresenta uma pose antes de desaparecer do cenário.

O contato lateral continua sendo uma situação de perigo e pode causar danos ao personagem.

4.3. Itens e pontuação

Os itens coletáveis foram distribuídos pelos cenários para incentivar a exploração e ajudar o jogador durante a aventura.

- Peixe: vale 10 pontos e contribui para a pontuação total.
- Tigela de leite: recupera um coração, respeitando o limite máximo de três.
- Sachê: recupera 50 pontos de energia, respeitando o limite máximo de 100.

Os itens de recuperação continuam disponíveis mesmo quando o personagem já está com o recurso completo.

A coleta de peixes é opcional e não interfere na possibilidade de concluir uma fase. Seu principal objetivo é aumentar a pontuação do jogador.

4.4. Sistema de energia

A energia controla a utilização da corrida e possui um limite máximo de 100 pontos.

O funcionamento acontece da seguinte maneira:

- Correr consome 20 pontos de energia por segundo.
- Caminhar normalmente recupera 8 pontos por segundo.
- Quando a energia chega a zero, a corrida fica indisponível.
- A corrida volta a ser permitida quando a energia atinge pelo menos 20 pontos.

Mesmo sem energia, o jogador continua podendo andar e pular normalmente. Dessa forma, a falta de energia não impede a continuidade da aventura.

4.5. Plataformas

As fases possuem diferentes tipos de apoios que podem ser utilizados pelo personagem durante a exploração.

Entre eles estão bancos, fontes, galhos, carros, caixas, lixeiras, cercas e outros elementos do cenário.

Essas estruturas utilizam colisões unidirecionais, permitindo que o gatinho atravesse por baixo durante um salto e consiga pousar normalmente sobre elas.

Também é possível descer de uma plataforma utilizando a tecla S. Nesse caso, somente o apoio atual é ignorado durante a descida.

4.6. Checkpoints e continuidade

Os checkpoints são responsáveis por definir os pontos de retorno do personagem quando ocorre uma queda.

Eles são ativados automaticamente pelo contato do jogador, mas não possuem indicadores visuais no cenário.

Caso o personagem precise retornar, será colocado no último checkpoint ativado. Se nenhum tiver sido alcançado, o retorno acontece no ponto inicial da fase.

As coletas e os pontos conquistados são mantidos após o respawn.

Ao reiniciar uma fase, seus objetos coletáveis são restaurados e a pontuação e os itens daquela fase são reiniciados, mantendo o total consolidado das fases anteriores.

Já uma nova partida restaura os três corações e zera a pontuação.

O jogo não possui salvamento permanente. Portanto, ao fechar o executável, o progresso da campanha é perdido. Os volumes de áudio são preservados somente durante a sessão aberta.

5. Fases e progressão

A campanha foi dividida em três fases, cada uma representando uma parte diferente do caminho que o gatinho precisa percorrer.

| Fase | Cena interna | Percurso aproximado | Objetivo |
|---|---|---:|---|
| Parque | Level01_Neighborhood | 730 unidades | Sair do galho, utilizar a cabeça da pessoa como apoio, alcançar o chão e seguir até o portão. |
| Rua Residencial | Level02_Park | 750 unidades | Percorrer a rua e encontrar a entrada da viela final. |
| Caminho de Casa | Level03_Forest | 790 unidades | Sair da viela, atravessar a rua e chegar ao portão com a pegada. |

Cada fase possui duração aproximada de 2 a 3 minutos, considerando caminhada, pulos e exploração. Esse tempo pode variar conforme a habilidade do jogador e a utilização da corrida.

A dificuldade aumenta gradualmente entre os cenários, acompanhando a evolução da campanha.

No Parque, a pessoa utilizada como apoio permanece estática. Ela não possui inteligência artificial ou diálogos, funcionando apenas como parte do cenário e como uma plataforma segura para o personagem.

A viela inicial e a casa que representa o destino final aparecem uma única vez, na terceira fase.

A Sandbox também permanece disponível como uma área técnica opcional, utilizada para testes e validações, mas não faz parte da sequência principal da campanha.

6. Personagens e obstáculos

6.1. Personagem principal

O protagonista é um gatinho laranja, desenvolvido em pixel art.

Sua movimentação visual utiliza oito poses estáticas controladas pelo Animator, que representam as diferentes ações realizadas durante o jogo.

O personagem possui movimentações de caminhada, corrida, salto e demais estados necessários para acompanhar as mecânicas implementadas.

6.2. Personagem secundário

No início da primeira fase existe uma pessoa estática, utilizada como apoio para que o gatinho consiga descer da árvore.

Esse elemento não possui movimentação, inteligência artificial ou interações por diálogo. Sua função é exclusivamente visual e mecânica.

6.3. Inimigos

O jogo possui dois tipos principais de inimigos:

- Cachorros: permanecem no chão e realizam patrulhas com diferentes padrões de movimentação, podendo ser lentas, rápidas ou curtas.
- Pombos: patrulham as áreas superiores dos cenários, oferecendo obstáculos durante os saltos e a exploração.

Os inimigos causam dano de acordo com as condições de contato físico implementadas e podem ser derrotados utilizando o pisão.

6.4. Colisões e elementos do cenário

O chão e as elevações de terra possuem colisões sólidas, impedindo que o personagem atravesse essas superfícies.

Já os apoios utilizam colisões unidirecionais, permitindo a passagem por baixo e o pouso sobre eles.

Os elementos decorativos não bloqueiam a movimentação ou as patrulhas dos cachorros, mantendo a separação entre os objetos visuais e os elementos que realmente interferem na jogabilidade.

O objetivo de cada fase é alcançar sua respectiva saída. Os peixes são itens opcionais, utilizados para aumentar a pontuação.

7. Apresentação visual, câmera e áudio

7.1. Identidade visual

O jogo utiliza o estilo pixel art, mantendo os sprites com configuração Point e proporções adequadas para preservar a aparência dos elementos.

Os três cenários definitivos foram integrados à campanha:

- Parque;
- Rua Residencial;
- Caminho de Casa.

A proposta visual busca manter uma identidade coerente entre as fases, permitindo que cada ambiente represente uma parte diferente da jornada.

Os checkpoints permanecem invisíveis por uma decisão de apresentação, sem que isso afete seu funcionamento.

7.2. Câmera

A câmera utiliza Orthographic Size de **6,5**, com acompanhamento horizontal suave e limites que impedem a visualização de áreas externas ao cenário.

Nas fases 2 e 3, foram configuradas alturas fixas para manter o enquadramento inicial:

- Fase 2: Y = 4,92.
- Fase 3: Y = 6,22193.

Essas configurações permitem acompanhar os pulos e visualizar os apoios disponíveis sem comprometer a composição dos cenários.

Durante respawns e transições, a câmera também respeita as alturas definidas.

A configuração original do Parque foi preservada, mantendo desativado o modo opcional de altura fixa nessa fase.

7.3. Interface e áudio

A interface apresenta as informações necessárias para acompanhar o personagem durante a aventura, incluindo:

- Quantidade de vidas;
- Pontuação;
- Barra de energia;
- Instruções de controle.

Os menus existentes permitem controlar o andamento da partida e ajustar os volumes disponíveis.

Os efeitos sonoros foram mantidos, mas não foi atribuída uma música de fundo nesta versão.

Quando o jogador perde todas as vidas, a tela de Game Over oferece a possibilidade de iniciar uma nova partida ou retornar ao menu.

Ao alcançar a casa na terceira fase, a campanha é encerrada com a mensagem de vitória.

8. Escopo final e limitações

O desenvolvimento foi direcionado à entrega de uma campanha curta e funcional, com três fases e as mecânicas principais de um jogo de plataforma.

Por isso, algumas funcionalidades ficaram fora do escopo desta versão:

- Não existe uma área interna da casa para exploração.
- Não foram desenvolvidas fases adicionais.
- Não há diálogos complexos ou cutscenes.
- O jogo não possui salvamento permanente da campanha.
- A Sandbox permanece como uma área opcional para validação, sem integrar a sequência principal.

Essas limitações fazem parte do escopo definido para a versão final do Cat Adventure.

9. Validação e entrega

Após a implementação das mecânicas e dos ajustes finais, foi realizada uma bateria de testes para verificar o funcionamento do jogo.

O resultado foi de **107 testes aprovados, sem falhas ou testes ignorados**, com duração total de 357,27 segundos.

A validação contemplou os principais sistemas do projeto, incluindo movimentação, colisões, plataformas, inimigos, combate, coleta de itens, vida, energia, checkpoints, respawn, menus, áudio, câmera e conclusão da campanha.

Também foi gerada uma versão de produção para **Windows x64**, preparada para execução independente da Unity.

As características da build final são:

- Quantidade de arquivos: 176.
- Tamanho total: 141,17 MiB (148.022.854 bytes).
- **Maior arquivo:** `CatAdventure_Data/data.unity3d`, com 50,12 MiB.

Com os testes concluídos e a build gerada, o projeto está preparado para a conferência final e distribuição.
