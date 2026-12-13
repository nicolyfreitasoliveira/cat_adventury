# Manual — Cat Adventure

## Executar no Windows

1. Clique no botão verde **Code** do GitHub.
2. Selecione **Download ZIP**.
3. Extraia **completamente** o arquivo baixado.
4. Abra a pasta **00-Build-Windows** na raiz do repositório extraído.
5. Execute **CatAdventure.exe**.

**Não é necessário instalar a Unity. Todos os arquivos e subpastas de
00-Build-Windows devem permanecer juntos.** Não copie apenas o executável
e não execute o jogo de dentro do ZIP. No menu, escolha **Iniciar aventura**.

Build Windows x64 de produção, 176 arquivos, **141.17 MiB** (148022854 bytes). Maior arquivo: `CatAdventure_Data/data.unity3d`, 50.12 MiB.

## Objetivo

Um gatinho laranja começa preso no galho de uma árvore no Parque.
Ele usa a cabeça de uma pessoa como apoio para descer e procura o caminho
de volta para casa. Passa pela Rua Residencial, atravessa uma viela e a rua
final, chegando à casa identificada pelo portão com uma pegada.

O encerramento apresenta: **“Lar, doce lar! Você encontrou o caminho de
volta para casa!”**. Não há interior da casa, fases adicionais, cutscenes
ou diálogos complexos.

## Controles

| Tecla | Ação |
|---|---|
| A/D ou setas esquerda/direita | Andar e mudar a direção |
| Shift | Correr enquanto houver energia disponível |
| Espaço | Pular; cair sobre um inimigo permite derrotá-lo por pisão |
| S | Descer pela plataforma unidirecional em que estiver apoiado |
| W/S | Escalar dentro das áreas de escalada; S prioriza a descida de plataformas |
| Esc | Pausar ou continuar |

No chão sólido, S não permite atravessar o piso. Menus aceitam seleção dos
botões e oferecem início, pausa, reinício, retorno ao menu e ajustes de volume.

## Itens e sobrevivência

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

## Percurso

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

Cachorros passam pelo chão sob os apoios. Para evitá-los, salte ou use
plataformas mantendo separação física. Pombos patrulham o ar. Para o pisão,
atinja o inimigo caindo por cima; contato lateral pode causar dano.

## Câmera e menus

Orthographic Size **6,5**, acompanhamento horizontal suave e limites
horizontais preservados. Nas fases 2 e 3, a altura é fixa em **y=4,92** e
**y=6,22193**, respectivamente, mantendo o enquadramento inicial. O campo
vertical comporta os pulos e os apoios atuais. Snap em respawns e transições
respeita essa altura. A cena e a configuração da câmera do Parque permanecem
intactas; o modo opcional de altura fixa fica desligado nela.

Esc abre a pausa. Continuar retoma; Reiniciar fase reinicia a fase atual;
Menu inicial retorna à tela de entrada. Música/Efeitos ajustam os volumes
existentes. Game Over e vitória oferecem nova partida ou menu. Para fechar,
use o fechamento normal da janela ou Alt+F4.

## Integridade e solução de problemas

Extraia novamente o ZIP se faltarem UnityPlayer.dll, CatAdventure_Data ou
outras dependências. Não mova o exe sozinho. SHA256SUMS.txt permite comparar
os hashes com uma ferramenta SHA-256; uma diferença indica arquivos diferentes
dos inventariados. O jogo precisa de Windows x64 e ambiente gráfico compatível
com a Unity; o teste automático headless não mede desempenho gráfico do computador.

Se desejar editar ou testar o código, siga a seção de abertura na Unity do
README. Jogar a build não exige Unity Hub, Editor ou compilador C#.
Não há arquivo de save permanente para restaurar uma campanha após fechar.

## Validação da entrega

**107/107 testes aprovados**, zero falhas e zero ignorados, em 357.27 segundos.

A validação manual anterior foi informada como aprovada pela responsável.
A conferência restante é a execução da build definitiva, sobretudo a nova
estabilidade vertical nas fases 2 e 3.
