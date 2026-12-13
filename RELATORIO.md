# Relatório técnico — Cat Adventure

## Identificação

Projeto: Cat Adventure. Responsável informada: Nicoly. Não foram fornecidos
instituição, disciplina, professor, turma ou período letivo; nenhum dado
acadêmico foi criado para completar o relatório.

## Objetivo

Entregar um jogo de plataforma 2D em pixel art, independente do Editor para
o jogador, no qual um gatinho retorna à sua casa por três fases.

Um gatinho laranja começa preso no galho de uma árvore no Parque.
Ele usa a cabeça de uma pessoa como apoio para descer e procura o caminho
de volta para casa. Passa pela Rua Residencial, atravessa uma viela e a rua
final, chegando à casa identificada pelo portão com uma pegada.

O encerramento apresenta: **“Lar, doce lar! Você encontrou o caminho de
volta para casa!”**. Não há interior da casa, fases adicionais, cutscenes
ou diálogos complexos.

## Processo de desenvolvimento

Foi criado um projeto Unity independente com organização de Assets,
dependências e metadados próprios. A infraestrutura genérica do JacqGame
foi consultada e adaptada sem modificar a referência. Mecânicas foram
validadas em Sandbox e depois nas fases longas da campanha.

Sprites finais foram extraídos das fichas fornecidas, com transparência,
escala e pivôs ajustados. O cenário do Parque recebeu o nascimento no
galho e o apoio na cabeça de uma pessoa estática. Rua Residencial e Caminho
de Casa receberam panoramas proporcionais, apoios alinhados e transições.
Os marcadores de checkpoint foram ocultados sem desativar a lógica.

A responsável informou aprovação manual do jogo anterior à última mudança.
A finalização restringiu a mudança de execução à câmera das fases 2 e 3,
seguida de testes, build Windows e documentação. Não foram realizadas
operações Git nem interação visual com a Unity durante a automação.

## Produto implementado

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

Orthographic Size **6,5**, acompanhamento horizontal suave e limites
horizontais preservados. Nas fases 2 e 3, a altura é fixa em **y=4,92** e
**y=6,22193**, respectivamente, mantendo o enquadramento inicial. O campo
vertical comporta os pulos e os apoios atuais. Snap em respawns e transições
respeita essa altura. A cena e a configuração da câmera do Parque permanecem
intactas; o modo opcional de altura fixa fica desligado nela.

## Validação e resultados

**107/107 testes aprovados**, zero falhas e zero ignorados, em 357.27 segundos.

A suíte inclui os 105 testes anteriores e dois testes de câmera, com
campanha completa do galho à casa usando entrada virtual de jogo real.
Também verifica checkpoints invisíveis, apoios, S, contato físico, pisão,
coleta, energia, dano, respawn, menus, áudio e vitória. A ausência de
referências GUID e scripts inválidos é auditada antes da construção.

Build Windows x64 de produção, 176 arquivos, **141.17 MiB** (148022854 bytes). Maior arquivo: `CatAdventure_Data/data.unity3d`, 50.12 MiB.

Inventário, SHA-256 e tamanho por arquivo permitem conferir a entrega.
Logs detalhados permanecem locais; VALIDACAO_FINAL.json registra o resumo
sanitizado destinado ao repositório. A distribuição principal é o ZIP do
GitHub com a pasta completa, sem exigir Unity ao professor.

## Limitações e conclusão

Não foi implementado save permanente, interior de casa ou conteúdo além das
três fases. Não há música de fundo atribuída; efeitos e controles atuais
foram preservados. Identificação acadêmica e autoria/licenças externas
não informadas permanecem explicitadas nos créditos.

O produto fica concluído para conferência do executável pela responsável.
Essa conferência gráfica no Windows continua manual; os testes headless
não equivalem a uma avaliação visual e de desempenho em toda máquina.
Commit e publicação aguardam autorização explícita.
