Desenvolvimento — Cat Adventure

1. Versão Windows para avaliação — 15/12/2026

Esta parte do documento apresenta as informações referentes à versão mais recente do Cat Adventure, preparada para avaliação em 15/12/2026. Ela reúne as correções realizadas, os resultados dos testes e os detalhes da build atual.

As seções posteriores, identificadas com a data de 13/12/2026, foram mantidas como histórico do desenvolvimento e descrevem etapas e versões anteriores do projeto.

1.1. Últimos ajustes e correções

Nesta etapa, foram realizados alguns ajustes para melhorar o funcionamento do jogo e corrigir detalhes identificados durante as verificações.

- Quedas e respawn: quando o jogador cai abaixo da posição Y −6,5, fora das zonas específicas de queda, o jogo utiliza o sistema normal de respawn, incluindo a aplicação de dano. Nas três saídas das fases, os gatilhos foram ajustados para manter a mesma base, largura e posição horizontal, além de cobrir mais 10 unidades acima do piso.
- Tigelas de leite: o componente SpriteRenderer foi reativado nas 53 instâncias do item. As posições, escalas e funcionalidades de recuperação de vida foram preservadas.
- Peixes da terceira fase: dois itens tiveram suas posições horizontais alteradas para X 316,5 e X 501,25. A altura e a escala foram mantidas para que as coletas ficassem melhor distribuídas.
- Menu de pausa: a pausa agora interrompe a simulação sem desligar o motor do jogo. A velocidade anterior é armazenada e restaurada quando o jogador seleciona a opção de continuar.
- Sandbox: o retorno ao menu principal foi ajustado para funcionar tanto pela pausa quanto pelas telas finais.

Os menus mais recentes, os cenários, a câmera, as dimensões, o balanceamento e os pacotes do projeto foram preservados.

Também foi verificado que não existe uma trilha musical atribuída nesta versão. Durante a abertura do projeto na Unity 6000.5.8f1, o pacote URP 17.5.0 foi resolvido e integrado, embora o manifesto do projeto solicite a versão 17.6.0.

1.2. Como os testes foram realizados

Para reproduzir a validação, basta abrir a pasta `CatAdventure` na versão indicada da Unity e executar o Play Mode pelo Test Runner.

A suíte de testes utilizada nesta etapa manteve os 114 casos anteriores e recebeu mais cinco verificações, totalizando 119 testes.

Dois testes que já existiam também foram modificados para exigir a navegação real entre as cenas do menu principal e da Sandbox, em vez de apenas verificar elementos isolados.

Outro ponto importante foi a validação da campanha completa. Nesse percurso, o jogo é iniciado pelo próprio botão de aventura e os comandos são enviados por meio de um teclado virtual interno à Unity. O personagem percorre as fases normalmente, sem teletransportes ou reposição artificial de vidas. Para agilizar a execução, a simulação foi acelerada em 4 vezes.

Nos testes isolados, o posicionamento do jogador em bordas e gatilhos específicos continua sendo permitido para verificar determinadas situações.

Durante a reprodução da campanha, foram registrados os seguintes resultados:

| Fase | Tempo de jogo | Vidas restantes | Pontuação acumulada |
|---|---:|---:|---:|
| Parque | 162,14 segundos | 3 | 420 |
| Rua Residencial | 152,88 segundos | 3 | 550 |
| Caminho de Casa | 158,70 segundos | 2 | 1.070 |

Além dos testes principais, foram realizadas duas verificações complementares em uma segunda cópia temporária do projeto.

Nessa etapa, foram testados os botões das telas finais e a apresentação da interface em resolução Full HD (1920×1080). Para realizar as capturas, a Unity desenhou os Canvas utilizando uma câmera posicionada acima do cenário, mantendo as escalas de referência da resolução Full HD.

As telas finais foram abertas separadamente para permitir a inspeção de cada estado.

É importante destacar que essas verificações foram feitas apenas na cópia temporária. A versão distribuída continua utilizando os Canvas originais em modo Overlay, e esses testes complementares não fazem parte dos 119 casos oficiais nem foram incorporados à build.

1.3. Resultado dos testes e distribuição

<badge color="success">119/119 testes aprovados</badge>

A validação foi concluída em 384,97 segundos, sem falhas, testes ignorados ou resultados inconclusivos.

Durante a execução, foram identificados dois avisos CS0618 relacionados ao uso de uma sobrecarga antiga nos testes do menu. Esses avisos não impediram a aprovação da suíte.

Também foi realizada uma verificação das referências utilizadas pelo projeto, abrangendo 275 arquivos e as cinco cenas existentes.

A build de produção foi gerada no formato StandaloneWindows64, utilizando Mono e compressão LZ4HC. O processo levou 76,91 segundos e terminou sem erros ou avisos do BuildPipeline.

Durante a preparação do pacote, foram removidos os símbolos de depuração, mantendo apenas o nome do PDB no registro CodeView da DLL `CatAdventure.Runtime`. Essa alteração ficou restrita ao texto desse registro, sem modificar o código executável.

O pacote final contém 175 arquivos de conteúdo, acompanhados do próprio manifesto SHA-256. O arquivo ZIP também passou por uma verificação de CRC, foi extraído e comparado byte a byte com os 176 arquivos presentes na pasta final da build.

Na conferência realizada no Windows, o executável extraído conseguiu apresentar o novo menu em Full HD e abrir o cenário do Parque com o HUD visível após a seleção do botão de aventura.

Durante essa execução, o log registrou uma falha na consulta da fila de informações do Direct3D 12. Apesar disso, a renderização continuou normalmente.

Entretanto, os comandos Esc e Espaço enviados pela automação não produziram um efeito visual perceptível no executável. Por esse motivo, é necessário confirmar o funcionamento dessas teclas utilizando um teclado físico antes da entrega definitiva.

A campanha completa já foi validada pelo Play Mode da Unity. A avaliação final da experiência na máquina de destino continua sob responsabilidade de Nicoly.

---

2. Histórico de desenvolvimento — 13/12/2026

2.1. Revisão visual dos menus

Em 13/12/2026, foi realizada uma atualização visual dos menus do Cat Adventure, solicitada por Nicoly depois da geração de uma build Windows anterior.

Essa alteração aconteceu após a entrega daquela versão. Por isso, a pasta `00-Build-Windows` permaneceu intacta e continuou contendo os menus antigos. Uma nova build ainda dependia da conferência visual solicitada.

O arquivo `VALIDACAO_FINAL.json` também continuou registrando os resultados da build anterior.

Menu inicial

A tela inicial recebeu uma nova apresentação, com céu azul, nuvens independentes, título CAT ADVENTURE e pegadas extraídas das referências visuais.

Os botões passaram a utilizar tons de laranja, com bordas e profundidade para destacar melhor as opções disponíveis.

A organização original dos elementos foi preservada: os botões de aventura e Sandbox permaneceram centralizados, enquanto os controles de música e efeitos ficaram organizados em duas colunas.

Também foi removido o rodapé que ainda fazia referência à versão de protótipo.

O subtítulo, os nomes das opções e as porcentagens de volume passaram a utilizar componentes de texto reais da Unity. Durante essa revisão, foram corrigidos os textos “Música” e “mecânicas”, além de manter a atualização dinâmica dos volumes.

Menu de pausa

A tela de pausa também recebeu uma nova identidade visual, utilizando um painel em tom creme, bordas laranjas, o título Pausa e elementos de pegadas.

Os sete botões que já existiam foram mantidos, incluindo suas instâncias e eventos originais. Dessa forma, a mudança visual não exigiu reconstruir as funcionalidades do menu.

Outro cuidado foi garantir que, ao sair da pausa, os elementos da interface recuperassem seus pais, posições, tamanhos, cores, fontes e estilos anteriores.

Esse comportamento foi importante para preservar corretamente as telas de vitória e Game Over, incluindo suas respectivas mensagens.

O cenário que aparece atrás do painel continua sendo o próprio jogo em execução, sem utilizar uma imagem estática como fundo. O HUD também permanece visível e atualizado normalmente, sem alterações no `HUDPresenter`.

Adaptação para diferentes resoluções

Os novos Canvas dos menus foram configurados utilizando 1920×1080 como referência, com ajustes proporcionais para outras resoluções e formatos de tela.

O painel de pausa também foi reposicionado para ficar abaixo dos cartões do HUD.

Já o HUD e as telas finais mantiveram o Canvas legado, preservando a apresentação que já existia.

2.2. Organização dos elementos visuais

As imagens originais utilizadas como referência foram preservadas nos seguintes caminhos:

- `Assets/Art/Reference/MenuMainReference.png`
- `Assets/Art/Reference/MenuPauseReference.png`

A partir delas, foram separados dez sprites, armazenados em `Assets/Resources/MenuArt`.

Esses elementos incluem o céu, o título, as pegadas, três nuvens, um conjunto de nuvens, um botão sem texto e o painel.

Os botões e o painel utilizam a configuração 9-slice, com filtro Point e sem compressão ou mipmaps.

Uma decisão importante nessa etapa foi não utilizar imagens completas como interface. Os textos dos botões, o título da pausa e as porcentagens continuam sendo elementos reais da Unity UI, permitindo que sejam apresentados e atualizados separadamente.

A organização da apresentação foi distribuída entre os seguintes componentes:

- `MainMenuUI`
- `SessionUI`
- `MenuTheme`
- `MenuViewport`
- `PauseMenuView`

O `MenuArtImporter` ficou responsável apenas pela configuração dos novos sprites.

Os áudios, as cenas, os sprites utilizados durante o jogo, a câmera, os colisores, a movimentação e as demais mecânicas foram preservados.

2.3. Validação da revisão visual

<badge color="success">114/114 testes aprovados</badge>

A primeira validação da revisão visual foi concluída com 114 testes aprovados, sem falhas ou testes ignorados, em 360,89 segundos.

Os testes foram executados com Unity 6000.5.8f1, utilizando batchmode/nographics em uma cópia isolada do projeto.

A suíte manteve os 107 testes anteriores e recebeu mais sete verificações específicas para os novos menus.

Foram avaliados:

- Botões e seus respectivos eventos.
- Ajustes de volume.
- Pausa e retomada nas três fases.
- Reinício da fase.
- Retorno ao menu principal.
- Apresentação do HUD.
- Restauração das telas de vitória e Game Over.
- Sprites utilizados nos menus.
- Adaptação para diferentes resoluções.

As resoluções verificadas foram 1920×1080, 1280×720, 1280×1024 e 2560×1080.

A campanha também foi executada de forma contínua até a vitória, terminando com três vidas restantes. Durante esse percurso, não foram utilizados teletransportes ou reposições artificiais de vidas.

Depois de identificar a necessidade de ajustar o posicionamento das nuvens na parte inferior da tela para outras proporções, o ajuste foi realizado e os sete testes específicos foram executados novamente.

O resultado dessa segunda verificação foi de 7/7 testes aprovados, em 3,91 segundos.

A publicação também passou por uma conferência de integridade. Foram encontrados 1.033 arquivos anteriores preservados sem alterações, além dos 176 arquivos da build com seus respectivos hashes mantidos.

As cenas, a câmera, o gameplay, o `HUDPresenter`, os áudios e a arte que já existia não foram modificados durante essa revisão.

Ao final, a cópia isolada e os relatórios individuais dessa execução foram removidos, enquanto os scripts dos testes permaneceram em `Assets/Tests/PlayMode`.

Durante a validação, também foi corrigida uma chamada de teste que havia sido descontinuada na Unity 6.5, além de problemas com acentos causados pela edição dos arquivos. A leitura e a escrita passaram a utilizar UTF-8 explicitamente.

Os testes também verificam os textos da interface e a mensagem original apresentada ao concluir a aventura.

Pendência daquela etapa: ainda era necessário conferir manualmente o estilo, as fontes, o enquadramento e a navegação dos menus diretamente no Editor da Unity. Naquele momento, não havia sido gerada uma nova build nem realizada qualquer operação Git ou interação visual automatizada com a Unity.

---

3. Estado da entrega em 13/12/2026

A versão preparada em 13/12/2026 foi organizada para Windows x64 e teve como última alteração de execução a estabilização vertical da câmera nas fases 2 e 3.

A responsável pelo projeto já havia informado que a validação manual da versão anterior estava aprovada.

Nessa etapa, os ajustes ficaram concentrados na câmera. Os seguintes elementos foram preservados:

- Áudio e menus.
- Cenários e sprites.
- Escalas e colisores.
- Movimentação do personagem.
- Sistema de energia e vida.
- Pontuação e inimigos.
- Checkpoints e saídas das fases.

Essa separação permitiu realizar as mudanças necessárias sem alterar as mecânicas que já haviam sido validadas.

## 4. Configuração e arquitetura do projeto

O Cat Adventure foi desenvolvido utilizando Unity 6000.5.8f1, C#, física 2D, Animator, URP 2D e Unity UI.

Os principais pacotes utilizados são:

| Pacote | Versão |
|---|---:|
| Input System | 1.20.0 |
| Universal RP | 17.6.0 |
| 2D Animation | 15.1.0 |
| 2D Sprite/Tilemap | 1.0.0 |
| UGUI | 2.5.0 |
| Test Framework | 1.7.0 |

As versões exatas dos pacotes e suas dependências estão registradas nos arquivos:

- `CatAdventure/Packages/manifest.json`
- `CatAdventure/Packages/packages-lock.json`

Os sprites foram configurados utilizando o filtro Point e um processo de importação que evita a perda de qualidade por compressão destrutiva.

O protagonista utiliza oito poses estáticas, controladas pelo Animator, com alteração da direção visual conforme sua movimentação.

4.1. Principais sistemas implementados

A organização do código foi dividida em diferentes sistemas, cada um responsável por uma parte do funcionamento do jogo.

Entre os principais estão:

- `PlayerController2D` e `InputReader`: responsáveis pelos comandos e pela movimentação do personagem.
- `PlayerLifeController`: controla a vida e os danos recebidos.
- `PlayerEnergy`: gerencia o consumo e a recuperação de energia.
- `PlayerAnimationPresenter`: apresenta as animações e poses do protagonista.
- `GameSession`: administra os dados da partida.
- `LevelFlowController` e `LevelObjective`: controlam o andamento e os objetivos das fases.
- `CameraFollow2D`: controla o acompanhamento do personagem pela câmera.
- `Collectible2D`: gerencia os itens coletáveis.
- `OneWayPlatform2D`: controla as plataformas unidirecionais.
- `EnemyGroundMovement2D` e `PatrolEnemy2D`: controlam a movimentação dos inimigos terrestres.
- `AirPatrolEnemy2D`: controla os inimigos que patrulham o ar.
- `EnemyContact2D`: gerencia o contato físico com os inimigos.
- `EnemyAppearance`: controla a apresentação visual dos inimigos.
- `Checkpoint2D`: gerencia os pontos de retorno.
- `GameAudio`: controla os efeitos sonoros.
- `SessionUI` e `MainMenuUI`: organizam as interfaces durante a partida e no menu principal.

O projeto também aproveita uma infraestrutura genérica do JacqGame, que serviu como referência para algumas estruturas internas.

Essa infraestrutura foi adaptada para atender às necessidades do Cat Adventure, sem depender dos diretórios originais e sem modificar o projeto de referência.

O sistema de energia foi integrado posteriormente como um recurso próprio e genérico do Cat Adventure.

Não foram utilizados personagens ou elementos de narrativa específicos da referência original.

5. Configuração final da câmera

A câmera utiliza Orthographic Size **6,5**, acompanhando o personagem horizontalmente de maneira suave e respeitando os limites do cenário.

Nas fases 2 e 3, foram definidas alturas fixas para manter o enquadramento inicial:

- Fase 2: Y = 4,92.
- Fase 3: Y = 6,22193.

Essas posições foram escolhidas para permitir uma boa visualização dos pulos e dos apoios presentes nos cenários.

Durante os respawns e as transições entre as fases, a câmera também respeita essas alturas.

A configuração original da câmera do Parque permaneceu intacta, com o modo opcional de altura fixa desativado.

### 5.1. Alterações no CameraFollow2D

O script `CameraFollow2D` recebeu apenas dois novos campos:

- `lockVertical`
- `fixedVerticalPosition`

Esses campos permitem ativar o bloqueio vertical e definir a altura desejada da câmera.

Quando o recurso está desativado, o comportamento anterior continua funcionando normalmente.

As novas configurações foram aplicadas somente nas cenas `Level02_Park` e `Level03_Forest`.

O Offset e o SmoothDamp já existentes foram preservados, evitando alterações desnecessárias no acompanhamento da câmera.

Os novos testes verificam o movimento horizontal, o salto, a queda e o pouso em plataformas elevadas, além do enquadramento, dos checkpoints, do respawn e da passagem da segunda para a terceira fase.

6. Campanha e apresentação dos cenários

A campanha principal foi organizada em três fases, cada uma representando uma parte da jornada do gatinho.

| Fase apresentada | Cena interna | Percurso aproximado | Objetivo |
|---|---|---:|---|
| Parque | Level01_Neighborhood | 730 unidades | Galho → cabeça da pessoa → chão → portão |
| Rua Residencial | Level02_Park | 750 unidades | Percorrer a rua e entrar na viela final |
| Caminho de Casa | Level03_Forest | 790 unidades | Sair da viela, atravessar a rua e chegar ao portão com pegada |

Cada fase possui duração aproximada de 2 a 3 minutos, dependendo da utilização da corrida, dos pulos e da exploração do cenário.

A dificuldade aumenta gradualmente ao longo da campanha.

A pessoa presente no Parque permanece estática e funciona como um apoio unidirecional. Sua cabeça acompanha o contorno superior do sprite para permitir que o gatinho utilize essa parte como plataforma.

A viela inicial e a casa final aparecem uma única vez, na terceira fase.

A Sandbox continua disponível como área técnica opcional, mas não faz parte da sequência principal da aventura.

6.1. Personagens e animações

O protagonista possui oito poses principais:

- Idle;
- Walk;
- Run;
- Jump;
- Land;
- Fall;
- Hurt;
- Die.

Essas poses são controladas pelo Animator. O estado de escalada utiliza uma apresentação que já existia no projeto.

Os cachorros e os pombos também possuem poses estáticas que representam seus estados de movimentação e derrota.

Os sprites, pivôs e colisores mantiveram os ajustes que já haviam sido validados anteriormente.

6.2. Cenário da terceira fase

O cenário do Caminho de Casa passou por uma recomposição visual para manter a continuidade do fundo e das texturas.

Essa etapa incluiu ajustes nos recortes decorativos, na rua e no subsolo, utilizando pixels nativos para preservar a aparência do cenário.

A geometria do percurso não foi alterada.

Os checkpoints também continuam funcionando normalmente, mesmo sem apresentação visual. Para isso, o SpriteRenderer permanece desativado no prefab compartilhado, inclusive após a ativação e o respawn.

7. Regras finais do jogo

As principais mecânicas do Cat Adventure foram mantidas conforme o balanceamento definido durante o desenvolvimento.

7.1. Vida e combate

- O personagem começa com três corações.
- O contato com inimigos pode causar dano e recuo.
- Após receber dano, existe um período de invulnerabilidade de 1,5 segundo.
- Ao cair sobre o topo de um inimigo, o gatinho consegue derrotá-lo por meio do pisão.
- Cada inimigo derrotado dessa maneira concede 200 pontos e um impulso para o personagem.
- A pose de derrota aparece antes de o inimigo desaparecer.

7.2. Itens e energia

- Peixes concedem 10 pontos cada.
- Tigelas de leite recuperam um coração, respeitando o limite de três.
- Sachês recuperam 50 pontos de energia, respeitando o limite de 100.
- Os itens de recuperação continuam disponíveis mesmo quando o recurso correspondente já está completo.

A energia possui capacidade máxima de 100 pontos.

A corrida consome 20 pontos por segundo, enquanto caminhar normalmente recupera 8 pontos por segundo.

Quando a energia chega a zero, o personagem precisa recuperar pelo menos 20 pontos para correr novamente. Caminhar e pular continuam disponíveis durante esse período.

7.3. Plataformas e checkpoints

As plataformas unidirecionais incluem bancos, fontes, galhos, carros, caixas, lixeiras, cercas e outros apoios acessíveis.

O jogador consegue atravessá-las de baixo para cima, pousar sobre elas e descer utilizando a tecla S.

A descida ignora somente o apoio atual.

Os checkpoints são ativados automaticamente por contato e definem o ponto de retorno do personagem. Caso nenhum tenha sido ativado, o jogador retorna ao ponto inicial da fase.

As coletas e os pontos permanecem após o respawn.

Ao reiniciar uma fase, seus objetos são restaurados e seus pontos e itens são reiniciados, preservando o total acumulado nas fases anteriores.

Uma nova partida restaura os três corações e zera a pontuação.

O jogo não possui salvamento permanente da campanha. Ao fechar o executável, o progresso é perdido, e os volumes de áudio são mantidos apenas durante a sessão aberta.

As saídas não exigem uma quantidade mínima de peixes. A coleta serve para aumentar a pontuação, enquanto a vitória depende de alcançar a casa na terceira fase.

7.4. Valores técnicos de movimentação

Os valores utilizados para configurar a movimentação foram preservados para permitir a reprodução do comportamento atual:

| Configuração | Valor |
|---|---:|
| Velocidade de caminhada | 5 |
| Velocidade de corrida | 8 |
| Velocidade de escalada | 4 |
| Impulso do pulo | 12 |
| Gravidade do Rigidbody2D | 3 |
| Pontuação do pisão | 200 |
| Impulso de retorno do pisão | 8 |

Esses valores foram registrados para documentação e reprodução, sem alterações de balanceamento nesta entrega.

O jogo possui efeitos sonoros para salto, coleta, pisão, dano e morte. Não há música de fundo atribuída atualmente, mas os controles de volume foram preservados.

Durante a revisão visual do menu inicial, o rodapé técnico antigo, que ainda fazia referência ao protótipo, foi removido.

## 8. Validação da versão anterior

<badge color="success">107/107 testes aprovados</badge>

A versão anterior da campanha passou por uma suíte de 107 testes, sem falhas ou testes ignorados, em 357,27 segundos.

Essa validação reuniu os 105 testes existentes e acrescentou duas verificações específicas para a câmera.

Foram avaliados:

- Movimentação e poses do Animator.
- Recebimento de dano e sistema de vida.
- Pisão e derrota dos inimigos.
- Respawn e checkpoints.
- Energia e itens coletáveis.
- Plataformas e utilização da tecla S.
- Patrulha dos inimigos.
- Transições entre as fases.
- Menus e controles de áudio.
- Conclusão da campanha.

O percurso contínuo utiliza um teclado virtual interno à Unity, sem controlar o teclado ou o mouse do sistema operacional.

Durante essa validação, o `timeScale` foi definido como 4 para acelerar os testes.

Não foram utilizados teletransportes ou reposições artificiais de vidas nesse percurso. Nos testes isolados de componentes, entretanto, o posicionamento direto do jogador continua sendo permitido para verificar situações específicas.

Também foi realizada uma auditoria das referências GUID dos assets serializados e dos scripts utilizados pelas cenas da build, por meio do `FinalizationBuilder.AuditReferences`.

A publicação local compara hashes e blocos YAML para garantir que as alterações fiquem restritas às duas câmeras.

Os logs brutos e arquivos XML foram tratados como resultados temporários e removidos durante a limpeza final. Os resultados consolidados permaneceram neste documento e no arquivo público `VALIDACAO_FINAL.json`.

Os scripts utilizados nos testes foram preservados, assim como a referência JacqGame, que continuou sendo consultada somente para leitura.

Observação: os 107 testes apresentados nesta seção correspondem à validação da versão anterior da campanha. As revisões posteriores dos menus e a validação mais recente de 119 testes estão documentadas nas seções correspondentes deste documento.

9. Build definitiva e distribuição

A build de produção foi preparada para Windows x64, com os seguintes dados:

- Quantidade de arquivos: 176.
- Tamanho total: 141,17 MiB (148.022.854 bytes).
- Maior arquivo: `CatAdventure_Data/data.unity3d`, com 50,12 MiB.

O executável principal está localizado em:

`00-Build-Windows/CatAdventure.exe`

A build utiliza StandaloneWindows64, Mono e compressão LZ4HC.

Ela foi gerada sem Development Build, sem depuração de scripts e sem conexão ao Profiler.

A pasta contém os arquivos Data, bibliotecas e demais componentes necessários para a execução. Portanto, não é necessário ter o Unity Editor instalado para jogar.

O arquivo `SHA256SUMS.txt` acompanha a build e permite verificar a integridade dos arquivos. Ele deve ser utilizado apenas para conferência, sem remover ou separar as dependências do executável.

Durante a preparação, também foi removido o despejo de símbolos Burst identificado como DoNotShip, pois ele não é necessário para o funcionamento do jogo.

Foi realizada uma inicialização headless durante 20 segundos, sem registro de erros. O processo foi encerrado pela própria validação, já que o menu permanece aguardando uma entrada do jogador.

Como esse teste não abriu uma janela gráfica, ele não substitui a conferência visual do executável.

9.1. Configurações utilizadas na build

Durante a geração da build, o BuildPipeline serializou algumas configurações derivadas, incluindo valores neutros de volume, filtros internos dos shaders URP e opções de batching.

Essas alterações foram realizadas somente em uma cópia isolada do projeto.

Os dados foram registrados localmente e os quatro arquivos autorais foram restaurados após a geração da build. Dessa forma, essas alterações temporárias não foram publicadas como mudanças de configuração do jogo.

9.2. Forma de distribuição

A distribuição principal foi planejada para acontecer diretamente pelo repositório GitHub, utilizando a opção:

Code → Download ZIP

Não existe dependência de GitHub Releases ou Git LFS para esse processo.

Também foi verificada a compatibilidade dos tamanhos dos arquivos com os limites do GitHub. O limite considerado é de 100 MiB por arquivo, embora arquivos acima de 50 MiB possam gerar avisos.

Documentação de referência: [GitHub — About large files on GitHub](https://docs.github.com/en/repositories/working-with-files/managing-large-files/about-large-files-on-github).

10. Organização do repositório

O projeto foi organizado em pastas para facilitar o acesso aos arquivos do jogo, ao código-fonte e à documentação.

A estrutura principal é a seguinte:

```text
cat_adventury/
├── 00-Build-Windows/       # Executável e arquivos necessários para jogar
├── CatAdventure/
│   ├── Assets/            # Código, cenas, prefabs, arte, áudio, UI e testes
│   ├── Packages/          # Dependências do projeto
│   └── ProjectSettings/   # Configurações compartilhadas da Unity
├── VALIDACAO_FINAL.json   # Resumo dos resultados da validação
├── README.md
├── DEVELOPMENT.md
├── GDD.md
├── RELATORIO.md
├── MANUAL.md
├── CREDITOS.md
└── ROTEIRO_VIDEO.md
```

Algumas pastas utilizadas durante o desenvolvimento não fazem parte da publicação final.

Entre elas estão Library, Temp, Logs, UserSettings, cópias isoladas, ferramentas locais de autoria e relatórios históricos de validação.

Esses diretórios são tratados pelo `.gitignore`, enquanto a pasta `00-Build-Windows` é incluída explicitamente, com todos os arquivos necessários para executar o jogo.

10.1. Situação do Git e da publicação

A branch local identificada durante a verificação é `main`.

Essa informação foi obtida pela leitura de HEAD, sem executar comandos Git.

Durante essa etapa, nenhuma operação de commit, push, merge, troca ou criação de branch foi realizada. Também não houve alteração do índice ou sincronização com o repositório remoto.

A publicação definitiva permanece condicionada à autorização explícita de Nicoly.

11. Conferência restante

Mesmo com os testes automatizados concluídos, ainda existe uma etapa importante antes de considerar a entrega completamente conferida.

É necessário executar a build Windows na máquina de destino, verificar o comportamento da câmera nas fases 2 e 3 e jogar até alcançar a tela de vitória.

Essa avaliação é importante porque a inicialização headless e os testes automatizados não substituem a experiência real de executar o jogo em um computador com interface gráfica.

Nenhuma nova mecânica está pendente para essa entrega.

As informações acadêmicas e os dados de autoria e licenças de imagens que não foram fornecidos permanecem identificados como não informados no arquivo `CREDITOS.md`.

12. Limpeza final da entrega — 13/12/2026

Durante a preparação do projeto para publicação, também foi realizada uma limpeza dos arquivos locais.

O processo foi feito analisando a origem e a finalidade dos arquivos, evitando exclusões genéricas que pudessem remover algum elemento necessário ao funcionamento do jogo.

Foram preservados:

- Todos os arquivos da pasta Assets, incluindo imagens originais, JSONs necessários e arquivos `.meta`.
- Os pacotes e suas configurações.
- As configurações do projeto na Unity.
- Os testes automatizados.
- Os scripts utilizados durante o desenvolvimento.
- Os documentos finais.
- A build Windows já existente.

A build não foi gerada novamente nem modificada durante essa limpeza.

12.1. Comparação antes e depois

A tabela apresenta a quantidade de arquivos e o tamanho lógico do diretório completo, incluindo a pasta `.git`.

| Medida | Antes da limpeza | Depois da limpeza |
|---|---:|---:|
| Quantidade de arquivos | 34.460 | 2.989 |
| Tamanho lógico em bytes | 2.425.688.710 | 372.342.735 |

A redução total foi de 2.053.345.975 bytes, com a remoção de 31.471 arquivos considerados descartáveis.

Esses valores representam o tamanho lógico dos arquivos, e não necessariamente o espaço físico ocupado em blocos no disco.

Considerando o projeto sem a pasta `.git`, os números foram:

| Medida | Antes | Depois |
|---|---:|---:|
| Quantidade de arquivos | 32.722 | 1.251 |
| Tamanho em bytes | 2.268.994.577 | 215.648.602 |

12.2. Arquivos removidos e preservados

Entre os principais itens removidos estavam:

- `CatAdventure/Library`, que continha 31.278 arquivos.
- `CatAdventure/Logs`, com 11 arquivos.
- `Tools/__pycache__`, com 17 arquivos.
- 165 arquivos históricos da pasta Validation.

Esses arquivos históricos incluíam logs, XMLs de execuções, snapshots JSON temporários, previews PNG e um backup de prefab.

Não havia builds antigas ou cópias isoladas restantes.

Na pasta Validation, foram mantidos apenas `reference-before.json` e `reuse-manifest.json`, que armazenam informações de proveniência utilizadas pelas ferramentas locais. Esses arquivos continuam fora da publicação.

A pasta UserSettings foi mantida localmente para preservar as preferências de desenvolvimento, mas continua ignorada pelo `.gitignore`.

Também foram adicionadas regras ao `.gitignore` para evitar a inclusão de diretórios de resultados de testes, arquivos de cobertura e caches de build.

#12.3. Integridade dos arquivos após a limpeza

Antes da limpeza, foi verificado se algum dos arquivos selecionados estava rastreado pelo índice do Git. Nenhum deles estava.

Por esse motivo, não foi necessário realizar alterações no índice, remoções pelo Git ou operações de commit e push.

A pasta `.git` também foi preservada integralmente, mantendo seus 1.738 arquivos e 156.694.133 bytes.

O conteúdo estimado para publicação ficou em:

- 1.220 arquivos.
- 215.421.419 bytes.

A maior redução aconteceu nos caches locais que já eram ignorados pelo Git. Portanto, essa economia não representa necessariamente uma redução equivalente no tamanho de uma publicação do repositório.

A integridade também foi conferida por meio dos hashes dos arquivos.

Foram preservados 2.987 hashes, incluindo todo o código e os assets do projeto.

A build continuou contendo os mesmos 176 arquivos e 148.022.854 bytes. Os 175 hashes de conteúdo registrados no `SHA256SUMS.txt`, assim como o próprio manifesto, permaneceram idênticos ao estado anterior à limpeza.

Os 107 testes aprovados da entrega anterior continuaram registrados neste documento, mas não foram executados novamente durante a limpeza.

A Unity também não foi aberta nessa etapa, pois o código não havia sido alterado e uma nova abertura do Editor reconstruiria os caches que tinham acabado de ser removidos.

Na próxima abertura, a Unity realizará novamente o processo de importação necessário para preparar o projeto.

---

13. Considerações finais

O desenvolvimento do Cat Adventure passou por diferentes etapas de implementação, ajustes visuais, correções de funcionamento e validações.

Ao longo desse processo, foram desenvolvidas as três fases da campanha, as mecânicas de movimentação e combate, o sistema de vida e energia, os itens coletáveis, os checkpoints e as interfaces do jogo.

Também foram realizados ajustes na câmera, melhorias na apresentação dos menus e verificações para garantir que os arquivos do projeto e da build permanecessem íntegros.

As diferentes etapas de testes registraram resultados positivos: 107 testes na validação anterior, 114 após a revisão visual dos menus e, por fim, 119 na versão mais recente.

A documentação mantém esses resultados separados para que seja possível acompanhar a evolução do projeto sem confundir as versões.

A build Windows foi preparada para funcionar de maneira independente da Unity, e o repositório reúne o executável, o projeto editável e os documentos necessários para compreender seu desenvolvimento.

Neste momento, a principal etapa restante é a conferência final na máquina de destino, incluindo a utilização de teclado físico, a verificação da câmera nas fases 2 e 3 e a conclusão da campanha pelo executável definitivo.

O objetivo é garantir que, além de passar pelos testes técnicos, o Cat Adventure também ofereça uma experiência adequada para quem vai jogar e avaliar o resultado final.
