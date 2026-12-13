# Desenvolvimento — Cat Adventure

## Estado final da entrega

Versão final preparada em 13/12/2026 para Windows x64. A responsável
informou que a validação manual anterior estava aprovada. A última alteração
de execução é a estabilização vertical da câmera nas fases 2 e 3.
Áudio, menus, cenários, sprites, escalas, colisores, movimentação, energia,
vida, pontuação, inimigos, checkpoints e saídas não foram modificados nesta etapa.

## Configuração e arquitetura

Unity **6000.5.8f1**, C#, física 2D, Animator, URP 2D e Unity UI.
Pacotes principais: Input System 1.20.0, Universal RP 17.6.0,
2D Animation 15.1.0, 2D Sprite/Tilemap 1.0.0, UGUI 2.5.0 e
Test Framework 1.7.0. As versões exatas e transitivas estão em
`CatAdventure/Packages/manifest.json` e `packages-lock.json`.
Sprites usam Point e importação sem compressão destrutiva. O protagonista
usa oito poses estáticas, com Animator e mudança de direção do visual.

Sistemas principais: PlayerController2D/InputReader, PlayerLifeController,
PlayerEnergy, PlayerAnimationPresenter, GameSession, LevelFlowController,
LevelObjective, CameraFollow2D, Collectible2D, OneWayPlatform2D,
EnemyGroundMovement2D/PatrolEnemy2D, AirPatrolEnemy2D, EnemyContact2D,
EnemyAppearance, Checkpoint2D, GameAudio, SessionUI e MainMenuUI.

O projeto reutiliza e adapta infraestrutura genérica do JacqGame, sem
depender de seus diretórios e sem modificar a referência. O sistema de
energia foi integrado posteriormente como recurso genérico do Cat Adventure.
Não foram importados personagens ou narrativa específicos da referência.

## Câmera final

Orthographic Size **6,5**, acompanhamento horizontal suave e limites
horizontais preservados. Nas fases 2 e 3, a altura é fixa em **y=4,92** e
**y=6,22193**, respectivamente, mantendo o enquadramento inicial. O campo
vertical comporta os pulos e os apoios atuais. Snap em respawns e transições
respeita essa altura. A cena e a configuração da câmera do Parque permanecem
intactas; o modo opcional de altura fixa fica desligado nela.

CameraFollow2D ganhou somente `lockVertical` e `fixedVerticalPosition`, com
comportamento anterior preservado quando o modo está desligado. Os campos
foram configurados apenas nas cenas Level02_Park e Level03_Forest. Offset e
SmoothDamp existentes são preservados. Os testes novos exercitam movimentação
horizontal, salto/queda/pouso em apoio elevado, enquadramento, checkpoint,
respawn e passagem da segunda para a terceira fase.

## Campanha e apresentação

| Fase apresentada | Cena interna preservada | Percurso aproximado | Objetivo |
|---|---|---:|---|
| Parque | Level01_Neighborhood | 730 unidades | Galho → cabeça da pessoa → chão → portão |
| Rua Residencial | Level02_Park | 750 unidades | Percorrer a rua e entrar na viela final |
| Caminho de Casa | Level03_Forest | 790 unidades | Sair da viela, atravessar a rua e chegar ao portão com pegada |

Cada fase leva aproximadamente 2–3 minutos com caminhada, pulos e exploração.
O tempo varia com corrida e habilidade. As fases têm dificuldade progressiva.
A pessoa do Parque é estática, sem diálogos ou IA, e sua cabeça é um apoio
unidirecional. Viela inicial e casa final da terceira fase aparecem uma vez.
A Sandbox permanece como área técnica opcional, fora da sequência da campanha.

O protagonista mantém oito poses Idle/Walk/Run/Jump/Land/Fall/Hurt/Die;
o estado de escalada reutiliza apresentação existente. Cachorros e pombos
mantêm poses estáticas de movimento e derrota. Sprites, pivôs e colisores
continuam com os ajustes previamente validados. A pessoa do Parque é
estática e sua cabeça acompanha o contorno superior do sprite.

O panorama da fase 3 conserva a viela e a casa únicas. O fundo e as texturas
foram recompostos em pixels nativos na etapa visual anterior, incluindo
continuidade de recortes decorativos, rua e subsolo; geometria não mudou.
Os checkpoints continuam ativos com SpriteRenderer desabilitado no prefab
compartilhado, inclusive após ativação e respawn.

## Regras finais

- **Vida:** três corações. Contato com inimigos causa dano e recuo; há
  invulnerabilidade temporária de 1,5 s para evitar dano duplicado.
- **Pisão:** cair sobre o topo do inimigo o derrota, concede 200 pontos e
  impulsiona o gatinho. A pose de derrotado aparece antes de ocultar o inimigo.
- **Peixe:** 10 pontos. **Tigela de leite:** recupera um coração até o máximo
  de três. **Sachê:** recupera 50 de energia até o máximo de 100.
- Curas e sachês permanecem disponíveis quando o recurso já está cheio.
- **Energia:** máximo 100; corrida consome 20/s; sem correr, recupera 8/s.
  Após esgotar, volta a permitir corrida ao recuperar 20. Andar e pular
  continuam disponíveis durante a exaustão.
- **Plataformas unidirecionais:** bancos, fontes, galhos, carros, caixas,
  lixeiras, cercas e apoios acessíveis. É possível atravessá-los de baixo
  para cima, pousar e descer com S. A descida ignora somente o apoio atual.
- **Checkpoints invisíveis:** ativados por contato, continuam definindo o
  ponto de retorno. Quedas que acionam o retorno recolocam o jogador no
  checkpoint, ou no nascimento inicial quando nenhum foi ativado.
- Coletas e pontos permanecem após respawn. Reiniciar a fase repõe seus
  objetos e reinicia seus pontos/itens, preservando o total consolidado das
  fases anteriores. Nova partida restaura três vidas e zera a pontuação.
- Não há salvamento permanente de campanha; fechar o jogo encerra o progresso.
  Volumes são preservados apenas durante a sessão aberta.
- As saídas não exigem um número mínimo de peixes nesta versão; a coleta
  favorece a pontuação. A vitória depende de alcançar a casa na terceira fase.

Valores técnicos preservados: caminhada 5, corrida 8, escalada 4,
impulso de pulo 12 e gravidade do Rigidbody2D 3. O pisão concede 200 pontos
e impulso de retorno 8. Os valores são registrados para reprodução, sem
rebalanceamento nesta entrega. Há efeitos de salto, coleta/pisão, dano e
morte; nenhuma música de fundo está atribuída atualmente. Controles de
volume e todos os menus existentes foram mantidos. O rodapé técnico legado
do menu permanece por estar fora do ajuste final autorizado.

## Validação final

**107/107 testes aprovados**, zero falhas e zero ignorados, em 357.27 segundos.

A suíte conserva os 105 testes existentes e acrescenta duas verificações
de câmera. Inclui movimento, poses/Animator, dano, pisão, respawn, vida,
energia, coletáveis, plataformas, S, patrulha, checkpoints invisíveis,
transições, menus, áudio e vitória. O percurso contínuo usa teclado virtual
interno à Unity, sem controlar teclado/mouse do sistema; `timeScale=4`
acelera somente a validação. Nenhum teletransporte ou reposição de vidas é
usado nesse percurso; testes isolados de componentes podem posicionar o jogador.

Referências GUID de assets serializados e scripts das cenas da build são
auditados por FinalizationBuilder.AuditReferences. A publicação local
compara hashes e blocos YAML para restringir as mudanças às duas câmeras.
Logs brutos e XML são resultados transitórios e foram removidos na limpeza
final. Os resultados consolidados permanecem neste documento e no resumo
sanitizado público VALIDACAO_FINAL.json. Os scripts dos testes foram preservados.
A revisão da referência JacqGame é somente leitura.

## Build definitiva e distribuição

Build Windows x64 de produção, 176 arquivos, **141.17 MiB** (148022854 bytes). Maior arquivo: `CatAdventure_Data/data.unity3d`, 50.12 MiB.

Saída: `00-Build-Windows/CatAdventure.exe`, StandaloneWindows64, Mono,
compressão LZ4HC, sem Development, depuração de scripts ou conexão ao
Profiler. A pasta inclui Data, bibliotecas e runtime necessários; Unity
Editor não é necessário para jogar. SHA256SUMS.txt identifica os arquivos
da build e não deve ser usado para separar ou remover dependências.

O despejo de símbolos Burst marcado DoNotShip foi removido; não é dependência
do jogo. A inicialização headless foi observada por 20 segundos sem erros e
encerrada pelo processo de validação, pois o menu permanece aguardando entrada.
Esse teste não abriu janela nem substitui a conferência gráfica do executável.

O BuildPipeline serializou defaults neutros de volume, filtros internos de
shaders URP e batching apenas na cópia isolada. Esses dados derivados foram
registrados localmente e os quatro arquivos autorais foram restaurados após
a build; não foram publicados como mudanças de configuração do jogo.

Distribuição principal: Code → Download ZIP no repositório GitHub, sem
dependência de Releases ou Git LFS. Compatibilidade de tamanhos é verificada
contra o limite de 100 MiB por arquivo; acima de 50 MiB pode haver aviso.
Fonte: https://docs.github.com/en/repositories/working-with-files/managing-large-files/about-large-files-on-github

## Repositório e operação

```text
cat_adventury/
├── 00-Build-Windows/       # CatAdventure.exe e todas as dependências
├── CatAdventure/
│   ├── Assets/            # Código, cenas, prefabs, arte, áudio, UI e testes
│   ├── Packages/          # Manifesto e lock das dependências
│   └── ProjectSettings/   # Configuração compartilhada da Unity
├── VALIDACAO_FINAL.json   # Resumo verificável da entrega
├── README.md
├── DEVELOPMENT.md
├── GDD.md
├── RELATORIO.md
├── MANUAL.md
├── CREDITOS.md
└── ROTEIRO_VIDEO.md
```

Library, Temp, Logs, UserSettings, cópias isoladas, Tools de autoria local e
relatórios históricos de Validation ficam fora da publicação pelo .gitignore.
A pasta 00-Build-Windows é explicitamente incluída, com todos os seus arquivos.

Branch local: main, identificada pela leitura de HEAD sem executar comandos Git.
Nenhum commit, push, merge, troca/criação de branch ou alteração de índice
é realizada por esta entrega. O remoto não é sincronizado. Publicação só
depois da autorização explícita da responsável.

## Conferência restante

Executar a build Windows na máquina de destino, conferir a câmera nas fases
2 e 3 e jogar até a vitória. Essa verificação manual do executável não foi
substituída pela inicialização headless. Nenhuma nova mecânica está pendente
para esta entrega. Identificação acadêmica e autoria/licenças de imagens
não fornecidas estão tratadas como não informadas em CREDITOS.md.

## Limpeza final da entrega — 13/12/2026

Inventário por origem e finalidade, sem exclusão genérica por extensão.
Arquivos de Assets (incluindo originais, JSONs necessários e todos os .meta),
Packages, ProjectSettings, testes automatizados, scripts de autoria e documentos
finais foram preservados. A build não foi regenerada nem modificada.

Contagem do diretório inteiro, incluindo .git preservado:

| Medida | Antes | Depois |
|---|---:|---:|
| Arquivos | 34460 | 2989 |
| Tamanho lógico em bytes | 2425688710 | 372342735 |

Economia líquida: 2053345975 bytes; 31471
arquivos descartáveis removidos. São tamanhos lógicos, não alocação de blocos
no disco. Sem .git: 32722 → 1251
arquivos; 2268994577 → 215648602 bytes.

Removidos: CatAdventure/Library (31278 arquivos), CatAdventure/Logs (11),
Tools/__pycache__ (17) e 165 saídas históricas de Validation: logs, XMLs de
execuções, snapshots JSON temporários, previews PNG e backup de prefab.
Não havia builds antigas nem cópias isoladas restantes. Foram mantidos em
Validation somente reference-before.json e reuse-manifest.json, dados de
proveniência usados pelas ferramentas locais; continuam fora da publicação.
UserSettings foi mantido localmente para preservar preferências e é ignorado.

.gitignore reforçado para diretórios de resultados de testes, cobertura e
caches de build. Nenhum resíduo selecionado estava rastreado no índice;
não houve alteração de índice, remoção Git, commit ou push. A pasta .git e
seus 1738 arquivos / 156694133 bytes são idênticos.

Conteúdo estimado para publicação: 1220 arquivos,
215421419 bytes. A maior redução ocorreu em caches locais
que já eram ignorados; não representa igual redução de uma publicação Git.

Integridade confirmada: 2987 hashes de arquivos
preservados, incluindo todo o código e assets. Build: 176 arquivos,
148022854 bytes; todos os 175 hashes de payload em SHA256SUMS.txt
e o próprio manifesto permanecem iguais ao estado anterior à limpeza.
Os 107/107 testes da entrega continuam registrados acima; não foram
reexecutados nem a Unity aberta nesta limpeza, pois o código não mudou e
isso reconstruiria caches. A próxima abertura do Editor reimportará o projeto.
