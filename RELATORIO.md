Relatório técnico — Cat Adventure

1. Identificação do projeto

Nome do projeto: Cat Adventure  
Responsável: Nicoly Freitas

O projeto Cat Adventure consiste no desenvolvimento de um jogo de plataforma 2D em pixel art, criado na Unity e preparado para funcionar de forma independente, sem que o jogador precise ter o Editor da Unity instalado.

As informações sobre instituição, disciplina, professor, turma e período letivo não foram fornecidas e, por isso, não foram incluídas neste relatório.

2. Objetivo do jogo

O objetivo do Cat Adventure é acompanhar a jornada de um gatinho laranja que precisa encontrar o caminho de volta para casa.

A aventura começa quando o gatinho fica preso no galho de uma árvore, no Parque. Para conseguir descer, ele utiliza a cabeça de uma pessoa como apoio e, a partir daí, começa sua jornada de volta para casa.

Durante o percurso, o jogador passa por três cenários: o Parque, a Rua Residencial e o Caminho de Casa. Ao longo das fases, é necessário superar obstáculos, utilizar plataformas, desviar de inimigos e encontrar itens que ajudam o personagem.

A aventura termina quando o gatinho finalmente chega à sua casa, identificada por um portão com uma pegada. Nesse momento, aparece a mensagem:

“Lar, doce lar! Você encontrou o caminho de volta para casa!”

A proposta foi manter uma história simples e objetiva, sem a necessidade de diálogos complexos, cenas cinematográficas ou conteúdos adicionais. O foco principal está na experiência de jogar e acompanhar o retorno do gatinho para casa.

3. Processo de desenvolvimento

O desenvolvimento foi realizado na Unity, com a criação de um projeto independente e organizado, contendo seus próprios arquivos, dependências e configurações.

Durante o processo, foi utilizada como referência uma estrutura de projeto já existente, chamada JacqGame. Essa estrutura serviu como base para algumas adaptações, sem que o projeto original fosse modificado.

Antes de aplicar as mecânicas diretamente nas fases principais, foram realizados testes em uma cena Sandbox. Isso permitiu verificar o funcionamento dos comandos, das colisões, dos inimigos, dos itens e dos demais elementos do jogo antes de integrá-los à campanha.

Também foram feitos ajustes nos sprites utilizados. As imagens fornecidas foram recortadas, tiveram seus fundos transparentes tratados e passaram por ajustes de escala e posicionamento para se encaixarem melhor nos cenários.

O Parque recebeu os elementos necessários para o início da aventura, incluindo o galho da árvore e a pessoa que serve de apoio para o gatinho descer. Nas outras duas fases, foram ajustados os cenários, as plataformas e as transições entre os percursos.

Os checkpoints também passaram por uma alteração visual: seus marcadores foram ocultados, mas a funcionalidade continuou ativa normalmente.

Após uma aprovação manual da versão anterior do jogo, foram realizados os últimos ajustes, concentrados principalmente no posicionamento da câmera das fases 2 e 3. Em seguida, foram executados novos testes e gerada a versão final para Windows.

## 4. Características do jogo

O jogo conta com três fases principais, cada uma representando uma parte do caminho que o gatinho precisa percorrer para chegar em casa.

| Fase | Cena interna | Percurso aproximado | Objetivo |
|---|---|---:|---|
| Parque | Level01_Neighborhood | 730 unidades | Descer da árvore, utilizar a cabeça da pessoa como apoio e chegar ao portão. |
| Rua Residencial | Level02_Park | 750 unidades | Percorrer a rua e chegar à viela final. |
| Caminho de Casa | Level03_Forest | 790 unidades | Sair da viela, atravessar a rua e alcançar o portão com a pegada. |

Cada fase possui duração aproximada de 2 a 3 minutos, dependendo da velocidade do jogador, da quantidade de pulos e do tempo utilizado para explorar o cenário.

A dificuldade aumenta gradualmente entre as fases, proporcionando uma progressão ao longo da aventura.

A pessoa presente no Parque permanece estática e funciona apenas como uma plataforma de apoio. Ela não possui inteligência artificial, movimentação ou diálogos.

A viela inicial e a casa que representa o destino final aparecem apenas uma vez na terceira fase. Já a Sandbox continua disponível como uma área técnica opcional, mas não faz parte da sequência principal do jogo.

4.1. Vida e sistema de combate

O gatinho começa com três corações, que representam sua quantidade de vidas.

Quando entra em contato com um inimigo pela lateral, recebe dano e sofre um pequeno recuo. Para evitar que o personagem perca vários corações em um único contato, foi implementado um período de invulnerabilidade de 1,5 segundo após receber dano.

Também existe a possibilidade de derrotar os inimigos pulando sobre eles. Quando o gatinho atinge a parte superior de um inimigo durante a queda, ele consegue derrotá-lo, recebe 200 pontos e ganha um impulso para continuar o percurso.

Após a derrota, o inimigo apresenta uma animação ou pose antes de desaparecer.

### 4.2. Itens coletáveis

Durante as fases, o jogador encontra diferentes itens que ajudam no progresso:

- Peixes: cada peixe coletado vale 10 pontos.
- Tigela de leite: recupera um coração, respeitando o limite máximo de três.
- Sachê: recupera 50 pontos de energia, respeitando o limite máximo de 100.

Os itens de recuperação continuam disponíveis mesmo quando o jogador já está com a vida ou energia completas.

4.3. Sistema de energia

O personagem possui uma barra de energia com capacidade máxima de 100 pontos.

Ao correr, o gatinho consome 20 pontos de energia por segundo. Quando está caminhando normalmente, recupera 8 pontos por segundo.

Caso a energia chegue a zero, a corrida fica temporariamente indisponível. Ela volta a funcionar quando o personagem recupera pelo menos 20 pontos.

Mesmo sem energia, o jogador ainda pode caminhar e pular normalmente, evitando que o personagem fique completamente impossibilitado de continuar a fase.

4.4. Plataformas e movimentação

O jogo possui diferentes tipos de plataformas, como bancos, fontes, galhos, carros, caixas, lixeiras, cercas e outros apoios espalhados pelos cenários.

Essas plataformas permitem que o personagem atravesse por baixo delas durante o salto e consiga pousar normalmente sobre suas superfícies.

Também foi implementada a possibilidade de descer das plataformas utilizando a tecla **S**, ignorando temporariamente apenas o apoio em que o personagem está.

4.5. Checkpoints e progresso

Os checkpoints funcionam de maneira invisível para o jogador. Ao passar por determinados pontos do cenário, o personagem ativa automaticamente um novo local de retorno.

Quando ocorre uma queda que exige o respawn, o gatinho retorna ao último checkpoint ativado. Caso nenhum tenha sido alcançado, ele volta ao ponto inicial da fase.

Os peixes coletados e os pontos obtidos permanecem registrados após o respawn.

Já ao reiniciar uma fase, seus itens e objetos coletáveis são restaurados, e a pontuação e os itens daquela fase são reiniciados. O total acumulado nas fases anteriores é preservado.

Ao iniciar uma nova partida, o jogo restaura os três corações e zera a pontuação.

É importante destacar que o jogo não possui salvamento permanente da campanha. Portanto, ao fechar o executável, o progresso da partida é perdido. As configurações de volume permanecem apenas enquanto o jogo estiver aberto.

Nesta versão, não existe uma quantidade mínima de peixes necessária para concluir uma fase. A coleta dos itens serve principalmente para aumentar a pontuação. Para vencer, basta alcançar a casa ao final da terceira fase.

5. Configuração da câmera

A câmera foi configurada para acompanhar o personagem horizontalmente, com movimentação suave e limites que impedem que o jogador visualize áreas externas ao cenário.

O tamanho ortográfico utilizado foi de **6,5**.

Nas fases 2 e 3, foram definidos valores fixos para a altura da câmera:

- Fase 2: Y = 4,92.
- Fase 3: Y = 6,22193.

Esses valores foram escolhidos para manter o enquadramento inicial adequado em cada cenário, permitindo visualizar os pulos e as plataformas sem comprometer a experiência de jogo.

Durante os respawns e as transições entre as fases, a câmera também respeita essas configurações, evitando mudanças bruscas de posicionamento.

A configuração original da câmera do Parque foi mantida sem alterações, e o recurso de altura fixa permanece desativado nessa fase.

6. Testes e validação

Após os ajustes finais, foi realizada uma bateria de testes para verificar se as principais funcionalidades continuavam funcionando corretamente.

O resultado foi de 107 testes aprovados, sem nenhuma falha ou teste ignorado, com duração total de 357,27 segundos.

A suíte de testes reúne os 105 testes anteriores e mais dois testes específicos para verificar o comportamento da câmera.

Entre os pontos avaliados estão:

- Funcionamento da campanha completa, desde o início no galho até a chegada à casa.
- Ativação e funcionamento dos checkpoints invisíveis.
- Colisões e utilização das plataformas.
- Descida das plataformas utilizando a tecla S.
- Contato com inimigos e sistema de dano.
- Derrota de inimigos por meio do pisão.
- Coleta de peixes e outros itens.
- Recuperação e consumo de energia.
- Sistema de vida e invulnerabilidade.
- Funcionamento do respawn.
- Menus e controles do jogo.
- Efeitos sonoros e áudio.
- Conclusão da campanha e apresentação da mensagem de vitória.

Também foi realizada uma verificação dos arquivos do projeto, incluindo referências GUID e scripts, para identificar possíveis problemas antes da geração da versão final.

O resultado demonstra que as funcionalidades previstas foram aprovadas nos testes automatizados realizados.

7. Build e entrega

Com a validação concluída, foi gerada uma versão de produção para **Windows x64**, permitindo que o jogo seja executado diretamente pelo computador, sem a necessidade de abrir a Unity.

A build final possui:

- 176 arquivos.
- Tamanho total: 141,17 MiB.
- Tamanho em bytes: 148.022.854 bytes.
- Maior arquivo:** `CatAdventure_Data/data.unity3d`, com 50,12 MiB.

Também foi criado um inventário dos arquivos, contendo seus respectivos tamanhos e códigos SHA-256, permitindo conferir a integridade dos arquivos entregues.

Os registros detalhados dos testes foram mantidos localmente, enquanto o arquivo `VALIDACAO_FINAL.json` contém um resumo sanitizado, preparado para acompanhar o projeto no repositório.

A forma principal de distribuição será por meio de um arquivo ZIP disponibilizado no GitHub, contendo a pasta completa do jogo e os arquivos necessários para sua execução.

Dessa maneira, o professor poderá baixar e abrir o jogo diretamente no Windows, sem precisar instalar ou utilizar a Unity.

8. Limitações do projeto

Apesar de o jogo estar concluído em relação às funcionalidades propostas, algumas possibilidades não foram implementadas nesta versão.

Entre as limitações estão:

- Ausência de salvamento permanente do progresso.
- A casa aparece apenas como destino final, sem uma área interna explorável.
- A campanha possui somente três fases.
- Não foram adicionadas cutscenes ou diálogos complexos.
- Não há música de fundo atribuída, embora os efeitos sonoros e os controles existentes tenham sido preservados.

As informações acadêmicas e os dados referentes à autoria e às licenças de recursos externos também não foram fornecidos, permanecendo pendentes de identificação nos créditos.

9. Considerações finais

O desenvolvimento do Cat Adventure resultou em um jogo de plataforma 2D com três fases, mecânicas de movimentação, combate, coleta de itens, sistema de vida, energia e checkpoints.

Ao longo do projeto, foram realizados ajustes nos cenários, nos personagens, nas colisões e no comportamento da câmera, além de testes para garantir que os elementos principais funcionassem corretamente.

A versão final foi gerada para Windows e está preparada para ser distribuída e executada de maneira independente da Unity.

Os 107 testes aprovados demonstram que as funcionalidades avaliadas atenderam aos critérios estabelecidos. No entanto, ainda é necessária uma conferência manual do executável no Windows, principalmente para avaliar visualmente os cenários, a apresentação do jogo e seu desempenho em diferentes computadores. Os testes automatizados, por si só, não substituem essa avaliação.

Com isso, o Cat Adventure está concluído para conferência final. A realização de commit e a publicação definitiva do projeto permanecem aguardando autorização.
