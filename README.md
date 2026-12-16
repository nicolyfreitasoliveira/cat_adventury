# Cat Adventure

Um jogo de plataforma 2D em pixel art para Windows x64. Ajude um gatinho
laranja a sair do Parque, atravessar a Rua Residencial e encontrar o
portão de casa. A campanha tem três fases.

## Baixar e jogar sem instalar a Unity

1. Abra o [repositório oficial](https://github.com/nicolyfreitasoliveira/cat_adventury) e selecione **Code → Download ZIP** na branch **main**.
2. No Windows, clique com o botão direito no ZIP e selecione **Extrair Tudo**.
3. Na pasta extraída, abra **cat_adventury-main → 00-Build-Windows**.
4. Execute **[CatAdventure.exe](00-Build-Windows/CatAdventure.exe)** e escolha **Iniciar aventura**.

O executável fica em `00-Build-Windows/CatAdventure.exe`. Mantenha toda a
pasta junta, incluindo as DLLs e as subpastas. Não execute de dentro do ZIP.
Para sair, use **Alt+F4**.

Quem recebeu **CatAdventure-Windows.zip** diretamente deve extrair o arquivo
e abrir **00-Build-Windows**. Essa cópia contém apenas o jogo e é enviada
separadamente. O download do GitHub já inclui o jogo, o projeto e a documentação.

## Controles

| Tecla | Ação |
|---|---|
| A/D ou setas esquerda/direita | Andar e mudar a direção |
| Shift esquerdo | Correr enquanto houver energia disponível |
| Espaço | Pular; cair sobre um inimigo permite derrotá-lo por pisão |
| S | Descer pela plataforma unidirecional em que estiver apoiado |
| W/S | Escalar dentro das áreas de escalada; S prioriza a descida de plataformas |
| Esc | Pausar ou continuar |

No chão sólido, S não permite atravessar o piso. Menus aceitam seleção dos
botões e oferecem início, pausa, reinício, retorno ao menu e ajustes de volume.
O controle de música permanece disponível, mas esta versão tem apenas efeitos
sonoros. Na pausa, **Continuar** preserva o impulso do salto ou da queda.
**Menu inicial** retorna à tela principal também a partir da Sandbox.

## Resultado dos testes

**119/119 testes Play Mode aprovados** em 15/12/2026. Nenhuma falha e
nenhum teste ignorado. A campanha foi percorrida do menu até a vitória
com teclado virtual, sem teletransporte ou reposição artificial de vidas.
Consulte o [registro de validação](VALIDACAO_FINAL.json) para conferir os
detalhes da execução e do pacote.

## História e objetivo

Um gatinho laranja começa preso no galho de uma árvore no Parque.
Ele usa a cabeça de uma pessoa como apoio para descer e procura o caminho
de volta para casa. Passa pela Rua Residencial, atravessa uma viela e a rua
final, chegando à casa identificada pelo portão com uma pegada.

O encerramento apresenta: **“Lar, doce lar! Você encontrou o caminho de
volta para casa!”**. Não há interior da casa, fases adicionais, cutscenes
ou diálogos complexos.

## Mecânicas e coletáveis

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

## Fases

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

## Inimigos

Cachorros patrulham o chão em velocidades e trechos diferentes, ignorando
as plataformas unidirecionais. Pombos patrulham o ar. Ambos podem ser
derrotados por pisão. Estar em um apoio só protege o gatinho quando houver
separação física real; não existe invulnerabilidade especial por plataforma.

## Câmera

Orthographic Size **6,5**, acompanhamento horizontal suave e limites
horizontais preservados. Nas fases 2 e 3, a altura é fixa em **y=4,92** e
**y=6,22193**, respectivamente, mantendo o enquadramento inicial. O campo
vertical comporta os pulos e os apoios atuais. Snap em respawns e transições
respeita essa altura. A cena e a configuração da câmera do Parque permanecem
intactas; o modo opcional de altura fixa fica desligado nela.

## Tecnologias

Unity **6000.5.8f1**, C#, física 2D, Animator, URP 2D e Unity UI.
Pacotes principais: Input System 1.20.0, Universal RP 17.5.0 (integrado ao Editor, manifesto solicita 17.6.0),
2D Animation 15.1.0, 2D Sprite/Tilemap 1.0.0, UGUI 2.5.0 e
Test Framework 1.7.0. As versões exatas e transitivas estão em
`CatAdventure/Packages/manifest.json` e `packages-lock.json`.
Sprites usam Point e importação sem compressão destrutiva. O protagonista
usa oito poses estáticas, com Animator e mudança de direção do visual.

## Estrutura do repositório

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
A pasta 00-Build-Windows é incluída com todos os seus arquivos. O Git
preserva os bytes da build para que os hashes coincidam após a extração.

## Abrir o projeto na Unity

1. Instale a Unity **6000.5.8f1** pelo Unity Hub.
2. Adicione a pasta **CatAdventure/** como projeto; não selecione a raiz
   do repositório nem a pasta da build.
3. Aguarde a restauração dos pacotes e a importação dos Assets; a primeira
   abertura pode precisar de internet e da licença normal do Editor.
4. Abra `Assets/Scenes/MainMenu.unity` e pressione **Play**.
5. Para testes, abra o Test Runner e execute os testes Play Mode.

Assets, Packages, ProjectSettings e arquivos `.meta` fazem parte do projeto.
Não são necessários os arquivos do JacqGame. As cenas finais já estão
salvas: não execute geradores legados sobre elas. Para gerar outra build,
é necessário o suporte Windows da Unity e uma saída vazia; o gerador
`FinalizationBuilder.BuildWindows` recusa sobrescrever um executável existente.

## Integridade da build

O arquivo [SHA256SUMS.txt](00-Build-Windows/SHA256SUMS.txt) lista os hashes
dos arquivos de execução. O campo `archive.sha256` do registro de validação
se aplica somente ao ZIP do jogo enviado separadamente. O ZIP gerado pelo
GitHub inclui outros arquivos e tem outro hash.

## Créditos e documentação

Responsável: Nicoly. Infraestrutura genérica adaptada do JacqGame, usado
somente como referência de leitura; arte fornecida pela responsável.
Origem e dados de atribuição conhecidos estão em [CREDITOS.md](CREDITOS.md).

- [DEVELOPMENT.md](DEVELOPMENT.md): arquitetura, configurações, testes e build.
- [GDD.md](GDD.md): design da versão final.
- [RELATORIO.md](RELATORIO.md): processo e resultados técnicos.
- [MANUAL.md](MANUAL.md): execução e regras para o jogador.
- [ROTEIRO_VIDEO.md](ROTEIRO_VIDEO.md): sequência sugerida de apresentação.
