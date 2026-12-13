# GDD — Cat Adventure

## Conceito e experiência

Plataforma 2D em pixel art para Windows x64, com uma campanha linear de
três fases. Exploração, saltos sobre apoios e gestão simples de vidas e
energia acompanham o retorno de um gatinho laranja à sua casa.

## História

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

## Regras implementadas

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

## Fases e progressão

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

## Personagens e obstáculos

Protagonista: gatinho laranja com oito poses estáticas controladas pelo
Animator. Pessoa estática no início do Parque: elemento de cenário e apoio
seguro. Inimigos: cachorros terrestres com patrulhas lentas, rápidas ou
curtas, e pombos aéreos.
Inimigos causam dano somente nas condições físicas existentes e admitem pisão.

Chão e elevações de terra permanecem sólidos; apoios usam colisão
unidirecional. Elementos decorativos não bloqueiam a patrulha dos cachorros.
O objetivo de cada fase é alcançar sua saída; peixes são opcionais para pontos.

## Apresentação, câmera e áudio

Orthographic Size **6,5**, acompanhamento horizontal suave e limites
horizontais preservados. Nas fases 2 e 3, a altura é fixa em **y=4,92** e
**y=6,22193**, respectivamente, mantendo o enquadramento inicial. O campo
vertical comporta os pulos e os apoios atuais. Snap em respawns e transições
respeita essa altura. A cena e a configuração da câmera do Parque permanecem
intactas; o modo opcional de altura fixa fica desligado nela.

Pixel art preservada com Point e proporções coerentes. Fundos definitivos
do Parque, Rua Residencial e Caminho de Casa estão integrados. Checkpoints
são invisíveis por opção de apresentação. Menus e efeitos existentes são
mantidos; não há música de fundo atribuída. HUD apresenta vidas, pontuação,
energia e instruções. Game Over permite iniciar nova partida; vitória
encerra a campanha na entrada da casa.

## Escopo final e validação

Não há interior da casa, diálogo complexo, cutscene, fase adicional ou
salvamento permanente. Sandbox é uma ferramenta opcional de validação.

**107/107 testes aprovados**, zero falhas e zero ignorados, em 357.27 segundos.

Build Windows x64 de produção, 176 arquivos, **141.17 MiB** (148022854 bytes). Maior arquivo: `CatAdventure_Data/data.unity3d`, 50.12 MiB.
